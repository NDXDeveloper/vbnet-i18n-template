' ═══════════════════════════════════════════════════════════════════════════════
'  LocaleManager.vb - Internationalization (i18n) support.
'
'  Part of the VB.NET i18n Template.
'
'  This unit provides multi-language support for the application. Translations are
'  stored in .lang files (INI format) in the locale folder, parsed by a small
'  home-grown INI reader (NO NuGet, NO satellite assemblies, NO ResourceManager).
'
'  ───────────────────────────────────────────────────────────────────────────────
'  Author: Nicolas DEOUX (NDXDev@gmail.com).
'
'  The public API (the LocaleManager class, the global Locale property and the _T
'  shortcut) is the stable contract of this engine — keep it unchanged so .lang
'  files and forms stay compatible.
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms

''' <summary>
''' Loads translations from <c>.lang</c> (INI) files and answers lookups by
''' <c>(Section, Key)</c>. One language is loaded at a time.
''' </summary>
Public NotInheritable Class LocaleManager

    ' Parsed content of the currently loaded language:
    '   section (case-insensitive) -> ( key (case-insensitive) -> value )
    Private _data As Dictionary(Of String, Dictionary(Of String, String))

    Private _currentLang As String = "en"
    Private ReadOnly _langPath As String
    Private ReadOnly _availableLanguages As New List(Of String)()
    Private ReadOnly _languageNames As New List(Of String)()

    Public Sub New()
        _data = NewSectionTable()
        _langPath = ResolveLangPath()

        ' Discover the bundled languages, then load the OS language (English if the
        ' detected one is not bundled). A saved preference, if any, is applied later
        ' by each form's InitializeLanguage().
        ScanAvailableLanguages()
        LoadLanguage(DetectOSLanguage())
    End Sub

    ' ── Path resolution ──────────────────────────────────────────────────────────

    ''' <summary>
    ''' Finds the locale folder next to the executable: <c>locale\</c> first, then
    ''' <c>lang\</c> as a fallback. Defaults to <c>locale\</c> even if missing.
    ''' </summary>
    Private Shared Function ResolveLangPath() As String
        Dim exeDir = Application.StartupPath

        Dim localeDir = Path.Combine(exeDir, "locale")
        If Directory.Exists(localeDir) Then Return localeDir

        Dim langDir = Path.Combine(exeDir, "lang")
        If Directory.Exists(langDir) Then Return langDir

        Return localeDir
    End Function

    ''' <summary>Resolved locale folder (handy for debugging).</summary>
    Public ReadOnly Property LangPath As String
        Get
            Return _langPath
        End Get
    End Property

    ' ── Language discovery ─────────────────────────────────────────────────────

    Private Sub ScanAvailableLanguages()
        _availableLanguages.Clear()
        _languageNames.Clear()

        ' English is always available as the fallback language and comes first.
        _availableLanguages.Add("en")
        _languageNames.Add("English")

        If Not Directory.Exists(_langPath) Then Return

        For Each file In Directory.EnumerateFiles(_langPath, "*.lang")
            Dim code = Path.GetFileNameWithoutExtension(file).ToLowerInvariant()
            If code = "en" Then Continue For   ' already added above

            ' Read just the [Language] Name header to label the entry.
            Try
                Dim table = ParseFile(file)
                Dim name = ReadValue(table, "Language", "Name", code)
                _availableLanguages.Add(code)
                _languageNames.Add(name)
            Catch
                ' Ignore an unreadable file and skip it.
            End Try
        Next
    End Sub

    ' ── Public properties ──────────────────────────────────────────────────────

    ''' <summary>Active language code, e.g. <c>"fr"</c>.</summary>
    Public ReadOnly Property CurrentLanguage As String
        Get
            Return _currentLang
        End Get
    End Property

    ''' <summary>Available language codes, English first, e.g. <c>["en", "fr"]</c>.</summary>
    Public ReadOnly Property AvailableLanguages As IReadOnlyList(Of String)
        Get
            Return _availableLanguages
        End Get
    End Property

    ''' <summary>
    ''' Display names parallel to <see cref="AvailableLanguages"/>, e.g.
    ''' <c>["English", "French - Français"]</c>.
    ''' </summary>
    Public ReadOnly Property LanguageNames As IReadOnlyList(Of String)
        Get
            Return _languageNames
        End Get
    End Property

    ''' <summary>
    ''' Index of a language code in <see cref="AvailableLanguages"/>, or -1.
    ''' Convenience helper because <see cref="IReadOnlyList(Of String)"/> has no
    ''' <c>IndexOf</c>.
    ''' </summary>
    Public Function IndexOfLanguage(code As String) As Integer
        If code Is Nothing Then Return -1
        For i = 0 To _availableLanguages.Count - 1
            If String.Equals(_availableLanguages(i), code, StringComparison.OrdinalIgnoreCase) Then
                Return i
            End If
        Next
        Return -1
    End Function

    ' ── Loading ─────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Loads a language by code (e.g. <c>"en"</c>, <c>"fr"</c>). Falls back to
    ''' English if the requested file is missing. Returns True on success.
    ''' </summary>
    Public Function LoadLanguage(code As String) As Boolean
        If TryLoad(code) Then Return True

        ' Requested language not found: fall back to English.
        If Not String.Equals(code, "en", StringComparison.OrdinalIgnoreCase) Then
            Return TryLoad("en")
        End If

        Return False
    End Function

    Private Function TryLoad(code As String) As Boolean
        If String.IsNullOrEmpty(code) Then Return False

        Dim filePath = Path.Combine(_langPath, code.ToLowerInvariant() & ".lang")
        If Not File.Exists(filePath) Then Return False

        Try
            _data = ParseFile(filePath)
            _currentLang = code.ToLowerInvariant()
            Return True
        Catch
            Return False
        End Try
    End Function

    ' ── Lookups ───────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Translated string for <paramref name="section"/>/<paramref name="key"/>.
    ''' Returns <paramref name="defaultValue"/> when the key is missing or empty,
    ''' so the UI never breaks.
    ''' </summary>
    Public Function GetString(section As String, key As String, Optional defaultValue As String = "") As String
        Dim value = ReadValue(_data, section, key, Nothing)
        If String.IsNullOrEmpty(value) Then Return defaultValue
        Return value
    End Function

    ' Per-section shortcuts. Lbl maps to [Label] and Msg to [Message] because
    ' Label and Message are WinForms / framework type names.
    Public Function Menu(key As String, Optional defaultValue As String = "") As String
        Return GetString("Menu", key, defaultValue)
    End Function

    Public Function Dialog(key As String, Optional defaultValue As String = "") As String
        Return GetString("Dialog", key, defaultValue)
    End Function

    Public Function Status(key As String, Optional defaultValue As String = "") As String
        Return GetString("Status", key, defaultValue)
    End Function

    Public Function Button(key As String, Optional defaultValue As String = "") As String
        Return GetString("Button", key, defaultValue)
    End Function

    Public Function Tooltip(key As String, Optional defaultValue As String = "") As String
        Return GetString("Tooltip", key, defaultValue)
    End Function

    Public Function Lbl(key As String, Optional defaultValue As String = "") As String
        Return GetString("Label", key, defaultValue)
    End Function

    Public Function Msg(key As String, Optional defaultValue As String = "") As String
        Return GetString("Message", key, defaultValue)
    End Function

    ' ── OS detection ──────────────────────────────────────────────────────────

    ''' <summary>
    ''' Two-letter UI language of Windows (e.g. <c>"fr"</c>) via
    ''' <see cref="CultureInfo.CurrentUICulture"/>. Returns that code if a matching
    ''' .lang file exists, otherwise <c>"en"</c>.
    ''' </summary>
    Private Function DetectOSLanguage() As String
        Dim code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant()
        If String.IsNullOrEmpty(code) Then Return "en"
        If File.Exists(Path.Combine(_langPath, code & ".lang")) Then Return code
        Return "en"
    End Function

    ' ── Home-grown INI parser ────────────────────────────────────────────────────

    Private Shared Function NewSectionTable() As Dictionary(Of String, Dictionary(Of String, String))
        Return New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Parses an INI-style .lang file into a section -> (key -> value) table.
    ''' Rules: lines whose first non-blank char is ';' are comments; '[Section]'
    ''' starts a section; 'Key=Value' adds an entry (split on the first '='); blank
    ''' lines are ignored. Section and key names are case-insensitive. Files are
    ''' read as UTF-8 (a BOM, if present, is stripped automatically).
    ''' </summary>
    Private Shared Function ParseFile(path As String) As Dictionary(Of String, Dictionary(Of String, String))
        Dim table = NewSectionTable()
        Dim current As Dictionary(Of String, String) = Nothing

        For Each raw In File.ReadAllLines(path, Text.Encoding.UTF8)
            Dim line = raw.Trim()
            If line.Length = 0 Then Continue For
            If line(0) = ";"c Then Continue For                       ' comment

            If line(0) = "["c AndAlso line.EndsWith("]", StringComparison.Ordinal) Then
                Dim sectionName = line.Substring(1, line.Length - 2).Trim()
                If Not table.TryGetValue(sectionName, current) Then
                    current = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
                    table(sectionName) = current
                End If
                Continue For
            End If

            Dim eq = line.IndexOf("="c)
            If eq < 0 Then Continue For                               ' not a Key=Value line

            ' Keys outside any section are ignored (defensive; .lang files always
            ' open with [Language]).
            If current Is Nothing Then Continue For

            Dim key = line.Substring(0, eq).Trim()
            Dim value = line.Substring(eq + 1).Trim()
            If key.Length > 0 Then current(key) = value
        Next

        Return table
    End Function

    Private Shared Function ReadValue(table As Dictionary(Of String, Dictionary(Of String, String)),
                                      section As String, key As String, defaultValue As String) As String
        Dim sec As Dictionary(Of String, String) = Nothing
        If table.TryGetValue(section, sec) Then
            Dim value As String = Nothing
            If sec.TryGetValue(key, value) Then Return value
        End If
        Return defaultValue
    End Function

End Class

''' <summary>
''' Process-wide access to the localization engine. <c>Locale</c> is a lazily
''' created singleton; <c>_T</c> is a free-function shortcut for
''' <see cref="LocaleManager.GetString"/>.
''' </summary>
Public Module LocaleModule

    Private _locale As LocaleManager

    ''' <summary>The global <see cref="LocaleManager"/> (created on first use).</summary>
    Public ReadOnly Property Locale As LocaleManager
        Get
            If _locale Is Nothing Then _locale = New LocaleManager()
            Return _locale
        End Get
    End Property

    ''' <summary>Shortcut: <c>_T("About", "Title", "About")</c>.</summary>
    Public Function _T(section As String, key As String, Optional defaultValue As String = "") As String
        Return Locale.GetString(section, key, defaultValue)
    End Function

End Module
