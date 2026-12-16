<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDevices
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
      pnlAddDevice = New Panel()
      btnDown = New RoundButton()
      btnUp = New RoundButton()
      btnEdit = New RoundButton()
      btnDelete = New RoundButton()
      btnAdd = New RoundButton()
      txtBoxIPAddress = New CueTextBox()
      txtBoxHostname = New CueTextBox()
      txtBoxDescription = New CueTextBox()
      pnlInfo = New Panel()
      txtBoxPsw = New CueTextBox()
      chkBoxEncryptPresets = New CheckBox()
      btnClose = New RoundButton()
      btnSave = New RoundButton()
      btnNew = New RoundButton()
      btnLoad = New RoundButton()
      btnOk = New RoundButton()
      lvDevices = New ListView()
      pnlAddDevice.SuspendLayout()
      pnlInfo.SuspendLayout()
      SuspendLayout()
      ' 
      ' pnlAddDevice
      ' 
      pnlAddDevice.Controls.Add(btnDown)
      pnlAddDevice.Controls.Add(btnUp)
      pnlAddDevice.Controls.Add(btnEdit)
      pnlAddDevice.Controls.Add(btnDelete)
      pnlAddDevice.Controls.Add(btnAdd)
      pnlAddDevice.Controls.Add(txtBoxIPAddress)
      pnlAddDevice.Controls.Add(txtBoxHostname)
      pnlAddDevice.Controls.Add(txtBoxDescription)
      pnlAddDevice.Dock = DockStyle.Top
      pnlAddDevice.Location = New Point(0, 0)
      pnlAddDevice.Name = "pnlAddDevice"
      pnlAddDevice.Size = New Size(800, 76)
      pnlAddDevice.TabIndex = 0
      ' 
      ' btnDown
      ' 
      btnDown.FlatStyle = FlatStyle.Flat
      btnDown.Location = New Point(732, 10)
      btnDown.Name = "btnDown"
      btnDown.Size = New Size(34, 28)
      btnDown.TabIndex = 10
      btnDown.UseVisualStyleBackColor = True
      ' 
      ' btnUp
      ' 
      btnUp.FlatStyle = FlatStyle.Flat
      btnUp.Location = New Point(692, 10)
      btnUp.Name = "btnUp"
      btnUp.Size = New Size(34, 28)
      btnUp.TabIndex = 9
      btnUp.UseVisualStyleBackColor = True
      ' 
      ' btnEdit
      ' 
      btnEdit.FlatStyle = FlatStyle.Flat
      btnEdit.Location = New Point(500, 10)
      btnEdit.Name = "btnEdit"
      btnEdit.Size = New Size(90, 28)
      btnEdit.TabIndex = 7
      btnEdit.Text = "&Edit"
      btnEdit.UseVisualStyleBackColor = True
      ' 
      ' btnDelete
      ' 
      btnDelete.FlatStyle = FlatStyle.Flat
      btnDelete.Location = New Point(596, 10)
      btnDelete.Name = "btnDelete"
      btnDelete.Size = New Size(90, 28)
      btnDelete.TabIndex = 8
      btnDelete.Text = "&Delete"
      btnDelete.UseVisualStyleBackColor = True
      ' 
      ' btnAdd
      ' 
      btnAdd.FlatStyle = FlatStyle.Flat
      btnAdd.Location = New Point(404, 10)
      btnAdd.Name = "btnAdd"
      btnAdd.Size = New Size(90, 28)
      btnAdd.TabIndex = 6
      btnAdd.Text = "&Add"
      btnAdd.UseVisualStyleBackColor = True
      ' 
      ' txtBoxIPAddress
      ' 
      txtBoxIPAddress.Location = New Point(12, 12)
      txtBoxIPAddress.Name = "txtBoxIPAddress"
      txtBoxIPAddress.Size = New Size(187, 23)
      txtBoxIPAddress.TabIndex = 3
      ' 
      ' txtBoxHostname
      ' 
      txtBoxHostname.Location = New Point(205, 12)
      txtBoxHostname.Name = "txtBoxHostname"
      txtBoxHostname.Size = New Size(187, 23)
      txtBoxHostname.TabIndex = 4
      ' 
      ' txtBoxDescription
      ' 
      txtBoxDescription.Location = New Point(12, 41)
      txtBoxDescription.Name = "txtBoxDescription"
      txtBoxDescription.Size = New Size(380, 23)
      txtBoxDescription.TabIndex = 5
      ' 
      ' pnlInfo
      ' 
      pnlInfo.Controls.Add(txtBoxPsw)
      pnlInfo.Controls.Add(chkBoxEncryptPresets)
      pnlInfo.Controls.Add(btnClose)
      pnlInfo.Controls.Add(btnSave)
      pnlInfo.Controls.Add(btnNew)
      pnlInfo.Controls.Add(btnLoad)
      pnlInfo.Controls.Add(btnOk)
      pnlInfo.Dock = DockStyle.Bottom
      pnlInfo.Location = New Point(0, 407)
      pnlInfo.Name = "pnlInfo"
      pnlInfo.Size = New Size(800, 43)
      pnlInfo.TabIndex = 2
      ' 
      ' txtBoxPsw
      ' 
      txtBoxPsw.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      txtBoxPsw.Location = New Point(500, 12)
      txtBoxPsw.Name = "txtBoxPsw"
      txtBoxPsw.Size = New Size(186, 23)
      txtBoxPsw.TabIndex = 6
      txtBoxPsw.UseSystemPasswordChar = True
      ' 
      ' chkBoxEncryptPresets
      ' 
      chkBoxEncryptPresets.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      chkBoxEncryptPresets.AutoSize = True
      chkBoxEncryptPresets.Location = New Point(410, 14)
      chkBoxEncryptPresets.Name = "chkBoxEncryptPresets"
      chkBoxEncryptPresets.Size = New Size(90, 19)
      chkBoxEncryptPresets.TabIndex = 5
      chkBoxEncryptPresets.Text = "Encrypt files"
      chkBoxEncryptPresets.UseVisualStyleBackColor = True
      ' 
      ' btnClose
      ' 
      btnClose.FlatStyle = FlatStyle.Flat
      btnClose.Location = New Point(206, 8)
      btnClose.Name = "btnClose"
      btnClose.Size = New Size(90, 28)
      btnClose.TabIndex = 2
      btnClose.Text = "&Close"
      btnClose.UseVisualStyleBackColor = True
      ' 
      ' btnSave
      ' 
      btnSave.FlatStyle = FlatStyle.Flat
      btnSave.Location = New Point(109, 8)
      btnSave.Name = "btnSave"
      btnSave.Size = New Size(90, 28)
      btnSave.TabIndex = 1
      btnSave.Text = "&Save"
      btnSave.UseVisualStyleBackColor = True
      ' 
      ' btnNew
      ' 
      btnNew.FlatStyle = FlatStyle.Flat
      btnNew.Location = New Point(12, 8)
      btnNew.Name = "btnNew"
      btnNew.Size = New Size(90, 28)
      btnNew.TabIndex = 0
      btnNew.Text = "&New"
      btnNew.UseVisualStyleBackColor = True
      ' 
      ' btnLoad
      ' 
      btnLoad.FlatStyle = FlatStyle.Flat
      btnLoad.Location = New Point(302, 8)
      btnLoad.Name = "btnLoad"
      btnLoad.Size = New Size(90, 28)
      btnLoad.TabIndex = 3
      btnLoad.Text = "&Load"
      btnLoad.UseVisualStyleBackColor = True
      ' 
      ' btnOk
      ' 
      btnOk.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnOk.FlatStyle = FlatStyle.Flat
      btnOk.Location = New Point(698, 8)
      btnOk.Name = "btnOk"
      btnOk.Size = New Size(90, 28)
      btnOk.TabIndex = 4
      btnOk.Text = "Ok"
      btnOk.UseVisualStyleBackColor = True
      ' 
      ' lvDevices
      ' 
      lvDevices.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      lvDevices.FullRowSelect = True
      lvDevices.Location = New Point(0, 82)
      lvDevices.Name = "lvDevices"
      lvDevices.Size = New Size(800, 319)
      lvDevices.TabIndex = 1
      lvDevices.UseCompatibleStateImageBehavior = False
      ' 
      ' frmDevices
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(800, 450)
      Controls.Add(lvDevices)
      Controls.Add(pnlInfo)
      Controls.Add(pnlAddDevice)
      Name = "frmDevices"
      StartPosition = FormStartPosition.CenterParent
      Text = "Devices"
      pnlAddDevice.ResumeLayout(False)
      pnlAddDevice.PerformLayout()
      pnlInfo.ResumeLayout(False)
      pnlInfo.PerformLayout()
      ResumeLayout(False)
   End Sub
   Friend WithEvents pnlAddDevice As Panel
   Friend WithEvents txtBoxIPAddress As CueTextBox
   Friend WithEvents txtBoxHostname As CueTextBox
   Friend WithEvents txtBoxDescription As CueTextBox
   Friend WithEvents pnlInfo As Panel
   Friend WithEvents btnOk As RoundButton
   Friend WithEvents btnAdd As RoundButton
   Friend WithEvents btnDelete As RoundButton
   Friend WithEvents lvDevices As ListView
   Friend WithEvents btnLoad As RoundButton
   Friend WithEvents btnNew As RoundButton
   Friend WithEvents btnSave As RoundButton
   Friend WithEvents btnClose As RoundButton
   Friend WithEvents btnEdit As RoundButton
   Friend WithEvents btnUp As RoundButton
   Friend WithEvents btnDown As RoundButton
   Friend WithEvents txtBoxPsw As CueTextBox
   Friend WithEvents chkBoxEncryptPresets As CheckBox
End Class
