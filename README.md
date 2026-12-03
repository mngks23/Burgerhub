# Burger Hub Kiosk System (C# WinForms + MongoDB)
1. Install MongoDB Community Server (running on mongodb://localhost:27017) or set env var MONGO_URI (e.g. Atlas).
2. Open KioskSystem.csproj in Visual Studio 2022 -> restore NuGet (MongoDB.Driver) -> F5.
3. Logins (change them in Admin > Staff): admin/admin123, cashier/cashier123, kitchen/kitchen123
Database: kiosk_db -> menu_items, orders, users, counters, audit_logs (created and seeded automatically).

## Editing the UI
Every window has a .Designer.cs file: double-click e.g. KioskForm.cs in Solution Explorer to open the visual designer.
Drag, resize, recolor, rename text. Event handlers live in the matching .cs file (e.g. btnCheckout_Click).
On the Kiosk form, the two hidden buttons btnTileTemplate / btnCategoryTemplate (pick them in the Properties window dropdown)
control the look of all menu tiles and category buttons that are generated from the database.

## v3 – Admin dashboard
Admins log in straight to the dashboard (sidebar: Dashboard, Orders, Menu & Inventory, Sales Reports, Staff, Audit Log, Kiosk, Kitchen).
Dashboard cards and 4 charts (today by hour, this week, selectable month, last 6 months) read live from MongoDB and auto-refresh every 5s.
Cancelled orders are excluded from every total. Charts are drawn by ComboChart.cs (no extra NuGet packages).

## v4 – Customer self-order kiosk
Customer Kiosk (full-screen, photo tiles, Esc = staff exit) -> customer gets an order number (status "Awaiting Payment", stock reserved)
-> Cashier Station finds the number, takes payment -> order goes to the Kitchen. Unpaid orders are cancelled after 30 min.
Unpaid orders are NOT counted in sales/income until paid. Photos: see Images/README.txt or upload in Edit Item.

## v5 – Bigger touch targets
Menu tiles, category buttons, cart +/- buttons, and the Pay / Start Over / Dine In / Take Out buttons are all larger for touchscreens.
Menu tiles resize automatically to fill the screen width (at least 2 columns). Real photos: see Images/README.txt.

## v6 – Real printable receipt
Receipt.cs draws an 80 mm thermal-style receipt: store header, big order number, date/time, cashier, itemised lines with options, VAT breakdown, total, cash/card paid and change.
Shown after payment (Cashier Station: "Print the receipt?" / walk-in Kiosk) and from Admin > Orders > "View / Print Receipt" (reprint any past order).
It opens a Print Preview with a Print button. Edit the store name, address, TIN, footer, VAT and paper width (80/58 mm) at the top of Receipt.cs.
Set AutoPrint = true there to print straight to the default printer with no preview.

## v7 – Advanced filtering (Orders + Audit Log)
Admin > Orders and Admin > Audit Log have a filter toolbar (AdminForm.Filters.cs, DbFilters.cs). Every change re-queries MongoDB immediately; filters combine with AND.
- Orders: search (order #, item, cashier), order type, payment type, item type (category), status, From/To date, sort (newest / oldest / highest / lowest total), Clear Filters.
- Audit Log: search (description / username / action), activity type, user, From/To date, sort (newest / oldest / user A-Z / user Z-A), Clear Filters, Refresh.
- Dropdowns list only values that exist in the database. Orange chips show active filters; click a chip to remove it.
- Read-only: no schema change, no new collections, existing records untouched. Shows up to 1000 rows; the status line says when more match.
