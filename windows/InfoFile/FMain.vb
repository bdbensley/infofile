' InfoFile — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under MIT and Apache-2.0; see LICENSE-MIT and
' LICENSE-APACHE.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Namespace InfoFile

    ' Main window. The shell (menus, file list, tabs and every fixed
    ' control) is designer-built in FMain.Designer.vb; the record
    ' card, search card and design preview are rendered here because
    ' their fields come from the database design.
    '
    ' Card layout: field pos_x is in character units, pos_y in rows.
    ' Each field shows its label above its input; memo fields are
    ' two rows tall; calculated fields are read-only and shaded.
    Public Class FMain

        Private Const CharWidth As Integer = 8
        Private Const RowHeight As Integer = 46

        Private _db As Db
        Private _files As New List(Of FileDef)
        Private _fileId As Integer = 0
        Private _fields As New List(Of FieldDef)
        Private _records As New List(Of RecordData)
        Private _index As Integer = -1
        Private _isNew As Boolean = False
        Private _foundSetActive As Boolean = False
        Private _loading As Boolean = False

        Private _cardInputs As New Dictionary(Of String, Control)(
            StringComparer.OrdinalIgnoreCase)
        Private _searchInputs As New Dictionary(Of String, Control)(
            StringComparer.OrdinalIgnoreCase)
        Private _searchOps As New Dictionary(Of String, ComboBox)(
            StringComparer.OrdinalIgnoreCase)
        Private _sortFieldNames As New List(Of String)
        Private _designFieldId As Integer = 0
        Private _savedSearches As New List(Of SavedSearch)
        Private _savedReports As New List(Of SavedReport)
        Private _reportFieldNames As New List(Of String)
        Private _totalFieldNames As New List(Of String)
        Private _groupFieldNames As New List(Of String)
        Private _repSortFieldNames As New List(Of String)
        Private _printLines As New List(Of String)
        Private _printIndex As Integer = 0

        Public Sub New(args As String())
            InitializeComponent()
            For Each t In Logic.FieldTypes
                cmbFldType.Items.Add(t)
            Next
            cmbFldType.SelectedIndex = 0

            Dim path = Program.DefaultDbPath()
            If args IsNot Nothing AndAlso args.Length >= 1 AndAlso
               Not args(0).StartsWith("--") Then
                path = args(0)
            End If
            Try
                _db = New Db(path, AddressOf Provider.CreateConnection)
            Catch ex As Exception
                MessageBox.Show("Could not open database " & path &
                                ":" & vbCrLf & ex.Message, "InfoFile",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
                _db = New Db(Program.DefaultDbPath(),
                             AddressOf Provider.CreateConnection)
            End Try
            RefreshFiles(0)
            If _files.Count = 0 Then
                lblStatus.Text = "Database: " & _db.DbPath &
                    "  |  No files yet - create one, start from a " &
                    "template, or open infofile-demo.db " &
                    "(File > Open another database)."
                MessageBox.Show(
                    "Welcome to InfoFile!" & vbCrLf & vbCrLf &
                    "This database is empty. You can:" & vbCrLf &
                    "  - click ""New file from template..."" for a " &
                    "ready-made form (appliances, inventory, " &
                    "contacts and more)," & vbCrLf &
                    "  - click ""New file..."" and design your own " &
                    "form on the Design Form tab, or" & vbCrLf &
                    "  - open the included infofile-demo.db with " &
                    "File > Open another database to explore.",
                    "InfoFile", MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            End If
        End Sub

        ' ---- small helpers -------------------------------------------

        Private Sub ShowError(message As String)
            MessageBox.Show(message, "InfoFile", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Sub

        Private Function Confirm(message As String) As Boolean
            Return MessageBox.Show(message, "InfoFile",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) = DialogResult.Yes
        End Function

        Private Function CurrentFile() As FileDef
            For Each f In _files
                If f.Id = _fileId Then Return f
            Next
            Return Nothing
        End Function

        Private Sub UpdateStatus()
            Dim f = CurrentFile()
            Dim s = "Database: " & _db.DbPath
            If f IsNot Nothing Then
                s &= "  |  File: " & f.Name & "  |  " &
                     _records.Count & " record(s)" &
                     If(_foundSetActive, " (found set)", "")
            End If
            lblStatus.Text = s
        End Sub

        ' ---- files -----------------------------------------------------

        Private Sub RefreshFiles(selectId As Integer)
            _loading = True
            _files = _db.ListFiles()
            lstFiles.Items.Clear()
            Dim sel = -1
            For i = 0 To _files.Count - 1
                lstFiles.Items.Add(_files(i).Name)
                If _files(i).Id = selectId Then sel = i
            Next
            If sel < 0 AndAlso _files.Count > 0 Then sel = 0
            lstFiles.SelectedIndex = sel
            _loading = False
            If sel >= 0 Then
                LoadFile(_files(sel).Id)
            Else
                _fileId = 0
                _fields = New List(Of FieldDef)
                _records = New List(Of RecordData)
                _index = -1
                RenderAll()
            End If
            UpdateStatus()
        End Sub

        Private Sub lstFiles_SelectedIndexChanged(sender As Object,
                e As EventArgs) Handles lstFiles.SelectedIndexChanged
            If _loading OrElse lstFiles.SelectedIndex < 0 Then Return
            LoadFile(_files(lstFiles.SelectedIndex).Id)
        End Sub

        Private Sub LoadFile(fileId As Integer)
            _fileId = fileId
            _fields = _db.ListFields(fileId)
            _foundSetActive = False
            _isNew = False
            RefreshSortPicker()
            ReloadAllRecords()
            RefreshFieldList(0)
            RenderSearchCard()
            RefreshSavedSearches()
            RefreshReportControls()
            RefreshSavedReports()
            txtReportPreview.Text = ""
            lblSearchCount.Text = ""
            UpdateStatus()
        End Sub

        Private Sub RenderAll()
            RenderCard()
            RefreshBrowse()
            UpdateNav()
            RenderPreview()
            RenderSearchCard()
        End Sub

        Private Sub btnNewFile_Click(sender As Object, e As EventArgs) _
                Handles btnNewFile.Click
            Dim name = PromptDialog.Ask(Me, "New file",
                "Name for the new file (for example Inventory):", "")
            If name Is Nothing OrElse name.Trim() = "" Then Return
            Try
                Dim id = _db.CreateFile(name.Trim())
                RefreshFiles(id)
                tabMain.SelectedTab = tabDesign
                MessageBox.Show(
                    "File created. Add fields on the Design Form tab " &
                    "(Add field, fill in the properties, Save field), " &
                    "or use Auto-layout after adding a few.",
                    "InfoFile", MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub btnDeleteFile_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteFile.Click
            Dim f = CurrentFile()
            If f Is Nothing Then Return
            If Not Confirm("Delete the file """ & f.Name &
                           """ and all its records? This cannot be " &
                           "undone (back up first if unsure).") Then
                Return
            End If
            _db.DeleteFile(f.Id)
            RefreshFiles(0)
        End Sub

        Private Sub NewFromTemplate()
            Using picker As New TemplatePicker()
                If picker.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    Dim id = _db.CreateFileFromTemplate(
                        picker.TemplateName, picker.FileName)
                    RefreshFiles(id)
                    tabMain.SelectedTab = tabRecords
                    lblStatus.Text = "Created """ & picker.FileName &
                        """ from the " & picker.TemplateName &
                        " template. The two sample records are " &
                        "fictional - delete them when ready."
                Catch ex As InvalidOperationException
                    ShowError(ex.Message)
                End Try
            End Using
        End Sub

        Private Sub btnFromTemplate_Click(sender As Object,
                e As EventArgs) Handles btnFromTemplate.Click
            NewFromTemplate()
        End Sub

        Private Sub mnuNewFromTemplate_Click(sender As Object,
                e As EventArgs) Handles mnuNewFromTemplate.Click
            NewFromTemplate()
        End Sub

        ' ---- card rendering ----------------------------------------------

        ' Render fields onto a panel. values/errors may be Nothing.
        ' forSearch adds a match-operator picker per field;
        ' previewOnly makes every input read-only.
        Private Function RenderFields(panel As Panel,
                fields As List(Of FieldDef),
                values As Dictionary(Of String, String),
                errors As Dictionary(Of String, String),
                forSearch As Boolean,
                previewOnly As Boolean) _
                As Dictionary(Of String, Control)
            panel.SuspendLayout()
            panel.Controls.Clear()
            Dim inputs As New Dictionary(Of String, Control)(
                StringComparer.OrdinalIgnoreCase)
            If fields.Count = 0 Then
                Dim hint As New Label With {
                    .Text = If(_fileId = 0,
                        "No file selected. Create a file or start " &
                        "from a template.",
                        "This file has no fields yet. Add some on " &
                        "the Design Form tab."),
                    .Location = New Point(12, 12),
                    .AutoSize = True}
                panel.Controls.Add(hint)
                panel.ResumeLayout()
                Return inputs
            End If
            For Each f In fields
                Dim x = 10 + Math.Max(0, f.PosX) * CharWidth
                Dim y = 8 + Math.Max(0, f.PosY) * RowHeight
                Dim w = Math.Max(48, f.Width * CharWidth)
                Dim labelText = f.DisplayLabel
                If f.Required AndAlso Not forSearch Then
                    labelText &= " *"
                End If
                If f.Type = "date" AndAlso Not f.IsCalculated Then
                    labelText &= " (yyyy-mm-dd)"
                End If
                If f.IsCalculated Then labelText &= " (calculated)"
                Dim lbl As New Label With {
                    .Text = labelText,
                    .Location = New Point(x, y),
                    .AutoSize = True}
                panel.Controls.Add(lbl)

                Dim inputY = y + 17
                Dim inputX = x
                Dim inputW = w
                If forSearch Then
                    Dim op As New ComboBox With {
                        .Location = New Point(x, inputY),
                        .Size = New Size(46, 24),
                        .DropDownStyle =
                            ComboBoxStyle.DropDownList}
                    op.Items.AddRange(New Object() {"=", "~", ">",
                        "<", ">=", "<=", "<>"})
                    op.SelectedItem = If(f.Type = "text" OrElse
                                         f.Type = "memo", "~", "=")
                    panel.Controls.Add(op)
                    _searchOps(f.Name) = op
                    inputX = x + 50
                    inputW = Math.Max(48, w - 50)
                End If

                Dim value = ""
                If values IsNot Nothing Then
                    Dim v As String = Nothing
                    If values.TryGetValue(f.Name, v) AndAlso
                       v IsNot Nothing Then value = v
                End If

                Dim input As Control
                If f.Type = "yesno" AndAlso Not forSearch AndAlso
                   Not f.IsCalculated Then
                    Dim chk As New CheckBox With {
                        .Text = "Yes",
                        .Location = New Point(inputX, inputY),
                        .Size = New Size(Math.Max(60, inputW), 24),
                        .Checked = Logic.ParseYesNo(value).GetValueOrDefault(False),
                        .Enabled = Not previewOnly}
                    input = chk
                Else
                    Dim txt As New TextBox With {
                        .Location = New Point(inputX, inputY),
                        .Size = New Size(inputW,
                            If(f.Type = "memo", RowHeight * 2 - 20, 24))}
                    If f.Type = "memo" Then
                        txt.Multiline = True
                        txt.ScrollBars = ScrollBars.Vertical
                    End If
                    If f.IsCalculated AndAlso Not forSearch Then
                        txt.ReadOnly = True
                        txt.BackColor = Color.LightYellow
                        txt.Text = Logic.FormatValue(f, value)
                        If errors IsNot Nothing AndAlso
                           errors.ContainsKey(f.Name) Then
                            txt.Text = ""
                            txt.BackColor = Color.MistyRose
                        End If
                    Else
                        txt.Text = value
                        txt.ReadOnly = previewOnly
                    End If
                    input = txt
                End If
                panel.Controls.Add(input)
                inputs(f.Name) = input
            Next
            panel.ResumeLayout()
            Return inputs
        End Function

        Private Sub RenderCard()
            Dim values As Dictionary(Of String, String) = Nothing
            Dim errors As Dictionary(Of String, String) = Nothing
            If _isNew Then
                values = New Dictionary(Of String, String)(
                    StringComparer.OrdinalIgnoreCase)
                For Each f In _fields
                    values(f.Name) = If(_newValues IsNot Nothing AndAlso
                        _newValues.ContainsKey(f.Name),
                        _newValues(f.Name), f.DefaultValue)
                Next
            ElseIf _index >= 0 AndAlso _index < _records.Count Then
                values = _records(_index).Values
                errors = _records(_index).Errors
            End If
            _cardInputs = RenderFields(pnlCard, _fields, values,
                                       errors, False, False)
            If errors IsNot Nothing AndAlso errors.Count > 0 Then
                Dim parts As New List(Of String)
                For Each kv In errors
                    parts.Add(kv.Key & ": " & kv.Value)
                Next
                lblCardError.Text = String.Join("  ", parts.ToArray())
            Else
                lblCardError.Text = ""
            End If
        End Sub

        Private _newValues As Dictionary(Of String, String) = Nothing

        Private Function CollectCardValues() _
                As Dictionary(Of String, String)
            Dim d As New Dictionary(Of String, String)(
                StringComparer.OrdinalIgnoreCase)
            For Each f In _fields
                If f.IsCalculated Then Continue For
                Dim c As Control = Nothing
                If Not _cardInputs.TryGetValue(f.Name, c) Then Continue For
                If TypeOf c Is CheckBox Then
                    d(f.Name) = If(DirectCast(c, CheckBox).Checked,
                                   "1", "0")
                Else
                    d(f.Name) = c.Text
                End If
            Next
            Return d
        End Function

        ' ---- records ------------------------------------------------------

        Private Sub ReloadAllRecords()
            _foundSetActive = False
            _records = _db.ListRecords(_fileId)
            ApplySort()
            _index = If(_records.Count > 0, 0, -1)
            _isNew = False
            _newValues = Nothing
            RenderCard()
            RefreshBrowse()
            UpdateNav()
            UpdateStatus()
        End Sub

        Private Sub RefreshSortPicker()
            _loading = True
            cmbSort.Items.Clear()
            _sortFieldNames.Clear()
            cmbSort.Items.Add("(record order)")
            _sortFieldNames.Add("")
            For Each f In _fields
                cmbSort.Items.Add(f.DisplayLabel)
                _sortFieldNames.Add(f.Name)
            Next
            cmbSort.SelectedIndex = 0
            _loading = False
        End Sub

        Private Sub ApplySort()
            Dim name = ""
            If cmbSort.SelectedIndex >= 0 AndAlso
               cmbSort.SelectedIndex < _sortFieldNames.Count Then
                name = _sortFieldNames(cmbSort.SelectedIndex)
            End If
            If name = "" Then
                _records.Sort(Function(a, b) a.Id.CompareTo(b.Id))
                Return
            End If
            For Each f In _fields
                If f.Name.Equals(name,
                        StringComparison.OrdinalIgnoreCase) Then
                    Logic.SortRecords(_records, f, chkSortDesc.Checked)
                    Return
                End If
            Next
        End Sub

        Private Sub cmbSort_SelectedIndexChanged(sender As Object,
                e As EventArgs) Handles cmbSort.SelectedIndexChanged
            If _loading Then Return
            Dim keepId = CurrentRecordId()
            ApplySort()
            _index = IndexOfRecord(keepId)
            RenderCard()
            RefreshBrowse()
            UpdateNav()
        End Sub

        Private Sub chkSortDesc_CheckedChanged(sender As Object,
                e As EventArgs) Handles chkSortDesc.CheckedChanged
            If _loading Then Return
            cmbSort_SelectedIndexChanged(sender, e)
        End Sub

        Private Function CurrentRecordId() As Integer
            If Not _isNew AndAlso _index >= 0 AndAlso
               _index < _records.Count Then
                Return _records(_index).Id
            End If
            Return 0
        End Function

        Private Function IndexOfRecord(id As Integer) As Integer
            For i = 0 To _records.Count - 1
                If _records(i).Id = id Then Return i
            Next
            Return If(_records.Count > 0, 0, -1)
        End Function

        Private Sub UpdateNav()
            If _isNew Then
                lblRecordPos.Text = "New record (not saved)"
            ElseIf _records.Count = 0 Then
                lblRecordPos.Text = "No records"
            Else
                lblRecordPos.Text = "Record " & (_index + 1) &
                                    " of " & _records.Count
            End If
            Dim has = _records.Count > 0
            btnFirst.Enabled = has
            btnPrev.Enabled = has
            btnNext.Enabled = has
            btnLast.Enabled = has
            btnDeleteRec.Enabled = has AndAlso Not _isNew
            btnDuplicate.Enabled = has AndAlso Not _isNew
            btnNewRec.Enabled = _fileId <> 0
            btnSaveRec.Enabled = _fileId <> 0
        End Sub

        Private Sub GoToRecord(index As Integer)
            If _records.Count = 0 Then Return
            _isNew = False
            _newValues = Nothing
            _index = Math.Max(0, Math.Min(index, _records.Count - 1))
            RenderCard()
            RefreshBrowseSelection()
            UpdateNav()
        End Sub

        Private Sub btnFirst_Click(sender As Object, e As EventArgs) _
                Handles btnFirst.Click
            GoToRecord(0)
        End Sub

        Private Sub btnPrev_Click(sender As Object, e As EventArgs) _
                Handles btnPrev.Click
            GoToRecord(_index - 1)
        End Sub

        Private Sub btnNext_Click(sender As Object, e As EventArgs) _
                Handles btnNext.Click
            GoToRecord(_index + 1)
        End Sub

        Private Sub btnLast_Click(sender As Object, e As EventArgs) _
                Handles btnLast.Click
            GoToRecord(_records.Count - 1)
        End Sub

        Private Sub btnNewRec_Click(sender As Object, e As EventArgs) _
                Handles btnNewRec.Click
            If _fileId = 0 Then Return
            _isNew = True
            _newValues = Nothing
            RenderCard()
            UpdateNav()
            FocusFirstCardInput()
        End Sub

        Private Sub btnDuplicate_Click(sender As Object, e As EventArgs) _
                Handles btnDuplicate.Click
            If _index < 0 OrElse _index >= _records.Count Then Return
            _newValues = New Dictionary(Of String, String)(
                StringComparer.OrdinalIgnoreCase)
            For Each f In _fields
                If Not f.IsCalculated Then
                    _newValues(f.Name) =
                        _records(_index).GetValue(f.Name)
                End If
            Next
            _isNew = True
            RenderCard()
            UpdateNav()
            FocusFirstCardInput()
        End Sub

        Private Sub FocusFirstCardInput()
            For Each f In _fields
                Dim c As Control = Nothing
                If _cardInputs.TryGetValue(f.Name, c) Then
                    c.Focus()
                    Return
                End If
            Next
        End Sub

        Private Sub btnSaveRec_Click(sender As Object, e As EventArgs) _
                Handles btnSaveRec.Click
            If _fileId = 0 Then Return
            Dim values = CollectCardValues()
            Try
                Dim id As Integer
                If _isNew Then
                    id = _db.InsertRecord(_fileId, values)
                ElseIf _index >= 0 AndAlso _index < _records.Count Then
                    id = _records(_index).Id
                    _db.UpdateRecord(_fileId, id, values)
                Else
                    Return
                End If
                Dim fresh = _db.GetRecord(_fileId, id)
                Dim at = IndexOfRecord(id)
                If at >= 0 AndAlso _records(at).Id = id Then
                    _records(at) = fresh
                Else
                    _records.Add(fresh)
                End If
                ApplySort()
                _isNew = False
                _newValues = Nothing
                _index = IndexOfRecord(id)
                RenderCard()
                RefreshBrowse()
                UpdateNav()
                UpdateStatus()
                lblCardError.Text = "Saved."
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub btnDeleteRec_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteRec.Click
            If _index < 0 OrElse _index >= _records.Count Then Return
            If Not Confirm("Delete this record?") Then Return
            _db.DeleteRecord(_fileId, _records(_index).Id)
            _records.RemoveAt(_index)
            If _index >= _records.Count Then
                _index = _records.Count - 1
            End If
            RenderCard()
            RefreshBrowse()
            UpdateNav()
            UpdateStatus()
        End Sub

        ' ---- browse grid ---------------------------------------------------

        Private Sub RefreshBrowse()
            _loading = True
            dgvBrowse.Columns.Clear()
            dgvBrowse.Rows.Clear()
            For Each f In _fields
                dgvBrowse.Columns.Add(f.Name, f.DisplayLabel)
            Next
            For Each rec In _records
                Dim cells As New List(Of Object)
                For Each f In _fields
                    cells.Add(Logic.FormatValue(f,
                                                rec.GetValue(f.Name)))
                Next
                Dim rowIndex = dgvBrowse.Rows.Add(cells.ToArray())
                dgvBrowse.Rows(rowIndex).Tag = rec.Id
            Next
            _loading = False
            RefreshBrowseSelection()
        End Sub

        Private Sub RefreshBrowseSelection()
            If _loading Then Return
            _loading = True
            dgvBrowse.ClearSelection()
            If _index >= 0 AndAlso _index < dgvBrowse.Rows.Count Then
                dgvBrowse.Rows(_index).Selected = True
                If dgvBrowse.Rows.Count > 0 Then
                    dgvBrowse.FirstDisplayedScrollingRowIndex =
                        Math.Max(0, _index)
                End If
            End If
            _loading = False
        End Sub

        Private Sub dgvBrowse_SelectionChanged(sender As Object,
                e As EventArgs) Handles dgvBrowse.SelectionChanged
            If _loading OrElse dgvBrowse.SelectedRows.Count = 0 Then
                Return
            End If
            Dim id = CInt(dgvBrowse.SelectedRows(0).Tag)
            Dim at = IndexOfRecord(id)
            If at >= 0 AndAlso at <> _index Then GoToRecord(at)
        End Sub

        Private Sub chkBrowse_CheckedChanged(sender As Object,
                e As EventArgs) Handles chkBrowse.CheckedChanged
            dgvBrowse.Visible = chkBrowse.Checked
            If chkBrowse.Checked Then
                pnlCard.Height = dgvBrowse.Top - pnlCard.Top - 8
            Else
                pnlCard.Height = tabRecords.ClientSize.Height -
                                 pnlCard.Top - 8
            End If
        End Sub

        ' ---- design form ---------------------------------------------------

        Private Sub RefreshFieldList(selectId As Integer)
            _loading = True
            lstFields.Items.Clear()
            Dim sel = -1
            For i = 0 To _fields.Count - 1
                Dim f = _fields(i)
                lstFields.Items.Add(f.DisplayLabel & "  (" & f.Name &
                    ", " & f.Type &
                    If(f.IsCalculated, ", calculated", "") & ")")
                If f.Id = selectId Then sel = i
            Next
            lstFields.SelectedIndex = sel
            _loading = False
            If sel >= 0 Then
                FillFieldEditor(_fields(sel))
            Else
                ClearFieldEditor()
            End If
            RenderPreview()
        End Sub

        Private Sub FillFieldEditor(f As FieldDef)
            _designFieldId = f.Id
            txtFldLabel.Text = f.Label
            txtFldName.Text = f.Name
            cmbFldType.SelectedItem = f.Type
            numFldX.Value = Math.Max(0, Math.Min(200, f.PosX))
            numFldY.Value = Math.Max(0, Math.Min(200, f.PosY))
            numFldWidth.Value = Math.Max(1, Math.Min(200, f.Width))
            chkFldRequired.Checked = f.Required
            chkFldIndexed.Checked = f.Indexed
            txtFldDefault.Text = f.DefaultValue
            txtFldValidation.Text = f.Validation
            txtFldFormula.Text = f.Formula
        End Sub

        Private Sub ClearFieldEditor()
            _designFieldId = 0
            txtFldLabel.Text = ""
            txtFldName.Text = ""
            cmbFldType.SelectedIndex = 0
            numFldX.Value = 0
            Dim maxY = -1
            For Each f In _fields
                If f.PosY > maxY Then maxY = f.PosY
            Next
            numFldY.Value = Math.Min(200, maxY + 1)
            numFldWidth.Value = 24
            chkFldRequired.Checked = False
            chkFldIndexed.Checked = False
            txtFldDefault.Text = ""
            txtFldValidation.Text = ""
            txtFldFormula.Text = ""
        End Sub

        Private Function EditorField() As FieldDef
            Dim seq = 0
            For Each f In _fields
                If f.Id = _designFieldId Then seq = f.Seq
            Next
            Return New FieldDef With {
                .Id = _designFieldId, .FileId = _fileId,
                .Name = txtFldName.Text.Trim(),
                .Label = txtFldLabel.Text.Trim(),
                .Type = CStr(cmbFldType.SelectedItem),
                .PosX = CInt(numFldX.Value),
                .PosY = CInt(numFldY.Value),
                .Width = CInt(numFldWidth.Value),
                .Required = chkFldRequired.Checked,
                .Indexed = chkFldIndexed.Checked,
                .DefaultValue = txtFldDefault.Text,
                .Validation = txtFldValidation.Text.Trim(),
                .Formula = txtFldFormula.Text.Trim(),
                .Seq = seq}
        End Function

        Private Sub RenderPreview()
            Dim preview As New List(Of FieldDef)
            Dim replaced = False
            For Each f In _fields
                If f.Id = _designFieldId AndAlso _designFieldId <> 0 Then
                    preview.Add(EditorField())
                    replaced = True
                Else
                    preview.Add(f)
                End If
            Next
            If Not replaced AndAlso txtFldName.Text.Trim() <> "" Then
                preview.Add(EditorField())
            End If
            RenderFields(pnlPreview, preview, Nothing, Nothing,
                         False, True)
        End Sub

        Private Sub FieldEditorChanged(sender As Object, e As EventArgs) _
                Handles txtFldLabel.TextChanged, txtFldName.TextChanged,
                        txtFldDefault.TextChanged,
                        txtFldValidation.TextChanged,
                        txtFldFormula.TextChanged,
                        cmbFldType.SelectedIndexChanged,
                        numFldX.ValueChanged, numFldY.ValueChanged,
                        numFldWidth.ValueChanged,
                        chkFldRequired.CheckedChanged,
                        chkFldIndexed.CheckedChanged
            If _loading Then Return
            RenderPreview()
        End Sub

        Private Sub lstFields_SelectedIndexChanged(sender As Object,
                e As EventArgs) Handles lstFields.SelectedIndexChanged
            If _loading OrElse lstFields.SelectedIndex < 0 Then Return
            FillFieldEditor(_fields(lstFields.SelectedIndex))
            RenderPreview()
        End Sub

        Private Sub btnAddField_Click(sender As Object, e As EventArgs) _
                Handles btnAddField.Click
            If _fileId = 0 Then
                ShowError("Create or select a file first.")
                Return
            End If
            _loading = True
            lstFields.SelectedIndex = -1
            _loading = False
            ClearFieldEditor()
            RenderPreview()
            txtFldLabel.Focus()
        End Sub

        Private Sub btnSaveField_Click(sender As Object, e As EventArgs) _
                Handles btnSaveField.Click
            If _fileId = 0 Then
                ShowError("Create or select a file first.")
                Return
            End If
            Dim f = EditorField()
            If f.Label = "" Then f.Label = f.Name
            Try
                Dim id As Integer
                If _designFieldId = 0 Then
                    id = _db.AddField(_fileId, f)
                Else
                    _db.UpdateField(f)
                    id = f.Id
                End If
                ReloadAfterDesignChange(id)
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub btnDeleteField_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteField.Click
            If _designFieldId = 0 Then
                ShowError("Select a field in the list first.")
                Return
            End If
            Dim f = EditorField()
            If Not Confirm("Delete the field """ & f.DisplayLabel &
                           """? Its values will no longer show.") Then
                Return
            End If
            _db.DeleteField(_designFieldId)
            ReloadAfterDesignChange(0)
        End Sub

        Private Sub btnAutoLayout_Click(sender As Object, e As EventArgs) _
                Handles btnAutoLayout.Click
            If _fields.Count = 0 Then Return
            Dim copies As New List(Of FieldDef)
            For Each f In _fields
                copies.Add(f.Clone())
            Next
            Logic.AutoLayout(copies)
            For Each c In copies
                _db.UpdateField(c)
            Next
            ReloadAfterDesignChange(_designFieldId)
        End Sub

        Private Sub ReloadAfterDesignChange(selectFieldId As Integer)
            Dim keepId = CurrentRecordId()
            _fields = _db.ListFields(_fileId)
            RefreshSortPicker()
            _records = _db.ListRecords(_fileId)
            _foundSetActive = False
            ApplySort()
            _index = IndexOfRecord(keepId)
            _isNew = False
            RenderCard()
            RefreshBrowse()
            UpdateNav()
            RefreshFieldList(selectFieldId)
            RenderSearchCard()
            RefreshReportControls()
            UpdateStatus()
        End Sub

        ' ---- search ----------------------------------------------------------

        Private Sub RenderSearchCard()
            _searchOps.Clear()
            _searchInputs = RenderFields(pnlSearchCard, _fields,
                                         Nothing, Nothing, True, False)
        End Sub

        Private Function CollectCriteria() As List(Of Criterion)
            Dim list As New List(Of Criterion)
            For Each f In _fields
                Dim c As Control = Nothing
                If Not _searchInputs.TryGetValue(f.Name, c) Then Continue For
                Dim value = c.Text.Trim()
                If value = "" Then Continue For
                Dim op = "="
                Dim combo As ComboBox = Nothing
                If _searchOps.TryGetValue(f.Name, combo) AndAlso
                   combo.SelectedItem IsNot Nothing Then
                    op = CStr(combo.SelectedItem)
                End If
                list.Add(New Criterion With {.FieldName = f.Name,
                                             .Op = op, .Value = value})
            Next
            Return list
        End Function

        Private Sub RunSearch()
            If _fileId = 0 Then Return
            Try
                Dim found = _db.Search(_fileId, CollectCriteria())
                _records = found
                _foundSetActive = True
                ApplySort()
                _index = If(_records.Count > 0, 0, -1)
                _isNew = False
                RenderCard()
                RefreshBrowse()
                UpdateNav()
                UpdateStatus()
                lblSearchCount.Text = "Found " & found.Count &
                    " record(s). The Records tab now shows this " &
                    "found set; Show all records brings back " &
                    "everything."
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub btnFind_Click(sender As Object, e As EventArgs) _
                Handles btnFind.Click
            RunSearch()
            tabMain.SelectedTab = tabRecords
        End Sub

        Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) _
                Handles btnClearSearch.Click
            RenderSearchCard()
            lblSearchCount.Text = ""
        End Sub

        Private Sub btnShowAll_Click(sender As Object, e As EventArgs) _
                Handles btnShowAll.Click
            ReloadAllRecords()
            lblSearchCount.Text = "Showing all " & _records.Count &
                                  " record(s)."
        End Sub

        Private Sub RefreshSavedSearches()
            _savedSearches = If(_fileId = 0, New List(Of SavedSearch),
                                _db.ListSearches(_fileId))
            lstSearches.Items.Clear()
            For Each s In _savedSearches
                lstSearches.Items.Add(s.Name)
            Next
        End Sub

        Private Sub btnSaveSearch_Click(sender As Object, e As EventArgs) _
                Handles btnSaveSearch.Click
            If _fileId = 0 Then Return
            Dim criteria = CollectCriteria()
            If criteria.Count = 0 Then
                ShowError("Type an example in at least one field " &
                          "before saving the search.")
                Return
            End If
            Dim name = txtSearchName.Text.Trim()
            If name = "" Then
                name = PromptDialog.Ask(Me, "Save search",
                                        "Name for this search:", "")
                If name Is Nothing OrElse name.Trim() = "" Then Return
                name = name.Trim()
            End If
            Try
                _db.SaveSearch(_fileId, name,
                               Logic.SerializeCriteria(criteria))
                txtSearchName.Text = name
                RefreshSavedSearches()
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub btnLoadSearch_Click(sender As Object, e As EventArgs) _
                Handles btnLoadSearch.Click
            If lstSearches.SelectedIndex < 0 Then
                ShowError("Select a saved search first.")
                Return
            End If
            Dim saved = _savedSearches(lstSearches.SelectedIndex)
            RenderSearchCard()
            For Each crit In Logic.ParseCriteria(saved.Criteria)
                Dim c As Control = Nothing
                If _searchInputs.TryGetValue(crit.FieldName, c) Then
                    c.Text = crit.Value
                    Dim combo As ComboBox = Nothing
                    If _searchOps.TryGetValue(crit.FieldName, combo) Then
                        combo.SelectedItem = crit.Op
                    End If
                End If
            Next
            txtSearchName.Text = saved.Name
            RunSearch()
        End Sub

        Private Sub btnDeleteSearch_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteSearch.Click
            If lstSearches.SelectedIndex < 0 Then Return
            Dim saved = _savedSearches(lstSearches.SelectedIndex)
            If Not Confirm("Delete saved search """ & saved.Name &
                           """?") Then Return
            _db.DeleteSearch(saved.Id)
            RefreshSavedSearches()
        End Sub

        ' ---- reports ----------------------------------------------------------

        Private Sub RefreshReportControls()
            clbReportFields.Items.Clear()
            _reportFieldNames.Clear()
            For Each f In _fields
                clbReportFields.Items.Add(f.DisplayLabel, True)
                _reportFieldNames.Add(f.Name)
            Next
            cmbGroup.Items.Clear()
            _groupFieldNames.Clear()
            cmbGroup.Items.Add("(no grouping)")
            _groupFieldNames.Add("")
            cmbRepSort.Items.Clear()
            _repSortFieldNames.Clear()
            cmbRepSort.Items.Add("(record order)")
            _repSortFieldNames.Add("")
            For Each f In _fields
                cmbGroup.Items.Add(f.DisplayLabel)
                _groupFieldNames.Add(f.Name)
                cmbRepSort.Items.Add(f.DisplayLabel)
                _repSortFieldNames.Add(f.Name)
            Next
            cmbGroup.SelectedIndex = 0
            cmbRepSort.SelectedIndex = 0
            clbTotals.Items.Clear()
            _totalFieldNames.Clear()
            For Each f In _fields
                If Logic.IsNumericType(f.Type) Then
                    clbTotals.Items.Add(f.DisplayLabel, False)
                    _totalFieldNames.Add(f.Name)
                End If
            Next
            Dim file = CurrentFile()
            txtRepTitle.Text = If(file Is Nothing, "", file.Name)
            chkRepDesc.Checked = False
            chkRepFoundOnly.Checked = False
        End Sub

        Private Function ReportDefFromUi() As ReportDef
            Dim def As New ReportDef With {
                .Title = txtRepTitle.Text.Trim(),
                .SortDesc = chkRepDesc.Checked}
            For i = 0 To clbReportFields.Items.Count - 1
                If clbReportFields.GetItemChecked(i) Then
                    def.Fields.Add(_reportFieldNames(i))
                End If
            Next
            If cmbGroup.SelectedIndex >= 0 Then
                def.GroupField = _groupFieldNames(cmbGroup.SelectedIndex)
            End If
            If cmbRepSort.SelectedIndex >= 0 Then
                def.SortField =
                    _repSortFieldNames(cmbRepSort.SelectedIndex)
            End If
            For i = 0 To clbTotals.Items.Count - 1
                If clbTotals.GetItemChecked(i) Then
                    def.Totals.Add(_totalFieldNames(i))
                End If
            Next
            Return def
        End Function

        Private Function BuildCurrentReport() As ReportResult
            Dim records As IList(Of RecordData) = Nothing
            If chkRepFoundOnly.Checked AndAlso _foundSetActive Then
                records = _records
            End If
            Return _db.BuildReport(_fileId, ReportDefFromUi(), records)
        End Function

        Private Sub btnPreview_Click(sender As Object, e As EventArgs) _
                Handles btnPreview.Click
            If _fileId = 0 Then Return
            txtReportPreview.Text = BuildCurrentReport().ToText()
        End Sub

        Private Sub MoveReportField(delta As Integer)
            Dim i = clbReportFields.SelectedIndex
            Dim j = i + delta
            If i < 0 OrElse j < 0 OrElse
               j >= clbReportFields.Items.Count Then Return
            Dim item = clbReportFields.Items(i)
            Dim checked = clbReportFields.GetItemChecked(i)
            Dim name = _reportFieldNames(i)
            clbReportFields.Items.RemoveAt(i)
            clbReportFields.Items.Insert(j, item)
            clbReportFields.SetItemChecked(j, checked)
            _reportFieldNames.RemoveAt(i)
            _reportFieldNames.Insert(j, name)
            clbReportFields.SelectedIndex = j
        End Sub

        Private Sub btnRepUp_Click(sender As Object, e As EventArgs) _
                Handles btnRepUp.Click
            MoveReportField(-1)
        End Sub

        Private Sub btnRepDown_Click(sender As Object, e As EventArgs) _
                Handles btnRepDown.Click
            MoveReportField(1)
        End Sub

        Private Sub btnPrint_Click(sender As Object, e As EventArgs) _
                Handles btnPrint.Click
            If _fileId = 0 Then Return
            Dim report = BuildCurrentReport()
            txtReportPreview.Text = report.ToText()
            _printLines = report.Lines
            _printIndex = 0
            Using doc As New PrintDocument()
                doc.DocumentName = If(txtRepTitle.Text.Trim() = "",
                                      "InfoFile report",
                                      txtRepTitle.Text.Trim())
                AddHandler doc.PrintPage, AddressOf PrintPageHandler
                Using dlg As New PrintDialog With {.Document = doc,
                        .UseEXDialog = True}
                    If dlg.ShowDialog(Me) = DialogResult.OK Then
                        doc.Print()
                    End If
                End Using
            End Using
        End Sub

        Private Sub PrintPageHandler(sender As Object,
                                     e As PrintPageEventArgs)
            Using font As New Font("Consolas", 9.5F)
                Dim lineHeight = font.GetHeight(e.Graphics) + 2
                Dim y = CSng(e.MarginBounds.Top)
                While _printIndex < _printLines.Count AndAlso
                      y + lineHeight <= e.MarginBounds.Bottom
                    e.Graphics.DrawString(_printLines(_printIndex),
                                          font, Brushes.Black,
                                          e.MarginBounds.Left, y)
                    y += lineHeight
                    _printIndex += 1
                End While
                e.HasMorePages = _printIndex < _printLines.Count
            End Using
        End Sub

        Private Sub btnExportReportCsv_Click(sender As Object,
                e As EventArgs) Handles btnExportReportCsv.Click
            If _fileId = 0 Then Return
            Using dlg As New SaveFileDialog With {
                    .Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    .FileName = "report.csv"}
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                File.WriteAllText(dlg.FileName,
                                  BuildCurrentReport().ToCsv(),
                                  New UTF8Encoding(True))
                lblStatus.Text = "Report CSV written: " & dlg.FileName
            End Using
        End Sub

        Private Sub RefreshSavedReports()
            _savedReports = If(_fileId = 0, New List(Of SavedReport),
                               _db.ListReports(_fileId))
            lstReports.Items.Clear()
            For Each r In _savedReports
                lstReports.Items.Add(r.Name)
            Next
        End Sub

        Private Sub btnSaveReport_Click(sender As Object, e As EventArgs) _
                Handles btnSaveReport.Click
            If _fileId = 0 Then Return
            Dim name = txtReportName.Text.Trim()
            If name = "" Then
                name = PromptDialog.Ask(Me, "Save report",
                                        "Name for this report:", "")
                If name Is Nothing OrElse name.Trim() = "" Then Return
                name = name.Trim()
            End If
            Try
                _db.SaveReport(_fileId, name,
                               ReportDefFromUi().Serialize())
                txtReportName.Text = name
                RefreshSavedReports()
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub btnLoadReport_Click(sender As Object, e As EventArgs) _
                Handles btnLoadReport.Click
            If lstReports.SelectedIndex < 0 Then
                ShowError("Select a saved report first.")
                Return
            End If
            Dim saved = _savedReports(lstReports.SelectedIndex)
            ApplyReportDef(ReportDef.Parse(saved.Definition))
            txtReportName.Text = saved.Name
            btnPreview_Click(sender, e)
        End Sub

        Private Sub ApplyReportDef(def As ReportDef)
            ' Checked fields first, in definition order; the rest
            ' follow unchecked.
            Dim orderedNames As New List(Of String)
            Dim orderedLabels As New List(Of String)
            Dim orderedChecked As New List(Of Boolean)
            For Each fieldName In def.Fields
                For Each f In _fields
                    If f.Name.Equals(fieldName,
                            StringComparison.OrdinalIgnoreCase) Then
                        orderedNames.Add(f.Name)
                        orderedLabels.Add(f.DisplayLabel)
                        orderedChecked.Add(True)
                    End If
                Next
            Next
            For Each f In _fields
                Dim already = False
                For Each n In orderedNames
                    If n.Equals(f.Name,
                            StringComparison.OrdinalIgnoreCase) Then
                        already = True
                    End If
                Next
                If Not already Then
                    orderedNames.Add(f.Name)
                    orderedLabels.Add(f.DisplayLabel)
                    orderedChecked.Add(False)
                End If
            Next
            clbReportFields.Items.Clear()
            _reportFieldNames.Clear()
            For i = 0 To orderedNames.Count - 1
                clbReportFields.Items.Add(orderedLabels(i),
                                          orderedChecked(i))
                _reportFieldNames.Add(orderedNames(i))
            Next
            cmbGroup.SelectedIndex = Math.Max(0,
                _groupFieldNames.FindIndex(
                    Function(n) n.Equals(def.GroupField,
                        StringComparison.OrdinalIgnoreCase)))
            cmbRepSort.SelectedIndex = Math.Max(0,
                _repSortFieldNames.FindIndex(
                    Function(n) n.Equals(def.SortField,
                        StringComparison.OrdinalIgnoreCase)))
            chkRepDesc.Checked = def.SortDesc
            For i = 0 To _totalFieldNames.Count - 1
                Dim check = False
                For Each t In def.Totals
                    If t.Equals(_totalFieldNames(i),
                            StringComparison.OrdinalIgnoreCase) Then
                        check = True
                    End If
                Next
                clbTotals.SetItemChecked(i, check)
            Next
            txtRepTitle.Text = def.Title
        End Sub

        Private Sub btnDeleteReport_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteReport.Click
            If lstReports.SelectedIndex < 0 Then Return
            Dim saved = _savedReports(lstReports.SelectedIndex)
            If Not Confirm("Delete saved report """ & saved.Name &
                           """?") Then Return
            _db.DeleteReport(saved.Id)
            RefreshSavedReports()
        End Sub

        ' ---- menus --------------------------------------------------------------

        Private Sub mnuOpenDb_Click(sender As Object, e As EventArgs) _
                Handles mnuOpenDb.Click
            Using dlg As New OpenFileDialog With {
                    .Filter = "InfoFile databases (*.db)|*.db|" &
                              "All files (*.*)|*.*",
                    .Title = "Open another database"}
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    _db = New Db(dlg.FileName,
                                 AddressOf Provider.CreateConnection)
                    RefreshFiles(0)
                Catch ex As Exception
                    ShowError("Could not open that database: " &
                              ex.Message)
                End Try
            End Using
        End Sub

        Private Sub mnuBackup_Click(sender As Object, e As EventArgs) _
                Handles mnuBackup.Click
            Try
                Dim path = _db.Backup()
                MessageBox.Show("Backup written:" & vbCrLf & path,
                                "InfoFile", MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            Catch ex As Exception
                ShowError("Backup failed: " & ex.Message)
            End Try
        End Sub

        Private Sub mnuImportCsv_Click(sender As Object, e As EventArgs) _
                Handles mnuImportCsv.Click
            If _fileId = 0 Then
                ShowError("Select a file first; imported rows go " &
                          "into the current file.")
                Return
            End If
            Using dlg As New OpenFileDialog With {
                    .Filter = "CSV files (*.csv)|*.csv|" &
                              "Text files (*.txt)|*.txt|" &
                              "All files (*.*)|*.*",
                    .Title = "Import CSV into " & CurrentFile().Name}
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim text = File.ReadAllText(dlg.FileName)
                Dim result = _db.ImportCsv(_fileId, text)
                ReloadAllRecords()
                Dim msg = "Imported " & result.Imported &
                          " record(s), skipped " & result.Skipped & "."
                If result.Errors.Count > 0 Then
                    msg &= vbCrLf & vbCrLf &
                           String.Join(vbCrLf, result.Errors.ToArray())
                End If
                MessageBox.Show(msg, "InfoFile Import",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            End Using
        End Sub

        Private Sub mnuExportCsv_Click(sender As Object, e As EventArgs) _
                Handles mnuExportCsv.Click
            If _fileId = 0 Then
                ShowError("Select a file first.")
                Return
            End If
            Using dlg As New SaveFileDialog With {
                    .Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    .FileName = CurrentFile().Name & ".csv"}
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                File.WriteAllText(dlg.FileName, _db.ExportCsv(_fileId),
                                  New UTF8Encoding(True))
                lblStatus.Text = "Exported: " & dlg.FileName
            End Using
        End Sub

        Private Sub mnuExit_Click(sender As Object, e As EventArgs) _
                Handles mnuExit.Click
            Close()
        End Sub

        Private Sub mnuAbout_Click(sender As Object, e As EventArgs) _
                Handles mnuAbout.Click
            MessageBox.Show(Logic.AboutText, "About InfoFile",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
        End Sub

    End Class

    ' Small one-line prompt (avoids the old InputBox).
    Public Class PromptDialog
        Inherits Form

        Private ReadOnly _txt As New TextBox()

        Private Sub New(title As String, prompt As String,
                        initial As String)
            Text = title
            FormBorderStyle = FormBorderStyle.FixedDialog
            StartPosition = FormStartPosition.CenterParent
            MinimizeBox = False
            MaximizeBox = False
            ClientSize = New Size(420, 130)
            Dim lbl As New Label With {.Text = prompt,
                .Location = New Point(12, 12),
                .Size = New Size(396, 36)}
            _txt.Location = New Point(12, 52)
            _txt.Size = New Size(396, 24)
            _txt.Text = initial
            Dim ok As New Button With {.Text = "OK",
                .Location = New Point(228, 88),
                .Size = New Size(84, 30),
                .DialogResult = DialogResult.OK}
            Dim cancel As New Button With {.Text = "Cancel",
                .Location = New Point(324, 88),
                .Size = New Size(84, 30),
                .DialogResult = DialogResult.Cancel}
            Controls.AddRange(New Control() {lbl, _txt, ok, cancel})
            AcceptButton = ok
            CancelButton = cancel
        End Sub

        Public Shared Function Ask(owner As IWin32Window, title As String,
                prompt As String, initial As String) As String
            Using dlg As New PromptDialog(title, prompt, initial)
                If dlg.ShowDialog(owner) = DialogResult.OK Then
                    Return dlg._txt.Text
                End If
            End Using
            Return Nothing
        End Function
    End Class

    ' "New file from template" picker: list, description, file name.
    Public Class TemplatePicker
        Inherits Form

        Private ReadOnly _lst As New ListBox()
        Private ReadOnly _desc As New Label()
        Private ReadOnly _name As New TextBox()
        Private ReadOnly _templates As List(Of TemplateDef)

        Public ReadOnly Property TemplateName As String
            Get
                If _lst.SelectedIndex < 0 Then Return ""
                Return _templates(_lst.SelectedIndex).Name
            End Get
        End Property

        Public ReadOnly Property FileName As String
            Get
                Return _name.Text.Trim()
            End Get
        End Property

        Public Sub New()
            _templates = Templates.All()
            Text = "New file from template"
            FormBorderStyle = FormBorderStyle.FixedDialog
            StartPosition = FormStartPosition.CenterParent
            MinimizeBox = False
            MaximizeBox = False
            ClientSize = New Size(560, 420)
            Dim lbl As New Label With {
                .Text = "Pick a ready-made form. It comes with two " &
                        "fictional sample records (delete them) and " &
                        "ready reports.",
                .Location = New Point(12, 10),
                .Size = New Size(536, 32)}
            _lst.Location = New Point(12, 48)
            _lst.Size = New Size(260, 290)
            For Each t In _templates
                _lst.Items.Add(t.Name)
            Next
            _desc.Location = New Point(284, 48)
            _desc.Size = New Size(264, 290)
            AddHandler _lst.SelectedIndexChanged,
                AddressOf OnSelectionChanged
            Dim lblName As New Label With {
                .Text = "Name for the new file:",
                .Location = New Point(12, 348),
                .AutoSize = True}
            _name.Location = New Point(160, 344)
            _name.Size = New Size(388, 24)
            Dim ok As New Button With {.Text = "Create file",
                .Location = New Point(356, 378),
                .Size = New Size(92, 30),
                .DialogResult = DialogResult.OK}
            Dim cancel As New Button With {.Text = "Cancel",
                .Location = New Point(456, 378),
                .Size = New Size(92, 30),
                .DialogResult = DialogResult.Cancel}
            Controls.AddRange(New Control() {lbl, _lst, _desc,
                                             lblName, _name, ok, cancel})
            AcceptButton = ok
            CancelButton = cancel
            If _lst.Items.Count > 0 Then _lst.SelectedIndex = 0
        End Sub

        Private Sub OnSelectionChanged(sender As Object, e As EventArgs)
            If _lst.SelectedIndex < 0 Then Return
            Dim t = _templates(_lst.SelectedIndex)
            _desc.Text = t.Description & vbCrLf & vbCrLf &
                t.Fields.Count & " fields, " & t.Reports.Count &
                " ready report(s)."
            _name.Text = t.Name
        End Sub
    End Class

End Namespace
