' InfoFile — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under MIT and Apache-2.0; see LICENSE-MIT and
' LICENSE-APACHE.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.Common
Imports System.Globalization
Imports System.IO
Imports System.Text

Namespace InfoFile

    ' SQLite data layer, GUI-free. Written against System.Data.Common
    ' so the exact same source runs in the shipped app
    ' (System.Data.SQLite on .NET Framework 4.8) and in the headless
    ' tests (Microsoft.Data.Sqlite on .NET 8). The caller injects a
    ' connection factory; all SQL is identical either way.
    '
    ' The schema is the shared InfoFile schema, identical in the
    ' Gambas3 Linux version - one .db file works in both programs:
    '   _infofile(key, value)          app='InfoFile', schema='1'
    '   _files(id, name, table_name, created)
    '   _fields(id, file_id, name, label, type, pos_x, pos_y, width,
    '           required, default_value, validation, formula,
    '           indexed, seq)
    '   _searches(id, file_id, name, criteria)
    '   _reports(id, file_id, name, definition)
    '   f_<fileid>(id, <stored fields...>)   one data table per file
    ' PRAGMA user_version=1. Calculated fields have no column.
    ' Dates are ISO text YYYY-MM-DD, number/money REAL, yesno 0/1.
    Public Class Db

        Private ReadOnly _factory As Func(Of String, DbConnection)
        Public Property DbPath As String

        Public Sub New(path As String,
                       factory As Func(Of String, DbConnection))
            DbPath = path
            _factory = factory
            OpenDb()
        End Sub

        ' ---- connection / low-level helpers ---------------------------

        Public Function OpenConn() As DbConnection
            Dim dir = Path.GetDirectoryName(Path.GetFullPath(DbPath))
            If dir <> "" AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If
            Dim conn = _factory(DbPath)
            conn.Open()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = "PRAGMA foreign_keys=ON;"
                cmd.ExecuteNonQuery()
            End Using
            Return conn
        End Function

        Private Shared Sub AddParams(cmd As DbCommand,
                params As IDictionary(Of String, Object))
            If params Is Nothing Then Return
            For Each kv In params
                Dim p = cmd.CreateParameter()
                p.ParameterName = "@" & kv.Key
                p.Value = If(kv.Value, DBNull.Value)
                cmd.Parameters.Add(p)
            Next
        End Sub

        Public Function Exec(sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As Integer
            Using conn = OpenConn()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = sql
                    AddParams(cmd, params)
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        End Function

        Public Function Scalar(sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As Object
            Using conn = OpenConn()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = sql
                    AddParams(cmd, params)
                    Dim v = cmd.ExecuteScalar()
                    If v Is DBNull.Value Then Return Nothing
                    Return v
                End Using
            End Using
        End Function

        Public Function Query(sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As DataTable
            Dim table As New DataTable()
            Using conn = OpenConn()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = sql
                    AddParams(cmd, params)
                    Using reader = cmd.ExecuteReader()
                        For i = 0 To reader.FieldCount - 1
                            Dim colName = reader.GetName(i)
                            Dim baseName = colName
                            Dim suffix = 2
                            While table.Columns.Contains(colName)
                                colName = baseName & "_" & suffix
                                suffix += 1
                            End While
                            table.Columns.Add(colName, GetType(Object))
                        Next
                        While reader.Read()
                            Dim row = table.NewRow()
                            For i = 0 To reader.FieldCount - 1
                                row(i) = If(reader.IsDBNull(i),
                                            DBNull.Value,
                                            reader.GetValue(i))
                            Next
                            table.Rows.Add(row)
                        End While
                    End Using
                End Using
            End Using
            Return table
        End Function

        Public Shared Function P(ParamArray pairs As Object()) _
                As Dictionary(Of String, Object)
            Dim d As New Dictionary(Of String, Object)
            Dim i = 0
            While i + 1 < pairs.Length
                d(CStr(pairs(i))) = pairs(i + 1)
                i += 2
            End While
            Return d
        End Function

        Private Shared Function CellStr(row As DataRow,
                                        col As String) As String
            If row Is Nothing OrElse
               Not row.Table.Columns.Contains(col) OrElse
               row(col) Is DBNull.Value Then Return ""
            Return Convert.ToString(row(col),
                                    CultureInfo.InvariantCulture)
        End Function

        Private Shared Function CellInt(row As DataRow,
                                        col As String) As Integer
            If row Is Nothing OrElse
               Not row.Table.Columns.Contains(col) OrElse
               row(col) Is DBNull.Value Then Return 0
            Return Convert.ToInt32(row(col),
                                   CultureInfo.InvariantCulture)
        End Function

        ' Identifiers (table/column names) come only from validated
        ' field names and our own f_<id> table names; quote anyway.
        Private Shared Function Q(ident As String) As String
            Return """" & ident.Replace("""", """""") & """"
        End Function

        ' ---- schema ----------------------------------------------------

        Public Const SchemaSql As String =
"CREATE TABLE IF NOT EXISTS _infofile(key TEXT PRIMARY KEY, value TEXT);
CREATE TABLE IF NOT EXISTS _files(id INTEGER PRIMARY KEY, name TEXT NOT NULL, table_name TEXT NOT NULL, created TEXT);
CREATE TABLE IF NOT EXISTS _fields(id INTEGER PRIMARY KEY, file_id INTEGER NOT NULL REFERENCES _files(id) ON DELETE CASCADE, name TEXT NOT NULL, label TEXT, type TEXT NOT NULL, pos_x INTEGER DEFAULT 0, pos_y INTEGER DEFAULT 0, width INTEGER DEFAULT 24, required INTEGER DEFAULT 0, default_value TEXT, validation TEXT, formula TEXT, indexed INTEGER DEFAULT 0, seq INTEGER DEFAULT 0);
CREATE TABLE IF NOT EXISTS _searches(id INTEGER PRIMARY KEY, file_id INTEGER NOT NULL, name TEXT NOT NULL, criteria TEXT);
CREATE TABLE IF NOT EXISTS _reports(id INTEGER PRIMARY KEY, file_id INTEGER NOT NULL, name TEXT NOT NULL, definition TEXT);"

        ' Create the schema if missing. Safe on an existing database.
        Public Sub OpenDb()
            Exec(SchemaSql)
            Exec("INSERT OR IGNORE INTO _infofile(key, value) " &
                 "VALUES('app', 'InfoFile');")
            Exec("INSERT OR IGNORE INTO _infofile(key, value) " &
                 "VALUES('schema', '1');")
            Exec("PRAGMA user_version=1;")
        End Sub

        Public Function SchemaVersion() As Integer
            Return CInt(Scalar("PRAGMA user_version;"))
        End Function

        ' ---- files ------------------------------------------------------

        Public Function ListFiles() As List(Of FileDef)
            Dim list As New List(Of FileDef)
            Dim t = Query("SELECT id, name, table_name, created " &
                          "FROM _files ORDER BY name COLLATE NOCASE, id;")
            For Each row As DataRow In t.Rows
                list.Add(New FileDef With {
                    .Id = CellInt(row, "id"),
                    .Name = CellStr(row, "name"),
                    .TableName = CellStr(row, "table_name"),
                    .Created = CellStr(row, "created")})
            Next
            Return list
        End Function

        Public Function GetFile(fileId As Integer) As FileDef
            For Each f In ListFiles()
                If f.Id = fileId Then Return f
            Next
            Return Nothing
        End Function

        Public Function CreateFile(name As String) As Integer
            Dim clean = If(name, "").Trim()
            If clean = "" Then
                Throw New InvalidOperationException(
                    "Give the file a name first.")
            End If
            For Each f In ListFiles()
                If f.Name.Equals(clean,
                        StringComparison.OrdinalIgnoreCase) Then
                    Throw New InvalidOperationException(
                        "There is already a file named " & clean & ".")
                End If
            Next
            Exec("INSERT INTO _files(name, table_name, created) " &
                 "VALUES(@name, '', @created);",
                 P("name", clean,
                   "created", DateTime.Now.ToString(
                       "yyyy-MM-dd HH:mm:ss",
                       CultureInfo.InvariantCulture)))
            Dim id = CInt(Scalar("SELECT last_insert_rowid();"))
            ' last_insert_rowid is per-connection; our Exec/Scalar use
            ' separate connections, so look the row up by name instead
            ' if that came back wrong.
            If GetFile(id) Is Nothing OrElse
               Not GetFile(id).Name.Equals(clean,
                   StringComparison.OrdinalIgnoreCase) Then
                For Each f In ListFiles()
                    If f.Name.Equals(clean,
                            StringComparison.OrdinalIgnoreCase) Then
                        id = f.Id
                    End If
                Next
            End If
            Dim table = "f_" & id
            Exec("UPDATE _files SET table_name=@t WHERE id=@id;",
                 P("t", table, "id", id))
            Exec("CREATE TABLE IF NOT EXISTS " & Q(table) &
                 "(id INTEGER PRIMARY KEY);")
            Return id
        End Function

        Public Sub DeleteFile(fileId As Integer)
            Dim f = GetFile(fileId)
            If f Is Nothing Then Return
            Exec("DROP TABLE IF EXISTS " & Q(f.TableName) & ";")
            Exec("DELETE FROM _fields WHERE file_id=@id;",
                 P("id", fileId))
            Exec("DELETE FROM _searches WHERE file_id=@id;",
                 P("id", fileId))
            Exec("DELETE FROM _reports WHERE file_id=@id;",
                 P("id", fileId))
            Exec("DELETE FROM _files WHERE id=@id;", P("id", fileId))
        End Sub

        ' ---- fields -----------------------------------------------------

        Public Function ListFields(fileId As Integer) As List(Of FieldDef)
            Dim list As New List(Of FieldDef)
            Dim t = Query(
                "SELECT id, file_id, name, label, type, pos_x, pos_y, " &
                "width, required, default_value, validation, formula, " &
                "indexed, seq FROM _fields WHERE file_id=@fid " &
                "ORDER BY seq, id;", P("fid", fileId))
            For Each row As DataRow In t.Rows
                list.Add(New FieldDef With {
                    .Id = CellInt(row, "id"),
                    .FileId = CellInt(row, "file_id"),
                    .Name = CellStr(row, "name"),
                    .Label = CellStr(row, "label"),
                    .Type = CellStr(row, "type"),
                    .PosX = CellInt(row, "pos_x"),
                    .PosY = CellInt(row, "pos_y"),
                    .Width = CellInt(row, "width"),
                    .Required = CellInt(row, "required") <> 0,
                    .DefaultValue = CellStr(row, "default_value"),
                    .Validation = CellStr(row, "validation"),
                    .Formula = CellStr(row, "formula"),
                    .Indexed = CellInt(row, "indexed") <> 0,
                    .Seq = CellInt(row, "seq")})
            Next
            Return list
        End Function

        Public Function GetField(fieldId As Integer) As FieldDef
            Dim t = Query("SELECT file_id FROM _fields WHERE id=@id;",
                          P("id", fieldId))
            If t.Rows.Count = 0 Then Return Nothing
            Dim fileId = CellInt(t.Rows(0), "file_id")
            For Each f In ListFields(fileId)
                If f.Id = fieldId Then Return f
            Next
            Return Nothing
        End Function

        Private Shared Function ColumnType(type As String) As String
            Select Case type
                Case "number", "money"
                    Return "REAL"
                Case "yesno"
                    Return "INTEGER"
                Case Else
                    Return "TEXT"
            End Select
        End Function

        Private Function TableColumns(table As String) As List(Of String)
            Dim cols As New List(Of String)
            Dim t = Query("PRAGMA table_info(" & Q(table) & ");")
            For Each row As DataRow In t.Rows
                cols.Add(CellStr(row, "name"))
            Next
            Return cols
        End Function

        Private Sub EnsureColumn(file As FileDef, f As FieldDef)
            If f.IsCalculated Then Return
            For Each c In TableColumns(file.TableName)
                If c.Equals(f.Name,
                        StringComparison.OrdinalIgnoreCase) Then Return
            Next
            Exec("ALTER TABLE " & Q(file.TableName) & " ADD COLUMN " &
                 Q(f.Name) & " " & ColumnType(f.Type) & ";")
        End Sub

        Private Sub ApplyIndex(file As FileDef, f As FieldDef)
            Dim idx = "idx_" & file.TableName & "_" & f.Name
            If f.Indexed AndAlso Not f.IsCalculated Then
                Exec("CREATE INDEX IF NOT EXISTS " & Q(idx) & " ON " &
                     Q(file.TableName) & "(" & Q(f.Name) & ");")
            Else
                Exec("DROP INDEX IF EXISTS " & Q(idx) & ";")
            End If
        End Sub

        Public Function AddField(fileId As Integer,
                                 f As FieldDef) As Integer
            Dim file = GetFile(fileId)
            If file Is Nothing Then
                Throw New InvalidOperationException("No such file.")
            End If
            f.FileId = fileId
            f.Name = If(f.Name, "").Trim()
            f.Type = If(f.Type, "text").Trim().ToLowerInvariant()
            Dim existing = ListFields(fileId)
            Dim err = Logic.ValidateFieldDef(f, existing)
            If err <> "" Then Throw New InvalidOperationException(err)
            If f.Seq <= 0 Then
                Dim maxSeq = 0
                For Each e In existing
                    If e.Seq > maxSeq Then maxSeq = e.Seq
                Next
                f.Seq = maxSeq + 1
            End If
            Exec("INSERT INTO _fields(file_id, name, label, type, " &
                 "pos_x, pos_y, width, required, default_value, " &
                 "validation, formula, indexed, seq) VALUES(@fid, " &
                 "@name, @label, @type, @x, @y, @w, @req, @def, " &
                 "@val, @formula, @idx, @seq);",
                 FieldParams(f))
            Dim id = 0
            For Each e In ListFields(fileId)
                If e.Name.Equals(f.Name,
                        StringComparison.OrdinalIgnoreCase) Then
                    id = e.Id
                End If
            Next
            f.Id = id
            EnsureColumn(file, f)
            ApplyIndex(file, f)
            Return id
        End Function

        Private Shared Function FieldParams(f As FieldDef) _
                As Dictionary(Of String, Object)
            Return P("fid", f.FileId, "name", f.Name,
                     "label", If(f.Label, ""), "type", f.Type,
                     "x", f.PosX, "y", f.PosY, "w", f.Width,
                     "req", If(f.Required, 1, 0),
                     "def", If(f.DefaultValue, ""),
                     "val", If(f.Validation, ""),
                     "formula", If(f.Formula, ""),
                     "idx", If(f.Indexed, 1, 0), "seq", f.Seq,
                     "id", f.Id)
        End Function

        Public Sub UpdateField(f As FieldDef)
            Dim old = GetField(f.Id)
            If old Is Nothing Then
                Throw New InvalidOperationException("No such field.")
            End If
            Dim file = GetFile(old.FileId)
            f.FileId = old.FileId
            f.Name = If(f.Name, "").Trim()
            f.Type = If(f.Type, "text").Trim().ToLowerInvariant()
            Dim err = Logic.ValidateFieldDef(f, ListFields(old.FileId))
            If err <> "" Then Throw New InvalidOperationException(err)

            Dim renamed = Not old.Name.Equals(f.Name,
                StringComparison.Ordinal)
            If renamed AndAlso Not old.IsCalculated Then
                ' Stored rename moves the column (SQLite >= 3.25).
                Dim hasCol = False
                For Each c In TableColumns(file.TableName)
                    If c.Equals(old.Name,
                            StringComparison.OrdinalIgnoreCase) Then
                        hasCol = True
                    End If
                Next
                If hasCol Then
                    Try
                        Exec("ALTER TABLE " & Q(file.TableName) &
                             " RENAME COLUMN " & Q(old.Name) &
                             " TO " & Q(f.Name) & ";")
                    Catch ex As Exception
                        Throw New InvalidOperationException(
                            "Could not rename the stored field " &
                            old.Name & " (" & ex.Message & "). " &
                            "Your SQLite version may be too old; " &
                            "the field was not changed.")
                    End Try
                End If
            End If
            Exec("UPDATE _fields SET name=@name, label=@label, " &
                 "type=@type, pos_x=@x, pos_y=@y, width=@w, " &
                 "required=@req, default_value=@def, " &
                 "validation=@val, formula=@formula, indexed=@idx, " &
                 "seq=@seq WHERE id=@id;", FieldParams(f))
            ' Stored->calculated leaves the column orphaned (ignored);
            ' calculated->stored needs the column created.
            EnsureColumn(file, f)
            If renamed Then
                Exec("DROP INDEX IF EXISTS " &
                     Q("idx_" & file.TableName & "_" & old.Name) & ";")
            End If
            ApplyIndex(file, f)
        End Sub

        Public Sub DeleteField(fieldId As Integer)
            Dim f = GetField(fieldId)
            If f Is Nothing Then Return
            Dim file = GetFile(f.FileId)
            If file IsNot Nothing Then
                Exec("DROP INDEX IF EXISTS " &
                     Q("idx_" & file.TableName & "_" & f.Name) & ";")
            End If
            ' The data column, if any, is left orphaned and ignored:
            ' every read goes through _fields metadata.
            Exec("DELETE FROM _fields WHERE id=@id;", P("id", fieldId))
        End Sub

        ' ---- records ----------------------------------------------------
        ' Values are strings by field name. Insert/Update validate
        ' first and throw InvalidOperationException with a friendly
        ' message naming the field when a value is not acceptable.

        Private Shared Function ToDbValue(f As FieldDef,
                                          raw As String) As Object
            Dim s = Logic.NormalizeValue(f, If(raw, ""))
            If s = "" Then
                If Logic.IsNumericType(f.Type) Then Return DBNull.Value
                If f.Type = "yesno" Then Return 0
                Return ""
            End If
            Select Case f.Type
                Case "number", "money"
                    Dim v As Double
                    If Logic.TryParseNumber(s, v) Then Return v
                    Return DBNull.Value
                Case "yesno"
                    Dim b = Logic.ParseYesNo(s)
                    Return If(b.HasValue AndAlso b.Value, 1, 0)
                Case Else
                    Return s
            End Select
        End Function

        Private Shared Function FromDbValue(f As FieldDef,
                                            v As Object) As String
            If v Is Nothing OrElse v Is DBNull.Value Then Return ""
            Select Case f.Type
                Case "number"
                    Return Logic.FormatNumber(Convert.ToDouble(v,
                        CultureInfo.InvariantCulture))
                Case "money"
                    Return Logic.FormatNumber(Convert.ToDouble(v,
                        CultureInfo.InvariantCulture))
                Case "yesno"
                    Return If(Convert.ToInt32(v,
                        CultureInfo.InvariantCulture) <> 0, "1", "0")
                Case Else
                    Return Convert.ToString(v,
                        CultureInfo.InvariantCulture)
            End Select
        End Function

        ' Fill defaults for absent keys (an explicit "" stays "").
        Private Shared Function WithDefaults(fields As List(Of FieldDef),
                values As IDictionary(Of String, String)) _
                As Dictionary(Of String, String)
            Dim d As New Dictionary(Of String, String)(
                StringComparer.OrdinalIgnoreCase)
            For Each kv In values
                d(kv.Key) = kv.Value
            Next
            For Each f In fields
                If Not f.IsCalculated AndAlso
                   Not d.ContainsKey(f.Name) AndAlso
                   If(f.DefaultValue, "") <> "" Then
                    d(f.Name) = f.DefaultValue
                End If
            Next
            Return d
        End Function

        Public Function InsertRecord(fileId As Integer,
                values As IDictionary(Of String, String)) As Integer
            Dim file = GetFile(fileId)
            If file Is Nothing Then
                Throw New InvalidOperationException("No such file.")
            End If
            Dim fields = ListFields(fileId)
            Dim vals = WithDefaults(fields, values)
            Dim err = Logic.ValidateRecord(fields, vals)
            If err <> "" Then Throw New InvalidOperationException(err)

            Dim stored As New List(Of FieldDef)
            For Each f In fields
                If Not f.IsCalculated Then stored.Add(f)
            Next
            If stored.Count = 0 Then
                Exec("INSERT INTO " & Q(file.TableName) &
                     " DEFAULT VALUES;")
            Else
                Dim cols As New List(Of String)
                Dim pars As New List(Of String)
                Dim params As New Dictionary(Of String, Object)
                For i = 0 To stored.Count - 1
                    Dim f = stored(i)
                    cols.Add(Q(f.Name))
                    pars.Add("@p" & i)
                    Dim raw As String = Nothing
                    If Not vals.TryGetValue(f.Name, raw) Then raw = ""
                    params("p" & i) = ToDbValue(f, raw)
                Next
                Exec("INSERT INTO " & Q(file.TableName) & "(" &
                     String.Join(", ", cols.ToArray()) & ") VALUES(" &
                     String.Join(", ", pars.ToArray()) & ");", params)
            End If
            Return CInt(Scalar("SELECT MAX(id) FROM " &
                               Q(file.TableName) & ";"))
        End Function

        Public Sub UpdateRecord(fileId As Integer, recordId As Integer,
                values As IDictionary(Of String, String))
            Dim file = GetFile(fileId)
            If file Is Nothing Then
                Throw New InvalidOperationException("No such file.")
            End If
            Dim fields = ListFields(fileId)
            Dim err = Logic.ValidateRecord(fields, values)
            If err <> "" Then Throw New InvalidOperationException(err)
            Dim sets As New List(Of String)
            Dim params As New Dictionary(Of String, Object)
            Dim i = 0
            For Each f In fields
                If f.IsCalculated Then Continue For
                Dim raw As String = Nothing
                If Not values.TryGetValue(f.Name, raw) Then Continue For
                sets.Add(Q(f.Name) & "=@p" & i)
                params("p" & i) = ToDbValue(f, raw)
                i += 1
            Next
            If sets.Count = 0 Then Return
            params("id") = recordId
            Exec("UPDATE " & Q(file.TableName) & " SET " &
                 String.Join(", ", sets.ToArray()) &
                 " WHERE id=@id;", params)
        End Sub

        Public Sub DeleteRecord(fileId As Integer, recordId As Integer)
            Dim file = GetFile(fileId)
            If file Is Nothing Then Return
            Exec("DELETE FROM " & Q(file.TableName) &
                 " WHERE id=@id;", P("id", recordId))
        End Sub

        Public Function CountRecords(fileId As Integer) As Integer
            Dim file = GetFile(fileId)
            If file Is Nothing Then Return 0
            Return CInt(Scalar("SELECT COUNT(*) FROM " &
                               Q(file.TableName) & ";"))
        End Function

        ' All records with calculated fields computed on read.
        ' sortField may be any field, calculated included; empty
        ' sorts by id.
        Public Function ListRecords(fileId As Integer,
                Optional sortField As String = "",
                Optional desc As Boolean = False) As List(Of RecordData)
            Dim list As New List(Of RecordData)
            Dim file = GetFile(fileId)
            If file Is Nothing Then Return list
            Dim fields = ListFields(fileId)
            Dim cols As New List(Of String) From {"id"}
            For Each f In fields
                If Not f.IsCalculated Then cols.Add(Q(f.Name))
            Next
            Dim t = Query("SELECT " & String.Join(", ", cols.ToArray()) &
                          " FROM " & Q(file.TableName) &
                          " ORDER BY id;")
            For Each row As DataRow In t.Rows
                Dim rec As New RecordData()
                rec.Values("id") = CellInt(row, "id").ToString(
                    CultureInfo.InvariantCulture)
                For Each f In fields
                    If f.IsCalculated Then
                        rec.Values(f.Name) = ""
                    Else
                        Dim v As Object = DBNull.Value
                        If row.Table.Columns.Contains(f.Name) Then
                            v = row(f.Name)
                        End If
                        rec.Values(f.Name) = FromDbValue(f, v)
                    End If
                Next
                Logic.ComputeCalculated(fields, rec)
                list.Add(rec)
            Next
            If sortField <> "" Then
                For Each f In fields
                    If f.Name.Equals(sortField,
                            StringComparison.OrdinalIgnoreCase) Then
                        Logic.SortRecords(list, f, desc)
                        Exit For
                    End If
                Next
            End If
            Return list
        End Function

        Public Function GetRecord(fileId As Integer,
                                  recordId As Integer) As RecordData
            For Each rec In ListRecords(fileId)
                If rec.Id = recordId Then Return rec
            Next
            Return Nothing
        End Function

        ' ---- search by example -----------------------------------------

        Public Function Search(fileId As Integer,
                criteria As IList(Of Criterion)) As List(Of RecordData)
            Dim fields = ListFields(fileId)
            For Each crit In criteria
                If If(crit.Value, "").Trim() = "" Then Continue For
                Dim known = False
                For Each f In fields
                    If f.Name.Equals(crit.FieldName,
                            StringComparison.OrdinalIgnoreCase) Then
                        known = True
                    End If
                Next
                If Not known Then
                    Throw New InvalidOperationException(
                        "Search field not in this file: " &
                        crit.FieldName)
                End If
            Next
            Dim result As New List(Of RecordData)
            For Each rec In ListRecords(fileId)
                If Logic.MatchesCriteria(fields, rec, criteria) Then
                    result.Add(rec)
                End If
            Next
            Return result
        End Function

        ' ---- saved searches / reports -----------------------------------

        Public Function ListSearches(fileId As Integer) _
                As List(Of SavedSearch)
            Dim list As New List(Of SavedSearch)
            Dim t = Query("SELECT id, file_id, name, criteria FROM " &
                          "_searches WHERE file_id=@fid " &
                          "ORDER BY name COLLATE NOCASE;",
                          P("fid", fileId))
            For Each row As DataRow In t.Rows
                list.Add(New SavedSearch With {
                    .Id = CellInt(row, "id"),
                    .FileId = CellInt(row, "file_id"),
                    .Name = CellStr(row, "name"),
                    .Criteria = CellStr(row, "criteria")})
            Next
            Return list
        End Function

        ' Save (insert or replace by name) a search; returns its id.
        Public Function SaveSearch(fileId As Integer, name As String,
                                   criteriaText As String) As Integer
            Dim clean = If(name, "").Trim()
            If clean = "" Then
                Throw New InvalidOperationException(
                    "Give the search a name first.")
            End If
            For Each s In ListSearches(fileId)
                If s.Name.Equals(clean,
                        StringComparison.OrdinalIgnoreCase) Then
                    Exec("UPDATE _searches SET criteria=@c " &
                         "WHERE id=@id;",
                         P("c", If(criteriaText, ""), "id", s.Id))
                    Return s.Id
                End If
            Next
            Exec("INSERT INTO _searches(file_id, name, criteria) " &
                 "VALUES(@fid, @name, @c);",
                 P("fid", fileId, "name", clean,
                   "c", If(criteriaText, "")))
            For Each s In ListSearches(fileId)
                If s.Name.Equals(clean,
                        StringComparison.OrdinalIgnoreCase) Then
                    Return s.Id
                End If
            Next
            Return 0
        End Function

        Public Sub DeleteSearch(searchId As Integer)
            Exec("DELETE FROM _searches WHERE id=@id;",
                 P("id", searchId))
        End Sub

        Public Function ListReports(fileId As Integer) _
                As List(Of SavedReport)
            Dim list As New List(Of SavedReport)
            Dim t = Query("SELECT id, file_id, name, definition FROM " &
                          "_reports WHERE file_id=@fid " &
                          "ORDER BY name COLLATE NOCASE;",
                          P("fid", fileId))
            For Each row As DataRow In t.Rows
                list.Add(New SavedReport With {
                    .Id = CellInt(row, "id"),
                    .FileId = CellInt(row, "file_id"),
                    .Name = CellStr(row, "name"),
                    .Definition = CellStr(row, "definition")})
            Next
            Return list
        End Function

        Public Function SaveReport(fileId As Integer, name As String,
                                   definition As String) As Integer
            Dim clean = If(name, "").Trim()
            If clean = "" Then
                Throw New InvalidOperationException(
                    "Give the report a name first.")
            End If
            For Each r In ListReports(fileId)
                If r.Name.Equals(clean,
                        StringComparison.OrdinalIgnoreCase) Then
                    Exec("UPDATE _reports SET definition=@d " &
                         "WHERE id=@id;",
                         P("d", If(definition, ""), "id", r.Id))
                    Return r.Id
                End If
            Next
            Exec("INSERT INTO _reports(file_id, name, definition) " &
                 "VALUES(@fid, @name, @d);",
                 P("fid", fileId, "name", clean,
                   "d", If(definition, "")))
            For Each r In ListReports(fileId)
                If r.Name.Equals(clean,
                        StringComparison.OrdinalIgnoreCase) Then
                    Return r.Id
                End If
            Next
            Return 0
        End Function

        Public Sub DeleteReport(reportId As Integer)
            Exec("DELETE FROM _reports WHERE id=@id;",
                 P("id", reportId))
        End Sub

        ' ---- reports ------------------------------------------------------

        ' Build a report over all records, or over a supplied set
        ' (for example the current search results).
        Public Function BuildReport(fileId As Integer, def As ReportDef,
                Optional records As IList(Of RecordData) = Nothing) _
                As ReportResult
            Dim recs As IList(Of RecordData) =
                If(records, ListRecords(fileId))
            Return Logic.BuildReport(def, ListFields(fileId), recs)
        End Function

        ' ---- CSV import / export -------------------------------------------

        Public Class ImportResult
            Public Property Imported As Integer = 0
            Public Property Skipped As Integer = 0
            Public Property Errors As New List(Of String)
        End Class

        ' Header row = field names; calculated fields included.
        Public Function ExportCsv(fileId As Integer) As String
            Dim fields = ListFields(fileId)
            Dim rows As New List(Of List(Of String))
            Dim header As New List(Of String)
            For Each f In fields
                header.Add(f.Name)
            Next
            rows.Add(header)
            For Each rec In ListRecords(fileId)
                Dim row As New List(Of String)
                For Each f In fields
                    ' Raw values (full money precision) so an
                    ' export/import round-trip loses nothing;
                    ' yesno goes out as Yes/No for readability.
                    If f.Type = "yesno" Then
                        row.Add(Logic.FormatValue(f,
                                                  rec.GetValue(f.Name)))
                    Else
                        row.Add(rec.GetValue(f.Name))
                    End If
                Next
                rows.Add(row)
            Next
            Return Logic.WriteCsv(rows)
        End Function

        ' Import maps columns by header name (case-insensitive).
        ' Calculated and unknown columns are ignored. Rows that fail
        ' validation are skipped and counted, with the reason kept.
        Public Function ImportCsv(fileId As Integer,
                                  csvText As String) As ImportResult
            Dim result As New ImportResult()
            Dim fields = ListFields(fileId)
            Dim rows = Logic.ParseCsv(csvText)
            If rows.Count = 0 Then Return result
            Dim header = rows(0)
            Dim colField As New List(Of FieldDef)
            For Each h In header
                Dim found As FieldDef = Nothing
                For Each f In fields
                    If Not f.IsCalculated AndAlso f.Name.Equals(
                            h.Trim(),
                            StringComparison.OrdinalIgnoreCase) Then
                        found = f
                    End If
                Next
                colField.Add(found)
            Next
            For r = 1 To rows.Count - 1
                Dim row = rows(r)
                Dim allBlank = True
                For Each c In row
                    If c.Trim() <> "" Then allBlank = False
                Next
                If allBlank Then Continue For
                Dim values As New Dictionary(Of String, String)(
                    StringComparer.OrdinalIgnoreCase)
                For c = 0 To Math.Min(row.Count, colField.Count) - 1
                    If colField(c) IsNot Nothing Then
                        values(colField(c).Name) = row(c)
                    End If
                Next
                Try
                    InsertRecord(fileId, values)
                    result.Imported += 1
                Catch ex As InvalidOperationException
                    result.Skipped += 1
                    If result.Errors.Count < 20 Then
                        result.Errors.Add("Row " & (r + 1) & ": " &
                                          ex.Message)
                    End If
                End Try
            Next
            Return result
        End Function

        ' ---- backup ---------------------------------------------------------

        ' Dated copy beside the database (or at destPath). Returns
        ' the backup path.
        Public Function Backup(Optional destPath As String = "") As String
            OpenDb()
            Dim dest = destPath
            If dest = "" Then
                Dim dir = Path.GetDirectoryName(
                    Path.GetFullPath(DbPath))
                dest = Path.Combine(dir,
                    "infofile-backup-" &
                    DateTime.Now.ToString("yyyyMMdd-HHmmss",
                        CultureInfo.InvariantCulture) & ".db")
            End If
            File.Copy(DbPath, dest, True)
            Return dest
        End Function

        ' ---- templates ----------------------------------------------------

        ' Create a new file from a ready-made template: designed
        ' form, the two fictional sample records, and its saved
        ' reports. fileName defaults to the template name.
        Public Function CreateFileFromTemplate(templateName As String,
                Optional fileName As String = "") As Integer
            Dim t = Templates.Find(templateName)
            If t Is Nothing Then
                Throw New InvalidOperationException(
                    "No such template: " & templateName)
            End If
            Dim name = If(fileName.Trim() = "", t.Name, fileName.Trim())
            Dim fileId = CreateFile(name)
            For Each f In t.Fields
                Dim c = f.Clone()
                c.Id = 0
                AddField(fileId, c)
            Next
            For Each sample In t.Samples
                InsertRecord(fileId, sample)
            Next
            For Each rep In t.Reports
                SaveReport(fileId, rep.Key, rep.Value.Serialize())
            Next
            Return fileId
        End Function

        ' ---- demo database --------------------------------------------------
        ' Fictional Inventory + Contacts, one saved search, one saved
        ' report. Only ever seeded into a demo database; a real
        ' database starts clean with no files.

        Public Sub SeedDemo()
            If ListFiles().Count > 0 Then
                Throw New InvalidOperationException(
                    "Demo data can only be seeded into an empty " &
                    "database.")
            End If

            Dim inv = CreateFile("Inventory")
            AddField(inv, New FieldDef With {.Name = "Item",
                .Label = "Item", .Type = "text", .PosX = 0, .PosY = 0,
                .Width = 34, .Required = True, .Indexed = True})
            AddField(inv, New FieldDef With {.Name = "Category",
                .Label = "Category", .Type = "text", .PosX = 0,
                .PosY = 1, .Width = 20,
                .Validation = "list:Hardware|Software|Supplies|Services",
                .Indexed = True})
            AddField(inv, New FieldDef With {.Name = "Qty",
                .Label = "Qty on hand", .Type = "number", .PosX = 0,
                .PosY = 2, .Width = 10,
                .Validation = "range:0:"})
            AddField(inv, New FieldDef With {.Name = "Price",
                .Label = "Price each", .Type = "money", .PosX = 16,
                .PosY = 2, .Width = 12,
                .Validation = "range:0:"})
            AddField(inv, New FieldDef With {.Name = "Value",
                .Label = "Value", .Type = "money", .PosX = 32,
                .PosY = 2, .Width = 14, .Formula = "=Qty*Price"})
            AddField(inv, New FieldDef With {.Name = "Reorder",
                .Label = "Reorder at", .Type = "number", .PosX = 0,
                .PosY = 3, .Width = 10,
                .Validation = "range:0:"})
            AddField(inv, New FieldDef With {.Name = "Notes",
                .Label = "Notes", .Type = "memo", .PosX = 0, .PosY = 4,
                .Width = 48})

            ' Item, Category, Qty, Price, Reorder, Notes
            ' (Wireless Mouse is below its reorder point on purpose.)
            Dim invRows As String()() = {
                New String() {"USB Cable 6ft", "Hardware", "40",
                              "4.50", "10", "Braided, USB-A to USB-C."},
                New String() {"Wireless Mouse", "Hardware", "3",
                              "18.99", "5", "Order more soon."},
                New String() {"Laptop Stand", "Hardware", "12",
                              "32.00", "4", ""},
                New String() {"Office Paper Case", "Supplies", "25",
                              "28.75", "6", "10 reams per case."},
                New String() {"Ink Cartridge Black", "Supplies", "9",
                              "21.49", "4", ""},
                New String() {"Antivirus License", "Software", "15",
                              "39.99", "5", "One year, one PC."},
                New String() {"Backup Drive 1TB", "Hardware", "7",
                              "59.95", "3", "USB 3 portable."},
                New String() {"Cleaning Kit", "Supplies", "20",
                              "8.25", "8", "Screen spray + cloth."}}
            For Each r In invRows
                InsertRecord(inv, New Dictionary(Of String, String) From {
                    {"Item", r(0)}, {"Category", r(1)}, {"Qty", r(2)},
                    {"Price", r(3)}, {"Reorder", r(4)},
                    {"Notes", r(5)}})
            Next

            SaveSearch(inv, "Low stock (Qty 3 or less)", "Qty<=3")
            Dim rep As New ReportDef With {
                .Title = "Inventory by Category",
                .GroupField = "Category",
                .SortField = "Item"}
            rep.Fields.AddRange(New String() {"Item", "Category",
                "Qty", "Price", "Value"})
            rep.Totals.Add("Value")
            SaveReport(inv, "Inventory by Category", rep.Serialize())

            Dim con = CreateFile("Contacts")
            AddField(con, New FieldDef With {.Name = "Name",
                .Label = "Name", .Type = "text", .PosX = 0, .PosY = 0,
                .Width = 34, .Required = True, .Indexed = True})
            AddField(con, New FieldDef With {.Name = "Phone",
                .Label = "Phone", .Type = "text", .PosX = 0, .PosY = 1,
                .Width = 20})
            AddField(con, New FieldDef With {.Name = "Email",
                .Label = "Email", .Type = "text", .PosX = 24, .PosY = 1,
                .Width = 32})
            AddField(con, New FieldDef With {.Name = "City",
                .Label = "City", .Type = "text", .PosX = 0, .PosY = 2,
                .Width = 24})
            AddField(con, New FieldDef With {.Name = "Customer",
                .Label = "Customer?", .Type = "yesno", .PosX = 28,
                .PosY = 2, .Width = 10})
            AddField(con, New FieldDef With {.Name = "Since",
                .Label = "Customer since", .Type = "date", .PosX = 0,
                .PosY = 3, .Width = 14})
            AddField(con, New FieldDef With {.Name = "Notes",
                .Label = "Notes", .Type = "memo", .PosX = 0, .PosY = 4,
                .Width = 48})

            ' Name, Phone, Email, City, Customer, Since, Notes
            ' (All people fictional.)
            Dim conRows As String()() = {
                New String() {"Ada Example", "555-0101",
                    "ada@example.com", "Springfield", "1",
                    "2021-03-15", "Prefers email."},
                New String() {"Ben Sample", "555-0102",
                    "ben@example.com", "Shelbyville", "1",
                    "2022-07-01", ""},
                New String() {"Cara Demo", "555-0103",
                    "cara@example.com", "Springfield", "0", "",
                    "Asked about a laptop."},
                New String() {"Dan Fictional", "555-0104",
                    "dan@example.com", "Capital City", "1",
                    "2020-11-20", "Small office, 4 PCs."},
                New String() {"Erin Placeholder", "555-0105",
                    "erin@example.com", "Shelbyville", "0", "", ""},
                New String() {"Frank Testcase", "555-0106",
                    "frank@example.com", "Springfield", "1",
                    "2024-01-09", "New customer."}}
            For Each r In conRows
                InsertRecord(con, New Dictionary(Of String, String) From {
                    {"Name", r(0)}, {"Phone", r(1)}, {"Email", r(2)},
                    {"City", r(3)}, {"Customer", r(4)},
                    {"Since", r(5)}, {"Notes", r(6)}})
            Next
        End Sub

    End Class

End Namespace
