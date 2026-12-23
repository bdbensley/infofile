# InfoFile

A friendly personal database — the power of InfoStar with the ease of
PFS:File and PFS:Report. Design your own record-card forms, enter
records like index cards, search by example, and print grouped reports
with subtotals and grand totals. No programming, no cloud, no
subscription: your data stays in one file on your machine.

![InfoFile records](linux/screenshot-records.png)

**Two versions, one database.** Windows (Visual Basic .NET, Windows
7 SP1/10/11) and Linux (Gambas3) open the same SQLite database file,
so you can start a file on one and continue on the other.

**15 ready-made templates**, each with a designed form, sample
records, and ready reports: Home Appliances, Electronics & Devices,
Serial Numbers / Asset Register, Receipts & Purchases, Vinyl Records
(LPs), Maintenance Schedule, Contacts / Address Book, Inventory /
Stock, Books, Movies, Tools & Equipment, Vehicles, Home Inventory
for Insurance, Service / Repair Log, Memberships & Subscriptions.

Also: calculated fields with plain formulas (Qty × Price),
validation, saved searches and reports, CSV import/export, dated
backup, demo database, and a full 34-page instruction manual in the
classic style (`manual/infofile-manual.pdf`).

## Download

Ready-to-run packages are on the
[Releases page](https://github.com/bdbensley/infofile/releases):
`infofile-windows-distribution.zip`,
`infofile-distribution.zip` (Linux), and `infofile-manual.pdf`.

## Build from source

- **Linux:** install Gambas 3 (`sudo apt install gambas3
  gambas3-gb-db gambas3-gb-db-sqlite3`), then open `linux/` in the
  Gambas IDE or compile with `gbc3`. See `linux/README.md`.
- **Windows:** open `windows/InfoFile.sln` in Visual Studio
  (.NET Framework 4.8). See `windows/README.md`.

The shared database schema is specified in `SPEC.md`; the canonical
template definitions are in `infofile-templates.txt`.

## License

InfoFile is dual-licensed under the MIT License and the Apache
License, Version 2.0. You may use, modify, and distribute it under
the terms of either license — see `LICENSE-MIT` and
`LICENSE-APACHE`. Copyright (c) 2026 Brett Bensley and Mark Bensley.

By Brett Bensley and Mark Bensley. Support our efforts with a
contribution: Venmo @Brett-Bensley-2, or PayPal
https://www.paypal.me/BrettBensley or bdbensley@gmail.com.
