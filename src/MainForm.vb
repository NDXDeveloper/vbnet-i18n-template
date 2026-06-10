' ═══════════════════════════════════════════════════════════════════════════════
'  MainForm.vb - Main window of the VB.NET i18n Template.
'
'  Demonstrates every translation category exposed by LocaleManager: menus,
'  toolbar + tooltips, labels, a text box with a PlaceholderText, a status bar,
'  confirmation / welcome dialogs and formatted messages ({0}, {1} and a literal %).
'
'  Every visible string is applied through Locale.* in UpdateLocale, which is
'  called once at startup and again on every language change (hot reload).
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Public Class MainForm

    Private Const AppVersion As String = "1.0.0"
    Private Const AppAuthor As String = "Nicolas DEOUX"

    Private ReadOnly _recentFiles As New List(Of String)()

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ── Lifecycle ──────────────────────────────────────────────────────────────

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeLanguage()   ' restore the saved language (or detect the OS one)
        UpdateLocale()         ' apply it to every control
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not Dialogs.Confirm(Me, Locale.Dialog("ConfirmExit", "Are you sure you want to quit?")) Then
            e.Cancel = True
        End If
    End Sub

    ''' <summary>
    ''' Picks the language at startup, in priority order:
    '''   1. the language saved in the configuration (the user's last choice);
    '''   2. otherwise the OS language detected by LocaleManager;
    '''   3. otherwise English.
    ''' </summary>
    Private Sub InitializeLanguage()
        Dim lang = Config.Language                       ' empty until the user picks one
        If String.IsNullOrEmpty(lang) Then
            If Not String.IsNullOrEmpty(Locale.CurrentLanguage) AndAlso
               Locale.IndexOfLanguage(Locale.CurrentLanguage) >= 0 Then
                lang = Locale.CurrentLanguage            ' OS-detected
            Else
                lang = "en"
            End If
        End If
        Locale.LoadLanguage(lang)
    End Sub

    ' ── Localization ───────────────────────────────────────────────────────────

    ''' <summary>
    ''' Re-applies every visible string from the active language. Called once at
    ''' startup and again after each language change.
    ''' </summary>
    Public Sub UpdateLocale()
        Me.Text = Locale.Lbl("AppTitle", "VB.NET i18n Template")

        ' Menus
        mnuFile.Text = Locale.Menu("File", "&File")
        mnuFileOpen.Text = Locale.Menu("FileOpen", "&Open File...")
        mnuFileRecent.Text = Locale.Menu("FileRecent", "&Recent Files")
        mnuFileExit.Text = Locale.Menu("FileExit", "E&xit")
        mnuEdit.Text = Locale.Menu("Edit", "&Edit")
        mnuEditCut.Text = Locale.Menu("EditCut", "Cu&t")
        mnuEditCopy.Text = Locale.Menu("EditCopy", "&Copy")
        mnuEditPaste.Text = Locale.Menu("EditPaste", "&Paste")
        mnuEditSelectAll.Text = Locale.Menu("EditSelectAll", "Select &All")
        mnuOptions.Text = Locale.Menu("Options", "&Options")
        mnuOptionsLanguage.Text = Locale.Menu("OptionsLanguage", "&Language")
        mnuOptionsPreferences.Text = Locale.Menu("OptionsPreferences", "&Preferences...")
        mnuHelp.Text = Locale.Menu("Help", "&Help")
        mnuHelpAbout.Text = Locale.Menu("HelpAbout", "&About")

        ' Toolbar (caption + tooltip)
        tbOpen.Text = Locale.Button("Open", "Open")
        tbOpen.ToolTipText = Locale.Tooltip("Open", "Open a file")
        tbOptions.Text = Locale.Button("Options", "Options")
        tbOptions.ToolTipText = Locale.Tooltip("Options", "Open the options dialog")
        tbAbout.Text = Locale.Button("About", "About")
        tbAbout.ToolTipText = Locale.Tooltip("About", "About this application")

        ' Labels and input
        lblTitle.Text = Locale.Lbl("Title", "VB.NET i18n Template")
        lblIntro.Text = Locale.Lbl("Intro", "A reusable template for multilingual desktop applications.")
        lblName.Text = Locale.Lbl("Name", "Your name:")
        txtName.PlaceholderText = Locale.Lbl("NameHint", "Type your name here")
        tips.SetToolTip(txtName, Locale.Tooltip("Name", "Enter the name used in the greeting"))
        lblProgressCaption.Text = Locale.Lbl("Progress", "Move the slider to see a formatted percentage:")

        ' Buttons
        btnGreet.Text = Locale.Button("Greet", "Greet")
        tips.SetToolTip(btnGreet, Locale.Tooltip("Greet", "Show a personalized welcome message"))
        btnConfirm.Text = Locale.Button("Confirm", "Reset...")

        ' Open dialog
        dlgOpen.Title = Locale.Dialog("OpenFileTitle", "Open File")
        dlgOpen.Filter = Locale.Dialog("OpenFileFilter", "All files (*.*)|*.*")

        ' Dynamic / formatted content
        RebuildRecentMenu()
        UpdateLanguageMenu()
        UpdateProgressLabel()
        UpdateSummaryLabel()

        ' Status bar
        statusState.Text = Locale.Status("Ready", "Ready")
        statusLang.Text = $"{CurrentLanguageName()} ({Locale.CurrentLanguage})"
    End Sub

    Private Function CurrentLanguageName() As String
        Dim idx = Locale.IndexOfLanguage(Locale.CurrentLanguage)
        If idx >= 0 AndAlso idx < Locale.LanguageNames.Count Then
            Return Locale.LanguageNames(idx)
        End If
        Return Locale.CurrentLanguage
    End Function

    ' ── Language switching (menu + options dialog) ─────────────────────────────

    ''' <summary>
    ''' Rebuilds the Options ▸ Language submenu: one checkable item per available
    ''' language (sorted by display name), the current one ticked.
    ''' </summary>
    Private Sub UpdateLanguageMenu()
        mnuOptionsLanguage.DropDownItems.Clear()

        Dim names = Locale.LanguageNames
        Dim codes = Locale.AvailableLanguages

        ' Sort by display name, keeping the mapping to the language code.
        Dim order = Enumerable.Range(0, names.Count).
                               OrderBy(Function(i) names(i), StringComparer.CurrentCulture).
                               ToList()

        For Each idx In order
            Dim item As New ToolStripMenuItem(names(idx)) With {
                .Tag = codes(idx),
                .Checked = String.Equals(codes(idx), Locale.CurrentLanguage, StringComparison.OrdinalIgnoreCase)
            }
            AddHandler item.Click, AddressOf OnLanguageMenuItemClick
            mnuOptionsLanguage.DropDownItems.Add(item)
        Next
    End Sub

    Private Sub OnLanguageMenuItemClick(sender As Object, e As EventArgs)
        Dim item = TryCast(sender, ToolStripMenuItem)
        If item Is Nothing Then Return
        Dim code = TryCast(item.Tag, String)
        If String.IsNullOrEmpty(code) Then Return

        SwitchLanguage(code)

        ' Defer the full refresh: UpdateLocale rebuilds this very submenu, which
        ' would dispose the clicked item while it is still handling its own click.
        ' The status confirmation is set *after* UpdateLocale (which resets it).
        BeginInvoke(New Action(AddressOf RefreshAfterLanguageChange))
    End Sub

    ''' <summary>Loads a language and persists the choice (restored next launch).</summary>
    Private Sub SwitchLanguage(code As String)
        Locale.LoadLanguage(code)
        Config.Language = code      ' remember…
        Config.Save()               ' …and persist it now
    End Sub

    ''' <summary>Re-applies the UI, then shows the "language changed" confirmation.</summary>
    Private Sub RefreshAfterLanguageChange()
        UpdateLocale()
        statusState.Text = Locale.Status("LanguageChanged", "Language changed")
    End Sub

    ''' <summary>
    ''' Called by the Options dialog when the user applies a language. Switches,
    ''' persists, then refreshes both windows.
    ''' </summary>
    Private Sub OnOptionsLanguageApplied(sender As Object, e As EventArgs)
        Dim dlg = TryCast(sender, OptionsForm)
        If dlg Is Nothing Then Return

        Dim code = dlg.SelectedLanguageCode
        If Not String.IsNullOrEmpty(code) Then SwitchLanguage(code)

        RefreshAfterLanguageChange()    ' refresh the main window + status
        dlg.UpdateLocale()              ' refresh the dialog itself
    End Sub

    ' ── Formatted messages (demonstrate {0} string, {1} integer and a literal %) ──

    Private Sub UpdateProgressLabel()
        ' {0} = integer, then a literal percent sign (no escaping needed in .NET).
        lblProgress.Text = String.Format(Locale.Msg("ProgressFormat", "Progress: {0} %"), tbProgress.Value)
    End Sub

    Private Sub UpdateSummaryLabel()
        Dim userName = txtName.Text.Trim()
        If userName.Length = 0 Then userName = Locale.Dialog("DefaultName", "World")
        ' {0} = string, {1} = integer, {2} = integer, plus a literal percent sign.
        lblSummary.Text = String.Format(
            Locale.Msg("SummaryFormat", "Hello {0} — {1} character(s), {2} % done"),
            userName, userName.Length, tbProgress.Value)
    End Sub

    Private Sub OnProgressChanged(sender As Object, e As EventArgs) Handles tbProgress.ValueChanged
        UpdateProgressLabel()
        UpdateSummaryLabel()
    End Sub

    Private Sub OnNameChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged
        UpdateSummaryLabel()
    End Sub

    ' ── Recent files (dynamic, translated menu) ─────────────────────────────────

    Private Sub RebuildRecentMenu()
        mnuFileRecent.DropDownItems.Clear()

        If _recentFiles.Count = 0 Then
            Dim empty As New ToolStripMenuItem(Locale.Menu("NoRecentFiles", "(No recent files)")) With {
                .Enabled = False
            }
            mnuFileRecent.DropDownItems.Add(empty)
            Return
        End If

        For Each filePath In _recentFiles
            Dim item As New ToolStripMenuItem(Path.GetFileName(filePath)) With {.Tag = filePath}
            AddHandler item.Click, AddressOf OnRecentItemClick
            mnuFileRecent.DropDownItems.Add(item)
        Next

        mnuFileRecent.DropDownItems.Add(New ToolStripSeparator())

        Dim clear As New ToolStripMenuItem(Locale.Menu("ClearRecentFiles", "Clear Recent Files"))
        AddHandler clear.Click, AddressOf OnClearRecentClick
        mnuFileRecent.DropDownItems.Add(clear)
    End Sub

    Private Sub OnRecentItemClick(sender As Object, e As EventArgs)
        Dim item = TryCast(sender, ToolStripMenuItem)
        If item Is Nothing Then Return
        Dim filePath = TryCast(item.Tag, String)
        If filePath Is Nothing Then Return
        statusState.Text = String.Format(Locale.Status("FileOpened", "File opened: {0}"), Path.GetFileName(filePath))
    End Sub

    Private Sub OnClearRecentClick(sender As Object, e As EventArgs)
        If Dialogs.Confirm(Me, Locale.Dialog("ConfirmClear", "Do you really want to clear the recent files list?")) Then
            _recentFiles.Clear()
            statusState.Text = Locale.Status("RecentCleared", "Recent files cleared")
            ' Defer the rebuild: the Sender is the dynamic "Clear" item and would be
            ' disposed while still handling its own click.
            BeginInvoke(New Action(AddressOf RebuildRecentMenu))
        End If
    End Sub

    Private Sub OpenFile(filePath As String)
        _recentFiles.Remove(filePath)
        _recentFiles.Insert(0, filePath)
        While _recentFiles.Count > 8
            _recentFiles.RemoveAt(_recentFiles.Count - 1)
        End While
        RebuildRecentMenu()
        statusState.Text = String.Format(Locale.Status("FileOpened", "File opened: {0}"), Path.GetFileName(filePath))
    End Sub

    ' ── Menu / toolbar / button handlers ────────────────────────────────────────

    Private Sub OnOpenClick(sender As Object, e As EventArgs) Handles mnuFileOpen.Click, tbOpen.Click
        If dlgOpen.ShowDialog(Me) = DialogResult.OK Then OpenFile(dlgOpen.FileName)
    End Sub

    Private Sub OnExitClick(sender As Object, e As EventArgs) Handles mnuFileExit.Click
        Close()
    End Sub

    Private Sub OnCutClick(sender As Object, e As EventArgs) Handles mnuEditCut.Click
        txtName.Cut()
    End Sub

    Private Sub OnCopyClick(sender As Object, e As EventArgs) Handles mnuEditCopy.Click
        txtName.Copy()
    End Sub

    Private Sub OnPasteClick(sender As Object, e As EventArgs) Handles mnuEditPaste.Click
        txtName.Paste()
    End Sub

    Private Sub OnSelectAllClick(sender As Object, e As EventArgs) Handles mnuEditSelectAll.Click
        txtName.SelectAll()
        txtName.Focus()
    End Sub

    Private Sub OnPreferencesClick(sender As Object, e As EventArgs) Handles mnuOptionsPreferences.Click, tbOptions.Click
        Using dlg As New OptionsForm()
            AddHandler dlg.LanguageApplied, AddressOf OnOptionsLanguageApplied
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub OnGreetClick(sender As Object, e As EventArgs) Handles btnGreet.Click
        Dim userName = txtName.Text.Trim()
        If userName.Length = 0 Then userName = Locale.Dialog("DefaultName", "World")
        Dialogs.Info(Me,
            String.Format(Locale.Dialog("Welcome", "Welcome, {0}!"), userName),
            Locale.Dialog("WelcomeTitle", "Welcome"))
    End Sub

    Private Sub OnConfirmClick(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If Dialogs.Confirm(Me, Locale.Dialog("ConfirmReset", "Reset the name field?")) Then
            txtName.Clear()
            UpdateSummaryLabel()
            statusState.Text = Locale.Status("Ready", "Ready")
        End If
    End Sub

    Private Sub OnAboutClick(sender As Object, e As EventArgs) Handles mnuHelpAbout.Click, tbAbout.Click
        Dim nl = Environment.NewLine
        Dim text =
            Locale.GetString("About", "AppName", "VB.NET i18n Template") & " " &
            Locale.GetString("About", "Version", "Version") & " " & AppVersion & nl & nl &
            Locale.GetString("About", "Description",
                "A reusable template for multilingual VB.NET / WinForms desktop applications.") & nl & nl &
            Locale.GetString("About", "Author", "Author") & ": " & AppAuthor & nl &
            Locale.GetString("About", "License", "License") & ": MIT"

        Dialogs.Info(Me, text,
            Locale.GetString("About", "Title", "About"),
            Locale.Button("Close", "Close"))
    End Sub

End Class
