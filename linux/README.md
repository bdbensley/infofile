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
