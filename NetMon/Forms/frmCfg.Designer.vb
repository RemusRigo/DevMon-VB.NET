<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCfg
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
      lblInterval = New Label()
      nudInterval = New NumericUpDown()
      btnOk = New RoundButton()
      btnCancel = New RoundButton()
      CType(nudInterval, ComponentModel.ISupportInitialize).BeginInit()
      SuspendLayout()
      '
      ' lblInterval
      '
      lblInterval.AutoSize = True
      lblInterval.Location = New Point(12, 19)
      lblInterval.Name = "lblInterval"
      lblInterval.Size = New Size(84, 15)
      lblInterval.TabIndex = 0
      lblInterval.Text = "Ping every (s):"
      '
      ' nudInterval
      '
      nudInterval.Location = New Point(120, 16)
      nudInterval.Maximum = New Decimal(New Integer() {3600, 0, 0, 0})
      nudInterval.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
      nudInterval.Name = "nudInterval"
      nudInterval.Size = New Size(70, 23)
      nudInterval.TabIndex = 1
      nudInterval.Value = New Decimal(New Integer() {5, 0, 0, 0})
      '
      ' btnOk
      '
      btnOk.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnOk.Location = New Point(86, 64)
      btnOk.Name = "btnOk"
      btnOk.Size = New Size(90, 28)
      btnOk.TabIndex = 2
      btnOk.Text = "Ok"
      btnOk.UseVisualStyleBackColor = True
      '
      ' btnCancel
      '
      btnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.Location = New Point(182, 64)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(90, 28)
      btnCancel.TabIndex = 3
      btnCancel.Text = "Cancel"
      btnCancel.UseVisualStyleBackColor = True
      '
      ' frmCfg
      '
      AcceptButton = btnOk
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      CancelButton = btnCancel
      ClientSize = New Size(284, 104)
      Controls.Add(btnCancel)
      Controls.Add(btnOk)
      Controls.Add(nudInterval)
      Controls.Add(lblInterval)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmCfg"
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterParent
      Text = "Settings"
      CType(nudInterval, ComponentModel.ISupportInitialize).EndInit()
      ResumeLayout(False)
      PerformLayout()
   End Sub
   Friend WithEvents lblInterval As Label
   Friend WithEvents nudInterval As NumericUpDown
   Friend WithEvents btnOk As RoundButton
   Friend WithEvents btnCancel As RoundButton
End Class
