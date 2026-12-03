﻿﻿using System.ComponentModel;
using System.Security.Cryptography;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
namespace KioskSystem;

public class Item {
    [BsonId, BsonRepresentation(BsonType.ObjectId)] public string? Id { get; set; }
    public string Name { get; set; } = ""; public string Category { get; set; } = ""; public decimal Price { get; set; }
    public string Emoji { get; set; } = "🍽️"; public int Stock { get; set; } = 100; public bool Available { get; set; } = true;
    [Browsable(false), BsonIgnoreIfNull] public byte[]? Photo { get; set; }
}
public class Line {
    public string Name { get; set; } = ""; public string Options { get; set; } = ""; public decimal Price { get; set; } public int Qty { get; set; } = 1;
    [BsonIgnore] public decimal Total => Price * Qty;
}
public class Order {
    [BsonId, BsonRepresentation(BsonType.ObjectId)] public string? Id { get; set; }
    public int Number { get; set; } public string DayKey { get; set; } = "";
    [BsonDateTimeOptions(Kind = DateTimeKind.Local)] public DateTime Time { get; set; } = DateTime.Now;
    public string Type { get; set; } = ""; public string Payment { get; set; } = ""; public string Status { get; set; } = "Preparing";
    public string Cashier { get; set; } = ""; public decimal Paid { get; set; }   // cash/card amount handed over (for the receipt)
    public List<Line> Lines { get; set; } = new(); public decimal Total { get; set; }
}
public class User {
    [BsonId, BsonRepresentation(BsonType.ObjectId)] public string? Id { get; set; }
    public string Username { get; set; } = ""; public string Hash { get; set; } = ""; public string Salt { get; set; } = ""; public string Role { get; set; } = "Cashier";
}
public static class Session { public static User? User; }

public static partial class Db {
    static IMongoCollection<Item> Items = null!; static IMongoCollection<Order> Orders = null!; static IMongoCollection<User> Users = null!;
    static IMongoCollection<BsonDocument> Counters = null!, Audit = null!;
    static Db() { BsonSerializer.RegisterSerializer(new DecimalSerializer(BsonType.Decimal128)); }

    public static void Connect() {
        var s = MongoClientSettings.FromConnectionString(Environment.GetEnvironmentVariable("MONGO_URI") ?? "mongodb://localhost:27017");
        s.ServerSelectionTimeout = TimeSpan.FromSeconds(4);
        var d = new MongoClient(s).GetDatabase("kiosk_db");
        d.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
        Items = d.GetCollection<Item>("menu_items"); Orders = d.GetCollection<Order>("orders"); Users = d.GetCollection<User>("users");
        Counters = d.GetCollection<BsonDocument>("counters"); Audit = d.GetCollection<BsonDocument>("audit_logs");
        var uq = new CreateIndexOptions { Unique = true };
        Items.Indexes.CreateOne(new CreateIndexModel<Item>(Builders<Item>.IndexKeys.Ascending(i => i.Name), uq));
        Users.Indexes.CreateOne(new CreateIndexModel<User>(Builders<User>.IndexKeys.Ascending(u => u.Username), uq));
        Orders.Indexes.CreateOne(new CreateIndexModel<Order>(Builders<Order>.IndexKeys.Ascending(o => o.DayKey).Ascending(o => o.Number), uq));
        Orders.Indexes.CreateOne(new CreateIndexModel<Order>(Builders<Order>.IndexKeys.Descending(o => o.Time)));
        if (Items.CountDocuments(FilterDefinition<Item>.Empty) == 0) Seed();
        if (Users.CountDocuments(FilterDefinition<User>.Empty) == 0) { CreateUser("admin", "admin123", "Admin"); CreateUser("cashier", "cashier123", "Cashier"); CreateUser("kitchen", "kitchen123", "Kitchen"); }
    }

