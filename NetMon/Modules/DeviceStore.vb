'--------------------------------------------------------------------------------------------------
' DeviceStore.vb: A module for managing device presets
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Text.Json

''' <summary>Saves / loads device lists as JSON presets in &lt;exe folder&gt;\Presets.</summary>
Public Module DeviceStore

   Public ReadOnly Property PresetsFolder As String = Path.Combine(AppContext.BaseDirectory, "Presets")

   ''' <summary>Last preset loaded or saved, used as the default in the file dialogs.</summary>
   Public Property LastPresetPath As String

   ' case-insensitive: hand-edited files may use "hostname" / "ipaddress"
   Private ReadOnly JsonOptions As New JsonSerializerOptions With {.WriteIndented = True, .PropertyNameCaseInsensitive = True}

   Public Function Load(filePath As String) As List(Of Device)
      Dim list = JsonSerializer.Deserialize(Of List(Of Device))(File.ReadAllText(filePath), JsonOptions)
      LastPresetPath = filePath
      If list Is Nothing Then Return New List(Of Device)()
      ' skip "null" entries and entries without hostname and IP (hand-edited files)
      Return list.Where(Function(d) d IsNot Nothing AndAlso d.Target <> "").ToList()
   End Function

   Public Sub Save(filePath As String, devices As IEnumerable(Of Device))
      Directory.CreateDirectory(Path.GetDirectoryName(filePath))
      File.WriteAllText(filePath, JsonSerializer.Serialize(devices.ToList(), JsonOptions))
      LastPresetPath = filePath
   End Sub

   ''' <summary>Asks for a preset to open. Returns Nothing if cancelled.</summary>
   Public Function AskOpenPath(owner As IWin32Window) As String
      Directory.CreateDirectory(PresetsFolder)
      Using dlg As New OpenFileDialog With {
         .Title = "Load devices",
         .Filter = "Device presets (*.json)|*.json",
         .InitialDirectory = PresetsFolder}
         Return If(dlg.ShowDialog(owner) = DialogResult.OK, dlg.FileName, Nothing)
      End Using
   End Function

   ''' <summary>Asks where to save a preset. Returns Nothing if cancelled.</summary>
   Public Function AskSavePath(owner As IWin32Window, Optional title As String = "Save devices", Optional fileName As String = Nothing) As String
      Directory.CreateDirectory(PresetsFolder)
      Using dlg As New SaveFileDialog With {
         .Title = title,
         .Filter = "Device presets (*.json)|*.json",
         .DefaultExt = "json",
         .InitialDirectory = If(LastPresetPath IsNot Nothing, Path.GetDirectoryName(LastPresetPath), PresetsFolder),
         .FileName = If(fileName, If(LastPresetPath IsNot Nothing, Path.GetFileName(LastPresetPath), "devices.json"))}
         Return If(dlg.ShowDialog(owner) = DialogResult.OK, dlg.FileName, Nothing)
      End Using
   End Function

End Module
