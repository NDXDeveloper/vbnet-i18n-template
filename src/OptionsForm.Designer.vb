' ═══════════════════════════════════════════════════════════════════════════════
'  OptionsForm.Designer.vb - Auto-generated-style layout for OptionsForm.
'
'  WinForms designer file (layout only). English captions are design-time
'  defaults; OptionsForm.UpdateLocale re-applies every string through Locale.*.
'
'  License: MIT (see LICENSE at the repository root).
' ═══════════════════════════════════════════════════════════════════════════════

Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OptionsForm
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.gbLanguage = New System.Windows.Forms.GroupBox()
        Me.lblLanguage = New System.Windows.Forms.Label()
        Me.cmbLanguage = New System.Windows.Forms.ComboBox()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnApply = New System.Windows.Forms.Button()

        Me.gbLanguage.SuspendLayout()
        Me.SuspendLayout()
        '
        ' gbLanguage
        '
        Me.gbLanguage.Controls.Add(Me.lblLanguage)
        Me.gbLanguage.Controls.Add(Me.cmbLanguage)
        Me.gbLanguage.Controls.Add(Me.lblHint)
        Me.gbLanguage.Location = New System.Drawing.Point(12, 12)
        Me.gbLanguage.Name = "gbLanguage"
        Me.gbLanguage.Size = New System.Drawing.Size(348, 120)
        Me.gbLanguage.TabIndex = 0
        Me.gbLanguage.TabStop = False
        Me.gbLanguage.Text = "Language"
        '
        ' lblLanguage
        '
        Me.lblLanguage.AutoSize = True
        Me.lblLanguage.Location = New System.Drawing.Point(16, 24)
        Me.lblLanguage.Name = "lblLanguage"
        Me.lblLanguage.Size = New System.Drawing.Size(62, 15)
        Me.lblLanguage.TabIndex = 0
        Me.lblLanguage.Text = "Language:"
        '
        ' cmbLanguage
        '
        Me.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLanguage.FormattingEnabled = True
        Me.cmbLanguage.Location = New System.Drawing.Point(16, 44)
        Me.cmbLanguage.Name = "cmbLanguage"
        Me.cmbLanguage.Size = New System.Drawing.Size(316, 23)
        Me.cmbLanguage.TabIndex = 1
        '
        ' lblHint
        '
        Me.lblHint.Location = New System.Drawing.Point(16, 76)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New System.Drawing.Size(316, 32)
        Me.lblHint.TabIndex = 2
        Me.lblHint.Text = "Changes apply instantly — no need to restart the application."
        '
        ' btnOK
        '
        Me.btnOK.Location = New System.Drawing.Point(108, 144)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(80, 28)
        Me.btnOK.TabIndex = 1
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Location = New System.Drawing.Point(192, 144)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 28)
        Me.btnCancel.TabIndex = 2
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        ' btnApply
        '
        Me.btnApply.Location = New System.Drawing.Point(276, 144)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(80, 28)
        Me.btnApply.TabIndex = 3
        Me.btnApply.Text = "Apply"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        ' OptionsForm
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(372, 184)
        Me.Controls.Add(Me.gbLanguage)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnApply)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "OptionsForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Options"

        Me.gbLanguage.ResumeLayout(False)
        Me.gbLanguage.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents gbLanguage As System.Windows.Forms.GroupBox
    Friend WithEvents lblLanguage As System.Windows.Forms.Label
    Friend WithEvents cmbLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents btnOK As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnApply As System.Windows.Forms.Button

End Class
