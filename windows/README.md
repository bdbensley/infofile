# InfoFile for Windows

A friendly file-card database in the spirit of InfoStar and
PFS:File / PFS:Report: design a form, enter records on cards, search
by example, and print grouped reports with totals. Start from one of
15 ready-made templates or design your own file.

By Brett Bensley and Mark Bensley. Dual-licensed under MIT and
Apache-2.0 (see License below).

Support the efforts by contributions to Venmo @Brett-Bensley-2, or
PayPal https://www.paypal.me/BrettBensley or bdbensley@gmail.com.

Visual Basic .NET WinForms, targeting **.NET Framework 4.8**, so the
same program runs on Windows 7 SP1, Windows 10, and Windows 11. All
data lives in one SQLite database file using the same schema as the
Gambas3 Linux version — one `.db` file works in both programs,
including files created from templates.

## Running it (no building)

Unzip the distribution and double-click `InfoFile.exe`. Keep
`System.Data.SQLite.dll` and the `x86\` / `x64\` folders (each holding
`SQLite.Interop.dll`, the native SQLite engine) beside the exe — the
program will not start without them.

First run on Windows 10/11: Windows may show a blue "Windows protected
your PC" box because InfoFile is a new program without a paid
code-signing certificate. Click **"More info"**, then **"Run anyway"**.
You only do this once.

Requires .NET Framework 4.8 (already installed on Windows 10/11; on
Windows 7 SP1 install it free from Microsoft first).

### Your data file

- With no argument: `infofile.db` beside the program if it exists,
  otherwise `%AppData%\InfoFile\infofile.db`, created clean (no files)
  on first run. A welcome message offers the template picker, a blank
  file, or the demo database.
- `infofile-demo.db` (included) is fictional demo data — an Inventory
  file (8 records, one below its reorder point, a calculated Value
  field, a saved low-stock search and an Inventory by Category report
  with totals) and a Contacts file (6 records). Open it with
  **File > Open another database** to explore safely, then open your
  real file again the same way. You can also pass a database path on
  the command line: `InfoFile.exe C:\path\to\file.db`, or write a
  fresh demo anywhere with `InfoFile.exe --demo C:\path\demo.db`.
- **File > Back up now** saves a dated copy
  (`infofile-backup-YYYYMMDD-HHMMSS.db`) beside your database. Back up
  regularly and keep a copy somewhere else (USB stick, another PC).

## Templates

**New file from template...** (button under the file list, or the File
menu) creates a file with a pre-designed form, two clearly fictional
sample records to delete, and ready saved reports — insurance
summaries with replacement-value totals where that makes sense:

1. Home Appliances
2. Electronics & Devices
3. Serial Numbers / Asset Register
4. Receipts & Purchases
5. Vinyl Records (LPs)
6. Maintenance Schedule
7. Contacts / Address Book
8. Inventory / Stock (Qty × Price value, calculated)
9. Books
10. Movies
11. Tools & Equipment
12. Vehicles
13. Home Inventory for Insurance (Qty × Replacement value, calculated)
14. Service / Repair Log
15. Memberships & Subscriptions (yearly cost, calculated)

The definitions live in `InfoFile\infofile-templates.txt` and are
embedded verbatim in the program; the Gambas3 Linux version embeds the
identical text, so both offer exactly the same templates.

## Features

File list on the left; tabs across the top:

- **Records** — index-card view: fields appear where you placed them
  on the form (labels above inputs, checkbox for yes/no, multi-line
  box for memo, calculated fields read-only and shaded). First / Prev
  / Next / Last with "Record n of m", New, Save, Delete, Duplicate, a
  sort picker (calculated fields included), and a browse grid below
  the card — click a row to jump to that record.
- **Design Form** — field list with Add / Delete field, a property
  editor (label, name, type, card X/Y in character/row units, width,
  required, default value, validation, formula, indexed), a live card
  preview as you type, and **Auto-layout card** to stack fields in
  order, PFS-style. Field types: text, number, money, date
  (yyyy-mm-dd), yes/no, memo. Adding a field to a file that already
  has records is fine; renaming a stored field keeps its data.
- **Search** — search by example: type an example in any fields, pick
  how each should match (`=` exact, `~` contains, `>`, `<`, `>=`,
  `<=`, `<>`), and Find. Blank fields are ignored; calculated fields
  are searchable. The found set becomes the Records tab's record set.
  Searches can be saved, loaded and deleted.
- **Reports** — pick fields and their order (Move up/down), group by
  a field, sort, tick numeric fields for subtotals per group plus a
  grand total, set a title, then Preview, Print, or Export CSV.
  Reports can run over all records or just the current found set, and
  can be saved, loaded and deleted.

Menus: File (New file from template, Open another database, Back up
now, Import CSV, Export CSV, Exit), Help (About). The status bar shows
the database path, current file and record count.

### Validation and calculated fields

- Validation per field: `list:New|Used|Broken` (must be one of) or
  `range:min:max` (either bound may be left empty, e.g. `range:0:`).
  Required fields, number/money parsing and real calendar dates are
  checked on save, with a message naming the field.
- A field with a formula is calculated — it has no stored column and
  is worked out when records are read. Formulas are parsed safely (no
  eval): numbers, field names, `+ - * /`, parentheses, unary minus,
  `ABS`, `ROUND(x[,n])`, `MIN`, `MAX`, and `IF(condition, a, b)` with
  comparisons `= <> < > <= >=`, including text comparisons like
  `IF(Period="Monthly", Cost*12, Cost)`. Calculated fields may use
  other calculated fields. Divide-by-zero, unknown fields and circular
  formulas show as an empty value with an error note on the card, never
  a crash. Examples: `=Qty*Price`, `=ROUND(Qty*Price,2)`,
  `=IF(Qty<Reorder,1,0)`.

### CSV import / export

Export writes a header row of field names and one row per record,
calculated fields included. Import maps columns by header name
(case-insensitive, any order); calculated and unknown columns are
ignored, rows that fail validation are skipped and counted with the
reason shown. Quoted fields with commas, quotes and newlines are
handled both ways.

## Building from source

Open `InfoFile.sln` in Visual Studio 2019/2022 and build, or from a
command line with the .NET SDK:

```
dotnet build InfoFile\InfoFile.vbproj -c Release
```

The main form shell is designer-built (`FMain.Designer.vb`) so it
opens in the Visual Studio form designer; the record/search/preview
cards are rendered in `FMain.vb` because their fields come from the
database. Core logic (`Logic.vb`, `Db.vb`, `Templates.vb`) is
GUI-free and written against `System.Data.Common`; `Provider.vb` is
the one place the shipped app names System.Data.SQLite.

Headless tests (260 checks: schema, file/field/record CRUD,
validation, formulas including string IF, search by example, report
grouping/subtotals/grand totals against hand-computed values, CSV
round-trips, demo seed, and every one of the 15 templates
instantiated, added to, searched and reported) run on .NET 8 and
link the exact same core sources, injecting Microsoft.Data.Sqlite
instead of System.Data.SQLite:

```
dotnet run --project InfoFile.Tests -c Release
dotnet run --project InfoFile.Tests -c Release -- --seed-demo infofile-demo.db
```

## First-run checklist (Windows)

This build was compiled and its core tested headlessly on Linux; the
Windows GUI and printer path have **not** been run yet. On first run
on Windows, please check:

1. `InfoFile.exe` starts (SmartScreen "More info" → "Run anyway" if
   asked) and the welcome message appears on the empty database.
2. **New file from template...** → Home Appliances → Create file: the
   card shows the two sample appliances; the Reports tab's saved
   "Insurance summary" previews with a replacement-value total.
3. Open `infofile-demo.db` (File > Open another database): Inventory
   shows 8 records, Value is calculated, the saved low-stock search
   finds the Wireless Mouse, and the saved report totals 2717.63.
4. Edit a record, Save, move away and back — the change stuck.
   Add a record, delete a sample record.
5. Design Form: add a field, Save field, see it on the Records card
   and in the preview; try Auto-layout.
6. Search by example (e.g. Category contains "hard"), then Show all.
7. Print a report preview; export a report CSV and a file CSV;
   import the file CSV into a scratch file.
8. File > Back up now, and confirm the dated backup file appears.

Anything that looks wrong — squeezed or overlapping card fields,
odd scaling, a dialog misbehaving — a screenshot helps fix it fast.

## Limits

- One database open at a time; one user at a time (SQLite file).
- Dates are entered as yyyy-mm-dd text.
- Deleting a field removes it from the form; its old data column is
  left in the database file but ignored by both versions.
- Money keeps full precision in storage (0.333 stays 0.333); display
  rounds to cents.

Instruction manual

infofile-manual.pdf, included in this package, is the full end-user
instruction manual: getting started on Windows and Linux, templates,
designing forms, search by example, reports, backup, a worked
insurance-inventory example, formula and validation references, and a
quick-reference card.

## License

InfoFile is dual-licensed under the MIT License and the Apache
License, Version 2.0. You may use, modify, and distribute it under
the terms of either license — see `LICENSE-MIT` and
`LICENSE-APACHE`. Copyright (c) 2026 Brett Bensley and Mark Bensley.
