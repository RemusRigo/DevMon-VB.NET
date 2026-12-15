'--------------------------------------------------------------------------------------------------
' frmPassword: Asks for the password of an encrypted preset
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

''' <summary>Password prompt. The check function is called on Ok; while it returns False the prompt
''' stays open and shows the error, so the user can retry or cancel.</summary>
<System.ComponentModel.DesignerCategory("Code")>
Public Class frmPassword
   Inherits Form

   Private ReadOnly _check As Func(Of String, String)
   Private ReadOnly lblPrompt As New Label With {.AutoSize = False, .Location = New Point(12, 12), .Size = New Size(316, 34)}
   Private ReadOnly txtBoxPsw As New CueTextBox With {.Location = New Point(12, 50), .Size = New Size(316, 23), .UseSystemPasswordChar = True}
   Private ReadOnly lblError As New Label With {.AutoSize = False, .Location = New Point(12, 78), .Size = New Size(316, 18)}
   Private WithEvents btnOk As New RoundButton With {.Text = "Ok", .Location = New Point(142, 102), .Size = New Size(90, 28)}
   Private ReadOnly btnCancel As New RoundButton With {.Text = "Cancel", .Location = New Point(238, 102), .Size = New Size(90, 28), .DialogResult = DialogResult.Cancel}

   ''' <param name="fileName">Shown in the prompt.</param>
   ''' <param name="check">Called with the password on Ok: returns Nothing if accepted, otherwise the error to show.</param>
   Public Sub New(fileName As String, check As Func(Of String, String))
      _check = check
      Text = "Password"
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      ShowInTaskbar = False
      ShowIcon = False
      StartPosition = FormStartPosition.CenterParent
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(340, 142)
      lblPrompt.Text = $"'{fileName}' is encrypted. Enter its password:"
      txtBoxPsw.Cue = Glyphs.Lock & " Password"
      Controls.AddRange({lblPrompt, txtBoxPsw, lblError, btnOk, btnCancel})
      AcceptButton = btnOk
      CancelButton = btnCancel
   End Sub

   Private Sub frmPassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      btnOk.Glyph = Glyphs.Ok
      btnCancel.Glyph = Glyphs.Cancel
      Theme.Apply(Me)
      lblError.ForeColor = Theme.Current.Offline
   End Sub

   ''' <summary>The accepted password (read it after DialogResult.OK).</summary>
   Public ReadOnly Property Password As String
      Get
         Return txtBoxPsw.Text
      End Get
   End Property

   Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
      If txtBoxPsw.Text = "" Then
         lblError.Text = "Enter the password."
         txtBoxPsw.Focus()
         Return
      End If
      Cursor = Cursors.WaitCursor                  ' deriving the key takes a moment
      Dim err = _check(txtBoxPsw.Text)
      Cursor = Cursors.Default
      If err Is Nothing Then
         DialogResult = DialogResult.OK
      Else
         lblError.Text = err
         txtBoxPsw.Focus()
         txtBoxPsw.SelectAll()
      End If
   End Sub

End Class
