# InfoFile — shared spec (Gambas3 + VB.NET, one database)

Brett Bensley commissioned 2026-12-23: best of InfoStar + ease of
PFS:File/PFS:Report. Authors: Brett Bensley and Mark Bensley.
Support line: Venmo @Brett-Bensley-2, PayPal
https://www.paypal.me/BrettBensley or bdbensley@gmail.com.
NO business-exclusion text. Dual-licensed MIT / Apache-2.0;
released 2026-12-23 at https://github.com/bdbensley/infofile

## Shared SQLite schema (identical both versions, PRAGMA user_version=1)

- `_infofile(key TEXT PRIMARY KEY, value TEXT)` — app='InfoFile', schema='1'
- `_files(id INTEGER PRIMARY KEY, name TEXT NOT NULL, table_name TEXT NOT NULL, created TEXT)`
- `_fields(id INTEGER PRIMARY KEY, file_id INTEGER NOT NULL REFERENCES _files(id) ON DELETE CASCADE,
   name TEXT NOT NULL, label TEXT, type TEXT NOT NULL, pos_x INTEGER DEFAULT 0, pos_y INTEGER DEFAULT 0,
   width INTEGER DEFAULT 24, required INTEGER DEFAULT 0, default_value TEXT, validation TEXT,
   formula TEXT, indexed INTEGER DEFAULT 0, seq INTEGER DEFAULT 0)`
  - type: text | number | money | date | yesno | memo
  - validation: '' | 'range:min:max' (either bound may be empty) | 'list:a|b|c'
  - formula: '' = stored field; non-empty = calculated, NOT a column in data table
  - name: [A-Za-z][A-Za-z0-9_]*, unique per file (case-insensitive), not 'id'
- `_searches(id INTEGER PRIMARY KEY, file_id INTEGER NOT NULL, name TEXT NOT NULL, criteria TEXT)`
  criteria lines: `FieldName<op>value`, op one of =, ~ (contains), >, <, >=, <=, <> ; one per line
- `_reports(id INTEGER PRIMARY KEY, file_id INTEGER NOT NULL, name TEXT NOT NULL, definition TEXT)`
  definition lines: title=..., fields=A,B,C  group=FieldName  sort=FieldName:asc|desc
  totals=A,B (numeric/money fields to subtotal+grand total)
- Data table per file: `f_<fileid>(id INTEGER PRIMARY KEY, <stored fields...>)`
  text/memo/date = TEXT (date ISO YYYY-MM-DD), number/money = REAL, yesno = INTEGER 0/1.
  Adding stored field = ALTER TABLE ADD COLUMN. Deleting field: remove metadata;
  column may remain orphaned (SQLite DROP COLUMN optional; either version must
  ignore columns not in _fields). Renaming field name: update metadata only if
  calculated; stored rename = ALTER TABLE RENAME COLUMN (supported sqlite>=3.25)
  else refuse with friendly message. Indexed flag: CREATE INDEX IF NOT EXISTS.

## Core behavior (both versions, GUI-free module, headless-testable)

- OpenDb(path): create schema if missing; demo seed only into demo db.
- CreateFile(name) / DeleteFile / ListFiles; AddField/UpdateField/DeleteField/ListFields.
- Records as name->value maps (strings at API boundary; convert by type).
  InsertRecord(file, values) -> id; UpdateRecord; DeleteRecord; GetRecord;
  ListRecords(file, sortField, desc) with calculated fields computed on read.
- Validation on save: required non-empty; number/money parse; date ISO valid;
  range/list checks. Return friendly error string naming the field label.
- Calculated fields: safe formula parser (NO eval): numbers, field refs
  (bare names), + - * / parentheses, unary minus, functions ABS, ROUND(x[,n]),
  MIN, MAX, IF(cond, a, b) with comparisons = <> < > <= >= in cond.
  Friendly errors (unknown field, divide by zero -> empty + error note).
  Calculated may reference other calculated fields (resolve recursively, cycle = error).
- Search by example: criteria list (field, op, value); text = exact (case-insens),
  ~ contains (case-insens); number/money/date compare numerically/ISO;
  calculated fields searchable by computing in memory. Empty criteria = all.
- Report: build text lines + structured rows: title, header, grouped sections
  with subtotals for totals fields, grand totals, record count. Export CSV of
  report rows; plain-text preview; print via GUI printer (text lines).
