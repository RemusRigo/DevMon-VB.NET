'--------------------------------------------------------------------------------------------------
' frmSave: Asks for the name of a preset to save in the Presets folder
'    © 2026 Remus Rigo
'       v1.0.20261215
'--------------------------------------------------------------------------------------------------

Public Class frmSave

   Private ReadOnly _title As String
   Private ReadOnly _name As String

   Public Sub New()
      Me.New(Nothing, Nothing)
   End Sub

   ''' <param name="title">Window title, Nothing for the default.</param>
   ''' <param name="name">Initial preset name (with or without .cfg), Nothing for none.</param>
   Public Sub New(title As String, name As String)
      InitializeComponent()
      _title = title
      _name = name
   End Sub

   ''' <summary>Full path of the preset to save (read it after DialogResult.OK).</summary>
   Public ReadOnly Property FilePath As String

   Private Sub frmSave_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = AppIcon
      ShowIcon = False
      ShowInTaskbar = False
      KeyPreview = True
      If Not String.IsNullOrEmpty(_title) Then Text = _title
      AcceptButton = btnSave
      txtBoxSave.Text = If(String.IsNullOrEmpty(_name), "", IO.Path.GetFileNameWithoutExtension(_name))
      txtBoxSave.SelectAll()
      Theme.Apply(Me)
   End Sub

   ' Esc cancels (the form has no Cancel button)
   Private Sub frmSave_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
      If e.KeyCode = Keys.Escape Then
         DialogResult = DialogResult.Cancel
         e.Handled = True
      End If
   End Sub

   ' save the current settings to a preset file
   Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
      Dim presetName = txtBoxSave.Text.Trim()
      If presetName.EndsWith("." & DeviceStore.PresetExt, StringComparison.OrdinalIgnoreCase) Then
         presetName = presetName.Substring(0, presetName.Length - DeviceStore.PresetExt.Length - 1).TrimEnd()
      End If
      If presetName = "" Then
         ShowError("Enter a name for the preset.")
         Return
      End If
      ' only a file name: no folder, no invalid characters, nothing that leaves the Presets folder
      If presetName.IndexOfAny(IO.Path.GetInvalidFileNameChars()) >= 0 OrElse presetName.Trim("."c) = "" Then
         ShowError("The name cannot contain any of: \ / : * ? "" < > |")
         Return
      End If

      ' names Windows reserves for devices (CON, NUL, COM1...)
      If System.Text.RegularExpressions.Regex.IsMatch(presetName, "^(CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])(\..*)?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase) Then
         ShowError($"'{presetName}' is reserved by Windows. Choose another name.")
         Return
      End If

      Dim path = IO.Path.Combine(DeviceStore.PresetsFolder, presetName & "." & DeviceStore.PresetExt)
      If Not DeviceStore.IsPresetPath(path) Then
         ShowError("This name cannot be used.")
         Return
      End If
      If IO.File.Exists(path) AndAlso
         MessageBox.Show(Me, $"'{presetName}' already exists. Replace it?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
         Return
      End If

      _FilePath = path
      DialogResult = DialogResult.OK
   End Sub

   Private Sub ShowError(message As String)
      MessageBox.Show(Me, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      txtBoxSave.Focus()
      txtBoxSave.SelectAll()
   End Sub

End Class
