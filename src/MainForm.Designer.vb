' ═══════════════════════════════════════════════════════════════════════════════
'  MainForm.Designer.vb - Auto-generated-style layout for MainForm.
'
'  This is the WinForms designer file: it only describes the
'  controls and their layout. It carries English captions as design-time defaults;
'  every visible string is re-applied at runtime by MainForm.UpdateLocale through
'  the Locale.* API, so these defaults are never what the user actually sees once a
'  language is loaded.
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()

        Me.menuMain = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileOpen = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileRecent = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuFileExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEdit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditCut = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditCopy = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditPaste = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditSelectAll = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuOptions = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuOptionsLanguage = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuOptionsSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuOptionsPreferences = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHelpAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolMain = New System.Windows.Forms.ToolStrip()
        Me.tbOpen = New System.Windows.Forms.ToolStripButton()
        Me.tbOptions = New System.Windows.Forms.ToolStripButton()
        Me.tbAbout = New System.Windows.Forms.ToolStripButton()
        Me.statusMain = New System.Windows.Forms.StatusStrip()
        Me.statusState = New System.Windows.Forms.ToolStripStatusLabel()
        Me.statusLang = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblIntro = New System.Windows.Forms.Label()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.btnGreet = New System.Windows.Forms.Button()
        Me.btnConfirm = New System.Windows.Forms.Button()
        Me.lblProgressCaption = New System.Windows.Forms.Label()
        Me.tbProgress = New System.Windows.Forms.TrackBar()
        Me.lblProgress = New System.Windows.Forms.Label()
        Me.lblSummary = New System.Windows.Forms.Label()
        Me.dlgOpen = New System.Windows.Forms.OpenFileDialog()
        Me.tips = New System.Windows.Forms.ToolTip(Me.components)

        Me.menuMain.SuspendLayout()
        Me.toolMain.SuspendLayout()
        Me.statusMain.SuspendLayout()
        CType(Me.tbProgress, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        '
        ' menuMain
        '
        Me.menuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuEdit, Me.mnuOptions, Me.mnuHelp})
        Me.menuMain.Location = New System.Drawing.Point(0, 0)
        Me.menuMain.Name = "menuMain"
        Me.menuMain.Size = New System.Drawing.Size(664, 24)
        Me.menuMain.TabIndex = 0
        '
        ' mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFileOpen, Me.mnuFileRecent, Me.mnuFileSep1, Me.mnuFileExit})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New System.Drawing.Size(37, 20)
        Me.mnuFile.Text = "&File"
        '
        ' mnuFileOpen
        '
        Me.mnuFileOpen.Name = "mnuFileOpen"
        Me.mnuFileOpen.ShortcutKeys = CType(System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O, System.Windows.Forms.Keys)
        Me.mnuFileOpen.Size = New System.Drawing.Size(180, 22)
        Me.mnuFileOpen.Text = "&Open File..."
        '
        ' mnuFileRecent
        '
        Me.mnuFileRecent.Name = "mnuFileRecent"
        Me.mnuFileRecent.Size = New System.Drawing.Size(180, 22)
        Me.mnuFileRecent.Text = "&Recent Files"
        '
        ' mnuFileSep1
        '
        Me.mnuFileSep1.Name = "mnuFileSep1"
        Me.mnuFileSep1.Size = New System.Drawing.Size(177, 6)
        '
        ' mnuFileExit
        '
        Me.mnuFileExit.Name = "mnuFileExit"
        Me.mnuFileExit.ShortcutKeys = CType(System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F4, System.Windows.Forms.Keys)
        Me.mnuFileExit.Size = New System.Drawing.Size(180, 22)
        Me.mnuFileExit.Text = "E&xit"
        '
        ' mnuEdit
        '
        Me.mnuEdit.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuEditCut, Me.mnuEditCopy, Me.mnuEditPaste, Me.mnuEditSelectAll})
        Me.mnuEdit.Name = "mnuEdit"
        Me.mnuEdit.Size = New System.Drawing.Size(39, 20)
        Me.mnuEdit.Text = "&Edit"
        '
        ' mnuEditCut
        '
        Me.mnuEditCut.Name = "mnuEditCut"
        Me.mnuEditCut.ShortcutKeys = CType(System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X, System.Windows.Forms.Keys)
        Me.mnuEditCut.Size = New System.Drawing.Size(180, 22)
        Me.mnuEditCut.Text = "Cu&t"
        '
        ' mnuEditCopy
        '
        Me.mnuEditCopy.Name = "mnuEditCopy"
        Me.mnuEditCopy.ShortcutKeys = CType(System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C, System.Windows.Forms.Keys)
        Me.mnuEditCopy.Size = New System.Drawing.Size(180, 22)
        Me.mnuEditCopy.Text = "&Copy"
        '
        ' mnuEditPaste
        '
        Me.mnuEditPaste.Name = "mnuEditPaste"
        Me.mnuEditPaste.ShortcutKeys = CType(System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.V, System.Windows.Forms.Keys)
        Me.mnuEditPaste.Size = New System.Drawing.Size(180, 22)
        Me.mnuEditPaste.Text = "&Paste"
        '
        ' mnuEditSelectAll
        '
        Me.mnuEditSelectAll.Name = "mnuEditSelectAll"
        Me.mnuEditSelectAll.ShortcutKeys = CType(System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.A, System.Windows.Forms.Keys)
        Me.mnuEditSelectAll.Size = New System.Drawing.Size(180, 22)
        Me.mnuEditSelectAll.Text = "Select &All"
        '
        ' mnuOptions
        '
        Me.mnuOptions.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuOptionsLanguage, Me.mnuOptionsSep1, Me.mnuOptionsPreferences})
        Me.mnuOptions.Name = "mnuOptions"
        Me.mnuOptions.Size = New System.Drawing.Size(61, 20)
        Me.mnuOptions.Text = "&Options"
        '
        ' mnuOptionsLanguage
        '
        Me.mnuOptionsLanguage.Name = "mnuOptionsLanguage"
        Me.mnuOptionsLanguage.Size = New System.Drawing.Size(180, 22)
        Me.mnuOptionsLanguage.Text = "&Language"
        '
        ' mnuOptionsSep1
        '
        Me.mnuOptionsSep1.Name = "mnuOptionsSep1"
        Me.mnuOptionsSep1.Size = New System.Drawing.Size(177, 6)
        '
        ' mnuOptionsPreferences
        '
        Me.mnuOptionsPreferences.Name = "mnuOptionsPreferences"
        Me.mnuOptionsPreferences.Size = New System.Drawing.Size(180, 22)
        Me.mnuOptionsPreferences.Text = "&Preferences..."
        '
        ' mnuHelp
        '
        Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuHelpAbout})
        Me.mnuHelp.Name = "mnuHelp"
        Me.mnuHelp.Size = New System.Drawing.Size(44, 20)
        Me.mnuHelp.Text = "&Help"
        '
        ' mnuHelpAbout
        '
        Me.mnuHelpAbout.Name = "mnuHelpAbout"
        Me.mnuHelpAbout.Size = New System.Drawing.Size(180, 22)
        Me.mnuHelpAbout.Text = "&About"
        '
        ' toolMain
        '
        Me.toolMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tbOpen, Me.tbOptions, Me.tbAbout})
        Me.toolMain.Location = New System.Drawing.Point(0, 24)
        Me.toolMain.Name = "toolMain"
        Me.toolMain.Size = New System.Drawing.Size(664, 25)
        Me.toolMain.TabIndex = 1
        '
        ' tbOpen
        '
        Me.tbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tbOpen.Name = "tbOpen"
        Me.tbOpen.Size = New System.Drawing.Size(40, 22)
        Me.tbOpen.Text = "Open"
        '
        ' tbOptions
        '
        Me.tbOptions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tbOptions.Name = "tbOptions"
        Me.tbOptions.Size = New System.Drawing.Size(53, 22)
        Me.tbOptions.Text = "Options"
        '
        ' tbAbout
        '
        Me.tbAbout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tbAbout.Name = "tbAbout"
        Me.tbAbout.Size = New System.Drawing.Size(47, 22)
        Me.tbAbout.Text = "About"
        '
        ' statusMain
        '
        Me.statusMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.statusState, Me.statusLang})
        Me.statusMain.Location = New System.Drawing.Point(0, 459)
        Me.statusMain.Name = "statusMain"
        Me.statusMain.Size = New System.Drawing.Size(664, 22)
        Me.statusMain.TabIndex = 2
        '
        ' statusState
        '
        Me.statusState.Name = "statusState"
        Me.statusState.Size = New System.Drawing.Size(569, 17)
        Me.statusState.Spring = True
        Me.statusState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.statusState.Text = "Ready"
        '
        ' statusLang
        '
        Me.statusLang.Name = "statusLang"
        Me.statusLang.Size = New System.Drawing.Size(80, 17)
        Me.statusLang.Text = "English (en)"
        '
        ' lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(12, 60)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(210, 25)
        Me.lblTitle.TabIndex = 3
        Me.lblTitle.Text = "VB.NET i18n Template"
        '
        ' lblIntro
        '
        Me.lblIntro.Location = New System.Drawing.Point(12, 92)
        Me.lblIntro.Name = "lblIntro"
        Me.lblIntro.Size = New System.Drawing.Size(640, 36)
        Me.lblIntro.TabIndex = 4
        Me.lblIntro.Text = "A reusable template for multilingual desktop applications."
        '
        ' lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(12, 140)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(67, 15)
        Me.lblName.TabIndex = 5
        Me.lblName.Text = "Your name:"
        '
        ' txtName
        '
        Me.txtName.Location = New System.Drawing.Point(12, 160)
        Me.txtName.Name = "txtName"
        Me.txtName.PlaceholderText = "Type your name here"
        Me.txtName.Size = New System.Drawing.Size(340, 23)
        Me.txtName.TabIndex = 6
        '
        ' btnGreet
        '
        Me.btnGreet.Location = New System.Drawing.Point(366, 159)
        Me.btnGreet.Name = "btnGreet"
        Me.btnGreet.Size = New System.Drawing.Size(130, 26)
        Me.btnGreet.TabIndex = 7
        Me.btnGreet.Text = "Greet"
        Me.btnGreet.UseVisualStyleBackColor = True
        '
        ' btnConfirm
        '
        Me.btnConfirm.Location = New System.Drawing.Point(506, 159)
        Me.btnConfirm.Name = "btnConfirm"
        Me.btnConfirm.Size = New System.Drawing.Size(146, 26)
        Me.btnConfirm.TabIndex = 8
        Me.btnConfirm.Text = "Reset..."
        Me.btnConfirm.UseVisualStyleBackColor = True
        '
        ' lblProgressCaption
        '
        Me.lblProgressCaption.AutoSize = True
        Me.lblProgressCaption.Location = New System.Drawing.Point(12, 208)
        Me.lblProgressCaption.Name = "lblProgressCaption"
        Me.lblProgressCaption.Size = New System.Drawing.Size(280, 15)
        Me.lblProgressCaption.TabIndex = 9
        Me.lblProgressCaption.Text = "Move the slider to see a formatted percentage:"
        '
        ' tbProgress
        '
        Me.tbProgress.Location = New System.Drawing.Point(10, 228)
        Me.tbProgress.Maximum = 100
        Me.tbProgress.Name = "tbProgress"
        Me.tbProgress.Size = New System.Drawing.Size(342, 45)
        Me.tbProgress.TabIndex = 10
        Me.tbProgress.TickFrequency = 10
        Me.tbProgress.Value = 50
        '
        ' lblProgress
        '
        Me.lblProgress.AutoSize = True
        Me.lblProgress.Location = New System.Drawing.Point(366, 240)
        Me.lblProgress.Name = "lblProgress"
        Me.lblProgress.Size = New System.Drawing.Size(78, 15)
        Me.lblProgress.TabIndex = 11
        Me.lblProgress.Text = "Progress: 50 %"
        '
        ' lblSummary
        '
        Me.lblSummary.Location = New System.Drawing.Point(12, 290)
        Me.lblSummary.Name = "lblSummary"
        Me.lblSummary.Size = New System.Drawing.Size(640, 40)
        Me.lblSummary.TabIndex = 12
        Me.lblSummary.Text = "Hello World"
        '
        ' dlgOpen
        '
        Me.dlgOpen.Filter = "All files (*.*)|*.*"
        Me.dlgOpen.Title = "Open File"
        '
        ' MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(664, 481)
        Me.Controls.Add(Me.lblSummary)
        Me.Controls.Add(Me.lblProgress)
        Me.Controls.Add(Me.tbProgress)
        Me.Controls.Add(Me.lblProgressCaption)
        Me.Controls.Add(Me.btnConfirm)
        Me.Controls.Add(Me.btnGreet)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblIntro)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.statusMain)
        Me.Controls.Add(Me.toolMain)
        Me.Controls.Add(Me.menuMain)
        Me.MainMenuStrip = Me.menuMain
        Me.MinimumSize = New System.Drawing.Size(680, 520)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "VB.NET i18n Template"

        Me.menuMain.ResumeLayout(False)
        Me.menuMain.PerformLayout()
        Me.toolMain.ResumeLayout(False)
        Me.toolMain.PerformLayout()
        Me.statusMain.ResumeLayout(False)
        Me.statusMain.PerformLayout()
        CType(Me.tbProgress, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents menuMain As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileOpen As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileRecent As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuFileExit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEdit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditCut As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditCopy As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditPaste As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditSelectAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuOptions As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuOptionsLanguage As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuOptionsSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuOptionsPreferences As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuHelp As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuHelpAbout As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents toolMain As System.Windows.Forms.ToolStrip
    Friend WithEvents tbOpen As System.Windows.Forms.ToolStripButton
    Friend WithEvents tbOptions As System.Windows.Forms.ToolStripButton
    Friend WithEvents tbAbout As System.Windows.Forms.ToolStripButton
    Friend WithEvents statusMain As System.Windows.Forms.StatusStrip
    Friend WithEvents statusState As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents statusLang As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblIntro As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents btnGreet As System.Windows.Forms.Button
    Friend WithEvents btnConfirm As System.Windows.Forms.Button
    Friend WithEvents lblProgressCaption As System.Windows.Forms.Label
    Friend WithEvents tbProgress As System.Windows.Forms.TrackBar
    Friend WithEvents lblProgress As System.Windows.Forms.Label
    Friend WithEvents lblSummary As System.Windows.Forms.Label
    Friend WithEvents dlgOpen As System.Windows.Forms.OpenFileDialog
    Friend WithEvents tips As System.Windows.Forms.ToolTip

End Class