    static void Seed() {
        Item I(string n, string c, decimal p, string e) => new() { Name = n, Category = c, Price = p, Emoji = e };
        Items.InsertMany(new[] {
            I("Classic Burger","Burgers",59,"🍔"), I("Cheeseburger","Burgers",69,"🍔"), I("Double Cheeseburger","Burgers",99,"🍔"), I("Bacon Burger","Burgers",89,"🥓"), I("Mushroom Swiss Burger","Burgers",95,"🍄"),
            I("Fried Chicken 1pc","Chicken",75,"🍗"), I("Fried Chicken 2pc","Chicken",139,"🍗"), I("Chicken Sandwich","Chicken",79,"🥪"), I("Chicken Nuggets 6pc","Chicken",89,"🍗"), I("Spicy Wings 4pc","Chicken",99,"🌶️"),
            I("French Fries","Sides",45,"🍟"), I("Onion Rings","Sides",55,"🧅"), I("Mashed Potato","Sides",35,"🥔"), I("Coleslaw","Sides",30,"🥗"), I("Creamy Spaghetti","Sides",59,"🍝"),
            I("Cola","Drinks",35,"🥤"), I("Lemon-Lime Soda","Drinks",35,"🥤"), I("Iced Tea","Drinks",35,"🧋"), I("Orange Juice","Drinks",49,"🍊"), I("Hot Coffee","Drinks",45,"☕"), I("Bottled Water","Drinks",25,"💧"),
            I("Soft Serve Sundae","Desserts",39,"🍨"), I("Apple Pie","Desserts",35,"🥧"), I("Halo-Halo","Desserts",69,"🍧"),
            I("Burger Combo","Combos",119,"🍔"), I("Chicken Combo","Combos",149,"🍗"), I("Kids Meal","Combos",109,"🧒"), I("Family Bundle (4 pax)","Combos",499,"👨‍👩‍👧‍👦") });
    }

