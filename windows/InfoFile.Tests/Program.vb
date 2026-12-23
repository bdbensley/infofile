' InfoFile — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under MIT and Apache-2.0; see LICENSE-MIT and
' LICENSE-APACHE.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data.Common
Imports System.Globalization
Imports System.IO
Imports Microsoft.Data.Sqlite

Namespace InfoFile.Tests

    ' Headless tests for Logic.vb + Db.vb (the exact sources shipped
    ' in the app), run against Microsoft.Data.Sqlite on .NET 8.
    ' Expected values are hand-computed, not copied from program
    ' output. Also generates the demo database:
    '   --seed-demo <path>
    Public Module Program

        Private _pass As Integer = 0
        Private _fail As Integer = 0

        Private Function Factory(path As String) As DbConnection
            Return New SqliteConnection("Data Source=" & path)
        End Function

        Private Sub Check(name As String, cond As Boolean)
            If cond Then
                _pass += 1
                Console.WriteLine("PASS " & name)
            Else
                _fail += 1
                Console.WriteLine("FAIL " & name)
            End If
        End Sub

        Private Sub CheckNum(name As String, actual As Double,
                             expected As Double)
            Check(name & " (got " &
                  actual.ToString("0.00", CultureInfo.InvariantCulture) &
                  ", want " &
                  expected.ToString("0.00", CultureInfo.InvariantCulture) &
                  ")", Math.Abs(actual - expected) < 0.005)
        End Sub

        Private Function Num(s As String) As Double
            Dim v As Double
            If Logic.TryParseNumber(s, v) Then Return v
            Return Double.NaN
        End Function

        Private Function Vals(ParamArray pairs As String()) _
                As Dictionary(Of String, String)
            Dim d As New Dictionary(Of String, String)(
                StringComparer.OrdinalIgnoreCase)
            Dim i = 0
            While i + 1 < pairs.Length
                d(pairs(i)) = pairs(i + 1)
                i += 2
            End While
            Return d
        End Function

        Public Sub Main(args As String())
            If args.Length >= 2 AndAlso args(0) = "--seed-demo" Then
                If File.Exists(args(1)) Then File.Delete(args(1))
                Dim demo As New Db(args(1), AddressOf Factory)
                demo.SeedDemo()
                Console.WriteLine("Demo database written: " & args(1))
                For Each f In demo.ListFiles()
                    Console.WriteLine("  " & f.Name & " records=" &
                                      demo.CountRecords(f.Id))
                Next
                Return
            End If

            Dim tmp = Path.Combine(Path.GetTempPath(),
                "infofile-tests-" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tmp)
            Try
                RunTests(tmp)
            Finally
                Try
                    Directory.Delete(tmp, True)
                Catch
                End Try
            End Try
            Console.WriteLine("----")
            Console.WriteLine(_pass & " passed, " & _fail & " failed")
            Environment.ExitCode = If(_fail = 0, 0, 1)
        End Sub

        Private Sub RunTests(tmp As String)
            FormulaTests()
            AboutTests()

            Dim db As New Db(Path.Combine(tmp, "test.db"),
                             AddressOf Factory)
            SchemaTests(db)
            Dim widgets = DesignTests(db)
            RecordTests(db, widgets)
            SearchTests(db, widgets)
            ReportTests(db, widgets)
            CsvTests(db, widgets, tmp)
            SavedTests(db, widgets)
            BackupTests(db, tmp)
            DemoTests(tmp)
            TemplateTests(tmp)
        End Sub

        ' ---------- formula parser (pure logic) ----------
        Private Sub FormulaTests()
            Dim fvals = Vals("Qty", "4", "Price", "2.50", "Reorder", "5",
                            "Empty", "")
            Dim resolve As Func(Of String, String) =
                Function(name As String) As String
                    Dim s As String = Nothing
                    If fvals.TryGetValue(name, s) Then Return s
                    Return Nothing
                End Function

            CheckNum("formula Qty*Price",
                Logic.EvaluateFormula("=Qty*Price", resolve), 10)
            CheckNum("formula precedence/parens",
                Logic.EvaluateFormula("(Qty+1)*2-3", resolve), 7)
            CheckNum("formula unary minus",
                Logic.EvaluateFormula("-Qty+10", resolve), 6)
            CheckNum("formula empty field is 0",
                Logic.EvaluateFormula("Empty+7", resolve), 7)
            CheckNum("formula IF true branch",
                Logic.EvaluateFormula(
                    "IF(Qty<Reorder, 1, 0)", resolve), 1)
            CheckNum("formula IF false branch",
                Logic.EvaluateFormula(
                    "IF(Qty>=Reorder, 1, 0)", resolve), 0)
            CheckNum("formula IF lazy (no div by zero)",
                Logic.EvaluateFormula(
                    "IF(Qty=4, 42, 1/0)", resolve), 42)
            CheckNum("formula ROUND 2 places",
                Logic.EvaluateFormula("ROUND(0.999, 2)", resolve), 1)
            CheckNum("formula ROUND half away from zero",
                Logic.EvaluateFormula("ROUND(2.5)", resolve), 3)
            CheckNum("formula ABS/MIN/MAX",
                Logic.EvaluateFormula(
                    "ABS(-3)+MIN(9,2,5)+MAX(1,8)", resolve), 13)
            CheckNum("formula comparison <>",
                Logic.EvaluateFormula("Qty<>4", resolve), 0)

            Dim mvals = Vals("Period", "Monthly", "Cost", "15.99")
            Dim mresolve As Func(Of String, String) =
                Function(name As String) As String
                    Dim sv As String = Nothing
                    If mvals.TryGetValue(name, sv) Then Return sv
                    Return Nothing
                End Function
            CheckNum("formula string IF (Monthly x12)",
                Logic.EvaluateFormula(
                    "IF(Period=""Monthly"",Cost*12," &
                    "IF(Period=""Weekly"",Cost*52,Cost))",
                    mresolve), 191.88)
            mvals("Period") = "Yearly"
            CheckNum("formula string IF (Yearly x1)",
                Logic.EvaluateFormula(
                    "IF(Period=""Monthly"",Cost*12," &
                    "IF(Period=""Weekly"",Cost*52,Cost))",
                    mresolve), 15.99)
            CheckNum("formula string <> comparison",
                Logic.EvaluateFormula(
                    "IF(Period<>""Monthly"",1,0)", mresolve), 1)

            Dim msg = ""
            Try
                Logic.EvaluateFormula("Qty/0", resolve)
            Catch ex As FormulaException
                msg = ex.Message
            End Try
            Check("formula divide by zero friendly",
                  msg.Contains("Divide by zero"))

            msg = ""
            Try
                Logic.EvaluateFormula("Nope*2", resolve)
            Catch ex As FormulaException
                msg = ex.Message
            End Try
            Check("formula unknown field friendly",
                  msg.Contains("Unknown field: Nope"))

            msg = ""
            Try
                Logic.ParseFormula("Qty +* 2")
            Catch ex As FormulaException
                msg = ex.Message
            End Try
            Check("formula syntax error caught", msg <> "")

            msg = ""
            Try
                Logic.EvaluateFormula("SQRT(4)", resolve)
            Catch ex As FormulaException
                msg = ex.Message
            End Try
            Check("formula unknown function friendly",
                  msg.Contains("Unknown function"))
        End Sub

        Private Sub AboutTests()
            Check("about names both authors",
                  Logic.AboutText.Contains("Brett Bensley") AndAlso
                  Logic.AboutText.Contains("Mark Bensley"))
            Check("about support line",
                  Logic.AboutText.Contains("@Brett-Bensley-2") AndAlso
                  Logic.AboutText.Contains(
                      "https://www.paypal.me/BrettBensley") AndAlso
                  Logic.AboutText.Contains("bdbensley@gmail.com"))
            Check("about has no business-exclusion text",
                  Not Logic.AboutText.Contains("Cornerstone") AndAlso
                  Not Logic.AboutText.Contains("Simonton") AndAlso
                  Not Logic.AboutText.Contains("Masterbrand"))
        End Sub

        ' ---------- schema ----------
        Private Sub SchemaTests(db As Db)
            Check("schema user_version=1", db.SchemaVersion() = 1)
            Check("schema _infofile app",
                  CStr(db.Scalar("SELECT value FROM _infofile " &
                                 "WHERE key='app';")) = "InfoFile")
            Check("schema _infofile schema",
                  CStr(db.Scalar("SELECT value FROM _infofile " &
                                 "WHERE key='schema';")) = "1")
            For Each t In {"_files", "_fields", "_searches", "_reports"}
                Check("schema table " & t,
                      db.Scalar("SELECT name FROM sqlite_master " &
                                "WHERE type='table' AND name='" & t &
                                "';") IsNot Nothing)
            Next
            Check("real db starts clean (no files)",
                  db.ListFiles().Count = 0)
        End Sub

        ' ---------- file / field design ----------
        Private Function DesignTests(db As Db) As Integer
            Dim widgets = db.CreateFile("Widgets")
            Check("create file returns id", widgets > 0)
            Check("data table is f_<id>",
                  db.GetFile(widgets).TableName = "f_" & widgets)

            Dim msg = ""
            Try
                db.CreateFile("widgets")
            Catch ex As InvalidOperationException
                msg = ex.Message
            End Try
            Check("duplicate file name refused", msg <> "")

            db.AddField(widgets, New FieldDef With {.Name = "Name",
                .Label = "Widget name", .Type = "text", .Width = 30,
                .Required = True, .Indexed = True})
            db.AddField(widgets, New FieldDef With {.Name = "Qty",
                .Label = "Quantity", .Type = "number", .Width = 10,
                .Validation = "range:0:100", .DefaultValue = "1"})
            db.AddField(widgets, New FieldDef With {.Name = "Price",
                .Label = "Price", .Type = "money", .Width = 12})
            db.AddField(widgets, New FieldDef With {.Name = "Total",
                .Label = "Total", .Type = "money", .Width = 12,
                .Formula = "=ROUND(Qty*Price,2)"})
            db.AddField(widgets, New FieldDef With {
                .Name = "DoubleTotal", .Label = "Double total",
                .Type = "money", .Width = 12, .Formula = "=Total*2"})
            db.AddField(widgets, New FieldDef With {.Name = "Status",
                .Label = "Status", .Type = "text", .Width = 12,
                .Validation = "list:New|Used"})
            db.AddField(widgets, New FieldDef With {.Name = "When",
                .Label = "Date", .Type = "date", .Width = 12})
            db.AddField(widgets, New FieldDef With {.Name = "Flag",
                .Label = "Flagged?", .Type = "yesno", .Width = 8})
            db.AddField(widgets, New FieldDef With {.Name = "Note",
                .Label = "Note", .Type = "memo", .Width = 40})

            Check("field count", db.ListFields(widgets).Count = 9)
            Dim cols = db.Query("PRAGMA table_info(f_" & widgets & ");")
            Dim colNames As New List(Of String)
            For Each row As System.Data.DataRow In cols.Rows
                colNames.Add(CStr(row("name")))
            Next
            Check("stored columns exist",
                  colNames.Contains("Name") AndAlso
                  colNames.Contains("Qty"))
            Check("calculated fields have no column",
                  Not colNames.Contains("Total") AndAlso
                  Not colNames.Contains("DoubleTotal"))
            Check("index created for indexed field",
                  db.Scalar("SELECT name FROM sqlite_master WHERE " &
                            "type='index' AND name='idx_f_" & widgets &
                            "_Name';") IsNot Nothing)

            msg = ""
            Try
                db.AddField(widgets, New FieldDef With {.Name = "name",
                    .Type = "text"})
            Catch ex As InvalidOperationException
                msg = ex.Message
            End Try
            Check("duplicate field name refused (case-insens)", msg <> "")

            msg = ""
            Try
                db.AddField(widgets, New FieldDef With {.Name = "1bad",
                    .Type = "text"})
            Catch ex As InvalidOperationException
                msg = ex.Message
            End Try
            Check("bad field name refused", msg <> "")

            msg = ""
            Try
                db.AddField(widgets, New FieldDef With {.Name = "id",
                    .Type = "text"})
            Catch ex As InvalidOperationException
                msg = ex.Message
            End Try
            Check("field named id refused", msg <> "")

            Return widgets
        End Function

        ' ---------- records + validation ----------
        Private Sub RecordTests(db As Db, widgets As Integer)
            ' Alpha: 10 x 2.50 = 25.00, double 50.00
            Dim a = db.InsertRecord(widgets, Vals(
                "Name", "Alpha", "Qty", "10", "Price", "2.50",
                "Status", "New", "When", "2026-01-15", "Flag", "Yes",
                "Note", "First, with comma"))
            ' Beta: 3 x 0.333 = 0.999 -> ROUND = 1.00, double 2.00
            Dim b = db.InsertRecord(widgets, Vals(
                "Name", "Beta", "Qty", "3", "Price", "0.333",
                "Status", "Used", "When", "2025-06-01", "Flag", "No",
                "Note", "Says ""hello""" & vbLf & "second line"))
            ' Gamma: Qty absent -> default 1; 1 x 5.00 = 5.00
            Dim g = db.InsertRecord(widgets, Vals(
                "Name", "Gamma", "Price", "5", "Status", "New",
                "When", "2026-02-01", "Flag", "1", "Note", ""))

            Check("record count 3", db.CountRecords(widgets) = 3)
            Dim ra = db.GetRecord(widgets, a)
            CheckNum("calculated Total Alpha",
                     Num(ra.GetValue("Total")), 25)
            CheckNum("calculated-of-calculated DoubleTotal Alpha",
                     Num(ra.GetValue("DoubleTotal")), 50)
            CheckNum("calculated ROUND Beta",
                     Num(db.GetRecord(widgets, b).GetValue("Total")), 1)
            Check("default value applied when absent",
                  db.GetRecord(widgets, g).GetValue("Qty") = "1")
            CheckNum("calculated with default Gamma",
                     Num(db.GetRecord(widgets, g).GetValue("Total")), 5)
            Check("yesno stored canonical",
                  ra.GetValue("Flag") = "1" AndAlso
                  db.GetRecord(widgets, b).GetValue("Flag") = "0")

            ' Validation failures name the field label.
            Dim cases As String()() = {
                New String() {"required",
                    "Widget name is required."},
                New String() {"range",
                    "Quantity must be at most 100."},
                New String() {"list",
                    "Status must be one of: New, Used."},
                New String() {"number",
                    "Quantity must be a number"},
                New String() {"date",
                    "Date must be a date like 2026-12-23"}}
            For Each c In cases
                Dim msg = ""
                Try
                    Select Case c(0)
                        Case "required"
                            db.InsertRecord(widgets, Vals("Name", ""))
                        Case "range"
                            db.InsertRecord(widgets, Vals(
                                "Name", "X", "Qty", "101"))
                        Case "list"
                            db.InsertRecord(widgets, Vals(
                                "Name", "X", "Status", "Broken"))
                        Case "number"
                            db.InsertRecord(widgets, Vals(
                                "Name", "X", "Qty", "lots"))
                        Case "date"
                            db.InsertRecord(widgets, Vals(
                                "Name", "X", "When", "15/01/2026"))
                    End Select
                Catch ex As InvalidOperationException
                    msg = ex.Message
                End Try
                Check("validation " & c(0) & " (" & msg & ")",
                      msg.Contains(c(1)))
            Next
            Check("failed inserts added nothing",
                  db.CountRecords(widgets) = 3)

            ' Update + sort + delete.
            db.UpdateRecord(widgets, b, Vals(
                "Name", "Beta", "Qty", "4", "Price", "0.333",
                "Status", "Used", "When", "2025-06-01", "Flag", "No",
                "Note", "updated"))
            ' 4 x 0.333 = 1.332 -> 1.33
            CheckNum("update recalculates",
                Num(db.GetRecord(widgets, b).GetValue("Total")), 1.33)

            Dim sorted = db.ListRecords(widgets, "Total", True)
            Check("sort by calculated desc: Alpha, Gamma, Beta",
                  sorted(0).GetValue("Name") = "Alpha" AndAlso
                  sorted(1).GetValue("Name") = "Gamma" AndAlso
                  sorted(2).GetValue("Name") = "Beta")

            ' Add a stored field after records exist (ALTER TABLE).
            db.AddField(widgets, New FieldDef With {.Name = "Shelf",
                .Label = "Shelf", .Type = "text", .Width = 8})
            db.UpdateRecord(widgets, a, Vals(
                "Name", "Alpha", "Qty", "10", "Price", "2.50",
                "Status", "New", "When", "2026-01-15", "Flag", "Yes",
                "Note", "First, with comma", "Shelf", "A3"))
            Check("added field stores value",
                  db.GetRecord(widgets, a).GetValue("Shelf") = "A3")

            ' Rename stored field: data follows the column.
            Dim shelf = FindField(db, widgets, "Shelf")
            shelf.Name = "Location"
            db.UpdateField(shelf)
            Check("renamed stored field keeps data",
                  db.GetRecord(widgets, a).GetValue("Location") = "A3")

            ' Delete the field: metadata gone, reads ignore orphan.
            db.DeleteField(shelf.Id)
            Check("deleted field gone from design",
                  FindField(db, widgets, "Location") Is Nothing)
            Check("records still readable after field delete",
                  db.GetRecord(widgets, a).GetValue("Name") = "Alpha")

            ' Calculated error surfaces as empty + note, not a crash.
            Dim badId = db.AddField(widgets, New FieldDef With {
                .Name = "Boom", .Label = "Boom", .Type = "number",
                .Formula = "=Qty/0"})
            Dim rBoom = db.GetRecord(widgets, a)
            Check("divide-by-zero calc is empty with error note",
                  rBoom.GetValue("Boom") = "" AndAlso
                  rBoom.Errors.ContainsKey("Boom") AndAlso
                  rBoom.Errors("Boom").Contains("Divide by zero"))
            db.DeleteField(badId)

            ' Circular formulas are an error note too.
            Dim c1 = db.AddField(widgets, New FieldDef With {
                .Name = "Circ1", .Type = "number", .Formula = "=Circ2+1"})
            Dim c2 = db.AddField(widgets, New FieldDef With {
                .Name = "Circ2", .Type = "number", .Formula = "=Circ1+1"})
            Dim rCirc = db.GetRecord(widgets, a)
            Check("circular formula error note",
                  rCirc.GetValue("Circ1") = "" AndAlso
                  rCirc.Errors.ContainsKey("Circ1"))
            db.DeleteField(c1)
            db.DeleteField(c2)

            db.DeleteRecord(widgets, g)
            Check("delete record", db.CountRecords(widgets) = 2)
            ' Re-add Gamma so later sections see 3 records again.
            db.InsertRecord(widgets, Vals(
                "Name", "Gamma", "Price", "5", "Status", "New",
                "When", "2026-02-01", "Flag", "1", "Note", ""))
        End Sub

        Private Function FindField(db As Db, fileId As Integer,
                                   name As String) As FieldDef
            For Each f In db.ListFields(fileId)
                If f.Name.Equals(name,
                        StringComparison.OrdinalIgnoreCase) Then
                    Return f
                End If
            Next
            Return Nothing
        End Function

        ' ---------- search by example ----------
        Private Function Crit(field As String, op As String,
                              value As String) As List(Of Criterion)
            Return New List(Of Criterion) From {
                New Criterion With {.FieldName = field, .Op = op,
                                    .Value = value}}
        End Function

        Private Sub SearchTests(db As Db, widgets As Integer)
            ' Records: Alpha New qty10 total25 2026-01-15 flag Yes
            '          Beta  Used qty4 total1.33 2025-06-01 flag No
            '          Gamma New qty1 total5 2026-02-01 flag Yes
            Check("search exact case-insensitive",
                  db.Search(widgets, Crit("Name", "=", "alpha")).Count = 1)
            Check("search contains case-insensitive",
                  db.Search(widgets, Crit("Name", "~", "AMM")).Count = 1)
            Check("search exact does not substring-match",
                  db.Search(widgets, Crit("Name", "=", "Alp")).Count = 0)
            Check("search number >",
                  db.Search(widgets, Crit("Qty", ">", "3")).Count = 2)
            Check("search number >=",
                  db.Search(widgets, Crit("Qty", ">=", "10")).Count = 1)
            Check("search number <>",
                  db.Search(widgets, Crit("Qty", "<>", "10")).Count = 2)
            Check("search calculated field",
                  db.Search(widgets, Crit("Total", ">", "10")).Count = 1)
            Check("search date <",
                  db.Search(widgets,
                      Crit("When", "<", "2026-01-01")).Count = 1)
            Check("search yesno = Yes",
                  db.Search(widgets, Crit("Flag", "=", "Yes")).Count = 2)
            Check("search empty criteria = all",
                  db.Search(widgets, New List(Of Criterion)).Count = 3)
            Check("search blank value ignored",
                  db.Search(widgets, Crit("Name", "=", "")).Count = 3)
            Dim two As New List(Of Criterion) From {
                New Criterion With {.FieldName = "Status", .Op = "=",
                                    .Value = "New"},
                New Criterion With {.FieldName = "Qty", .Op = "<",
                                    .Value = "5"}}
            Dim found = db.Search(widgets, two)
            Check("search two criteria AND (Gamma only)",
                  found.Count = 1 AndAlso
                  found(0).GetValue("Name") = "Gamma")

            Dim msg = ""
            Try
                db.Search(widgets, Crit("Nope", "=", "x"))
            Catch ex As InvalidOperationException
                msg = ex.Message
            End Try
            Check("search unknown field friendly", msg <> "")
        End Sub

        ' ---------- reports ----------
        Private Sub ReportTests(db As Db, widgets As Integer)
            ' Group by Status, totals Qty + Total.
            ' New:  Alpha qty10 total25 + Gamma qty1 total5
            '       => qty 11, total 30.00
            ' Used: Beta qty4 total1.33 => qty 4, total 1.33
            ' Grand: qty 15, total 31.33, records 3.
            Dim def As New ReportDef With {
                .Title = "Widgets by Status", .GroupField = "Status",
                .SortField = "Name"}
            def.Fields.AddRange(New String() {"Name", "Status",
                "Qty", "Total"})
            def.Totals.AddRange(New String() {"Qty", "Total"})
            Dim rep = db.BuildReport(widgets, def)

            Check("report record count", rep.RecordCount = 3)
            Check("report group count", rep.Groups.Count = 2)
            Dim newGroup As ReportGroup = Nothing
            Dim usedGroup As ReportGroup = Nothing
            For Each grp In rep.Groups
                If grp.Key = "New" Then newGroup = grp
                If grp.Key = "Used" Then usedGroup = grp
            Next
            Check("report groups found",
                  newGroup IsNot Nothing AndAlso usedGroup IsNot Nothing)
            If newGroup IsNot Nothing Then
                CheckNum("report New subtotal Total",
                         newGroup.Subtotals("Total"), 30)
                CheckNum("report New subtotal Qty",
                         newGroup.Subtotals("Qty"), 11)
            End If
            If usedGroup IsNot Nothing Then
                CheckNum("report Used subtotal Total",
                         usedGroup.Subtotals("Total"), 1.33)
            End If
            CheckNum("report grand total Total",
                     rep.GrandTotals("Total"), 31.33)
            CheckNum("report grand total Qty",
                     rep.GrandTotals("Qty"), 15)
            Dim text = rep.ToText()
            Check("report text has title/subtotal/grand/count",
                  text.Contains("Widgets by Status") AndAlso
                  text.Contains("Subtotal for New") AndAlso
                  text.Contains("Grand total") AndAlso
                  text.Contains("Records: 3"))
            Dim csv = rep.ToCsv()
            Check("report CSV has header + grand total row",
                  csv.Contains("Widget name") AndAlso
                  csv.Contains("Grand total"))

            ' Definition serialize/parse round-trip.
            Dim def2 = ReportDef.Parse(def.Serialize())
            Check("report definition round-trip",
                  def2.Title = "Widgets by Status" AndAlso
                  def2.GroupField = "Status" AndAlso
                  def2.SortField = "Name" AndAlso
                  Not def2.SortDesc AndAlso
                  def2.Fields.Count = 4 AndAlso
                  def2.Totals.Count = 2)
        End Sub

        ' ---------- CSV ----------
        Private Sub CsvTests(db As Db, widgets As Integer, tmp As String)
            ' Pure CSV reader/writer with quotes, commas, newlines.
            Dim rows As New List(Of List(Of String)) From {
                New List(Of String) From {"a,b", "say ""hi""",
                    "line1" & vbLf & "line2", "plain"}}
            Dim parsed = Logic.ParseCsv(Logic.WriteCsv(rows))
            Check("csv quote/comma/newline round-trip",
                  parsed.Count = 1 AndAlso parsed(0).Count = 4 AndAlso
                  parsed(0)(0) = "a,b" AndAlso
                  parsed(0)(1) = "say ""hi""" AndAlso
                  parsed(0)(2) = "line1" & vbLf & "line2" AndAlso
                  parsed(0)(3) = "plain")

            ' Export includes calculated; re-import into a fresh file
            ' with the same design (calc/unknown columns ignored).
            Dim exported = db.ExportCsv(widgets)
            Check("export header has field names incl calculated",
                  exported.StartsWith("Name,Qty,Price,Total,"))
            Check("export quotes comma note",
                  exported.Contains("""First, with comma"""))

            Dim db2 As New Db(Path.Combine(tmp, "import.db"),
                              AddressOf Factory)
            Dim copy = db2.CreateFile("Widgets copy")
            For Each f In db.ListFields(widgets)
                Dim c = f.Clone()
                c.Id = 0
                db2.AddField(copy, c)
            Next
            Dim res = db2.ImportCsv(copy, exported)
            Check("csv round-trip imported 3 skipped 0",
                  res.Imported = 3 AndAlso res.Skipped = 0)
            Dim alpha As RecordData = Nothing
            For Each rec In db2.ListRecords(copy)
                If rec.GetValue("Name") = "Alpha" Then alpha = rec
            Next
            Check("csv round-trip Alpha found", alpha IsNot Nothing)
            If alpha IsNot Nothing Then
                Check("csv round-trip note intact",
                      alpha.GetValue("Note") = "First, with comma")
                CheckNum("csv round-trip calculated recomputed",
                         Num(alpha.GetValue("Total")), 25)
            End If

            ' Bad rows skipped and counted; header case-insensitive.
            Dim bad = "name,QTY,price,status,UnknownCol" & vbCrLf &
                      "Delta,2,3.00,New,x" & vbCrLf &
                      ",2,3.00,New,x" & vbCrLf &
                      "Echo,999,3.00,New,x" & vbCrLf
            Dim res2 = db2.ImportCsv(copy, bad)
            Check("csv import skips invalid rows",
                  res2.Imported = 1 AndAlso res2.Skipped = 2 AndAlso
                  res2.Errors.Count = 2)
        End Sub

        ' ---------- saved searches / reports ----------
        Private Sub SavedTests(db As Db, widgets As Integer)
            Dim criteria = Logic.SerializeCriteria(
                Crit("Status", "=", "New"))
            Check("criteria serialize", criteria = "Status=New")
            Dim parsed = Logic.ParseCriteria(
                "Qty>=3" & vbLf & "Name~alp" & vbLf & "Flag<>0")
            Check("criteria parse ops",
                  parsed.Count = 3 AndAlso parsed(0).Op = ">=" AndAlso
                  parsed(1).Op = "~" AndAlso parsed(2).Op = "<>")

            db.SaveSearch(widgets, "New widgets", criteria)
            db.SaveSearch(widgets, "New widgets", "Qty>1")
            Dim searches = db.ListSearches(widgets)
            Check("saved search upsert by name",
                  searches.Count = 1 AndAlso
                  searches(0).Criteria = "Qty>1")
            Check("saved search runs",
                  db.Search(widgets,
                      Logic.ParseCriteria(searches(0).Criteria)).
                      Count = 2)
            db.DeleteSearch(searches(0).Id)
            Check("saved search deleted",
                  db.ListSearches(widgets).Count = 0)

            Dim def As New ReportDef With {.Title = "All widgets"}
            def.Fields.Add("Name")
            db.SaveReport(widgets, "All widgets", def.Serialize())
            Dim reports = db.ListReports(widgets)
            Check("saved report stored",
                  reports.Count = 1 AndAlso
                  ReportDef.Parse(reports(0).Definition).Title =
                      "All widgets")
            db.DeleteReport(reports(0).Id)
            Check("saved report deleted",
                  db.ListReports(widgets).Count = 0)

            ' Delete-file cleanup.
            Dim scratch = db.CreateFile("Scratch")
            db.AddField(scratch, New FieldDef With {.Name = "X",
                .Type = "text"})
            db.InsertRecord(scratch, Vals("X", "1"))
            db.DeleteFile(scratch)
            Check("delete file removes it",
                  db.GetFile(scratch) Is Nothing AndAlso
                  db.Scalar("SELECT name FROM sqlite_master WHERE " &
                            "type='table' AND name='f_" & scratch &
                            "';") Is Nothing)
        End Sub

        Private Sub BackupTests(db As Db, tmp As String)
            Dim path = db.Backup()
            Check("backup file created with dated name",
                  File.Exists(path) AndAlso
                  IO.Path.GetFileName(path).
                      StartsWith("infofile-backup-"))
            Dim copy As New Db(path, AddressOf Factory)
            Check("backup opens with same files",
                  copy.ListFiles().Count = db.ListFiles().Count)
        End Sub

        ' ---------- demo database ----------
        Private Sub DemoTests(tmp As String)
            Dim demo As New Db(Path.Combine(tmp, "demo.db"),
                               AddressOf Factory)
            demo.SeedDemo()
            Dim files = demo.ListFiles()
            Check("demo has Inventory + Contacts", files.Count = 2)
            Dim inv = 0, con = 0
            For Each f In files
                If f.Name = "Inventory" Then inv = f.Id
                If f.Name = "Contacts" Then con = f.Id
            Next
            Check("demo inventory 8 records",
                  demo.CountRecords(inv) = 8)
            Check("demo contacts 6 records",
                  demo.CountRecords(con) = 6)

            ' Hand-computed: 40x4.50=180, 3x18.99=56.97, 12x32=384,
            ' 25x28.75=718.75, 9x21.49=193.41, 15x39.99=599.85,
            ' 7x59.95=419.65, 20x8.25=165. Grand total 2717.63.
            Dim def As New ReportDef With {
                .Title = "Inventory by Category",
                .GroupField = "Category", .SortField = "Item"}
            def.Fields.AddRange(New String() {"Item", "Category",
                "Qty", "Price", "Value"})
            def.Totals.Add("Value")
            Dim rep = demo.BuildReport(inv, def)
            CheckNum("demo report grand total Value",
                     rep.GrandTotals("Value"), 2717.63)
            ' Hardware 180+56.97+384+419.65=1040.62
            ' Software 599.85; Supplies 718.75+193.41+165=1077.16
            Dim expect As New Dictionary(Of String, Double) From {
                {"Hardware", 1040.62}, {"Software", 599.85},
                {"Supplies", 1077.16}}
            For Each grp In rep.Groups
                If expect.ContainsKey(grp.Key) Then
                    CheckNum("demo subtotal " & grp.Key,
                             grp.Subtotals("Value"), expect(grp.Key))
                Else
                    Check("demo unexpected group " & grp.Key, False)
                End If
            Next
            Check("demo report 3 groups", rep.Groups.Count = 3)

            Dim searches = demo.ListSearches(inv)
            Check("demo has one saved search", searches.Count = 1)
            If searches.Count = 1 Then
                Dim found = demo.Search(inv,
                    Logic.ParseCriteria(searches(0).Criteria))
                Check("demo low-stock search finds Wireless Mouse",
                      found.Count = 1 AndAlso
                      found(0).GetValue("Item") = "Wireless Mouse")
            End If
            Dim reports = demo.ListReports(inv)
            Check("demo has one saved report", reports.Count = 1)
            If reports.Count = 1 Then
                Dim savedDef = ReportDef.Parse(reports(0).Definition)
                Check("demo saved report is by Category w/ Value total",
                      savedDef.GroupField = "Category" AndAlso
                      savedDef.Totals.Contains("Value"))
            End If

            ' The one below-reorder item, by formula-style check.
            Dim low = 0
            For Each rec In demo.ListRecords(inv)
                If Num(rec.GetValue("Qty")) <
                   Num(rec.GetValue("Reorder")) Then low += 1
            Next
            Check("demo exactly one item below reorder", low = 1)
            Check("demo contacts customers = 4",
                  demo.Search(con, Crit("Customer", "=", "Yes")).
                      Count = 4)

            Dim msg = ""
            Try
                demo.SeedDemo()
            Catch ex As InvalidOperationException
                msg = ex.Message
            End Try
            Check("demo seed refused on non-empty db", msg <> "")
        End Sub

        ' ---------- templates (canonical 15) ----------
        Private Sub TemplateTests(tmp As String)
            Dim templates = InfoFile.Templates.All()
            Check("15 canonical templates", templates.Count = 15)
            Dim expectedNames = {
                "Home Appliances", "Electronics & Devices",
                "Serial Numbers / Asset Register",
                "Receipts & Purchases", "Vinyl Records (LPs)",
                "Maintenance Schedule", "Contacts / Address Book",
                "Inventory / Stock", "Books", "Movies",
                "Tools & Equipment", "Vehicles",
                "Home Inventory for Insurance",
                "Service / Repair Log",
                "Memberships & Subscriptions"}
            For i = 0 To Math.Min(expectedNames.Length,
                                  templates.Count) - 1
                Check("template " & (i + 1) & " is " &
                      expectedNames(i),
                      templates(i).Name = expectedNames(i))
            Next

            Dim db As New Db(Path.Combine(tmp, "templates.db"),
                             AddressOf Factory)
            For Each t In templates
                Dim fileId = db.CreateFileFromTemplate(t.Name)
                Dim fields = db.ListFields(fileId)
                Check(t.Name & ": fields created",
                      fields.Count = t.Fields.Count AndAlso
                      fields.Count >= 5)
                Check(t.Name & ": 2 sample records",
                      db.CountRecords(fileId) = 2)
                Check(t.Name & ": saved reports",
                      db.ListReports(fileId).Count = t.Reports.Count AndAlso
                      t.Reports.Count >= 1)
                ' list validation stored in list:a|b form
                For Each f In fields
                    If f.Validation.StartsWith("list:") Then
                        Check(t.Name & ": " & f.Name &
                              " list validation uses |",
                              Not f.Validation.Contains(";"))
                    End If
                Next

                ' Add a record: copy of sample 1, first field marked.
                Dim added As New Dictionary(Of String, String)(
                    t.Samples(0), StringComparer.OrdinalIgnoreCase)
                Dim firstField = fields(0).Name
                added(firstField) = added(firstField) & " (test copy)"
                Dim newId = db.InsertRecord(fileId, added)
                Check(t.Name & ": add record",
                      db.CountRecords(fileId) = 3 AndAlso
                      db.GetRecord(fileId, newId) IsNot Nothing)

                ' Search by example on the first field (contains).
                Dim found = db.Search(fileId, Crit(firstField, "~",
                                                   "test copy"))
                Check(t.Name & ": search finds added record",
                      found.Count = 1)

                ' Every saved report builds over all 3 records;
                ' grand totals match an independent sum in the test.
                Dim records = db.ListRecords(fileId)
                For Each saved In db.ListReports(fileId)
                    Dim def = ReportDef.Parse(saved.Definition)
                    Dim rep = db.BuildReport(fileId, def)
                    Check(t.Name & " / " & saved.Name &
                          ": report covers 3 records",
                          rep.RecordCount = 3)
                    For Each totalField In def.Totals
                        Dim expect = 0.0
                        For Each rec In records
                            Dim v As Double
                            If Logic.TryParseNumber(
                                    rec.GetValue(totalField), v) Then
                                expect += v
                            End If
                        Next
                        CheckNum(t.Name & " / " & saved.Name &
                                 " grand total " & totalField,
                                 rep.GrandTotals(totalField), expect)
                    Next
                Next
            Next

            ' Hand-computed spot checks on calculated templates.
            ' Inventory samples: 14x9.99=139.86, 3x64.99=194.97.
            Dim invId = 0, homeId = 0, membId = 0
            For Each f In db.ListFiles()
                If f.Name = "Inventory / Stock" Then invId = f.Id
                If f.Name = "Home Inventory for Insurance" Then
                    homeId = f.Id
                End If
                If f.Name = "Memberships & Subscriptions" Then
                    membId = f.Id
                End If
            Next
            Dim invValues As New List(Of Double)
            For Each rec In db.ListRecords(invId)
                invValues.Add(Num(rec.GetValue("Value")))
            Next
            invValues.Sort()
            ' third record is the test copy of sample 1: 139.86 again
            CheckNum("template Inventory Value 3x64.99",
                     invValues(2), 194.97)
            CheckNum("template Inventory Value 14x9.99",
                     invValues(0), 139.86)
            ' Home inventory: sofa 1x1099, chairs 6x150=900,
            ' test copy of sofa 1099. Report total 3098.
            Dim homeRep = db.BuildReport(homeId,
                ReportDef.Parse(db.ListReports(homeId)(0).Definition))
            CheckNum("template Home Inventory TotalValue grand total",
                     homeRep.GrandTotals("TotalValue"), 3098)
            ' Memberships: monthly 15.99x12=191.88 (x2 with test
            ' copy), yearly 89. Report total 472.76.
            Dim membRep = db.BuildReport(membId,
                ReportDef.Parse(db.ListReports(membId)(0).Definition))
            CheckNum("template Memberships YearlyCost grand total",
                     membRep.GrandTotals("YearlyCost"), 472.76)
        End Sub

    End Module

End Namespace
