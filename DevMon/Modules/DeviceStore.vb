'--------------------------------------------------------------------------------------------------
' DeviceStore.vb: A module for managing device presets
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Text
Imports System.Text.Json

''' <summary>Saves / loads device lists as presets (*.cfg) in &lt;exe folder&gt;\Presets.
''' A preset is JSON, either plain text or password-encrypted (see PresetCrypto).</summary>
Public Module DeviceStore

   Public Const PresetExt As String = "cfg"
   Private Const PresetFilter As String = "Device presets (*.cfg)|*.cfg"

   Public ReadOnly Property PresetsFolder As String = Path.Combine(AppContext.BaseDirectory, "Presets")

   ''' <summary>Last preset loaded or saved, used as the default in the file dialogs.</summary>
   Public Property LastPresetPath As String

   ' case-insensitive: hand-edited files may use "hostname" / "ipaddress"
   Private ReadOnly JsonOptions As New JsonSerializerOptions With {.WriteIndented = True, .PropertyNameCaseInsensitive = True}

   ''' <summary>True if the file is password-encrypted.</summary>
   Public Function IsEncrypted(filePath As String) As Boolean
      Dim head(5) As Byte
      Using fs = File.OpenRead(filePath)
         Dim n = fs.Read(head, 0, head.Length)
         Return n = head.Length AndAlso PresetCrypto.IsEncrypted(head)
      End Using
   End Function

   ''' <summary>Loads a preset without asking for a password (monitor): an encrypted preset
   ''' is opened with the key remembered on this PC when its password was last entered.</summary>
   Public Function Load(filePath As String) As List(Of Device)
      Dim data = File.ReadAllBytes(filePath)
      If PresetCrypto.IsEncrypted(data) Then
         Dim key = PresetCrypto.FindKey(PresetCrypto.ReadSalt(data))
         If key Is Nothing Then
            Throw New InvalidOperationException("This preset is encrypted. Open it once in Devices and enter its password, then the monitor can load it.")
         End If
         data = PresetCrypto.Decrypt(data, key)
      End If
      Return Parse(data, filePath)
   End Function

   ''' <summary>Loads a preset with its password (Devices). Remembers the key, so the monitor can load it later.
   ''' Throws CryptographicException if the password is wrong.</summary>
   ''' <param name="key">The key of the file, Nothing if the file is plain text.</param>
   Public Function Load(filePath As String, password As String, ByRef key As PresetKey) As List(Of Device)
      Dim data = File.ReadAllBytes(filePath)
      key = Nothing
      If PresetCrypto.IsEncrypted(data) Then
         key = PresetKey.Derive(password, PresetCrypto.ReadSalt(data))
         data = PresetCrypto.Decrypt(data, key)
         PresetCrypto.RememberKey(key)
      End If
      Return Parse(data, filePath)
   End Function

   Private Function Parse(data As Byte(), filePath As String) As List(Of Device)
      Dim text = Encoding.UTF8.GetString(data).TrimStart(ChrW(&HFEFF))     ' a hand-edited file may have a BOM
      Dim list = JsonSerializer.Deserialize(Of List(Of Device))(text, JsonOptions)
      LastPresetPath = filePath
      If list Is Nothing Then Return New List(Of Device)()
      ' skip "null" entries and entries without hostname and IP (hand-edited files)
      Return list.Where(Function(d) d IsNot Nothing AndAlso d.Target <> "").ToList()
   End Function

   ''' <summary>Saves a preset, encrypted with key, or as plain text if key is Nothing.</summary>
   Public Sub Save(filePath As String, devices As IEnumerable(Of Device), Optional key As PresetKey = Nothing)
      Directory.CreateDirectory(Path.GetDirectoryName(filePath))
      Dim data = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(devices.ToList(), JsonOptions))
      If key IsNot Nothing Then
         data = PresetCrypto.Encrypt(data, key)
         PresetCrypto.RememberKey(key)
      End If
      File.WriteAllBytes(filePath, data)
      LastPresetPath = filePath
   End Sub

   ''' <summary>Asks for a preset to open. Starts in the folder of the last preset (registry), if it still exists.</summary>
   ''' <returns>The chosen file, or Nothing if cancelled.</returns>
   Public Function AskOpenPath(owner As IWin32Window) As String
      Directory.CreateDirectory(PresetsFolder)
      Dim last = If(LastPresetPath, AppSettings.LastPreset)
      Dim lastFolder = If(String.IsNullOrEmpty(last), Nothing, Path.GetDirectoryName(last))
      Dim useLast = lastFolder IsNot Nothing AndAlso Directory.Exists(lastFolder)
      Using dlg As New OpenFileDialog With {
         .Title = "Load devices",
         .Filter = PresetFilter,
         .InitialDirectory = If(useLast, lastFolder, PresetsFolder),
         .FileName = If(useLast AndAlso File.Exists(last), Path.GetFileName(last), "")}
         Return If(dlg.ShowDialog(owner) = DialogResult.OK, dlg.FileName, Nothing)
      End Using
   End Function

   ''' <summary>Asks where to save a preset. Returns Nothing if cancelled.</summary>
   Public Function AskSavePath(owner As IWin32Window, Optional title As String = "Save devices", Optional fileName As String = Nothing) As String
      Directory.CreateDirectory(PresetsFolder)
      Using dlg As New SaveFileDialog With {
         .Title = title,
         .Filter = PresetFilter,
         .DefaultExt = PresetExt,
         .InitialDirectory = If(LastPresetPath IsNot Nothing, Path.GetDirectoryName(LastPresetPath), PresetsFolder),
         .FileName = If(fileName, If(LastPresetPath IsNot Nothing, Path.ChangeExtension(Path.GetFileName(LastPresetPath), PresetExt), "devices." & PresetExt))}
         Return If(dlg.ShowDialog(owner) = DialogResult.OK, dlg.FileName, Nothing)
      End Using
   End Function

End Module
