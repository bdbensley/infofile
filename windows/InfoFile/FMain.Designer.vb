Option Strict On
Option Explicit On

Namespace InfoFile

    ' FMain designer file - open FMain in the Visual Studio form
    ' designer and drag controls around as you like. The record
    ' card, search card and design preview are rendered in code
    ' (FMain.vb) because their fields come from the database;
    ' everything else is declared and placed here.
    Partial Public Class FMain
        Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()

            Me.mnuMain = New System.Windows.Forms.MenuStrip()
            Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuNewFromTemplate = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuOpenDb = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuBackup = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuSep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.mnuImportCsv = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuExportCsv = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuSep2 = New System.Windows.Forms.ToolStripSeparator()
            Me.mnuExit = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuAbout = New System.Windows.Forms.ToolStripMenuItem()
            Me.pnlFiles = New System.Windows.Forms.Panel()
            Me.lblFiles = New System.Windows.Forms.Label()
            Me.lstFiles = New System.Windows.Forms.ListBox()
            Me.btnNewFile = New System.Windows.Forms.Button()
            Me.btnDeleteFile = New System.Windows.Forms.Button()
            Me.btnFromTemplate = New System.Windows.Forms.Button()
            Me.tabMain = New System.Windows.Forms.TabControl()
            Me.tabRecords = New System.Windows.Forms.TabPage()
            Me.tabDesign = New System.Windows.Forms.TabPage()
            Me.tabSearch = New System.Windows.Forms.TabPage()
            Me.tabReports = New System.Windows.Forms.TabPage()
            Me.btnFirst = New System.Windows.Forms.Button()
            Me.btnPrev = New System.Windows.Forms.Button()
            Me.lblRecordPos = New System.Windows.Forms.Label()
            Me.btnNext = New System.Windows.Forms.Button()
            Me.btnLast = New System.Windows.Forms.Button()
            Me.btnNewRec = New System.Windows.Forms.Button()
            Me.btnSaveRec = New System.Windows.Forms.Button()
            Me.btnDeleteRec = New System.Windows.Forms.Button()
            Me.btnDuplicate = New System.Windows.Forms.Button()
            Me.lblSort = New System.Windows.Forms.Label()
            Me.cmbSort = New System.Windows.Forms.ComboBox()
            Me.chkSortDesc = New System.Windows.Forms.CheckBox()
            Me.chkBrowse = New System.Windows.Forms.CheckBox()
            Me.lblCardError = New System.Windows.Forms.Label()
            Me.pnlCard = New System.Windows.Forms.Panel()
            Me.dgvBrowse = New System.Windows.Forms.DataGridView()
            Me.lstFields = New System.Windows.Forms.ListBox()
            Me.btnAddField = New System.Windows.Forms.Button()
            Me.btnDeleteField = New System.Windows.Forms.Button()
            Me.btnAutoLayout = New System.Windows.Forms.Button()
            Me.grpField = New System.Windows.Forms.GroupBox()
            Me.lblFldLabel = New System.Windows.Forms.Label()
            Me.txtFldLabel = New System.Windows.Forms.TextBox()
            Me.lblFldName = New System.Windows.Forms.Label()
            Me.txtFldName = New System.Windows.Forms.TextBox()
            Me.lblFldType = New System.Windows.Forms.Label()
            Me.cmbFldType = New System.Windows.Forms.ComboBox()
            Me.lblFldDefault = New System.Windows.Forms.Label()
            Me.txtFldDefault = New System.Windows.Forms.TextBox()
            Me.lblFldValidation = New System.Windows.Forms.Label()
            Me.txtFldValidation = New System.Windows.Forms.TextBox()
            Me.lblValidationHint = New System.Windows.Forms.Label()
            Me.lblFldFormula = New System.Windows.Forms.Label()
            Me.txtFldFormula = New System.Windows.Forms.TextBox()
            Me.lblFormulaHint = New System.Windows.Forms.Label()
            Me.lblFldX = New System.Windows.Forms.Label()
            Me.numFldX = New System.Windows.Forms.NumericUpDown()
            Me.lblFldY = New System.Windows.Forms.Label()
            Me.numFldY = New System.Windows.Forms.NumericUpDown()
            Me.lblFldWidth = New System.Windows.Forms.Label()
            Me.numFldWidth = New System.Windows.Forms.NumericUpDown()
            Me.chkFldRequired = New System.Windows.Forms.CheckBox()
            Me.chkFldIndexed = New System.Windows.Forms.CheckBox()
            Me.btnSaveField = New System.Windows.Forms.Button()
            Me.lblPreview = New System.Windows.Forms.Label()
            Me.pnlPreview = New System.Windows.Forms.Panel()
            Me.lblSearchHint = New System.Windows.Forms.Label()
            Me.pnlSearchCard = New System.Windows.Forms.Panel()
            Me.btnFind = New System.Windows.Forms.Button()
            Me.btnClearSearch = New System.Windows.Forms.Button()
            Me.btnShowAll = New System.Windows.Forms.Button()
            Me.lblSearchCount = New System.Windows.Forms.Label()
            Me.lblSavedSearches = New System.Windows.Forms.Label()
            Me.lstSearches = New System.Windows.Forms.ListBox()
            Me.txtSearchName = New System.Windows.Forms.TextBox()
            Me.btnSaveSearch = New System.Windows.Forms.Button()
            Me.btnLoadSearch = New System.Windows.Forms.Button()
            Me.btnDeleteSearch = New System.Windows.Forms.Button()
            Me.lblRepFields = New System.Windows.Forms.Label()
            Me.clbReportFields = New System.Windows.Forms.CheckedListBox()
            Me.btnRepUp = New System.Windows.Forms.Button()
            Me.btnRepDown = New System.Windows.Forms.Button()
            Me.lblGroup = New System.Windows.Forms.Label()
            Me.cmbGroup = New System.Windows.Forms.ComboBox()
            Me.lblRepSort = New System.Windows.Forms.Label()
            Me.cmbRepSort = New System.Windows.Forms.ComboBox()
            Me.chkRepDesc = New System.Windows.Forms.CheckBox()
            Me.lblTotals = New System.Windows.Forms.Label()
            Me.clbTotals = New System.Windows.Forms.CheckedListBox()
            Me.lblRepTitle = New System.Windows.Forms.Label()
            Me.txtRepTitle = New System.Windows.Forms.TextBox()
            Me.chkRepFoundOnly = New System.Windows.Forms.CheckBox()
            Me.btnPreview = New System.Windows.Forms.Button()
            Me.btnPrint = New System.Windows.Forms.Button()
            Me.btnExportReportCsv = New System.Windows.Forms.Button()
            Me.lblSavedReports = New System.Windows.Forms.Label()
            Me.lstReports = New System.Windows.Forms.ListBox()
            Me.txtReportName = New System.Windows.Forms.TextBox()
            Me.btnSaveReport = New System.Windows.Forms.Button()
            Me.btnLoadReport = New System.Windows.Forms.Button()
            Me.btnDeleteReport = New System.Windows.Forms.Button()
            Me.txtReportPreview = New System.Windows.Forms.TextBox()
            Me.staMain = New System.Windows.Forms.StatusStrip()
            Me.lblStatus = New System.Windows.Forms.ToolStripStatusLabel()

            Me.SuspendLayout()
            Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuNewFromTemplate, Me.mnuOpenDb, Me.mnuBackup, Me.mnuSep1, Me.mnuImportCsv, Me.mnuExportCsv, Me.mnuSep2, Me.mnuExit})
            Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAbout})
            Me.mnuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuHelp})
            Me.staMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus})
            Me.lblStatus.Spring = True
            Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.mnuMain.Name = "mnuMain"
            Me.mnuMain.Location = New System.Drawing.Point(0, 0)
            Me.mnuMain.Size = New System.Drawing.Size(1120, 24)
            Me.mnuFile.Text = "&File"
            Me.mnuFile.Name = "mnuFile"
            Me.mnuNewFromTemplate.Text = "&New file from template..."
            Me.mnuNewFromTemplate.Name = "mnuNewFromTemplate"
            Me.mnuOpenDb.Text = "&Open another database..."
            Me.mnuOpenDb.Name = "mnuOpenDb"
            Me.mnuBackup.Text = "&Back up now"
            Me.mnuBackup.Name = "mnuBackup"
            Me.mnuSep1.Name = "mnuSep1"
            Me.mnuImportCsv.Text = "&Import CSV into current file..."
            Me.mnuImportCsv.Name = "mnuImportCsv"
            Me.mnuExportCsv.Text = "&Export current file to CSV..."
            Me.mnuExportCsv.Name = "mnuExportCsv"
            Me.mnuSep2.Name = "mnuSep2"
            Me.mnuExit.Text = "E&xit"
            Me.mnuExit.Name = "mnuExit"
            Me.mnuHelp.Text = "&Help"
            Me.mnuHelp.Name = "mnuHelp"
            Me.mnuAbout.Text = "&About InfoFile"
            Me.mnuAbout.Name = "mnuAbout"
            Me.pnlFiles.Name = "pnlFiles"
            Me.pnlFiles.Location = New System.Drawing.Point(0, 24)
            Me.pnlFiles.Size = New System.Drawing.Size(192, 690)
            Me.pnlFiles.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.lblFiles.Name = "lblFiles"
            Me.lblFiles.Location = New System.Drawing.Point(8, 8)
            Me.lblFiles.Size = New System.Drawing.Size(176, 20)
            Me.lblFiles.Text = "Files"
            Me.lstFiles.Name = "lstFiles"
            Me.lstFiles.Location = New System.Drawing.Point(8, 32)
            Me.lstFiles.Size = New System.Drawing.Size(176, 520)
            Me.lstFiles.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.btnNewFile.Name = "btnNewFile"
            Me.btnNewFile.Location = New System.Drawing.Point(8, 560)
            Me.btnNewFile.Size = New System.Drawing.Size(84, 30)
            Me.btnNewFile.Text = "New file..."
            Me.btnNewFile.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.btnDeleteFile.Name = "btnDeleteFile"
            Me.btnDeleteFile.Location = New System.Drawing.Point(100, 560)
            Me.btnDeleteFile.Size = New System.Drawing.Size(84, 30)
            Me.btnDeleteFile.Text = "Delete file"
            Me.btnDeleteFile.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.btnFromTemplate.Name = "btnFromTemplate"
            Me.btnFromTemplate.Location = New System.Drawing.Point(8, 596)
            Me.btnFromTemplate.Size = New System.Drawing.Size(176, 34)
            Me.btnFromTemplate.Text = "New file from template..."
            Me.btnFromTemplate.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.tabMain.Name = "tabMain"
            Me.tabMain.Location = New System.Drawing.Point(198, 30)
            Me.tabMain.Size = New System.Drawing.Size(916, 678)
            Me.tabMain.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.tabRecords.Name = "tabRecords"
            Me.tabRecords.Location = New System.Drawing.Point(0, 0)
            Me.tabRecords.Size = New System.Drawing.Size(0, 0)
            Me.tabRecords.Text = "Records"
            Me.tabDesign.Name = "tabDesign"
            Me.tabDesign.Location = New System.Drawing.Point(0, 0)
            Me.tabDesign.Size = New System.Drawing.Size(0, 0)
            Me.tabDesign.Text = "Design Form"
            Me.tabSearch.Name = "tabSearch"
            Me.tabSearch.Location = New System.Drawing.Point(0, 0)
            Me.tabSearch.Size = New System.Drawing.Size(0, 0)
            Me.tabSearch.Text = "Search"
            Me.tabReports.Name = "tabReports"
            Me.tabReports.Location = New System.Drawing.Point(0, 0)
            Me.tabReports.Size = New System.Drawing.Size(0, 0)
            Me.tabReports.Text = "Reports"
            Me.btnFirst.Name = "btnFirst"
            Me.btnFirst.Location = New System.Drawing.Point(8, 8)
            Me.btnFirst.Size = New System.Drawing.Size(70, 28)
            Me.btnFirst.Text = "|<< First"
            Me.btnPrev.Name = "btnPrev"
            Me.btnPrev.Location = New System.Drawing.Point(82, 8)
            Me.btnPrev.Size = New System.Drawing.Size(70, 28)
            Me.btnPrev.Text = "< Prev"
            Me.lblRecordPos.Name = "lblRecordPos"
            Me.lblRecordPos.Location = New System.Drawing.Point(158, 12)
            Me.lblRecordPos.Size = New System.Drawing.Size(130, 20)
            Me.lblRecordPos.Text = "Record 0 of 0"
            Me.btnNext.Name = "btnNext"
            Me.btnNext.Location = New System.Drawing.Point(292, 8)
            Me.btnNext.Size = New System.Drawing.Size(70, 28)
            Me.btnNext.Text = "Next >"
            Me.btnLast.Name = "btnLast"
            Me.btnLast.Location = New System.Drawing.Point(366, 8)
            Me.btnLast.Size = New System.Drawing.Size(70, 28)
            Me.btnLast.Text = "Last >>|"
            Me.btnNewRec.Name = "btnNewRec"
            Me.btnNewRec.Location = New System.Drawing.Point(456, 8)
            Me.btnNewRec.Size = New System.Drawing.Size(70, 28)
            Me.btnNewRec.Text = "New"
            Me.btnSaveRec.Name = "btnSaveRec"
            Me.btnSaveRec.Location = New System.Drawing.Point(530, 8)
            Me.btnSaveRec.Size = New System.Drawing.Size(70, 28)
            Me.btnSaveRec.Text = "Save"
            Me.btnDeleteRec.Name = "btnDeleteRec"
            Me.btnDeleteRec.Location = New System.Drawing.Point(604, 8)
            Me.btnDeleteRec.Size = New System.Drawing.Size(70, 28)
            Me.btnDeleteRec.Text = "Delete"
            Me.btnDuplicate.Name = "btnDuplicate"
            Me.btnDuplicate.Location = New System.Drawing.Point(678, 8)
            Me.btnDuplicate.Size = New System.Drawing.Size(90, 28)
            Me.btnDuplicate.Text = "Duplicate"
            Me.lblSort.Name = "lblSort"
            Me.lblSort.Location = New System.Drawing.Point(8, 46)
            Me.lblSort.Size = New System.Drawing.Size(52, 20)
            Me.lblSort.Text = "Sort by:"
            Me.cmbSort.Name = "cmbSort"
            Me.cmbSort.Location = New System.Drawing.Point(62, 42)
            Me.cmbSort.Size = New System.Drawing.Size(170, 24)
            Me.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.chkSortDesc.Name = "chkSortDesc"
            Me.chkSortDesc.Location = New System.Drawing.Point(240, 44)
            Me.chkSortDesc.Size = New System.Drawing.Size(100, 22)
            Me.chkSortDesc.Text = "Descending"
            Me.chkBrowse.Name = "chkBrowse"
            Me.chkBrowse.Location = New System.Drawing.Point(350, 44)
            Me.chkBrowse.Size = New System.Drawing.Size(100, 22)
            Me.chkBrowse.Text = "Browse list"
            Me.chkBrowse.Checked = True
            Me.lblCardError.Name = "lblCardError"
            Me.lblCardError.Location = New System.Drawing.Point(460, 44)
            Me.lblCardError.Size = New System.Drawing.Size(440, 22)
            Me.lblCardError.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.lblCardError.ForeColor = System.Drawing.Color.Firebrick
            Me.pnlCard.Name = "pnlCard"
            Me.pnlCard.Location = New System.Drawing.Point(8, 72)
            Me.pnlCard.Size = New System.Drawing.Size(892, 360)
            Me.pnlCard.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.pnlCard.AutoScroll = True
            Me.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlCard.BackColor = System.Drawing.Color.White
            Me.dgvBrowse.Name = "dgvBrowse"
            Me.dgvBrowse.Location = New System.Drawing.Point(8, 440)
            Me.dgvBrowse.Size = New System.Drawing.Size(892, 196)
            Me.dgvBrowse.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.dgvBrowse.AllowUserToAddRows = False
            Me.dgvBrowse.AllowUserToDeleteRows = False
            Me.dgvBrowse.ReadOnly = True
            Me.dgvBrowse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvBrowse.MultiSelect = False
            Me.dgvBrowse.RowHeadersVisible = False
            Me.dgvBrowse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            Me.lstFields.Name = "lstFields"
            Me.lstFields.Location = New System.Drawing.Point(8, 8)
            Me.lstFields.Size = New System.Drawing.Size(224, 400)
            Me.lstFields.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.btnAddField.Name = "btnAddField"
            Me.btnAddField.Location = New System.Drawing.Point(8, 414)
            Me.btnAddField.Size = New System.Drawing.Size(108, 30)
            Me.btnAddField.Text = "Add field"
            Me.btnAddField.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.btnDeleteField.Name = "btnDeleteField"
            Me.btnDeleteField.Location = New System.Drawing.Point(124, 414)
            Me.btnDeleteField.Size = New System.Drawing.Size(108, 30)
            Me.btnDeleteField.Text = "Delete field"
            Me.btnDeleteField.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.btnAutoLayout.Name = "btnAutoLayout"
            Me.btnAutoLayout.Location = New System.Drawing.Point(8, 450)
            Me.btnAutoLayout.Size = New System.Drawing.Size(224, 30)
            Me.btnAutoLayout.Text = "Auto-layout card"
            Me.btnAutoLayout.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.grpField.Name = "grpField"
            Me.grpField.Location = New System.Drawing.Point(242, 8)
            Me.grpField.Size = New System.Drawing.Size(430, 472)
            Me.grpField.Text = "Field properties"
            Me.grpField.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Me.lblFldLabel.Name = "lblFldLabel"
            Me.lblFldLabel.Location = New System.Drawing.Point(12, 31)
            Me.lblFldLabel.Size = New System.Drawing.Size(170, 20)
            Me.lblFldLabel.Text = "Label (shown on card):"
            Me.txtFldLabel.Name = "txtFldLabel"
            Me.txtFldLabel.Location = New System.Drawing.Point(186, 28)
            Me.txtFldLabel.Size = New System.Drawing.Size(228, 24)
            Me.txtFldLabel.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.lblFldName.Name = "lblFldName"
            Me.lblFldName.Location = New System.Drawing.Point(12, 65)
            Me.lblFldName.Size = New System.Drawing.Size(170, 20)
            Me.lblFldName.Text = "Name (used in formulas):"
            Me.txtFldName.Name = "txtFldName"
            Me.txtFldName.Location = New System.Drawing.Point(186, 62)
            Me.txtFldName.Size = New System.Drawing.Size(228, 24)
            Me.txtFldName.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.lblFldType.Name = "lblFldType"
            Me.lblFldType.Location = New System.Drawing.Point(12, 99)
            Me.lblFldType.Size = New System.Drawing.Size(170, 20)
            Me.lblFldType.Text = "Type:"
            Me.cmbFldType.Name = "cmbFldType"
            Me.cmbFldType.Location = New System.Drawing.Point(186, 96)
            Me.cmbFldType.Size = New System.Drawing.Size(228, 24)
            Me.cmbFldType.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.cmbFldType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lblFldDefault.Name = "lblFldDefault"
            Me.lblFldDefault.Location = New System.Drawing.Point(12, 133)
            Me.lblFldDefault.Size = New System.Drawing.Size(170, 20)
            Me.lblFldDefault.Text = "Default value:"
            Me.txtFldDefault.Name = "txtFldDefault"
            Me.txtFldDefault.Location = New System.Drawing.Point(186, 130)
            Me.txtFldDefault.Size = New System.Drawing.Size(228, 24)
            Me.txtFldDefault.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.lblFldValidation.Name = "lblFldValidation"
            Me.lblFldValidation.Location = New System.Drawing.Point(12, 167)
            Me.lblFldValidation.Size = New System.Drawing.Size(170, 20)
            Me.lblFldValidation.Text = "Validation:"
            Me.txtFldValidation.Name = "txtFldValidation"
            Me.txtFldValidation.Location = New System.Drawing.Point(186, 164)
            Me.txtFldValidation.Size = New System.Drawing.Size(228, 24)
            Me.txtFldValidation.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.lblValidationHint.Name = "lblValidationHint"
            Me.lblValidationHint.Location = New System.Drawing.Point(186, 192)
            Me.lblValidationHint.Size = New System.Drawing.Size(228, 18)
            Me.lblValidationHint.Text = "list:New|Used   or   range:min:max"
            Me.lblValidationHint.ForeColor = System.Drawing.Color.Gray
            Me.lblFldFormula.Name = "lblFldFormula"
            Me.lblFldFormula.Location = New System.Drawing.Point(12, 217)
            Me.lblFldFormula.Size = New System.Drawing.Size(170, 20)
            Me.lblFldFormula.Text = "Formula (calculated):"
            Me.txtFldFormula.Name = "txtFldFormula"
            Me.txtFldFormula.Location = New System.Drawing.Point(186, 214)
            Me.txtFldFormula.Size = New System.Drawing.Size(228, 24)
            Me.txtFldFormula.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.lblFormulaHint.Name = "lblFormulaHint"
            Me.lblFormulaHint.Location = New System.Drawing.Point(186, 242)
            Me.lblFormulaHint.Size = New System.Drawing.Size(300, 18)
            Me.lblFormulaHint.Text = "e.g. =Qty*Price   IF(Qty<Reorder,1,0)"
            Me.lblFormulaHint.ForeColor = System.Drawing.Color.Gray
            Me.lblFldX.Name = "lblFldX"
            Me.lblFldX.Location = New System.Drawing.Point(12, 267)
            Me.lblFldX.Size = New System.Drawing.Size(110, 20)
            Me.lblFldX.Text = "Card X (chars):"
            Me.numFldX.Name = "numFldX"
            Me.numFldX.Location = New System.Drawing.Point(124, 264)
            Me.numFldX.Size = New System.Drawing.Size(60, 24)
            Me.numFldX.Maximum = 200
            Me.lblFldY.Name = "lblFldY"
            Me.lblFldY.Location = New System.Drawing.Point(196, 267)
            Me.lblFldY.Size = New System.Drawing.Size(100, 20)
            Me.lblFldY.Text = "Card Y (rows):"
            Me.numFldY.Name = "numFldY"
            Me.numFldY.Location = New System.Drawing.Point(298, 264)
            Me.numFldY.Size = New System.Drawing.Size(60, 24)
            Me.numFldY.Maximum = 200
            Me.lblFldWidth.Name = "lblFldWidth"
            Me.lblFldWidth.Location = New System.Drawing.Point(12, 301)
            Me.lblFldWidth.Size = New System.Drawing.Size(110, 20)
            Me.lblFldWidth.Text = "Width (chars):"
            Me.numFldWidth.Name = "numFldWidth"
            Me.numFldWidth.Location = New System.Drawing.Point(124, 298)
            Me.numFldWidth.Size = New System.Drawing.Size(60, 24)
            Me.numFldWidth.Minimum = 1
            Me.numFldWidth.Maximum = 200
            Me.numFldWidth.Value = 24
            Me.chkFldRequired.Name = "chkFldRequired"
            Me.chkFldRequired.Location = New System.Drawing.Point(196, 300)
            Me.chkFldRequired.Size = New System.Drawing.Size(90, 22)
            Me.chkFldRequired.Text = "Required"
            Me.chkFldIndexed.Name = "chkFldIndexed"
            Me.chkFldIndexed.Location = New System.Drawing.Point(292, 300)
            Me.chkFldIndexed.Size = New System.Drawing.Size(90, 22)
            Me.chkFldIndexed.Text = "Indexed"
            Me.btnSaveField.Name = "btnSaveField"
            Me.btnSaveField.Location = New System.Drawing.Point(12, 338)
            Me.btnSaveField.Size = New System.Drawing.Size(140, 32)
            Me.btnSaveField.Text = "Save field"
            Me.lblPreview.Name = "lblPreview"
            Me.lblPreview.Location = New System.Drawing.Point(682, 8)
            Me.lblPreview.Size = New System.Drawing.Size(200, 20)
            Me.lblPreview.Text = "Card preview:"
            Me.lblPreview.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.pnlPreview.Name = "pnlPreview"
            Me.pnlPreview.Location = New System.Drawing.Point(682, 32)
            Me.pnlPreview.Size = New System.Drawing.Size(218, 448)
            Me.pnlPreview.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right
            Me.pnlPreview.AutoScroll = True
            Me.pnlPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlPreview.BackColor = System.Drawing.Color.White
            Me.lblSearchHint.Name = "lblSearchHint"
            Me.lblSearchHint.Location = New System.Drawing.Point(8, 8)
            Me.lblSearchHint.Size = New System.Drawing.Size(700, 20)
            Me.lblSearchHint.Text = "Type an example in any fields, pick how each should match, then Find. Blank fields are ignored."
            Me.lblSearchHint.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.pnlSearchCard.Name = "pnlSearchCard"
            Me.pnlSearchCard.Location = New System.Drawing.Point(8, 34)
            Me.pnlSearchCard.Size = New System.Drawing.Size(640, 602)
            Me.pnlSearchCard.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.pnlSearchCard.AutoScroll = True
            Me.pnlSearchCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlSearchCard.BackColor = System.Drawing.Color.White
            Me.btnFind.Name = "btnFind"
            Me.btnFind.Location = New System.Drawing.Point(660, 34)
            Me.btnFind.Size = New System.Drawing.Size(110, 34)
            Me.btnFind.Text = "Find"
            Me.btnFind.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnClearSearch.Name = "btnClearSearch"
            Me.btnClearSearch.Location = New System.Drawing.Point(778, 34)
            Me.btnClearSearch.Size = New System.Drawing.Size(110, 34)
            Me.btnClearSearch.Text = "Clear"
            Me.btnClearSearch.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnShowAll.Name = "btnShowAll"
            Me.btnShowAll.Location = New System.Drawing.Point(660, 76)
            Me.btnShowAll.Size = New System.Drawing.Size(228, 30)
            Me.btnShowAll.Text = "Show all records"
            Me.btnShowAll.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.lblSearchCount.Name = "lblSearchCount"
            Me.lblSearchCount.Location = New System.Drawing.Point(660, 114)
            Me.lblSearchCount.Size = New System.Drawing.Size(228, 36)
            Me.lblSearchCount.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.lblSavedSearches.Name = "lblSavedSearches"
            Me.lblSavedSearches.Location = New System.Drawing.Point(660, 158)
            Me.lblSavedSearches.Size = New System.Drawing.Size(228, 20)
            Me.lblSavedSearches.Text = "Saved searches:"
            Me.lblSavedSearches.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.lstSearches.Name = "lstSearches"
            Me.lstSearches.Location = New System.Drawing.Point(660, 182)
            Me.lstSearches.Size = New System.Drawing.Size(228, 150)
            Me.lstSearches.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.txtSearchName.Name = "txtSearchName"
            Me.txtSearchName.Location = New System.Drawing.Point(660, 340)
            Me.txtSearchName.Size = New System.Drawing.Size(228, 24)
            Me.txtSearchName.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnSaveSearch.Name = "btnSaveSearch"
            Me.btnSaveSearch.Location = New System.Drawing.Point(660, 370)
            Me.btnSaveSearch.Size = New System.Drawing.Size(110, 30)
            Me.btnSaveSearch.Text = "Save search"
            Me.btnSaveSearch.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnLoadSearch.Name = "btnLoadSearch"
            Me.btnLoadSearch.Location = New System.Drawing.Point(778, 370)
            Me.btnLoadSearch.Size = New System.Drawing.Size(110, 30)
            Me.btnLoadSearch.Text = "Load"
            Me.btnLoadSearch.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnDeleteSearch.Name = "btnDeleteSearch"
            Me.btnDeleteSearch.Location = New System.Drawing.Point(660, 406)
            Me.btnDeleteSearch.Size = New System.Drawing.Size(228, 30)
            Me.btnDeleteSearch.Text = "Delete saved search"
            Me.btnDeleteSearch.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.lblRepFields.Name = "lblRepFields"
            Me.lblRepFields.Location = New System.Drawing.Point(8, 8)
            Me.lblRepFields.Size = New System.Drawing.Size(220, 20)
            Me.lblRepFields.Text = "Fields (in report order):"
            Me.clbReportFields.Name = "clbReportFields"
            Me.clbReportFields.Location = New System.Drawing.Point(8, 32)
            Me.clbReportFields.Size = New System.Drawing.Size(220, 210)
            Me.clbReportFields.CheckOnClick = True
            Me.btnRepUp.Name = "btnRepUp"
            Me.btnRepUp.Location = New System.Drawing.Point(8, 248)
            Me.btnRepUp.Size = New System.Drawing.Size(106, 28)
            Me.btnRepUp.Text = "Move up"
            Me.btnRepDown.Name = "btnRepDown"
            Me.btnRepDown.Location = New System.Drawing.Point(122, 248)
            Me.btnRepDown.Size = New System.Drawing.Size(106, 28)
            Me.btnRepDown.Text = "Move down"
            Me.lblGroup.Name = "lblGroup"
            Me.lblGroup.Location = New System.Drawing.Point(244, 8)
            Me.lblGroup.Size = New System.Drawing.Size(140, 20)
            Me.lblGroup.Text = "Group by:"
            Me.cmbGroup.Name = "cmbGroup"
            Me.cmbGroup.Location = New System.Drawing.Point(244, 32)
            Me.cmbGroup.Size = New System.Drawing.Size(200, 24)
            Me.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lblRepSort.Name = "lblRepSort"
            Me.lblRepSort.Location = New System.Drawing.Point(244, 64)
            Me.lblRepSort.Size = New System.Drawing.Size(140, 20)
            Me.lblRepSort.Text = "Sort by:"
            Me.cmbRepSort.Name = "cmbRepSort"
            Me.cmbRepSort.Location = New System.Drawing.Point(244, 88)
            Me.cmbRepSort.Size = New System.Drawing.Size(200, 24)
            Me.cmbRepSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.chkRepDesc.Name = "chkRepDesc"
            Me.chkRepDesc.Location = New System.Drawing.Point(244, 118)
            Me.chkRepDesc.Size = New System.Drawing.Size(120, 22)
            Me.chkRepDesc.Text = "Descending"
            Me.lblTotals.Name = "lblTotals"
            Me.lblTotals.Location = New System.Drawing.Point(244, 146)
            Me.lblTotals.Size = New System.Drawing.Size(220, 20)
            Me.lblTotals.Text = "Totals (subtotal + grand):"
            Me.clbTotals.Name = "clbTotals"
            Me.clbTotals.Location = New System.Drawing.Point(244, 170)
            Me.clbTotals.Size = New System.Drawing.Size(200, 72)
            Me.clbTotals.CheckOnClick = True
            Me.lblRepTitle.Name = "lblRepTitle"
            Me.lblRepTitle.Location = New System.Drawing.Point(460, 8)
            Me.lblRepTitle.Size = New System.Drawing.Size(200, 20)
            Me.lblRepTitle.Text = "Report title:"
            Me.txtRepTitle.Name = "txtRepTitle"
            Me.txtRepTitle.Location = New System.Drawing.Point(460, 32)
            Me.txtRepTitle.Size = New System.Drawing.Size(260, 24)
            Me.txtRepTitle.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.chkRepFoundOnly.Name = "chkRepFoundOnly"
            Me.chkRepFoundOnly.Location = New System.Drawing.Point(460, 64)
            Me.chkRepFoundOnly.Size = New System.Drawing.Size(220, 22)
            Me.chkRepFoundOnly.Text = "Current found set only"
            Me.btnPreview.Name = "btnPreview"
            Me.btnPreview.Location = New System.Drawing.Point(460, 96)
            Me.btnPreview.Size = New System.Drawing.Size(110, 34)
            Me.btnPreview.Text = "Preview"
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Location = New System.Drawing.Point(578, 96)
            Me.btnPrint.Size = New System.Drawing.Size(110, 34)
            Me.btnPrint.Text = "Print..."
            Me.btnExportReportCsv.Name = "btnExportReportCsv"
            Me.btnExportReportCsv.Location = New System.Drawing.Point(696, 96)
            Me.btnExportReportCsv.Size = New System.Drawing.Size(130, 34)
            Me.btnExportReportCsv.Text = "Export CSV..."
            Me.lblSavedReports.Name = "lblSavedReports"
            Me.lblSavedReports.Location = New System.Drawing.Point(460, 146)
            Me.lblSavedReports.Size = New System.Drawing.Size(200, 20)
            Me.lblSavedReports.Text = "Saved reports:"
            Me.lstReports.Name = "lstReports"
            Me.lstReports.Location = New System.Drawing.Point(460, 170)
            Me.lstReports.Size = New System.Drawing.Size(220, 72)
            Me.txtReportName.Name = "txtReportName"
            Me.txtReportName.Location = New System.Drawing.Point(688, 170)
            Me.txtReportName.Size = New System.Drawing.Size(200, 24)
            Me.txtReportName.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnSaveReport.Name = "btnSaveReport"
            Me.btnSaveReport.Location = New System.Drawing.Point(688, 200)
            Me.btnSaveReport.Size = New System.Drawing.Size(96, 28)
            Me.btnSaveReport.Text = "Save report"
            Me.btnSaveReport.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnLoadReport.Name = "btnLoadReport"
            Me.btnLoadReport.Location = New System.Drawing.Point(792, 200)
            Me.btnLoadReport.Size = New System.Drawing.Size(96, 28)
            Me.btnLoadReport.Text = "Load"
            Me.btnLoadReport.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.btnDeleteReport.Name = "btnDeleteReport"
            Me.btnDeleteReport.Location = New System.Drawing.Point(688, 234)
            Me.btnDeleteReport.Size = New System.Drawing.Size(200, 28)
            Me.btnDeleteReport.Text = "Delete saved report"
            Me.btnDeleteReport.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.txtReportPreview.Name = "txtReportPreview"
            Me.txtReportPreview.Location = New System.Drawing.Point(8, 286)
            Me.txtReportPreview.Size = New System.Drawing.Size(892, 350)
            Me.txtReportPreview.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.txtReportPreview.Multiline = True
            Me.txtReportPreview.ReadOnly = True
            Me.txtReportPreview.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtReportPreview.WordWrap = False
            Me.txtReportPreview.Font = New System.Drawing.Font("Consolas", 9.75!)
            Me.staMain.Name = "staMain"
            Me.staMain.Location = New System.Drawing.Point(0, 714)
            Me.staMain.Size = New System.Drawing.Size(1120, 26)
            Me.lblStatus.Name = "lblStatus"
            Me.Controls.Add(Me.mnuMain)
            Me.Controls.Add(Me.pnlFiles)
            Me.Controls.Add(Me.tabMain)
            Me.Controls.Add(Me.staMain)
            Me.pnlFiles.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblFiles, Me.lstFiles, Me.btnNewFile, Me.btnDeleteFile, Me.btnFromTemplate})
            Me.tabMain.Controls.AddRange(New System.Windows.Forms.Control() {Me.tabRecords, Me.tabDesign, Me.tabSearch, Me.tabReports})
            Me.tabRecords.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnFirst, Me.btnPrev, Me.lblRecordPos, Me.btnNext, Me.btnLast, Me.btnNewRec, Me.btnSaveRec, Me.btnDeleteRec, Me.btnDuplicate, Me.lblSort, Me.cmbSort, Me.chkSortDesc, Me.chkBrowse, Me.lblCardError, Me.pnlCard, Me.dgvBrowse})
            Me.tabDesign.Controls.AddRange(New System.Windows.Forms.Control() {Me.lstFields, Me.btnAddField, Me.btnDeleteField, Me.btnAutoLayout, Me.grpField, Me.lblPreview, Me.pnlPreview})
            Me.grpField.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblFldLabel, Me.txtFldLabel, Me.lblFldName, Me.txtFldName, Me.lblFldType, Me.cmbFldType, Me.lblFldDefault, Me.txtFldDefault, Me.lblFldValidation, Me.txtFldValidation, Me.lblValidationHint, Me.lblFldFormula, Me.txtFldFormula, Me.lblFormulaHint, Me.lblFldX, Me.numFldX, Me.lblFldY, Me.numFldY, Me.lblFldWidth, Me.numFldWidth, Me.chkFldRequired, Me.chkFldIndexed, Me.btnSaveField})
            Me.tabSearch.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblSearchHint, Me.pnlSearchCard, Me.btnFind, Me.btnClearSearch, Me.btnShowAll, Me.lblSearchCount, Me.lblSavedSearches, Me.lstSearches, Me.txtSearchName, Me.btnSaveSearch, Me.btnLoadSearch, Me.btnDeleteSearch})
            Me.tabReports.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblRepFields, Me.clbReportFields, Me.btnRepUp, Me.btnRepDown, Me.lblGroup, Me.cmbGroup, Me.lblRepSort, Me.cmbRepSort, Me.chkRepDesc, Me.lblTotals, Me.clbTotals, Me.lblRepTitle, Me.txtRepTitle, Me.chkRepFoundOnly, Me.btnPreview, Me.btnPrint, Me.btnExportReportCsv, Me.lblSavedReports, Me.lstReports, Me.txtReportName, Me.btnSaveReport, Me.btnLoadReport, Me.btnDeleteReport, Me.txtReportPreview})
            Me.mnuMain.Dock = System.Windows.Forms.DockStyle.Top
            Me.staMain.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.MainMenuStrip = Me.mnuMain
            Me.ClientSize = New System.Drawing.Size(1120, 740)
            Me.MinimumSize = New System.Drawing.Size(960, 620)
            Me.Text = "InfoFile"
            Me.Name = "FMain"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

        Friend WithEvents mnuMain As System.Windows.Forms.MenuStrip
        Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuNewFromTemplate As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuOpenDb As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuBackup As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuSep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents mnuImportCsv As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuExportCsv As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuSep2 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents mnuExit As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuHelp As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuAbout As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents pnlFiles As System.Windows.Forms.Panel
        Friend WithEvents lblFiles As System.Windows.Forms.Label
        Friend WithEvents lstFiles As System.Windows.Forms.ListBox
        Friend WithEvents btnNewFile As System.Windows.Forms.Button
        Friend WithEvents btnDeleteFile As System.Windows.Forms.Button
        Friend WithEvents btnFromTemplate As System.Windows.Forms.Button
        Friend WithEvents tabMain As System.Windows.Forms.TabControl
        Friend WithEvents tabRecords As System.Windows.Forms.TabPage
        Friend WithEvents tabDesign As System.Windows.Forms.TabPage
        Friend WithEvents tabSearch As System.Windows.Forms.TabPage
        Friend WithEvents tabReports As System.Windows.Forms.TabPage
        Friend WithEvents btnFirst As System.Windows.Forms.Button
        Friend WithEvents btnPrev As System.Windows.Forms.Button
        Friend WithEvents lblRecordPos As System.Windows.Forms.Label
        Friend WithEvents btnNext As System.Windows.Forms.Button
        Friend WithEvents btnLast As System.Windows.Forms.Button
        Friend WithEvents btnNewRec As System.Windows.Forms.Button
        Friend WithEvents btnSaveRec As System.Windows.Forms.Button
        Friend WithEvents btnDeleteRec As System.Windows.Forms.Button
        Friend WithEvents btnDuplicate As System.Windows.Forms.Button
        Friend WithEvents lblSort As System.Windows.Forms.Label
        Friend WithEvents cmbSort As System.Windows.Forms.ComboBox
        Friend WithEvents chkSortDesc As System.Windows.Forms.CheckBox
        Friend WithEvents chkBrowse As System.Windows.Forms.CheckBox
        Friend WithEvents lblCardError As System.Windows.Forms.Label
        Friend WithEvents pnlCard As System.Windows.Forms.Panel
        Friend WithEvents dgvBrowse As System.Windows.Forms.DataGridView
        Friend WithEvents lstFields As System.Windows.Forms.ListBox
        Friend WithEvents btnAddField As System.Windows.Forms.Button
        Friend WithEvents btnDeleteField As System.Windows.Forms.Button
        Friend WithEvents btnAutoLayout As System.Windows.Forms.Button
        Friend WithEvents grpField As System.Windows.Forms.GroupBox
        Friend WithEvents lblFldLabel As System.Windows.Forms.Label
        Friend WithEvents txtFldLabel As System.Windows.Forms.TextBox
        Friend WithEvents lblFldName As System.Windows.Forms.Label
        Friend WithEvents txtFldName As System.Windows.Forms.TextBox
        Friend WithEvents lblFldType As System.Windows.Forms.Label
        Friend WithEvents cmbFldType As System.Windows.Forms.ComboBox
        Friend WithEvents lblFldDefault As System.Windows.Forms.Label
        Friend WithEvents txtFldDefault As System.Windows.Forms.TextBox
        Friend WithEvents lblFldValidation As System.Windows.Forms.Label
        Friend WithEvents txtFldValidation As System.Windows.Forms.TextBox
        Friend WithEvents lblValidationHint As System.Windows.Forms.Label
        Friend WithEvents lblFldFormula As System.Windows.Forms.Label
        Friend WithEvents txtFldFormula As System.Windows.Forms.TextBox
        Friend WithEvents lblFormulaHint As System.Windows.Forms.Label
        Friend WithEvents lblFldX As System.Windows.Forms.Label
        Friend WithEvents numFldX As System.Windows.Forms.NumericUpDown
        Friend WithEvents lblFldY As System.Windows.Forms.Label
        Friend WithEvents numFldY As System.Windows.Forms.NumericUpDown
        Friend WithEvents lblFldWidth As System.Windows.Forms.Label
        Friend WithEvents numFldWidth As System.Windows.Forms.NumericUpDown
        Friend WithEvents chkFldRequired As System.Windows.Forms.CheckBox
        Friend WithEvents chkFldIndexed As System.Windows.Forms.CheckBox
        Friend WithEvents btnSaveField As System.Windows.Forms.Button
        Friend WithEvents lblPreview As System.Windows.Forms.Label
        Friend WithEvents pnlPreview As System.Windows.Forms.Panel
        Friend WithEvents lblSearchHint As System.Windows.Forms.Label
        Friend WithEvents pnlSearchCard As System.Windows.Forms.Panel
        Friend WithEvents btnFind As System.Windows.Forms.Button
        Friend WithEvents btnClearSearch As System.Windows.Forms.Button
        Friend WithEvents btnShowAll As System.Windows.Forms.Button
        Friend WithEvents lblSearchCount As System.Windows.Forms.Label
        Friend WithEvents lblSavedSearches As System.Windows.Forms.Label
        Friend WithEvents lstSearches As System.Windows.Forms.ListBox
        Friend WithEvents txtSearchName As System.Windows.Forms.TextBox
        Friend WithEvents btnSaveSearch As System.Windows.Forms.Button
        Friend WithEvents btnLoadSearch As System.Windows.Forms.Button
        Friend WithEvents btnDeleteSearch As System.Windows.Forms.Button
        Friend WithEvents lblRepFields As System.Windows.Forms.Label
        Friend WithEvents clbReportFields As System.Windows.Forms.CheckedListBox
        Friend WithEvents btnRepUp As System.Windows.Forms.Button
        Friend WithEvents btnRepDown As System.Windows.Forms.Button
        Friend WithEvents lblGroup As System.Windows.Forms.Label
        Friend WithEvents cmbGroup As System.Windows.Forms.ComboBox
        Friend WithEvents lblRepSort As System.Windows.Forms.Label
        Friend WithEvents cmbRepSort As System.Windows.Forms.ComboBox
        Friend WithEvents chkRepDesc As System.Windows.Forms.CheckBox
        Friend WithEvents lblTotals As System.Windows.Forms.Label
        Friend WithEvents clbTotals As System.Windows.Forms.CheckedListBox
        Friend WithEvents lblRepTitle As System.Windows.Forms.Label
        Friend WithEvents txtRepTitle As System.Windows.Forms.TextBox
        Friend WithEvents chkRepFoundOnly As System.Windows.Forms.CheckBox
        Friend WithEvents btnPreview As System.Windows.Forms.Button
        Friend WithEvents btnPrint As System.Windows.Forms.Button
        Friend WithEvents btnExportReportCsv As System.Windows.Forms.Button
        Friend WithEvents lblSavedReports As System.Windows.Forms.Label
        Friend WithEvents lstReports As System.Windows.Forms.ListBox
        Friend WithEvents txtReportName As System.Windows.Forms.TextBox
        Friend WithEvents btnSaveReport As System.Windows.Forms.Button
        Friend WithEvents btnLoadReport As System.Windows.Forms.Button
        Friend WithEvents btnDeleteReport As System.Windows.Forms.Button
        Friend WithEvents txtReportPreview As System.Windows.Forms.TextBox
        Friend WithEvents staMain As System.Windows.Forms.StatusStrip
        Friend WithEvents lblStatus As System.Windows.Forms.ToolStripStatusLabel
    End Class

End Namespace