    // ---- users / security ----
    static string HashPw(string p, byte[] salt) => Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(p, salt, 100_000, HashAlgorithmName.SHA256, 32));
    public static void CreateUser(string name, string pw, string role) {
        var salt = RandomNumberGenerator.GetBytes(16);
        Users.InsertOne(new User { Username = name, Salt = Convert.ToBase64String(salt), Hash = HashPw(pw, salt), Role = role });
    }
    public static User? Login(string name, string pw) {
        var u = Users.Find(x => x.Username == name).FirstOrDefault(); if (u == null) return null;
        return CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(HashPw(pw, Convert.FromBase64String(u.Salt))), Convert.FromBase64String(u.Hash)) ? u : null;
    }
    public static List<User> GetUsers() => Users.Find(FilterDefinition<User>.Empty).ToList();
    public static void DeleteUser(string id) { Users.DeleteOne(u => u.Id == id); Log("USER_DELETE", id); }
    public static void ResetPw(string id, string pw) {
        var salt = RandomNumberGenerator.GetBytes(16);
        Users.UpdateOne(u => u.Id == id, Builders<User>.Update.Set(u => u.Salt, Convert.ToBase64String(salt)).Set(u => u.Hash, HashPw(pw, salt))); Log("PW_RESET", id);
    }
    public static void Log(string action, string detail) =>
        Audit.InsertOne(new BsonDocument { { "time", DateTime.UtcNow }, { "user", Session.User?.Username ?? "-" }, { "action", action }, { "detail", detail } });
    public static List<object> Logs() => Audit.Find(FilterDefinition<BsonDocument>.Empty).Sort(Builders<BsonDocument>.Sort.Descending("time")).Limit(300).ToList()
        .Select(d => (object)new { Time = d["time"].ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"), User = d["user"].AsString, Action = d["action"].AsString, Detail = d["detail"].AsString }).ToList();

    // ---- menu ----
    public static List<Item> GetMenu(bool all = false) => Items.Find(all ? FilterDefinition<Item>.Empty : Builders<Item>.Filter.Eq(i => i.Available, true)).ToList();
    public static void SaveItem(Item i) {
        if (i.Id == null) Items.InsertOne(i); else Items.ReplaceOne(x => x.Id == i.Id, i);
        Log("MENU_SAVE", $"{i.Name} ₱{i.Price} stock={i.Stock} available={i.Available}");
    }
    public static void DeleteItem(string id) { Items.DeleteOne(i => i.Id == id); Log("MENU_DELETE", id); }
    public static void AddStock(string id, int n) { Items.UpdateOne(i => i.Id == id, Builders<Item>.Update.Inc(i => i.Stock, n)); Log("STOCK", $"{id} {n:+#;-#}"); }

    // ---- orders ----
    static int NextNo(string key) => Counters.FindOneAndUpdate(Builders<BsonDocument>.Filter.Eq("_id", "order-" + key), Builders<BsonDocument>.Update.Inc("seq", 1),
        new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After })["seq"].AsInt32;   // atomic counter, no duplicates

    static void Restock(IEnumerable<Line> ls) { foreach (var l in ls) Items.UpdateOne(i => i.Name == l.Name, Builders<Item>.Update.Inc(i => i.Stock, l.Qty)); }

    /// Atomically deducts stock per item (rolls back on failure), numbers the order and saves it. Returns an error message or null.
    public static string? PlaceOrder(Order o) {
        var done = new List<Line>();
        foreach (var l in o.Lines) {
            var r = Items.UpdateOne(i => i.Name == l.Name && i.Available && i.Stock >= l.Qty, Builders<Item>.Update.Inc(i => i.Stock, -l.Qty));
            if (r.ModifiedCount == 0) { Restock(done); return $"Sorry, not enough stock for {l.Name}."; }
            done.Add(l);
        }
        o.DayKey = DateTime.Today.ToString("yyyyMMdd"); o.Number = NextNo(o.DayKey); o.Time = DateTime.Now;
        try { Orders.InsertOne(o); } catch { Restock(done); throw; }
        Log("ORDER", $"#{o.Number:000} ₱{o.Total} {o.Payment}"); return null;
    }
    public static List<Order> ActiveOrders() => Orders.Find(o => o.Status == "Preparing" || o.Status == "Ready").SortBy(o => o.Time).ToList();
    public static void SetStatus(string id, string s) => Orders.UpdateOne(o => o.Id == id, Builders<Order>.Update.Set(o => o.Status, s));
    public static bool Cancel(string id) {
        var o = Orders.FindOneAndUpdate(x => x.Id == id && x.Status != "Cancelled", Builders<Order>.Update.Set(x => x.Status, "Cancelled"));
        if (o == null) return false; Restock(o.Lines); Log("CANCEL", $"#{o.Number:000} ₱{o.Total}"); return true;
    }
    public static Order? GetOrder(string id) => Orders.Find(o => o.Id == id).FirstOrDefault();
    public static void UpdateUser(string id, string name, string role) {
        Users.UpdateOne(u => u.Id == id, Builders<User>.Update.Set(u => u.Username, name).Set(u => u.Role, role)); Log("USER_EDIT", $"{name} ({role})");
    }
    public static List<Order> PendingOrders() => Orders.Find(o => o.Status == "Awaiting Payment").SortBy(o => o.Time).ToList();
    public static bool PayOrder(string id, string method, decimal paid = 0) {
        var r = Orders.UpdateOne(o => o.Id == id && o.Status == "Awaiting Payment", Builders<Order>.Update.Set(o => o.Status, "Preparing").Set(o => o.Payment, method).Set(o => o.Paid, paid)
            .Set(o => o.Cashier, Session.User?.Username ?? "cashier").Set(o => o.Time, DateTime.Now));
        if (r.ModifiedCount > 0) Log("PAYMENT", $"{id} {method}"); return r.ModifiedCount > 0;
    }
    public static void ExpireUnpaid(int minutes) {   // unpaid kiosk orders are cancelled and their stock returned
        var cut = DateTime.Now.AddMinutes(-minutes);
        foreach (var o in Orders.Find(x => x.Status == "Awaiting Payment" && x.Time < cut).ToList()) Cancel(o.Id!);
    }
    public static long LowStockCount(int n) => Items.CountDocuments(i => i.Stock <= n);
    public static List<Order> History(DateTime? day) {
        if (day == null) return Orders.Find(FilterDefinition<Order>.Empty).SortByDescending(o => o.Time).Limit(500).ToList();
        var a = DateTime.SpecifyKind(day.Value.Date, DateTimeKind.Local); var b = a.AddDays(1);
        return Orders.Find(o => o.Time >= a && o.Time < b).SortByDescending(o => o.Time).ToList();
    }
    public static List<Order> Between(DateTime a, DateTime b) {   // sales = non-cancelled orders in [a,b)
        a = DateTime.SpecifyKind(a, DateTimeKind.Local); b = DateTime.SpecifyKind(b, DateTimeKind.Local);
        return Orders.Find(o => o.Time >= a && o.Time < b && o.Status != "Cancelled" && o.Status != "Awaiting Payment").ToList();
    }
}

public static class UI {
    public static string Summary(Order o) => string.Join("; ", o.Lines.Select(l => $"{l.Qty}x {l.Name} {l.Options}".Trim()));
}
