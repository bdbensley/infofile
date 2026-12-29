' InfoFile — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under MIT and Apache-2.0; see LICENSE-MIT and
' LICENSE-APACHE.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions

Namespace InfoFile

    ' InfoFile core logic, GUI-free and database-free: field/file
    ' definitions, validation, the safe calculated-field formula
    ' parser (no eval), search-by-example matching, report building
    ' and CSV reading/writing. Db.vb adds SQLite storage on top.
    ' Records cross this API as name -> string maps; conversion to
    ' and from storage types happens by field type.
    '
    ' By Brett Bensley and Mark Bensley. Dual-licensed under MIT
    ' and Apache-2.0; see LICENSE-MIT and LICENSE-APACHE.
    ' Support the efforts by contributions to Venmo @Brett-Bensley-2,
    ' or PayPal https://www.paypal.me/BrettBensley or
    ' bdbensley@gmail.com.

    Public Class FileDef
        Public Property Id As Integer
        Public Property Name As String = ""
        Public Property TableName As String = ""
        Public Property Created As String = ""
    End Class

    Public Class FieldDef
        Public Property Id As Integer
        Public Property FileId As Integer
        Public Property Name As String = ""
        Public Property Label As String = ""
        ' text | number | money | date | yesno | memo
        Public Property Type As String = "text"
        Public Property PosX As Integer = 0
        Public Property PosY As Integer = 0
        Public Property Width As Integer = 24
        Public Property Required As Boolean = False
        Public Property DefaultValue As String = ""
        ' '' | 'range:min:max' | 'list:a|b|c'
        Public Property Validation As String = ""
        ' '' = stored field; non-empty = calculated, not a column
        Public Property Formula As String = ""
        Public Property Indexed As Boolean = False
        Public Property Seq As Integer = 0

        Public ReadOnly Property IsCalculated As Boolean
            Get
                Return Formula IsNot Nothing AndAlso Formula.Trim() <> ""
            End Get
        End Property

        Public ReadOnly Property DisplayLabel As String
            Get
                If Label IsNot Nothing AndAlso Label.Trim() <> "" Then
                    Return Label.Trim()
                End If
                Return Name
            End Get
        End Property

        Public Function Clone() As FieldDef
            Return New FieldDef With {
                .Id = Id, .FileId = FileId, .Name = Name, .Label = Label,
                .Type = Type, .PosX = PosX, .PosY = PosY, .Width = Width,
                .Required = Required, .DefaultValue = DefaultValue,
                .Validation = Validation, .Formula = Formula,
                .Indexed = Indexed, .Seq = Seq}
        End Function
    End Class

    Public Class Criterion
        Public Property FieldName As String = ""
        ' one of = ~ > < >= <= <>
        Public Property Op As String = "="
        Public Property Value As String = ""
    End Class

    Public Class SavedSearch
        Public Property Id As Integer
        Public Property FileId As Integer
        Public Property Name As String = ""
        Public Property Criteria As String = ""
    End Class

    Public Class SavedReport
        Public Property Id As Integer
        Public Property FileId As Integer
        Public Property Name As String = ""
        Public Property Definition As String = ""
    End Class

    ' One record: string values by field name (plus "id"), and any
    ' calculated-field error notes by field name.
    Public Class RecordData
        Public Property Values As New Dictionary(Of String, String)(
            StringComparer.OrdinalIgnoreCase)
        Public Property Errors As New Dictionary(Of String, String)(
            StringComparer.OrdinalIgnoreCase)

        Public ReadOnly Property Id As Integer
            Get
                Dim s As String = Nothing
                If Values.TryGetValue("id", s) Then
                    Dim n As Integer
                    If Integer.TryParse(s, n) Then Return n
                End If
                Return 0
            End Get
        End Property

        Public Function GetValue(fieldName As String) As String
            Dim s As String = Nothing
            If Values.TryGetValue(fieldName, s) AndAlso s IsNot Nothing Then
                Return s
            End If
            Return ""
        End Function
    End Class

    Public Class ReportDef
        Public Property Title As String = ""
        Public Property Fields As New List(Of String)
        Public Property GroupField As String = ""
        Public Property SortField As String = ""
        Public Property SortDesc As Boolean = False
        Public Property Totals As New List(Of String)

        ' Definition text, one setting per line:
        '   title=Inventory by Category
        '   fields=Item,Category,Qty,Price,Value
        '   group=Category
        '   sort=Item:asc
        '   totals=Value
        Public Function Serialize() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("title=" & Title)
            sb.AppendLine("fields=" & String.Join(",", Fields.ToArray()))
            sb.AppendLine("group=" & GroupField)
            sb.AppendLine("sort=" & SortField &
                          If(SortDesc, ":desc", ":asc"))
            sb.AppendLine("totals=" & String.Join(",", Totals.ToArray()))
            Return sb.ToString().TrimEnd()
        End Function

        Public Shared Function Parse(text As String) As ReportDef
            Dim d As New ReportDef()
            If text Is Nothing Then Return d
            For Each rawLine In text.Split(
                    New String() {vbCrLf, vbLf, vbCr},
                    StringSplitOptions.None)
                Dim line = rawLine.Trim()
                Dim eq = line.IndexOf("="c)
                If eq < 0 Then Continue For
                Dim key = line.Substring(0, eq).Trim().ToLowerInvariant()
                Dim val = line.Substring(eq + 1).Trim()
                Select Case key
                    Case "title"
                        d.Title = val
                    Case "fields"
                        d.Fields = SplitNames(val)
                    Case "group"
                        d.GroupField = val
                    Case "sort"
                        Dim parts = val.Split(":"c)
                        d.SortField = parts(0).Trim()
                        d.SortDesc = parts.Length > 1 AndAlso
                            parts(1).Trim().Equals("desc",
                                StringComparison.OrdinalIgnoreCase)
                    Case "totals"
                        d.Totals = SplitNames(val)
                End Select
            Next
            Return d
        End Function

        Private Shared Function SplitNames(val As String) As List(Of String)
            Dim list As New List(Of String)
            For Each p In val.Split(","c)
                Dim s = p.Trim()
                If s <> "" Then list.Add(s)
            Next
            Return list
        End Function
    End Class

    Public Class ReportGroup
        Public Property Key As String = ""
        Public Property RecordCount As Integer = 0
        Public Property Subtotals As New Dictionary(Of String, Double)(
            StringComparer.OrdinalIgnoreCase)
    End Class

    Public Class ReportResult
        Public Property Lines As New List(Of String)
        ' Header row, then data rows, subtotal rows, grand-total row.
        Public Property CsvRows As New List(Of List(Of String))
        Public Property RecordCount As Integer = 0
        Public Property Groups As New List(Of ReportGroup)
        Public Property GrandTotals As New Dictionary(Of String, Double)(
            StringComparer.OrdinalIgnoreCase)

        Public Function ToText() As String
            Return String.Join(vbCrLf, Lines.ToArray())
        End Function

        Public Function ToCsv() As String
            Return Logic.WriteCsv(CsvRows)
        End Function
    End Class

    Public Class FormulaException
        Inherits Exception
        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    Public Module Logic

        Public Const AboutText As String =
            "InfoFile" & vbCrLf & vbCrLf &
            "A friendly file-card database in the spirit of InfoStar " &
            "and PFS:File / PFS:Report: design a form, enter records " &
            "on cards, search by example, and print grouped reports " &
            "with totals." & vbCrLf & vbCrLf &
            "By Brett Bensley and Mark Bensley." & vbCrLf &
            "Dual-licensed under MIT and Apache-2.0." &
            vbCrLf & vbCrLf &
            "Support the efforts by contributions to " &
            "Venmo @Brett-Bensley-2, or PayPal " &
            "https://www.paypal.me/BrettBensley or bdbensley@gmail.com." & vbCrLf & vbCrLf &
            "TERMS OF USE, DISCLAIMER, AND LIMITATION OF LIABILITY" & vbCrLf & vbCrLf &
            "1. Acceptance. By installing, copying, or using InfoFile, you accept these terms. If you do not accept them, do not use the program. These terms apply to every copy, including copies you share with others, so pass them along with the program. InfoFile is dual-licensed under the MIT License and the Apache License, Version 2.0 (see LICENSE-MIT and LICENSE-APACHE); these terms supplement that license and do not take away any rights it grants you. If these terms and the license ever conflict about your rights to use, copy, modify, or distribute the program, the license controls." & vbCrLf & vbCrLf &
            "2. Provided ""as is"" - no warranty. InfoFile is provided ""as is"" and ""as available,"" free of charge, with no warranty of any kind, express or implied, including any implied warranty of merchantability, fitness for a particular purpose, accuracy, or non-infringement. The authors do not promise that the program is error-free, that it will meet your needs, that it will work with your computer, printer, or other equipment or services, or that defects will be corrected. Software can contain mistakes even after careful testing, and you use it at your own risk." & vbCrLf & vbCrLf &
            "3. Verify before you rely on it. You are responsible for checking everything the program records, calculates, or reports before you rely on it: the records you enter, calculated-field formulas and results, validation rules, search results, grouped reports with their subtotals and grand totals, CSV imports and exports, and any values you put on things - replacement values for insurance, prices, quantities, serial numbers, and dates. The ready-made templates and their sample records are examples only; check every field, formula, and report against your own records before you use them for real, and confirm anything you send to an insurer, an accountant, or anyone else against your own documents first. A wrong entry, a wrong formula, or a program mistake can put a wrong total in a report, and catching that is your job, not the program's." & vbCrLf & vbCrLf &
            "4. Backups are your responsibility. Back up your database file regularly, keep copies somewhere other than the computer the program runs on (for example a USB flash drive or another computer), and test that a backup actually restores before you need it. A backup you have never tested may not save you. The authors are not responsible for lost, corrupted, or overwritten data, however it happens - program error, computer or drive failure, power loss, theft, accident, or misuse. If losing the data would hurt, your backup routine is the protection, not this program." & vbCrLf & vbCrLf &
            "5. Security and passwords. You are responsible for who can reach the computer and the database file. Your records may hold names, addresses, phone numbers, serial numbers, values, and other private information; keep the computer, the database file, every backup, and every CSV export private and protected with your own passwords and physical security. Anyone who can open the database file can read and change it." & vbCrLf & vbCrLf &
            "6. Proper use. Use the program only for lawful purposes and only with data you have the right to hold. Do not use it to defraud anyone, evade taxes, inflate an insurance claim, or misrepresent your records. You are responsible for your own records and dealings, and for complying with the laws that apply to you, including tax, privacy, and consumer-protection laws." & vbCrLf & vbCrLf &
            "7. No professional advice. InfoFile is a record-keeping tool, not an accountant, tax advisor, lawyer, insurance professional, appraiser, or other professional. Nothing in the program, its templates, its manual, or its reports is tax, accounting, legal, insurance, valuation, or other professional advice, and a total the program prints is not an appraisal. For advice about your situation, consult a qualified professional." & vbCrLf & vbCrLf &
            "8. Limitation of liability. To the fullest extent permitted by law, the authors (Brett Bensley and Mark Bensley) and Bensley Computers are not liable for any damages arising from the use of, or inability to use, this program - including lost profits, lost or corrupted data, wrong records, totals, or reports, insurance or tax consequences, or amounts owed to or by anyone, or any indirect, incidental, consequential, or punitive damages - even if advised such damages were possible. If liability cannot be excluded entirely, it is limited to the amount you paid for the program, which may be nothing. Some places do not allow certain warranty exclusions or liability limits, so parts of these terms may not apply to you; the rest still applies." & vbCrLf & vbCrLf &
            "9. Support and updates. Support, fixes, and updates are offered, if at all, as a courtesy and may be changed or stopped at any time. Voluntary contributions toward the effort do not create a warranty, a support contract, or any other obligation." & vbCrLf & vbCrLf &
            "10. About these terms. These terms are written in plain English to state clearly who bears which risk; they are not legal advice and do not guarantee any particular legal outcome. If you need terms reviewed for your business, or if any part of these terms is unclear, consult your own attorney." & vbCrLf & vbCrLf

        Public ReadOnly FieldTypes As String() =
            {"text", "number", "money", "date", "yesno", "memo"}

        ' ---- names / types ------------------------------------------

        Public Function IsValidFieldName(name As String) As Boolean
            If name Is Nothing Then Return False
            If name.Equals("id", StringComparison.OrdinalIgnoreCase) Then
                Return False
            End If
            Return Regex.IsMatch(name, "^[A-Za-z][A-Za-z0-9_]*$")
        End Function

        Public Function IsNumericType(type As String) As Boolean
            Return type = "number" OrElse type = "money"
        End Function

        ' ---- value parsing / formatting -----------------------------

        ' Accepts plain numbers, and money as typed ($1,234.50).
        Public Function TryParseNumber(raw As String,
                                       ByRef value As Double) As Boolean
            value = 0
            If raw Is Nothing Then Return False
            Dim s = raw.Trim().Replace("$", "").Replace(",", "")
            If s = "" Then Return False
            Return Double.TryParse(s, NumberStyles.Float,
                                   CultureInfo.InvariantCulture, value)
        End Function

        Public Function IsValidIsoDate(raw As String) As Boolean
            If raw Is Nothing Then Return False
            Dim d As DateTime
            Return DateTime.TryParseExact(raw.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, d)
        End Function

        ' "1"/"0"/"Yes"/"No"/"true"/"false"/"Y"/"N" -> True/False;
        ' returns Nothing when unrecognised.
        Public Function ParseYesNo(raw As String) As Boolean?
            If raw Is Nothing Then Return Nothing
            Select Case raw.Trim().ToLowerInvariant()
                Case "1", "yes", "y", "true", "on"
                    Return True
                Case "0", "no", "n", "false", "off", ""
                    Return False
                Case Else
                    Return Nothing
            End Select
        End Function

        ' Canonical string form of a value for its field type.
        ' Unparseable values come back trimmed, unchanged, so
        ' validation can report them.
        Public Function NormalizeValue(field As FieldDef,
                                       raw As String) As String
            If raw Is Nothing Then Return ""
            Dim s = raw.Trim()
            If s = "" Then Return ""
            Select Case field.Type
                Case "number"
                    Dim v As Double
                    If TryParseNumber(s, v) Then Return FormatNumber(v)
                    Return s
                Case "money"
                    ' Keep full precision (0.333 stays 0.333);
                    ' two-decimal formatting is display-only.
                    Dim v As Double
                    If TryParseNumber(s, v) Then Return FormatNumber(v)
                    Return s
                Case "yesno"
                    Dim b = ParseYesNo(s)
                    If b.HasValue Then Return If(b.Value, "1", "0")
                    Return s
                Case Else
                    Return If(field.Type = "memo", raw, s)
            End Select
        End Function

        Public Function FormatNumber(v As Double) As String
            If v = Math.Truncate(v) AndAlso Math.Abs(v) < 1000000000000.0 Then
                Return CLng(v).ToString(CultureInfo.InvariantCulture)
            End If
            Return v.ToString("0.##########", CultureInfo.InvariantCulture)
        End Function

        ' Human display form: money 0.00, yesno Yes/No, rest as-is.
        Public Function FormatValue(field As FieldDef,
                                    raw As String) As String
            If raw Is Nothing OrElse raw = "" Then Return ""
            Select Case field.Type
                Case "money"
                    Dim v As Double
                    If TryParseNumber(raw, v) Then
                        Return v.ToString("0.00",
                                          CultureInfo.InvariantCulture)
                    End If
                    Return raw
                Case "number"
                    Dim v As Double
                    If TryParseNumber(raw, v) Then Return FormatNumber(v)
                    Return raw
                Case "yesno"
                    Dim b = ParseYesNo(raw)
                    If b.HasValue Then Return If(b.Value, "Yes", "No")
                    Return raw
                Case Else
                    Return raw
            End Select
        End Function

        ' ---- validation ---------------------------------------------
        ' Returns "" when the record may be saved, otherwise a
        ' friendly message naming the field label.

        Public Function ValidateRecord(
                fields As IList(Of FieldDef),
                values As IDictionary(Of String, String)) As String
            For Each f In fields
                If f.IsCalculated Then Continue For
                Dim raw As String = Nothing
                If Not values.TryGetValue(f.Name, raw) OrElse
                   raw Is Nothing Then raw = ""
                Dim s = raw.Trim()
                If s = "" Then
                    If f.Required Then
                        Return f.DisplayLabel & " is required."
                    End If
                    Continue For
                End If
                Select Case f.Type
                    Case "number", "money"
                        Dim v As Double
                        If Not TryParseNumber(s, v) Then
                            Return f.DisplayLabel &
                                " must be a number (you entered """ &
                                s & """)."
                        End If
                    Case "date"
                        If Not IsValidIsoDate(s) Then
                            Return f.DisplayLabel &
                                " must be a date like 2026-12-23 " &
                                "(you entered """ & s & """)."
                        End If
                    Case "yesno"
                        If Not ParseYesNo(s).HasValue Then
                            Return f.DisplayLabel &
                                " must be Yes or No."
                        End If
                End Select
                Dim err = CheckValidationRule(f, s)
                If err <> "" Then Return err
            Next
            Return ""
        End Function

        Private Function CheckValidationRule(f As FieldDef,
                                             s As String) As String
            Dim rule = If(f.Validation, "").Trim()
            If rule = "" Then Return ""
            If rule.StartsWith("list:", StringComparison.OrdinalIgnoreCase) Then
                Dim allowed = rule.Substring(5).Split("|"c)
                For Each a In allowed
                    If s.Equals(a.Trim(),
                                StringComparison.OrdinalIgnoreCase) Then
                        Return ""
                    End If
                Next
                Return f.DisplayLabel & " must be one of: " &
                       String.Join(", ", allowed) & "."
            End If
            If rule.StartsWith("range:", StringComparison.OrdinalIgnoreCase) Then
                Dim parts = rule.Substring(6).Split(":"c)
                Dim lo = If(parts.Length > 0, parts(0).Trim(), "")
                Dim hi = If(parts.Length > 1, parts(1).Trim(), "")
                If IsNumericType(f.Type) Then
                    Dim v As Double
                    If Not TryParseNumber(s, v) Then Return ""
                    Dim bound As Double
                    If lo <> "" AndAlso TryParseNumber(lo, bound) AndAlso
                       v < bound Then
                        Return f.DisplayLabel & " must be at least " &
                               lo & "."
                    End If
                    If hi <> "" AndAlso TryParseNumber(hi, bound) AndAlso
                       v > bound Then
                        Return f.DisplayLabel & " must be at most " &
                               hi & "."
                    End If
                Else
                    ' ISO dates (and text) compare correctly as strings.
                    If lo <> "" AndAlso String.Compare(s, lo,
                            StringComparison.OrdinalIgnoreCase) < 0 Then
                        Return f.DisplayLabel & " must be at least " &
                               lo & "."
                    End If
                    If hi <> "" AndAlso String.Compare(s, hi,
                            StringComparison.OrdinalIgnoreCase) > 0 Then
                        Return f.DisplayLabel & " must be at most " &
                               hi & "."
                    End If
                End If
                Return ""
            End If
            Return "" ' unknown rule: ignore rather than block saving
        End Function

        ' Check a field definition itself (design time). Returns ""
        ' or a friendly message. existing = other fields in the file.
        Public Function ValidateFieldDef(f As FieldDef,
                existing As IList(Of FieldDef)) As String
            If Not IsValidFieldName(f.Name) Then
                Return "Field name must start with a letter and use " &
                       "only letters, digits and underscores, and " &
                       "cannot be ""id""."
            End If
            For Each e In existing
                If e.Id <> f.Id AndAlso e.Name.Equals(f.Name,
                        StringComparison.OrdinalIgnoreCase) Then
                    Return "There is already a field named " & f.Name & "."
                End If
            Next
            Dim typeOk = False
            For Each t In FieldTypes
                If t = f.Type Then typeOk = True
            Next
            If Not typeOk Then Return "Unknown field type: " & f.Type
            If f.Width < 1 Then Return "Width must be at least 1."
            If f.PosX < 0 OrElse f.PosY < 0 Then
                Return "Card position cannot be negative."
            End If
            Dim rule = If(f.Validation, "").Trim()
            If rule <> "" AndAlso
               Not rule.StartsWith("list:",
                       StringComparison.OrdinalIgnoreCase) AndAlso
               Not rule.StartsWith("range:",
                       StringComparison.OrdinalIgnoreCase) Then
                Return "Validation must be empty, list:a|b|c or " &
                       "range:min:max."
            End If
            If f.IsCalculated Then
                Try
                    ParseFormula(f.Formula)
                Catch ex As FormulaException
                    Return "Formula: " & ex.Message
                End Try
            End If
            Return ""
        End Function

        ' ---- calculated-field formulas ------------------------------
        ' Safe recursive-descent parser, no eval. Grammar:
        '   expr       := comparison
        '   comparison := additive ( (=|<>|<|>|<=|>=) additive )?
        '   additive   := term ( (+|-) term )*
        '   term       := unary ( (*|/) unary )*
        '   unary      := (-|+) unary | primary
        '   primary    := number | "text" | fieldname | func(args) | ( expr )
        ' Functions: ABS(x), ROUND(x[,n]), MIN(...), MAX(...),
        ' IF(cond, a, b). String literals compare with = and <>
        ' (e.g. IF(Period="Monthly", Cost*12, Cost)). A leading
        ' "=" is allowed and ignored.

        Private Class Node
            Public Kind As String = ""   ' num ref neg bin cmp func
            Public Num As Double
            Public Name As String = ""   ' field or function or operator
            Public Args As New List(Of Node)
        End Class

        Private Class Token
            Public Kind As String = ""   ' num name op lparen rparen comma
            Public Text As String = ""
            Public Num As Double
        End Class

        Private Function Tokenize(formula As String) As List(Of Token)
            Dim s = formula.Trim()
            If s.StartsWith("=") Then s = s.Substring(1)
            Dim tokens As New List(Of Token)
            Dim i = 0
            While i < s.Length
                Dim c = s(i)
                If Char.IsWhiteSpace(c) Then
                    i += 1
                ElseIf Char.IsDigit(c) OrElse
                       (c = "."c AndAlso i + 1 < s.Length AndAlso
                        Char.IsDigit(s(i + 1))) Then
                    Dim start = i
                    Dim seenDot = False
                    While i < s.Length AndAlso
                          (Char.IsDigit(s(i)) OrElse
                           (s(i) = "."c AndAlso Not seenDot))
                        If s(i) = "."c Then seenDot = True
                        i += 1
                    End While
                    Dim text = s.Substring(start, i - start)
                    Dim v As Double
                    If Not Double.TryParse(text, NumberStyles.Float,
                            CultureInfo.InvariantCulture, v) Then
                        Throw New FormulaException(
                            "Bad number """ & text & """ in formula.")
                    End If
                    tokens.Add(New Token With {.Kind = "num",
                                               .Text = text, .Num = v})
                ElseIf c = """"c Then
                    ' String literal: "text" ("" = one quote inside).
                    Dim sb As New StringBuilder()
                    i += 1
                    Dim closed = False
                    While i < s.Length
                        If s(i) = """"c Then
                            If i + 1 < s.Length AndAlso
                               s(i + 1) = """"c Then
                                sb.Append(""""c)
                                i += 2
                            Else
                                closed = True
                                i += 1
                                Exit While
                            End If
                        Else
                            sb.Append(s(i))
                            i += 1
                        End If
                    End While
                    If Not closed Then
                        Throw New FormulaException(
                            "Unclosed "" in formula.")
                    End If
                    tokens.Add(New Token With {.Kind = "str",
                                               .Text = sb.ToString()})
                ElseIf Char.IsLetter(c) OrElse c = "_"c Then
                    Dim start = i
                    While i < s.Length AndAlso
                          (Char.IsLetterOrDigit(s(i)) OrElse s(i) = "_"c)
                        i += 1
                    End While
                    tokens.Add(New Token With {.Kind = "name",
                        .Text = s.Substring(start, i - start)})
                ElseIf c = "("c Then
                    tokens.Add(New Token With {.Kind = "lparen",
                                               .Text = "("})
                    i += 1
                ElseIf c = ")"c Then
                    tokens.Add(New Token With {.Kind = "rparen",
                                               .Text = ")"})
                    i += 1
                ElseIf c = ","c Then
                    tokens.Add(New Token With {.Kind = "comma",
                                               .Text = ","})
                    i += 1
                ElseIf c = "<"c OrElse c = ">"c Then
                    Dim op = c.ToString()
                    If i + 1 < s.Length AndAlso
                       (s(i + 1) = "="c OrElse
                        (c = "<"c AndAlso s(i + 1) = ">"c)) Then
                        op &= s(i + 1)
                        i += 1
                    End If
                    tokens.Add(New Token With {.Kind = "op", .Text = op})
                    i += 1
                ElseIf "+-*/=".Contains(c.ToString()) Then
                    tokens.Add(New Token With {.Kind = "op",
                                               .Text = c.ToString()})
                    i += 1
                Else
                    Throw New FormulaException(
                        "Unexpected character """ & c & """ in formula.")
                End If
            End While
            Return tokens
        End Function

        Private Class Parser
            Public Tokens As List(Of Token)
            Public Pos As Integer = 0

            Public Function Peek() As Token
                If Pos < Tokens.Count Then Return Tokens(Pos)
                Return Nothing
            End Function

            Public Function NextTok() As Token
                Dim t = Peek()
                Pos += 1
                Return t
            End Function

            Public Function ParseAll() As Node
                If Tokens.Count = 0 Then
                    Throw New FormulaException("Formula is empty.")
                End If
                Dim n = ParseComparison()
                If Pos < Tokens.Count Then
                    Throw New FormulaException(
                        "Unexpected """ & Tokens(Pos).Text &
                        """ in formula.")
                End If
                Return n
            End Function

            Private Function ParseComparison() As Node
                Dim left = ParseAdditive()
                Dim t = Peek()
                If t IsNot Nothing AndAlso t.Kind = "op" AndAlso
                   (t.Text = "=" OrElse t.Text = "<>" OrElse
                    t.Text = "<" OrElse t.Text = ">" OrElse
                    t.Text = "<=" OrElse t.Text = ">=") Then
                    NextTok()
                    Dim right = ParseAdditive()
                    Dim n As New Node With {.Kind = "cmp", .Name = t.Text}
                    n.Args.Add(left)
                    n.Args.Add(right)
                    Return n
                End If
                Return left
            End Function

            Private Function ParseAdditive() As Node
                Dim left = ParseTerm()
                While True
                    Dim t = Peek()
                    If t Is Nothing OrElse t.Kind <> "op" OrElse
                       (t.Text <> "+" AndAlso t.Text <> "-") Then
                        Return left
                    End If
                    NextTok()
                    Dim right = ParseTerm()
                    Dim n As New Node With {.Kind = "bin", .Name = t.Text}
                    n.Args.Add(left)
                    n.Args.Add(right)
                    left = n
                End While
                Return left
            End Function

            Private Function ParseTerm() As Node
                Dim left = ParseUnary()
                While True
                    Dim t = Peek()
                    If t Is Nothing OrElse t.Kind <> "op" OrElse
                       (t.Text <> "*" AndAlso t.Text <> "/") Then
                        Return left
                    End If
                    NextTok()
                    Dim right = ParseUnary()
                    Dim n As New Node With {.Kind = "bin", .Name = t.Text}
                    n.Args.Add(left)
                    n.Args.Add(right)
                    left = n
                End While
                Return left
            End Function

            Private Function ParseUnary() As Node
                Dim t = Peek()
                If t IsNot Nothing AndAlso t.Kind = "op" AndAlso
                   (t.Text = "-" OrElse t.Text = "+") Then
                    NextTok()
                    Dim inner = ParseUnary()
                    If t.Text = "+" Then Return inner
                    Dim n As New Node With {.Kind = "neg"}
                    n.Args.Add(inner)
                    Return n
                End If
                Return ParsePrimary()
            End Function

            Private Function ParsePrimary() As Node
                Dim t = NextTok()
                If t Is Nothing Then
                    Throw New FormulaException(
                        "Formula ends unexpectedly.")
                End If
                Select Case t.Kind
                    Case "num"
                        Return New Node With {.Kind = "num", .Num = t.Num}
                    Case "str"
                        Return New Node With {.Kind = "str",
                                              .Name = t.Text}
                    Case "lparen"
                        Dim inner = ParseComparison()
                        Dim close = NextTok()
                        If close Is Nothing OrElse
                           close.Kind <> "rparen" Then
                            Throw New FormulaException(
                                "Missing closing parenthesis in formula.")
                        End If
                        Return inner
                    Case "name"
                        Dim nxt = Peek()
                        If nxt IsNot Nothing AndAlso
                           nxt.Kind = "lparen" Then
                            NextTok()
                            Dim n As New Node With {.Kind = "func",
                                .Name = t.Text.ToUpperInvariant()}
                            Dim first = Peek()
                            If first IsNot Nothing AndAlso
                               first.Kind = "rparen" Then
                                NextTok()
                                Return n
                            End If
                            While True
                                n.Args.Add(ParseComparison())
                                Dim sep = NextTok()
                                If sep IsNot Nothing AndAlso
                                   sep.Kind = "rparen" Then Exit While
                                If sep Is Nothing OrElse
                                   sep.Kind <> "comma" Then
                                    Throw New FormulaException(
                                        "Expected , or ) in " &
                                        t.Text & "(...).")
                                End If
                            End While
                            Return n
                        End If
                        Return New Node With {.Kind = "ref",
                                              .Name = t.Text}
                    Case Else
                        Throw New FormulaException(
                            "Unexpected """ & t.Text & """ in formula.")
                End Select
            End Function
        End Class

        ' Parse only (syntax check); throws FormulaException.
        Public Sub ParseFormula(formula As String)
            Dim p As New Parser With {.Tokens = Tokenize(formula)}
            p.ParseAll()
        End Sub

        ' Evaluate a formula. resolve(fieldName) returns the field's
        ' string value, or Nothing when the field does not exist.
        ' Throws FormulaException with a friendly message.
        Public Function EvaluateFormula(formula As String,
                resolve As Func(Of String, String)) As Double
            Dim p As New Parser With {.Tokens = Tokenize(formula)}
            Dim ast = p.ParseAll()
            Return EvalNode(ast, resolve)
        End Function

        ' Values during evaluation are Double or String. Arithmetic
        ' needs numbers; comparisons work on either, so
        ' IF(Period="Monthly", Cost*12, Cost) does the right thing.
        Private Function EvalNode(n As Node,
                resolve As Func(Of String, String)) As Double
            Dim v = EvalValue(n, resolve)
            If TypeOf v Is Double Then Return CDbl(v)
            Throw New FormulaException(
                "Formula result is not a number (""" & CStr(v) & """).")
        End Function

        Private Function ToNum(v As Object, what As String) As Double
            If TypeOf v Is Double Then Return CDbl(v)
            Throw New FormulaException(
                what & " is not a number (""" & CStr(v) & """).")
        End Function

        Private Function EvalValue(n As Node,
                resolve As Func(Of String, String)) As Object
            Select Case n.Kind
                Case "num"
                    Return n.Num
                Case "str"
                    Return n.Name
                Case "ref"
                    Dim raw = resolve(n.Name)
                    If raw Is Nothing Then
                        Throw New FormulaException(
                            "Unknown field: " & n.Name)
                    End If
                    If raw.Trim() = "" Then Return 0.0
                    Dim v As Double
                    If TryParseNumber(raw, v) Then Return v
                    Dim b = ParseYesNo(raw)
                    If b.HasValue AndAlso
                       (raw.Trim().Equals("yes",
                            StringComparison.OrdinalIgnoreCase) OrElse
                        raw.Trim().Equals("no",
                            StringComparison.OrdinalIgnoreCase) OrElse
                        raw.Trim().Equals("true",
                            StringComparison.OrdinalIgnoreCase) OrElse
                        raw.Trim().Equals("false",
                            StringComparison.OrdinalIgnoreCase)) Then
                        Return If(b.Value, 1.0, 0.0)
                    End If
                    Return raw.Trim()
                Case "neg"
                    Return -ToNum(EvalValue(n.Args(0), resolve),
                                  "Value after -")
                Case "bin"
                    Dim a = ToNum(EvalValue(n.Args(0), resolve),
                                  "Left side of " & n.Name)
                    Dim b2 = ToNum(EvalValue(n.Args(1), resolve),
                                   "Right side of " & n.Name)
                    Select Case n.Name
                        Case "+"
                            Return a + b2
                        Case "-"
                            Return a - b2
                        Case "*"
                            Return a * b2
                        Case "/"
                            If b2 = 0 Then
                                Throw New FormulaException(
                                    "Divide by zero.")
                            End If
                            Return a / b2
                    End Select
                Case "cmp"
                    Dim va = EvalValue(n.Args(0), resolve)
                    Dim vb = EvalValue(n.Args(1), resolve)
                    Dim c As Integer
                    If TypeOf va Is Double AndAlso
                       TypeOf vb Is Double Then
                        c = CDbl(va).CompareTo(CDbl(vb))
                    Else
                        Dim sa = If(TypeOf va Is Double,
                                    FormatNumber(CDbl(va)), CStr(va))
                        Dim sb = If(TypeOf vb Is Double,
                                    FormatNumber(CDbl(vb)), CStr(vb))
                        c = String.Compare(sa, sb,
                            StringComparison.OrdinalIgnoreCase)
                    End If
                    Dim ok As Boolean
                    Select Case n.Name
                        Case "="
                            ok = (c = 0)
                        Case "<>"
                            ok = (c <> 0)
                        Case "<"
                            ok = (c < 0)
                        Case ">"
                            ok = (c > 0)
                        Case "<="
                            ok = (c <= 0)
                        Case ">="
                            ok = (c >= 0)
                    End Select
                    Return If(ok, 1.0, 0.0)
                Case "func"
                    Return EvalFunc(n, resolve)
            End Select
            Throw New FormulaException("Bad formula.")
        End Function

        Private Function EvalFunc(n As Node,
                resolve As Func(Of String, String)) As Object
            Select Case n.Name
                Case "ABS"
                    RequireArgs(n, 1, 1)
                    Return Math.Abs(EvalNode(n.Args(0), resolve))
                Case "ROUND"
                    RequireArgs(n, 1, 2)
                    Dim places = 0
                    If n.Args.Count = 2 Then
                        places = CInt(Math.Round(
                            EvalNode(n.Args(1), resolve)))
                    End If
                    If places < 0 Then places = 0
                    If places > 10 Then places = 10
                    Return Math.Round(EvalNode(n.Args(0), resolve),
                                      places,
                                      MidpointRounding.AwayFromZero)
                Case "MIN", "MAX"
                    RequireArgs(n, 1, Integer.MaxValue)
                    Dim best = EvalNode(n.Args(0), resolve)
                    For i = 1 To n.Args.Count - 1
                        Dim v = EvalNode(n.Args(i), resolve)
                        If n.Name = "MIN" Then
                            If v < best Then best = v
                        Else
                            If v > best Then best = v
                        End If
                    Next
                    Return best
                Case "IF"
                    RequireArgs(n, 3, 3)
                    ' Lazy: the untaken branch is not evaluated, so
                    ' IF(Qty=0, 0, Total/Qty) is safe.
                    If EvalNode(n.Args(0), resolve) <> 0 Then
                        Return EvalValue(n.Args(1), resolve)
                    End If
                    Return EvalValue(n.Args(2), resolve)
                Case Else
                    Throw New FormulaException(
                        "Unknown function: " & n.Name &
                        " (use ABS, ROUND, MIN, MAX or IF).")
            End Select
        End Function

        Private Sub RequireArgs(n As Node, min As Integer, max As Integer)
            If n.Args.Count < min OrElse n.Args.Count > max Then
                Throw New FormulaException(
                    n.Name & " got " & n.Args.Count &
                    " argument(s); expected " &
                    If(min = max, min.ToString(),
                       min & " to " & max) & ".")
            End If
        End Sub

        ' Fill in calculated fields of one record in place.
        ' Calculated fields may reference other calculated fields;
        ' they resolve recursively and a cycle is an error note.
        ' On error the value is "" and Errors(field) says why.
        Public Sub ComputeCalculated(fields As IList(Of FieldDef),
                                     rec As RecordData)
            Dim byName As New Dictionary(Of String, FieldDef)(
                StringComparer.OrdinalIgnoreCase)
            For Each f In fields
                byName(f.Name) = f
            Next
            Dim visiting As New HashSet(Of String)(
                StringComparer.OrdinalIgnoreCase)
            Dim done As New HashSet(Of String)(
                StringComparer.OrdinalIgnoreCase)

            Dim resolve As Func(Of String, String) = Nothing
            Dim computeOne As Action(Of FieldDef) = Nothing

            computeOne = Sub(f As FieldDef)
                If done.Contains(f.Name) Then Return
                If visiting.Contains(f.Name) Then
                    Throw New FormulaException(
                        "Circular formula involving " & f.Name & ".")
                End If
                visiting.Add(f.Name)
                Try
                    Dim v = EvaluateFormula(f.Formula, resolve)
                    rec.Values(f.Name) = NormalizeValue(f,
                        v.ToString("R", CultureInfo.InvariantCulture))
                    rec.Errors.Remove(f.Name)
                Catch ex As FormulaException
                    rec.Values(f.Name) = ""
                    rec.Errors(f.Name) = ex.Message
                Finally
                    visiting.Remove(f.Name)
                    done.Add(f.Name)
                End Try
            End Sub

            resolve = Function(fieldName As String) As String
                Dim f As FieldDef = Nothing
                If Not byName.TryGetValue(fieldName, f) Then
                    Return Nothing ' unknown field
                End If
                If f.IsCalculated Then
                    If visiting.Contains(f.Name) Then
                        Throw New FormulaException(
                            "Circular formula involving " & f.Name & ".")
                    End If
                    computeOne(f)
                    Dim err As String = Nothing
                    If rec.Errors.TryGetValue(f.Name, err) Then
                        Throw New FormulaException(
                            f.Name & ": " & err)
                    End If
                End If
                Return rec.GetValue(f.Name)
            End Function

            For Each f In fields
                If f.IsCalculated Then computeOne(f)
            Next
        End Sub

        ' ---- comparing / sorting ------------------------------------

        ' Typed comparison of two string values for a field type:
        ' numeric for number/money, ISO string for date, Yes/No for
        ' yesno, case-insensitive text otherwise. Empties sort first.
        Public Function CompareValues(field As FieldDef, a As String,
                                      b As String) As Integer
            Dim sa = If(a, "").Trim()
            Dim sb = If(b, "").Trim()
            If sa = "" AndAlso sb = "" Then Return 0
            If sa = "" Then Return -1
            If sb = "" Then Return 1
            If IsNumericType(field.Type) Then
                Dim va As Double, vb As Double
                Dim oka = TryParseNumber(sa, va)
                Dim okb = TryParseNumber(sb, vb)
                If oka AndAlso okb Then Return va.CompareTo(vb)
                If oka Then Return -1
                If okb Then Return 1
            End If
            If field.Type = "yesno" Then
                Dim ba = ParseYesNo(sa)
                Dim bb = ParseYesNo(sb)
                If ba.HasValue AndAlso bb.HasValue Then
                    Return ba.Value.CompareTo(bb.Value)
                End If
            End If
            Return String.Compare(sa, sb,
                                  StringComparison.OrdinalIgnoreCase)
        End Function

        Public Sub SortRecords(records As List(Of RecordData),
                               field As FieldDef, desc As Boolean)
            records.Sort(Function(x, y)
                Dim c = CompareValues(field, x.GetValue(field.Name),
                                      y.GetValue(field.Name))
                If c = 0 Then c = x.Id.CompareTo(y.Id)
                Return If(desc, -c, c)
            End Function)
        End Sub

        ' ---- search by example --------------------------------------

        Public Function MatchesCriterion(field As FieldDef,
                recordValue As String, crit As Criterion) As Boolean
            Dim want = If(crit.Value, "").Trim()
            If want = "" Then Return True ' blank example = no test
            Dim have = If(recordValue, "")
            Select Case crit.Op
                Case "~"
                    Return have.IndexOf(want,
                        StringComparison.OrdinalIgnoreCase) >= 0
                Case "=", "<>", ">", "<", ">=", "<="
                    Dim c As Integer
                    If field.Type = "yesno" Then
                        Dim bh = ParseYesNo(have)
                        Dim bw = ParseYesNo(want)
                        If Not bw.HasValue Then Return False
                        c = If(bh.HasValue, bh.Value, False).CompareTo(
                                bw.Value)
                    Else
                        c = CompareValues(field, have, want)
                        ' CompareValues puts empty first; an empty
                        ' value never equals a non-empty example.
                        If have.Trim() = "" AndAlso crit.Op = "=" Then
                            Return False
                        End If
                    End If
                    Select Case crit.Op
                        Case "="
                            Return c = 0
                        Case "<>"
                            Return c <> 0
                        Case ">"
                            Return c > 0
                        Case "<"
                            Return c < 0
                        Case ">="
                            Return c >= 0
                        Case "<="
                            Return c <= 0
                    End Select
                Case Else
                    Return False
            End Select
            Return False
        End Function

        Public Function MatchesCriteria(fields As IList(Of FieldDef),
                rec As RecordData,
                criteria As IList(Of Criterion)) As Boolean
            Dim byName As New Dictionary(Of String, FieldDef)(
                StringComparer.OrdinalIgnoreCase)
            For Each f In fields
                byName(f.Name) = f
            Next
            For Each crit In criteria
                If If(crit.Value, "").Trim() = "" Then Continue For
                Dim f As FieldDef = Nothing
                If Not byName.TryGetValue(crit.FieldName, f) Then
                    Return False
                End If
                If Not MatchesCriterion(f, rec.GetValue(f.Name),
                                        crit) Then
                    Return False
                End If
            Next
            Return True
        End Function

        ' Criteria text: one "FieldName<op>value" per line.
        Public Function SerializeCriteria(
                criteria As IList(Of Criterion)) As String
            Dim lines As New List(Of String)
            For Each c In criteria
                If If(c.Value, "").Trim() = "" Then Continue For
                lines.Add(c.FieldName & c.Op & c.Value)
            Next
            Return String.Join(vbLf, lines.ToArray())
        End Function

        Public Function ParseCriteria(text As String) As List(Of Criterion)
            Dim list As New List(Of Criterion)
            If text Is Nothing Then Return list
            For Each rawLine In text.Split(
                    New String() {vbCrLf, vbLf, vbCr},
                    StringSplitOptions.None)
                Dim line = rawLine.Trim()
                If line = "" Then Continue For
                Dim m = Regex.Match(line,
                    "^([A-Za-z][A-Za-z0-9_]*)(>=|<=|<>|=|~|>|<)(.*)$")
                If m.Success Then
                    list.Add(New Criterion With {
                        .FieldName = m.Groups(1).Value,
                        .Op = m.Groups(2).Value,
                        .Value = m.Groups(3).Value})
                End If
            Next
            Return list
        End Function

        ' ---- reports --------------------------------------------------

        ' Build a grouped report with subtotals and grand totals.
        ' records must already have calculated fields computed.
        Public Function BuildReport(def As ReportDef,
                fields As IList(Of FieldDef),
                records As IList(Of RecordData)) As ReportResult
            Dim byName As New Dictionary(Of String, FieldDef)(
                StringComparer.OrdinalIgnoreCase)
            For Each f In fields
                byName(f.Name) = f
            Next
            Dim cols As New List(Of FieldDef)
            For Each name In def.Fields
                Dim f As FieldDef = Nothing
                If byName.TryGetValue(name, f) Then cols.Add(f)
            Next
            If cols.Count = 0 Then cols.AddRange(fields)

            Dim groupField As FieldDef = Nothing
            If def.GroupField <> "" Then
                byName.TryGetValue(def.GroupField, groupField)
            End If
            Dim sortField As FieldDef = Nothing
            If def.SortField <> "" Then
                byName.TryGetValue(def.SortField, sortField)
            End If
            Dim totalFields As New List(Of FieldDef)
            For Each name In def.Totals
                Dim f As FieldDef = Nothing
                If byName.TryGetValue(name, f) AndAlso
                   IsNumericType(f.Type) Then
                    totalFields.Add(f)
                End If
            Next

            Dim sorted As New List(Of RecordData)(records)
            sorted.Sort(Function(x, y)
                If groupField IsNot Nothing Then
                    Dim cg = CompareValues(groupField,
                        x.GetValue(groupField.Name),
                        y.GetValue(groupField.Name))
                    If cg <> 0 Then Return cg
                End If
                If sortField IsNot Nothing Then
                    Dim cs = CompareValues(sortField,
                        x.GetValue(sortField.Name),
                        y.GetValue(sortField.Name))
                    If cs <> 0 Then Return If(def.SortDesc, -cs, cs)
                End If
                Return x.Id.CompareTo(y.Id)
            End Function)

            Dim result As New ReportResult With {
                .RecordCount = sorted.Count}
            For Each tf In totalFields
                result.GrandTotals(tf.Name) = 0
            Next

            ' Column widths from labels and formatted values.
            Dim widths As New List(Of Integer)
            For Each col In cols
                Dim w = col.DisplayLabel.Length
                For Each rec In sorted
                    Dim s = FormatValue(col, rec.GetValue(col.Name))
                    If s.Length > w Then w = s.Length
                Next
                If w > 40 Then w = 40
                If w < 4 Then w = 4
                widths.Add(w)
            Next

            Dim header As New List(Of String)
            For Each col In cols
                header.Add(col.DisplayLabel)
            Next
            result.CsvRows.Add(header)

            If def.Title.Trim() <> "" Then
                result.Lines.Add(def.Title.Trim())
                result.Lines.Add("")
            End If
            result.Lines.Add(RenderRow(cols, widths,
                Function(col) col.DisplayLabel))
            result.Lines.Add(RenderRow(cols, widths,
                Function(col) New String("-"c,
                    Math.Min(widths(cols.IndexOf(col)), 40))))

            Dim currentGroup As ReportGroup = Nothing
            Dim currentKey As String = Nothing

            Dim closeGroup As Action =
                Sub()
                    If currentGroup Is Nothing Then Return
                    result.Groups.Add(currentGroup)
                    If totalFields.Count > 0 Then
                        Dim parts As New List(Of String)
                        For Each tf In totalFields
                            parts.Add(tf.DisplayLabel & " " &
                                FormatValue(tf, currentGroup.
                                    Subtotals(tf.Name).ToString(
                                    "R", CultureInfo.InvariantCulture)))
                        Next
                        result.Lines.Add("Subtotal for " &
                            If(currentKey = "", "(blank)", currentKey) &
                            ": " & String.Join("   ", parts.ToArray()))
                        Dim csvRow As New List(Of String)
                        For Each col In cols
                            If currentGroup.Subtotals.ContainsKey(
                                    col.Name) Then
                                csvRow.Add(FormatValue(col,
                                    currentGroup.Subtotals(col.Name).
                                        ToString("R",
                                            CultureInfo.InvariantCulture)))
                            ElseIf col Is cols(0) Then
                                csvRow.Add("Subtotal: " &
                                    If(currentKey = "", "(blank)",
                                       currentKey))
                            Else
                                csvRow.Add("")
                            End If
                        Next
                        result.CsvRows.Add(csvRow)
                    End If
                    result.Lines.Add("")
                End Sub

            For Each rec In sorted
                If groupField IsNot Nothing Then
                    Dim key = FormatValue(groupField,
                                          rec.GetValue(groupField.Name))
                    If currentGroup Is Nothing OrElse
                       Not key.Equals(currentKey,
                           StringComparison.OrdinalIgnoreCase) Then
                        closeGroup()
                        currentKey = key
                        currentGroup = New ReportGroup With {.Key = key}
                        For Each tf In totalFields
                            currentGroup.Subtotals(tf.Name) = 0
                        Next
                        result.Lines.Add(groupField.DisplayLabel &
                            ": " & If(key = "", "(blank)", key))
                    End If
                ElseIf currentGroup Is Nothing Then
                    currentGroup = New ReportGroup()
                    For Each tf In totalFields
                        currentGroup.Subtotals(tf.Name) = 0
                    Next
                End If

                currentGroup.RecordCount += 1
                Dim csvData As New List(Of String)
                For Each col In cols
                    csvData.Add(FormatValue(col,
                                            rec.GetValue(col.Name)))
                Next
                result.CsvRows.Add(csvData)
                result.Lines.Add(RenderRow(cols, widths,
                    Function(col) FormatValue(col,
                                              rec.GetValue(col.Name))))

                For Each tf In totalFields
                    Dim v As Double
                    If TryParseNumber(rec.GetValue(tf.Name), v) Then
                        currentGroup.Subtotals(tf.Name) += v
                        result.GrandTotals(tf.Name) += v
                    End If
                Next
            Next
            If groupField IsNot Nothing Then
                closeGroup()
            ElseIf currentGroup IsNot Nothing Then
                result.Groups.Add(currentGroup)
            End If

            If totalFields.Count > 0 Then
                Dim parts As New List(Of String)
                For Each tf In totalFields
                    parts.Add(tf.DisplayLabel & " " &
                        FormatValue(tf, result.GrandTotals(tf.Name).
                            ToString("R",
                                     CultureInfo.InvariantCulture)))
                Next
                result.Lines.Add("Grand total: " &
                                 String.Join("   ", parts.ToArray()))
                Dim csvRow As New List(Of String)
                For Each col In cols
                    If result.GrandTotals.ContainsKey(col.Name) Then
                        csvRow.Add(FormatValue(col,
                            result.GrandTotals(col.Name).ToString(
                                "R", CultureInfo.InvariantCulture)))
                    ElseIf col Is cols(0) Then
                        csvRow.Add("Grand total")
                    Else
                        csvRow.Add("")
                    End If
                Next
                result.CsvRows.Add(csvRow)
            End If
            result.Lines.Add("Records: " & result.RecordCount)
            Return result
        End Function

        Private Function RenderRow(cols As List(Of FieldDef),
                widths As List(Of Integer),
                cell As Func(Of FieldDef, String)) As String
            Dim sb As New StringBuilder()
            For i = 0 To cols.Count - 1
                Dim s = If(cell(cols(i)), "")
                s = s.Replace(vbCr, " ").Replace(vbLf, " ")
                If s.Length > widths(i) Then
                    s = s.Substring(0, widths(i))
                End If
                If IsNumericType(cols(i).Type) Then
                    sb.Append(s.PadLeft(widths(i)))
                Else
                    sb.Append(s.PadRight(widths(i)))
                End If
                If i < cols.Count - 1 Then sb.Append("  ")
            Next
            Return sb.ToString().TrimEnd()
        End Function

        ' ---- CSV ------------------------------------------------------

        Public Function WriteCsv(rows As IList(Of List(Of String))) As String
            Dim sb As New StringBuilder()
            For Each row In rows
                For i = 0 To row.Count - 1
                    If i > 0 Then sb.Append(","c)
                    Dim s = If(row(i), "")
                    If s.Contains(",") OrElse s.Contains("""") OrElse
                       s.Contains(vbCr) OrElse s.Contains(vbLf) Then
                        sb.Append(""""c)
                        sb.Append(s.Replace("""", """"""))
                        sb.Append(""""c)
                    Else
                        sb.Append(s)
                    End If
                Next
                sb.Append(vbCrLf)
            Next
            Return sb.ToString()
        End Function

        ' Full CSV reader: quoted fields may hold commas, doubled
        ' quotes and newlines. Blank trailing line is dropped.
        Public Function ParseCsv(text As String) As List(Of List(Of String))
            Dim rows As New List(Of List(Of String))
            If text Is Nothing OrElse text = "" Then Return rows
            Dim row As New List(Of String)
            Dim field As New StringBuilder()
            Dim inQuotes = False
            Dim i = 0
            Dim fieldStarted = False
            While i < text.Length
                Dim c = text(i)
                If inQuotes Then
                    If c = """"c Then
                        If i + 1 < text.Length AndAlso
                           text(i + 1) = """"c Then
                            field.Append(""""c)
                            i += 2
                        Else
                            inQuotes = False
                            i += 1
                        End If
                    Else
                        field.Append(c)
                        i += 1
                    End If
                ElseIf c = """"c AndAlso Not fieldStarted Then
                    inQuotes = True
                    fieldStarted = True
                    i += 1
                ElseIf c = ","c Then
                    row.Add(field.ToString())
                    field.Clear()
                    fieldStarted = False
                    i += 1
                ElseIf c = vbCr OrElse c = vbLf Then
                    If c = vbCr AndAlso i + 1 < text.Length AndAlso
                       text(i + 1) = vbLf Then i += 1
                    i += 1
                    row.Add(field.ToString())
                    field.Clear()
                    fieldStarted = False
                    rows.Add(row)
                    row = New List(Of String)
                Else
                    field.Append(c)
                    fieldStarted = True
                    i += 1
                End If
            End While
            If fieldStarted OrElse field.Length > 0 OrElse row.Count > 0 Then
                row.Add(field.ToString())
                rows.Add(row)
            End If
            Return rows
        End Function

        ' ---- form design helper ---------------------------------------

        ' PFS-style auto-layout: stack fields in seq order, one per
        ' row (memo gets two), all at the left edge.
        Public Sub AutoLayout(fields As IList(Of FieldDef))
            Dim y = 0
            For Each f In fields
                f.PosX = 0
                f.PosY = y
                y += If(f.Type = "memo", 2, 1)
            Next
        End Sub

    End Module

End Namespace
