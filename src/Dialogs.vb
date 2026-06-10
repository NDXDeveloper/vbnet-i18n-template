' ═══════════════════════════════════════════════════════════════════════════════
'  Dialogs.vb - Home-grown message dialogs with translated buttons.
'
'  The buttons of the system MessageBox (OK / Yes / No) are provided by the OS and
'  cannot be translated by our .lang system. To stay faithful to "every visible
'  string goes through Locale.*", this unit builds a tiny modal form in code whose
'  buttons are labelled from Locale.Button(...).
'
'  Public helpers:
'    Dialogs.Confirm(owner, message[, title])  -> Boolean   (Yes / No)
'    Dialogs.Info(owner, message[, title, btn]) -> (nothing) (OK / Close)
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Translated replacements for <see cref="MessageBox"/>.</summary>
Public Module Dialogs

    ''' <summary>
    ''' Yes / No confirmation. Returns True if the user chose Yes. The title
    ''' defaults to <c>[Dialog] ConfirmTitle</c>.
    ''' </summary>
    Public Function Confirm(owner As IWin32Window, message As String, Optional title As String = Nothing) As Boolean
        Dim t = If(title, Locale.Dialog("ConfirmTitle", "Confirmation"))
        Using f As New LocalizedDialogForm(message, t,
                New DialogButtonSpec(Locale.Button("Yes", "Yes"), DialogResult.Yes, isDefault:=True, isCancel:=False),
                New DialogButtonSpec(Locale.Button("No", "No"), DialogResult.No, isDefault:=False, isCancel:=True))
            Return f.ShowDialog(owner) = DialogResult.Yes
        End Using
    End Function

    ''' <summary>
    ''' Informational message with a single dismiss button. The title defaults to
    ''' <c>[Dialog] WelcomeTitle</c> and the button to <c>[Button] OK</c>.
    ''' </summary>
    Public Sub Info(owner As IWin32Window, message As String,
                    Optional title As String = Nothing, Optional buttonCaption As String = Nothing)
        Dim t = If(title, Locale.Dialog("WelcomeTitle", "Information"))
        Dim cap = If(buttonCaption, Locale.Button("OK", "OK"))
        Using f As New LocalizedDialogForm(message, t,
                New DialogButtonSpec(cap, DialogResult.OK, isDefault:=True, isCancel:=True))
            f.ShowDialog(owner)
        End Using
    End Sub

End Module

''' <summary>Describes one button of a <see cref="LocalizedDialogForm"/>.</summary>
Friend NotInheritable Class DialogButtonSpec
    Public ReadOnly Property Caption As String
    Public ReadOnly Property Result As DialogResult
    Public ReadOnly Property IsDefault As Boolean
    Public ReadOnly Property IsCancel As Boolean

    Public Sub New(caption As String, result As DialogResult, isDefault As Boolean, isCancel As Boolean)
        Me.Caption = caption
        Me.Result = result
        Me.IsDefault = isDefault
        Me.IsCancel = isCancel
    End Sub
End Class

''' <summary>
''' A minimal modal dialog built entirely in code: a word-wrapping message label
''' and one or more right-aligned buttons whose captions come from the caller
''' (already translated through Locale.*).
''' </summary>
Friend NotInheritable Class LocalizedDialogForm
    Inherits Form

    Public Sub New(message As String, title As String, ParamArray buttons As DialogButtonSpec())
        Const margin As Integer = 16
        Const gap As Integer = 8
        Const btnWidth As Integer = 88
        Const btnHeight As Integer = 28
        Const maxTextWidth As Integer = 380

        Text = title
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        AutoScaleMode = AutoScaleMode.Font

        Dim label As New Label() With {
            .AutoSize = True,
            .MaximumSize = New Size(maxTextWidth, 0),
            .Location = New Point(margin, margin),
            .Text = message
        }
        Controls.Add(label)

        Dim count = buttons.Length
        Dim rowWidth = count * btnWidth + (count - 1) * gap
        Dim textWidth = Math.Max(label.PreferredWidth, 200)

        Dim clientWidth = Math.Max(textWidth, rowWidth) + 2 * margin
        Dim buttonsTop = label.Bottom + margin + 4
        Dim clientHeight = buttonsTop + btnHeight + margin
        ClientSize = New Size(clientWidth, clientHeight)

        ' Lay buttons out right-aligned, in declaration order.
        Dim x = clientWidth - margin - rowWidth
        For Each spec In buttons
            Dim b As New Button() With {
                .Text = spec.Caption,
                .DialogResult = spec.Result,
                .Size = New Size(btnWidth, btnHeight),
                .Location = New Point(x, buttonsTop)
            }
            Controls.Add(b)
            If spec.IsDefault Then AcceptButton = b
            If spec.IsCancel Then CancelButton = b
            x += btnWidth + gap
        Next
    End Sub

End Class
