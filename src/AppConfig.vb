' ═══════════════════════════════════════════════════════════════════════════════
'  AppConfig.vb - Minimal persistent application configuration.
'
'  Stores settings as an INI file in the per-user roaming application data folder:
'      %APPDATA%\VbNetI18nTemplate\config.ini
'
'  Reduced to what the template needs: a single persisted setting, the chosen UI
'  language. Kept small and easy to extend — add fields and read/write them in
'  Load/Save exactly like Language.
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On
Option Infer On

Imports System.IO

''' <summary>
''' Persistent per-user settings, backed by an INI file under
''' <c>%APPDATA%\VbNetI18nTemplate\config.ini</c>.
''' </summary>
Public NotInheritable Class AppConfig

    Private Const AppId As String = "VbNetI18nTemplate"
    Private Const ConfigFileName As String = "config.ini"
    Private Const SectionGeneral As String = "General"
    Private Const KeyLanguage As String = "Language"

    Private _language As String = ""        ' empty = no preference yet (auto-detect)
    Private _modified As Boolean = False

    Public Sub New()
        ConfigFilePath = Path.Combine(GetConfigDir(), ConfigFileName)
        Load()
    End Sub

    ''' <summary>Full path of the INI file actually used.</summary>
    Public ReadOnly Property ConfigFilePath As String

    ''' <summary>True when a setting changed since the last load/save.</summary>
    Public ReadOnly Property Modified As Boolean
        Get
            Return _modified
        End Get
    End Property

    ''' <summary>
    ''' Saved UI language code, e.g. <c>"en"</c> or <c>"fr"</c>. An empty string
    ''' means "no preference yet": detect the OS language at startup.
    ''' </summary>
    Public Property Language As String
        Get
            Return _language
        End Get
        Set(value As String)
            Dim v = If(value, "")
            If String.Equals(_language, v, StringComparison.Ordinal) Then Return
            _language = v
            _modified = True
        End Set
    End Property

    Private Shared Function GetConfigDir() As String
        Dim appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        Return Path.Combine(appData, AppId)
    End Function

    ''' <summary>Reads the INI file into memory (keeps defaults if it does not exist yet).</summary>
    Public Sub Load()
        If Not File.Exists(ConfigFilePath) Then Return   ' nothing saved yet: keep defaults

        Try
            Dim inSection = False
            For Each raw In File.ReadAllLines(ConfigFilePath, Text.Encoding.UTF8)
                Dim line = raw.Trim()
                If line.Length = 0 OrElse line(0) = ";"c Then Continue For

                If line(0) = "["c AndAlso line.EndsWith("]", StringComparison.Ordinal) Then
                    Dim name = line.Substring(1, line.Length - 2).Trim()
                    inSection = String.Equals(name, SectionGeneral, StringComparison.OrdinalIgnoreCase)
                    Continue For
                End If

                If Not inSection Then Continue For

                Dim eq = line.IndexOf("="c)
                If eq < 0 Then Continue For

                Dim key = line.Substring(0, eq).Trim()
                Dim value = line.Substring(eq + 1).Trim()
                If String.Equals(key, KeyLanguage, StringComparison.OrdinalIgnoreCase) Then
                    _language = value
                End If
            Next
            _modified = False
        Catch
            ' Ignore an unreadable/corrupt config and keep defaults.
        End Try
    End Sub

    ''' <summary>Writes the current settings back to the INI file.</summary>
    Public Sub Save()
        Try
            Dim dir = GetConfigDir()
            If Not Directory.Exists(dir) Then Directory.CreateDirectory(dir)

            Dim sb As New Text.StringBuilder()
            sb.AppendLine("; VB.NET i18n Template - user configuration")
            sb.AppendLine("[" & SectionGeneral & "]")
            sb.AppendLine(KeyLanguage & "=" & _language)

            File.WriteAllText(ConfigFilePath, sb.ToString(), New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False))
            _modified = False
        Catch
            ' Ignore write errors (e.g. a read-only profile directory).
        End Try
    End Sub

End Class

''' <summary>Process-wide access to the persistent configuration (created on first use).</summary>
Public Module ConfigModule

    Private _config As AppConfig

    ''' <summary>The global <see cref="AppConfig"/> instance.</summary>
    Public ReadOnly Property Config As AppConfig
        Get
            If _config Is Nothing Then _config = New AppConfig()
            Return _config
        End Get
    End Property

End Module
