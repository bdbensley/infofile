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

## Terms of Use, Disclaimer, and Limitation of Liability

**1. Acceptance.** By installing, copying, or using InfoFile, you accept these terms. If you do not accept them, do not use the program. These terms apply to every copy, including copies you share with others, so pass them along with the program. InfoFile is dual-licensed under the MIT License and the Apache License, Version 2.0 (see LICENSE-MIT and LICENSE-APACHE); these terms supplement that license and do not take away any rights it grants you. If these terms and the license ever conflict about your rights to use, copy, modify, or distribute the program, the license controls.

**2. Provided "as is" - no warranty.** InfoFile is provided "as is" and "as available," free of charge, with no warranty of any kind, express or implied, including any implied warranty of merchantability, fitness for a particular purpose, accuracy, or non-infringement. The authors do not promise that the program is error-free, that it will meet your needs, that it will work with your computer, printer, or other equipment or services, or that defects will be corrected. Software can contain mistakes even after careful testing, and you use it at your own risk.

**3. Verify before you rely on it.** You are responsible for checking everything the program records, calculates, or reports before you rely on it: the records you enter, calculated-field formulas and results, validation rules, search results, grouped reports with their subtotals and grand totals, CSV imports and exports, and any values you put on things - replacement values for insurance, prices, quantities, serial numbers, and dates. The ready-made templates and their sample records are examples only; check every field, formula, and report against your own records before you use them for real, and confirm anything you send to an insurer, an accountant, or anyone else against your own documents first. A wrong entry, a wrong formula, or a program mistake can put a wrong total in a report, and catching that is your job, not the program's.

**4. Backups are your responsibility.** Back up your database file regularly, keep copies somewhere other than the computer the program runs on (for example a USB flash drive or another computer), and test that a backup actually restores before you need it. A backup you have never tested may not save you. The authors are not responsible for lost, corrupted, or overwritten data, however it happens - program error, computer or drive failure, power loss, theft, accident, or misuse. If losing the data would hurt, your backup routine is the protection, not this program.

**5. Security and passwords.** You are responsible for who can reach the computer and the database file. Your records may hold names, addresses, phone numbers, serial numbers, values, and other private information; keep the computer, the database file, every backup, and every CSV export private and protected with your own passwords and physical security. Anyone who can open the database file can read and change it.

**6. Proper use.** Use the program only for lawful purposes and only with data you have the right to hold. Do not use it to defraud anyone, evade taxes, inflate an insurance claim, or misrepresent your records. You are responsible for your own records and dealings, and for complying with the laws that apply to you, including tax, privacy, and consumer-protection laws.

**7. No professional advice.** InfoFile is a record-keeping tool, not an accountant, tax advisor, lawyer, insurance professional, appraiser, or other professional. Nothing in the program, its templates, its manual, or its reports is tax, accounting, legal, insurance, valuation, or other professional advice, and a total the program prints is not an appraisal. For advice about your situation, consult a qualified professional.

**8. Limitation of liability.** To the fullest extent permitted by law, the authors (Brett Bensley and Mark Bensley) and Bensley Computers are not liable for any damages arising from the use of, or inability to use, this program - including lost profits, lost or corrupted data, wrong records, totals, or reports, insurance or tax consequences, or amounts owed to or by anyone, or any indirect, incidental, consequential, or punitive damages - even if advised such damages were possible. If liability cannot be excluded entirely, it is limited to the amount you paid for the program, which may be nothing. Some places do not allow certain warranty exclusions or liability limits, so parts of these terms may not apply to you; the rest still applies.

**9. Support and updates.** Support, fixes, and updates are offered, if at all, as a courtesy and may be changed or stopped at any time. Voluntary contributions toward the effort do not create a warranty, a support contract, or any other obligation.

**10. About these terms.** These terms are written in plain English to state clearly who bears which risk; they are not legal advice and do not guarantee any particular legal outcome. If you need terms reviewed for your business, or if any part of these terms is unclear, consult your own attorney.
