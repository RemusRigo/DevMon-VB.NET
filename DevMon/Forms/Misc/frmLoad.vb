'--------------------------------------------------------------------------------------------------
' frmLoad: Lists the presets (*.cfg) in the Presets folder; double click (or Enter) loads one
'    © 2026 Remus Rigo
'       v1.0.20261215
'--------------------------------------------------------------------------------------------------

Public Class frmLoad

   Private ReadOnly _selectName As String

   Public Sub New()
      Me.New(Nothing)
   End Sub

   ''' <param name="selectName">Preset to preselect (file name, e.g. the last one used), Nothing for none.</param>
   Public Sub New(selectName As String)
      InitializeComponent()
      _selectName = selectName
   End Sub

   ''' <summary>Full path of the chosen preset (read it after DialogResult.OK).</summary>
   Public ReadOnly Property FilePath As String

   Private Sub frmLoad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = AppIcon
      ShowIcon = False
      ShowInTaskbar = False
      KeyPreview = True
      Theme.Apply(Me)

      ' preset names without the .cfg extension, sorted
      lstBoxPresets.Items.Clear()
      For Each preset In DeviceStore.ListPresets()
         lstBoxPresets.Items.Add(IO.Path.GetFileNameWithoutExtension(preset))
      Next
      If lstBoxPresets.Items.Count = 0 Then Return

      Dim index = 0
      If Not String.IsNullOrEmpty(_selectName) Then
         Dim found = lstBoxPresets.FindStringExact(IO.Path.GetFileNameWithoutExtension(_selectName))
         If found >= 0 Then index = found
      End If
      lstBoxPresets.SelectedIndex = index
   End Sub

   ' load the selected preset
   Private Sub lstBoxPresets_DoubleClick(sender As Object, e As EventArgs) Handles lstBoxPresets.DoubleClick
      AcceptSelected()
   End Sub

   ' Enter loads the selected preset, Esc cancels
   Private Sub frmLoad_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
      Select Case e.KeyCode
         Case Keys.Enter
            AcceptSelected()
            e.Handled = True
         Case Keys.Escape
            DialogResult = DialogResult.Cancel
            e.Handled = True
      End Select
   End Sub

   Private Sub AcceptSelected()
      If lstBoxPresets.SelectedItem Is Nothing Then Return
      _FilePath = IO.Path.Combine(DeviceStore.PresetsFolder, lstBoxPresets.SelectedItem.ToString() & "." & DeviceStore.PresetExt)
      DialogResult = DialogResult.OK
   End Sub

End Class
