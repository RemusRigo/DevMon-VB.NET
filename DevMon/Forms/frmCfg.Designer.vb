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
      tbCardWidth = New TrackBar()
      lblCardWidth = New Label()
      tbCardHeight = New TrackBar()
      lblCardHeight = New Label()
      CType(nudInterval, ComponentModel.ISupportInitialize).BeginInit()
      CType(tbCardWidth, ComponentModel.ISupportInitialize).BeginInit()
      CType(tbCardHeight, ComponentModel.ISupportInitialize).BeginInit()
      SuspendLayout()
      ' 
      ' lblInterval
      ' 
      lblInterval.AutoSize = True
      lblInterval.Location = New Point(12, 9)
      lblInterval.Name = "lblInterval"
      lblInterval.Size = New Size(81, 15)
      lblInterval.TabIndex = 0
      lblInterval.Text = "Ping every (s):"
      ' 
      ' nudInterval
      ' 
      nudInterval.Location = New Point(119, 7)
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
      btnOk.FlatStyle = FlatStyle.Flat
      btnOk.Location = New Point(307, 140)
      btnOk.Name = "btnOk"
      btnOk.Size = New Size(90, 28)
      btnOk.TabIndex = 4
      btnOk.Text = "Ok"
      btnOk.UseVisualStyleBackColor = True
      ' 
      ' btnCancel
      ' 
      btnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.FlatStyle = FlatStyle.Flat
      btnCancel.Location = New Point(403, 140)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(90, 28)
      btnCancel.TabIndex = 5
      btnCancel.Text = "Cancel"
      btnCancel.UseVisualStyleBackColor = True
      ' 
      ' tbCardWidth
      ' 
      tbCardWidth.LargeChange = 25
      tbCardWidth.Location = New Point(109, 45)
      tbCardWidth.Maximum = 200
      tbCardWidth.Minimum = 75
      tbCardWidth.Name = "tbCardWidth"
      tbCardWidth.Size = New Size(384, 45)
      tbCardWidth.SmallChange = 5
      tbCardWidth.TabIndex = 7
      tbCardWidth.TickFrequency = 25
      tbCardWidth.Value = 100
      ' 
      ' lblCardWidth
      ' 
      lblCardWidth.AutoSize = True
      lblCardWidth.Location = New Point(12, 48)
      lblCardWidth.Name = "lblCardWidth"
      lblCardWidth.Size = New Size(78, 15)
      lblCardWidth.TabIndex = 6
      lblCardWidth.Text = "Card width: #"
      ' 
      ' tbCardHeight
      ' 
      tbCardHeight.LargeChange = 25
      tbCardHeight.Location = New Point(109, 86)
      tbCardHeight.Maximum = 200
      tbCardHeight.Minimum = 75
      tbCardHeight.Name = "tbCardHeight"
      tbCardHeight.Size = New Size(384, 45)
      tbCardHeight.SmallChange = 5
      tbCardHeight.TabIndex = 9
      tbCardHeight.TickFrequency = 25
      tbCardHeight.Value = 100
      ' 
      ' lblCardHeight
      ' 
      lblCardHeight.AutoSize = True
      lblCardHeight.Location = New Point(12, 89)
      lblCardHeight.Name = "lblCardHeight"
      lblCardHeight.Size = New Size(82, 15)
      lblCardHeight.TabIndex = 8
      lblCardHeight.Text = "Card height: #"
      ' 
      ' frmCfg
      ' 
      AcceptButton = btnOk
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      CancelButton = btnCancel
      ClientSize = New Size(505, 180)
      Controls.Add(tbCardHeight)
      Controls.Add(lblCardHeight)
      Controls.Add(tbCardWidth)
      Controls.Add(lblCardWidth)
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
      CType(tbCardWidth, ComponentModel.ISupportInitialize).EndInit()
      CType(tbCardHeight, ComponentModel.ISupportInitialize).EndInit()
      ResumeLayout(False)
      PerformLayout()
   End Sub
   Friend WithEvents lblInterval As Label
   Friend WithEvents nudInterval As NumericUpDown
   Friend WithEvents btnOk As RoundButton
   Friend WithEvents btnCancel As RoundButton
   Friend WithEvents tbCardWidth As TrackBar
   Friend WithEvents lblCardWidth As Label
   Friend WithEvents tbCardHeight As TrackBar
   Friend WithEvents lblCardHeight As Label
End Class
