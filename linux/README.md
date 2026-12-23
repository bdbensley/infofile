# InfoFile

Design your own record cards — the power of InfoStar with the ease of
PFS:File and PFS:Report. Linux (Gambas 3) version; the same database
file opens in the Windows version of InfoFile.

Authors: **Brett Bensley and Mark Bensley**

Support our efforts with a contribution: Venmo **@Brett-Bensley-2**, or
PayPal https://www.paypal.me/BrettBensley or bdbensley@gmail.com.

## Run it

You need Gambas 3 with the database components:

```
sudo apt install gambas3 gambas3-gb-db gambas3-gb-db-sqlite3
gbr3 infofile.gambas                  # your own database (starts empty)
gbr3 infofile.gambas infofile-demo.db # try the demo data first
```

Your database is `infofile.db` beside the program if one is there,
otherwise `~/infofile-data/infofile.db`. Pass a path to open a
different database. File > Back up database now writes a dated copy
(`infofile-backup-YYYYMMDD-HHMMSS.db`) beside it.

To modify the program, open this folder in the Gambas IDE
(`gambas3 infofile/`). The main window layout is designer-built in
`.src/FMain.form`; all rules live in the GUI-free `.src/Data.module`
and `.src/Logic.module`.

## What it does

- **Files** — each file is a set of records you design: Inventory,
  Contacts, Books, anything. Start blank or from a template (below).
- **Design Form** — add fields (text, number, money, date, yes/no,
  memo), place them on the card (column 0 = left, 48 = right; rows
  0, 1, 2...), set required/default/indexed, validation
  (`range:min:max` or `list:a|b|c`), or make a **calculated field**
  with a formula: `Qty * Price`,
  `IF(Period="Monthly", Cost*12, Cost)`. Functions: ABS, ROUND, MIN,
  MAX, IF, with comparisons `= <> < > <= >=`. Calculated fields can
  use other calculated fields; errors (divide by zero, unknown field,
  circular formula) show as "Error" with the reason in the tooltip.
  **Auto-layout** stacks fields in order, PFS-style.
- **Records** — index-card view plus a browse list below. First/Prev/
  Next/Last, New/Save/Delete/Duplicate, sort by any field (including
  calculated). Calculated values update live as you type.
- **Search** — search by example: fill in a blank card, pick an
  operator per field (`=` exact, `~` contains, `> < >= <= <>`),
  Find. Results become the current record set. Save searches by name.
- **Reports** — pick fields in order, group by, sort, tick totals
  fields (double-click) for subtotals + grand total. Preview, print,
  or export CSV. Save reports by name. Reports run on the current
  record set, so search first to report on just the found records.
- **CSV** — File > Export/Import CSV per file. Header row = field
  names; export includes calculated fields; import maps by header
  name and reports imported/skipped rows.

## Templates

**New from template...** offers 15 ready-made designs, each with a
designed form, two sample records (delete them when ready), and
ready-made report(s) — insurance summaries with replacement-value
totals where they make sense:

Home Appliances · Electronics & Devices · Serial Numbers / Asset
Register · Receipts & Purchases · Vinyl Records (LPs) · Maintenance
Schedule · Contacts / Address Book · Inventory / Stock · Books ·
Movies · Tools & Equipment · Vehicles · Home Inventory for Insurance ·
Service / Repair Log · Memberships & Subscriptions

The definitions are identical in the Windows version; the canonical
text is `infofile-templates.txt` in this folder (also embedded in the
program, so the compiled file is self-contained).

## Demo database

`infofile-demo.db` has two fictional files: **Inventory** (8 items,
calculated Stock value = Qty × Price, one item below its reorder
level, a saved "Hardware items" search and an "Inventory by Category"
report totaling $4,016.74) and **Contacts** (6 people). Regenerate it
any time with `gbr3 infofile.gambas -- --demo infofile-demo.db`.

## Data format

One SQLite file, shared with the Windows version
(`PRAGMA user_version=1`): `_infofile`, `_files`, `_fields`,
`_searches`, `_reports`, plus one `f_<id>` table per file holding the
stored fields (calculated fields are computed, not stored). Dates are
ISO `YYYY-MM-DD`, money/number are REAL, yes/no is 0/1.

## Tests

Headless tests for the core (schema, CRUD, validation, formulas,
search, reports, CSV round-trip, demo seed, and every template):

```
cp .src/Data.module .src/Logic.module .src/Templates.module tests/.src/
gbc3 tests && gbx3 tests
```

311 checks, expected values hand-computed. Verification hooks:
`--demo <path>`, `--tab=N --screenshot=OUT.png`,
`--file=NAME`, `--templates`, `--preview-report`,
`--report-pdf=OUT.pdf`.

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
