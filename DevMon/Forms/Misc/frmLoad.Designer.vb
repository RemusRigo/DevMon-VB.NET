<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLoad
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
      lstBoxPresets = New ListBox()
      SuspendLayout()
      ' 
      ' lstBoxPresets
      ' 
      lstBoxPresets.BorderStyle = BorderStyle.None
      lstBoxPresets.Dock = DockStyle.Fill
      lstBoxPresets.FormattingEnabled = True
      lstBoxPresets.Location = New Point(0, 0)
      lstBoxPresets.Name = "lstBoxPresets"
      lstBoxPresets.Size = New Size(234, 461)
      lstBoxPresets.Sorted = True
      lstBoxPresets.TabIndex = 0
      ' 
      ' frmLoad
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(234, 461)
      Controls.Add(lstBoxPresets)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmLoad"
      StartPosition = FormStartPosition.CenterParent
      Text = "Load Preset"
      ResumeLayout(False)
   End Sub

   Friend WithEvents lstBoxPresets As ListBox
End Class
