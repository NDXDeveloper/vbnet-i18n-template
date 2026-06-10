' ═══════════════════════════════════════════════════════════════════════════════
'  OptionsForm.vb - Options dialog of the VB.NET i18n Template.
'
'  Hosts the language selector. The drop-down list is filled from
'  Locale.AvailableLanguages / Locale.LanguageNames, and switching language is
'  applied on the fly (no restart) through the LanguageApplied event, which the
'  main form handles so it can refresh every open window.
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On
Option Infer On

Imports System.Windows.Forms

Public Class OptionsForm

    ''' <summary>Raised when the user applies a language; the host wires the actual switch.</summary>
    Public Event LanguageApplied As EventHandler

    Private _initialLang As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub OptionsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitFromCurrent()
    End Sub

    ''' <summary>
    ''' Prepares the dialog from the active language: fills the list and selects the
    ''' current language. Remembers it so Cancel can revert a live preview.
    ''' </summary>
    Public Sub InitFromCurrent()
        _initialLang = Locale.CurrentLanguage
        PopulateLanguages()

        Dim idx = Locale.IndexOfLanguage(Locale.CurrentLanguage)
        If idx >= 0 AndAlso idx < cmbLanguage.Items.Count Then
            cmbLanguage.SelectedIndex = idx
        ElseIf cmbLanguage.Items.Count > 0 Then
            cmbLanguage.SelectedIndex = 0
        End If

        UpdateLocale()
    End Sub

    Private Sub PopulateLanguages()
        cmbLanguage.BeginUpdate()
        Try
            cmbLanguage.Items.Clear()
            ' AvailableLanguages and LanguageNames are parallel lists, so the combo
            ' index maps 1:1 to a language code.
            For Each langName In Locale.LanguageNames
                cmbLanguage.Items.Add(langName)
            Next
        Finally
            cmbLanguage.EndUpdate()
        End Try
    End Sub

    ''' <summary>ISO code currently selected in the combo (e.g. "en", "fr"), or "".</summary>
    Public ReadOnly Property SelectedLanguageCode As String
        Get
            Dim i = cmbLanguage.SelectedIndex
            If i >= 0 AndAlso i < Locale.AvailableLanguages.Count Then
                Return Locale.AvailableLanguages(i)
            End If
            Return ""
        End Get
    End Property

    ''' <summary>Re-applies every visible string from the active language.</summary>
    Public Sub UpdateLocale()
        Me.Text = Locale.GetString("Options", "Title", "Options")
        gbLanguage.Text = Locale.GetString("Options", "LanguageGroup", "Language")
        lblLanguage.Text = Locale.GetString("Options", "Language", "Language:")
        lblHint.Text = Locale.GetString("Options", "Hint",
            "Changes apply instantly — no need to restart the application.")
        btnOK.Text = Locale.Button("OK", "OK")
        btnCancel.Text = Locale.Button("Cancel", "Cancel")
        btnApply.Text = Locale.Button("Apply", "Apply")
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        RaiseEvent LanguageApplied(Me, EventArgs.Empty)
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        RaiseEvent LanguageApplied(Me, EventArgs.Empty)
        DialogResult = DialogResult.OK
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' Revert to the language that was active when the dialog opened.
        If Not String.IsNullOrEmpty(_initialLang) AndAlso
           Not String.Equals(Locale.CurrentLanguage, _initialLang, StringComparison.OrdinalIgnoreCase) Then
            Dim idx = Locale.IndexOfLanguage(_initialLang)
            If idx >= 0 AndAlso idx < cmbLanguage.Items.Count Then cmbLanguage.SelectedIndex = idx
            RaiseEvent LanguageApplied(Me, EventArgs.Empty)
        End If
        DialogResult = DialogResult.Cancel
    End Sub

End Class
