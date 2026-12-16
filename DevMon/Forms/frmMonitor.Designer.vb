<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMonitor
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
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

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()>
   Private Sub InitializeComponent()
      components = New ComponentModel.Container()
      pnlDisplay = New FlowLayoutPanel()
      pnlOptions = New Panel()
      btnSettings = New RoundButton()
      btnTheme = New RoundButton()
      btnDevices = New RoundButton()
      btnLoad = New RoundButton()
      pnlInfo = New Panel()
      rbtnAll = New RadioButton()
      rbtnOffline = New RadioButton()
      rbtnOnline = New RadioButton()
      lblOffline = New Label()
      lblOnline = New Label()
      tipCards = New ToolTip(components)
      btnSwitch = New RoundButton()
      pnlOptions.SuspendLayout()
      pnlInfo.SuspendLayout()
      SuspendLayout()
      ' 
      ' pnlDisplay
      ' 
      pnlDisplay.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pnlDisplay.AutoScroll = True
      pnlDisplay.Location = New Point(3, 41)
      pnlDisplay.Name = "pnlDisplay"
      pnlDisplay.Padding = New Padding(6)
      pnlDisplay.Size = New Size(790, 366)
      pnlDisplay.TabIndex = 1
      ' 
      ' pnlOptions
      ' 
      pnlOptions.Controls.Add(btnSettings)
      pnlOptions.Controls.Add(btnTheme)
      pnlOptions.Controls.Add(btnDevices)
      pnlOptions.Controls.Add(btnLoad)
      pnlOptions.Dock = DockStyle.Top
      pnlOptions.Location = New Point(0, 0)
      pnlOptions.Name = "pnlOptions"
      pnlOptions.Size = New Size(800, 35)
      pnlOptions.TabIndex = 2
      ' 
      ' btnSettings
      ' 
      btnSettings.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      btnSettings.FlatStyle = FlatStyle.Flat
      btnSettings.Location = New Point(732, 4)
      btnSettings.Name = "btnSettings"
      btnSettings.Size = New Size(28, 28)
      btnSettings.TabIndex = 3
      btnSettings.UseVisualStyleBackColor = True
      ' 
      ' btnTheme
      ' 
      btnTheme.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      btnTheme.FlatStyle = FlatStyle.Flat
      btnTheme.Location = New Point(766, 4)
      btnTheme.Name = "btnTheme"
      btnTheme.Size = New Size(28, 28)
      btnTheme.TabIndex = 2
      btnTheme.UseVisualStyleBackColor = True
      ' 
      ' btnDevices
      ' 
      btnDevices.FlatStyle = FlatStyle.Flat
      btnDevices.Location = New Point(102, 4)
      btnDevices.Name = "btnDevices"
      btnDevices.Size = New Size(96, 28)
      btnDevices.TabIndex = 1
      btnDevices.Text = "Devices"
      btnDevices.UseVisualStyleBackColor = True
      ' 
      ' btnLoad
      ' 
      btnLoad.FlatStyle = FlatStyle.Flat
      btnLoad.Location = New Point(6, 4)
      btnLoad.Name = "btnLoad"
      btnLoad.Size = New Size(90, 28)
      btnLoad.TabIndex = 0
      btnLoad.Text = "Load"
      btnLoad.UseVisualStyleBackColor = True
      ' 
      ' pnlInfo
      ' 
      pnlInfo.Controls.Add(btnSwitch)
      pnlInfo.Controls.Add(rbtnAll)
      pnlInfo.Controls.Add(rbtnOffline)
      pnlInfo.Controls.Add(rbtnOnline)
      pnlInfo.Controls.Add(lblOffline)
      pnlInfo.Controls.Add(lblOnline)
      pnlInfo.Dock = DockStyle.Bottom
      pnlInfo.Location = New Point(0, 413)
      pnlInfo.Name = "pnlInfo"
      pnlInfo.Size = New Size(800, 37)
      pnlInfo.TabIndex = 3
      ' 
      ' rbtnAll
      ' 
      rbtnAll.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      rbtnAll.AutoSize = True
      rbtnAll.Checked = True
      rbtnAll.Location = New Point(714, 11)
      rbtnAll.Name = "rbtnAll"
      rbtnAll.Size = New Size(39, 19)
      rbtnAll.TabIndex = 4
      rbtnAll.TabStop = True
      rbtnAll.Text = "All"
      rbtnAll.UseVisualStyleBackColor = True
      ' 
      ' rbtnOffline
      ' 
      rbtnOffline.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      rbtnOffline.AutoSize = True
      rbtnOffline.Location = New Point(645, 11)
      rbtnOffline.Name = "rbtnOffline"
      rbtnOffline.Size = New Size(61, 19)
      rbtnOffline.TabIndex = 3
      rbtnOffline.Text = "Offline"
      rbtnOffline.UseVisualStyleBackColor = True
      ' 
      ' rbtnOnline
      ' 
      rbtnOnline.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      rbtnOnline.AutoSize = True
      rbtnOnline.Location = New Point(577, 11)
      rbtnOnline.Name = "rbtnOnline"
      rbtnOnline.Size = New Size(60, 19)
      rbtnOnline.TabIndex = 2
      rbtnOnline.Text = "Online"
      rbtnOnline.UseVisualStyleBackColor = True
      ' 
      ' lblOffline
      ' 
      lblOffline.AutoSize = True
      lblOffline.Location = New Point(125, 13)
      lblOffline.Name = "lblOffline"
      lblOffline.Size = New Size(56, 15)
      lblOffline.TabIndex = 1
      lblOffline.Text = "Offline: #"
      ' 
      ' lblOnline
      ' 
      lblOnline.AutoSize = True
      lblOnline.Location = New Point(12, 13)
      lblOnline.Name = "lblOnline"
      lblOnline.Size = New Size(55, 15)
      lblOnline.TabIndex = 0
      lblOnline.Text = "Online: #"
      ' 
      ' btnSwitch
      ' 
      btnSwitch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnSwitch.FlatStyle = FlatStyle.Flat
      btnSwitch.Location = New Point(766, 6)
      btnSwitch.Name = "btnSwitch"
      btnSwitch.Size = New Size(28, 28)
      btnSwitch.TabIndex = 4
      tipCards.SetToolTip(btnSwitch, "Switch between Host and Description")
      btnSwitch.UseVisualStyleBackColor = True
      ' 
      ' frmMonitor
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(800, 450)
      Controls.Add(pnlInfo)
      Controls.Add(pnlOptions)
      Controls.Add(pnlDisplay)
      Name = "frmMonitor"
      StartPosition = FormStartPosition.CenterScreen
      Text = "DevMon"
      WindowState = FormWindowState.Maximized
      pnlOptions.ResumeLayout(False)
      pnlInfo.ResumeLayout(False)
      pnlInfo.PerformLayout()
      ResumeLayout(False)
   End Sub
   Friend WithEvents pnlDisplay As FlowLayoutPanel
   Friend WithEvents pnlOptions As Panel
   Friend WithEvents btnLoad As RoundButton
   Friend WithEvents btnDevices As RoundButton
   Friend WithEvents btnTheme As RoundButton
   Friend WithEvents pnlInfo As Panel
   Friend WithEvents lblOffline As Label
   Friend WithEvents lblOnline As Label
   Friend WithEvents tipCards As ToolTip
   Friend WithEvents btnSettings As RoundButton
   Friend WithEvents rbtnAll As RadioButton
   Friend WithEvents rbtnOffline As RadioButton
   Friend WithEvents rbtnOnline As RadioButton
   Friend WithEvents btnSwitch As RoundButton

End Class
