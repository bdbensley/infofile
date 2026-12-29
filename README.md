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
backup, demo database, and a full 37-page instruction manual in the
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
