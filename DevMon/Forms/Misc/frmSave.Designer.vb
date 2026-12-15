<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSave
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()> _
   Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.  
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()> _
   Private Sub InitializeComponent()
      txtBoxSave = New TextBox()
      btnSave = New Button()
      SuspendLayout()
      ' 
      ' txtBoxSave
      ' 
      txtBoxSave.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      txtBoxSave.Location = New Point(12, 12)
      txtBoxSave.Name = "txtBoxSave"
      txtBoxSave.Size = New Size(460, 23)
      txtBoxSave.TabIndex = 0
      ' 
      ' btnSave
      ' 
      btnSave.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnSave.Location = New Point(368, 92)
      btnSave.Name = "btnSave"
      btnSave.Size = New Size(75, 23)
      btnSave.TabIndex = 1
      btnSave.Text = "Save"
      btnSave.UseVisualStyleBackColor = True
      ' 
      ' frmSave
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(484, 136)
      Controls.Add(btnSave)
      Controls.Add(txtBoxSave)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmSave"
      StartPosition = FormStartPosition.CenterParent
      Text = "Save Preset"
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents txtBoxSave As TextBox
   Friend WithEvents btnSave As Button
End Class