- CSV import/export per file: header row = field names; export includes
  calculated; import maps by header name (case-insens), creates records,
  reports imported/skipped counts; quoted fields with commas/quotes/newlines.
- Backup: dated copy `infofile-backup-YYYYMMDD-HHMMSS.db` beside db (or chosen).
- Demo database `infofile-demo.db`: fictional Inventory file
  (Item text req, Category text list-validation, Qty number, Price money,
  Value money calculated =Qty*Price, Reorder number, Notes memo; ~8 records,
  one with Qty below Reorder) and Contacts file (Name req, Phone, Email,
  City, Customer yesno, Since date, Notes memo; ~6 records), one saved search,
  one saved report (Inventory by Category with Value total). Real DB starts
  clean (no files) — first-run hint to create a file or open demo.
- Default db: infofile.db beside program if exists else per-user data folder
  (Gambas ~/infofile-data/, VB %AppData%\InfoFile\); command-line arg = db path.
  Headless flags: --demo <path> writes demo db and exits; --selftest maybe.

## GUI (both; designer-built main form shell, dynamic card fields in code)

Tabs: Records | Design Form | Search | Reports. File list + New/Delete file.
Records: index-card panel rendering fields at pos_x/pos_y (grid units ~ chars,
row height fixed), labels, inputs by type (checkbox yesno, textarea memo,
calculated read-only shaded); nav First/Prev/Next/Last + "Record n of m";
New/Save/Delete/Duplicate; browse grid toggle/list below or beside; sort picker.
Design: field list, Add/Delete field, property editor (label,name,type,x,y,
width,required,default,validation,formula,indexed), live card preview;
"auto-layout" button stacking fields in seq order (PFS ease).
Search: blank card (example), Find, Clear, results count, saved searches
save/load/delete; results become current record set for Records tab.
Reports: pick fields (checklist/order), group by, sort, totals check, title;
Preview text, Print, Export CSV; saved reports save/load/delete.
Menus: File (Open another database, Back up now, Import CSV, Export CSV, Exit),
Help (About with authors+support). Status bar with db path + record count.

## Packaging

Gambas ~/workspace/infofile/ (.project Component=gb.gui NEVER gb.qt5, gb.form,
gb.db, gb.db.sqlite3; designer FMain.form), VB ~/workspace/infofile-windows/
(net48 WinForms, VS solution, FMain.Designer.vb, System.Data.SQLite.Core like
FixIT). READMEs both; Windows distribution README SmartScreen note.
Library zips ~/workspace/your_files/: infofile.zip (full), infofile-source.zip,
infofile-distribution.zip (compiled+demo+README only), and -windows equivalents.
Verify clean compile, headless tests w/ independent expected values, Gambas GUI
screenshot under Xvfb inspected, cross-version: demo db made by one opens in other.

## Templates (Brett addition 2026-12-23)

"New file from template" picker in both versions. ~12-14 templates, identical
definitions both versions (duplicated definitions verified by tests, or shared
portable format both read). Each: pre-designed form (fields/types/layout,
calculated/validation where apt), 2 clearly fictional sample records (deletable),
1-2 ready saved reports where sensible (insurance summary w/ totals).
Minimum: Home Appliances; Electronics & Devices; Serial Numbers / Asset
Register; Receipts & Purchases; Vinyl Records (LPs); Maintenance Schedule.
Plus popular: Contacts/Address Book, Inventory/Stock, Books, Movies,
Tools & Equipment, Vehicles, Home Inventory for Insurance, Service/Repair Log,
Memberships & Subscriptions, Recipes/Wine if easy. Insurance/repair fields:
purchase date/price, retailer, warranty expiry, serial, model, condition,
replacement value, room/location, service/next-due dates, notes; insured-value
totals report. Tests: instantiate EACH template, add record, search, report
totals where applicable; template-created file opens/edits/reports cross-version.
README/demo showcase templates.

Canonical template definitions: ~/workspace/infofile-templates.txt (15 templates).
BOTH versions embed this exact file content (copy into project, embed as string/
resource) and parse it — guarantees identical templates. Format documented in
file header. Formula parser must also support string literals "text" and
string equality in IF conditions (Memberships YearlyCost uses it).
Template file note: list-validation options are separated by ';' in the
template file (since '|' is the field delimiter); parser converts to stored
'list:a|b|c' form.
