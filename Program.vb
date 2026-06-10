' ═══════════════════════════════════════════════════════════════════════════════
'  Program.vb - Application entry point.
'
'  Modern WinForms startup: a custom Sub Main (the project uses
'  MyType=WindowsFormsWithCustomSubMain) that calls the generated
'  ApplicationConfiguration.Initialize() before running the main form.
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On

Imports System.Windows.Forms

Module Program

    <STAThread()>
    Public Sub Main()
        ' Equivalent of the generated ApplicationConfiguration.Initialize(): enable
        ' visual styles, GDI+ text rendering and per-monitor high-DPI awareness.
        ' The VB source generator only emits ApplicationConfiguration when the VB
        ' application framework owns startup; this template uses a custom Sub Main
        ' (MyType=WindowsFormsWithCustomSubMain), so we call the same APIs directly.
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.Run(New MainForm())
    End Sub

End Module
