using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
namespace KioskSystem;

/// <summary>What the Order History toolbar asks for. Null / empty = "no filter on this".</summary>
public class OrderFilter {
    public string? Type, Payment, Category, Status, Search; public DateTime? From, To; public string Sort = "Newest first";
}
/// <summary>What the Audit Log toolbar asks for.</summary>
public class AuditFilter {
    public string? Action, User, Search; public DateTime? From, To; public string Sort = "Newest activity first";
}
public record AuditRow(string Time, string User, string Action, string Detail);

// Read-only queries. Nothing here inserts, updates or deletes. All filtering runs inside MongoDB (not in memory).
public static partial class Db {
    public const int FilterLimit = 1000;   // max rows shown at once; the status line says when more match
    static DateTime DayStart(DateTime d) => DateTime.SpecifyKind(d.Date, DateTimeKind.Local);

    // ---------- dropdown contents: only values that really exist in the database ----------
    static List<string> Clean(IEnumerable<string?> xs) => xs.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!).Distinct().OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
    public static List<string> OrderTypes() => Clean(Orders.Distinct(o => o.Type, FilterDefinition<Order>.Empty).ToList());
    public static List<string> PaymentTypes() => Clean(Orders.Distinct(o => o.Payment, FilterDefinition<Order>.Empty).ToList());
    public static List<string> OrderStatuses() => Clean(Orders.Distinct(o => o.Status, FilterDefinition<Order>.Empty).ToList());
    public static List<string> Categories() => Clean(Items.Distinct(i => i.Category, FilterDefinition<Item>.Empty).ToList());
    public static List<string> AuditActions() => Clean(Audit.Distinct<string>("action", FilterDefinition<BsonDocument>.Empty).ToList());
    public static List<string> AuditUsers() => Clean(Audit.Distinct<string>("user", FilterDefinition<BsonDocument>.Empty).ToList());

    // ---------- order history ----------
    static FilterDefinition<Order> BuildOrderFilter(OrderFilter f) {
        var b = Builders<Order>.Filter; var all = new List<FilterDefinition<Order>>();
        if (!string.IsNullOrEmpty(f.Type)) all.Add(b.Eq(o => o.Type, f.Type));
        if (!string.IsNullOrEmpty(f.Payment)) all.Add(b.Eq(o => o.Payment, f.Payment));
        if (!string.IsNullOrEmpty(f.Status)) all.Add(b.Eq(o => o.Status, f.Status));
        if (f.From != null) all.Add(b.Gte(o => o.Time, DayStart(f.From.Value)));
        if (f.To != null) all.Add(b.Lt(o => o.Time, DayStart(f.To.Value).AddDays(1)));   // end date is inclusive
        if (!string.IsNullOrEmpty(f.Category)) {
            // order lines store the item name, so the category is resolved through the menu: "orders with at least one item from this category"
            var names = Items.Find(i => i.Category == f.Category).Project(i => i.Name).ToList();
            all.Add(b.ElemMatch(o => o.Lines, Builders<Line>.Filter.In(l => l.Name, names)));
        }
        var s = f.Search?.Trim();
        if (!string.IsNullOrEmpty(s)) {
            var rx = new BsonRegularExpression(Regex.Escape(s), "i");   // escaped: typed text is never treated as a pattern
            var any = new List<FilterDefinition<Order>> {
                b.Regex(o => o.Cashier, rx), b.Regex(o => o.Type, rx), b.Regex(o => o.Payment, rx),
                b.ElemMatch(o => o.Lines, Builders<Line>.Filter.Regex(l => l.Name, rx)) };
            if (int.TryParse(s.TrimStart('#'), out var n)) any.Add(b.Eq(o => o.Number, n));
            if (s.Length == 24 && ObjectId.TryParse(s, out _)) any.Add(b.Eq(o => o.Id, s));
            all.Add(b.Or(any));
        }
        return all.Count == 0 ? FilterDefinition<Order>.Empty : b.And(all);
    }

    /// <returns>rows to show, how many orders matched, how many orders exist in total</returns>
    public static (List<Order> Rows, long Matched, long Total) QueryOrders(OrderFilter f) {
        var def = BuildOrderFilter(f); var so = Builders<Order>.Sort;
        var sort = f.Sort switch {
            "Oldest first" => so.Ascending(o => o.Time),
            "Highest total" => so.Combine(so.Descending(o => o.Total), so.Descending(o => o.Time)),
            "Lowest total" => so.Combine(so.Ascending(o => o.Total), so.Descending(o => o.Time)),
            _ => so.Descending(o => o.Time)
        };
        var rows = Orders.Find(def).Sort(sort).Limit(FilterLimit).ToList();
        return (rows, Orders.CountDocuments(def), Orders.CountDocuments(FilterDefinition<Order>.Empty));
    }

    // ---------- audit log ----------
    public static (List<AuditRow> Rows, long Matched, long Total) QueryLogs(AuditFilter f) {
        var b = Builders<BsonDocument>.Filter; var all = new List<FilterDefinition<BsonDocument>>();
        if (!string.IsNullOrEmpty(f.Action)) all.Add(b.Eq("action", f.Action));
        if (!string.IsNullOrEmpty(f.User)) all.Add(b.Eq("user", f.User));
        if (f.From != null) all.Add(b.Gte("time", DayStart(f.From.Value).ToUniversalTime()));   // audit times are stored in UTC
        if (f.To != null) all.Add(b.Lt("time", DayStart(f.To.Value).AddDays(1).ToUniversalTime()));
        var s = f.Search?.Trim();
        if (!string.IsNullOrEmpty(s)) {
            var rx = new BsonRegularExpression(Regex.Escape(s), "i");
            all.Add(b.Or(b.Regex("detail", rx), b.Regex("user", rx), b.Regex("action", rx)));
        }
        var def = all.Count == 0 ? FilterDefinition<BsonDocument>.Empty : b.And(all);
        var so = Builders<BsonDocument>.Sort;
        var sort = f.Sort switch {
            "Oldest activity first" => so.Ascending("time"),
            "User name (A–Z)" => so.Combine(so.Ascending("user"), so.Descending("time")),
            "User name (Z–A)" => so.Combine(so.Descending("user"), so.Descending("time")),
            _ => so.Descending("time")
        };
        var rows = Audit.Find(def).Sort(sort).Limit(FilterLimit).ToList().Select(d => new AuditRow(
            d.GetValue("time", BsonNull.Value).IsValidDateTime ? d["time"].ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "",
            d.GetValue("user", "-").ToString()!, d.GetValue("action", "").ToString()!, d.GetValue("detail", "").ToString()!)).ToList();
        return (rows, Audit.CountDocuments(def), Audit.CountDocuments(FilterDefinition<BsonDocument>.Empty));
    }
}
