'--------------------------------------------------------------------------------------------------
' DeviceStore.vb: A module for managing device presets
'    © 2026 Remus Rigo
'       v1.0.20261216
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Text
Imports System.Text.Encodings.Web
Imports System.Text.Json

''' <summary>Saves / loads device lists as presets (*.cfg) in &lt;exe folder&gt;\Presets.
''' A preset is JSON, either plain text or password-encrypted (see PresetCrypto), one device per line:
''' <code>
''' {
'''    "192.168.1.1": ["Router", "Main gateway"],
'''    "nas.local": ["", "Backup NAS"]
''' }
''' </code>
''' The key is the address that is pinged: the IP address, or the hostname if the device has no IP.
''' The value is [hostname, description]; for a device without IP the hostname is the key, so the first item is "".</summary>
Public Module DeviceStore

   Public Const PresetExt As String = "cfg"

   Public ReadOnly Property PresetsFolder As String = Path.Combine(AppContext.BaseDirectory, "Presets")

   ''' <summary>Last preset loaded or saved, preselected in frmLoad / frmSave.</summary>
   Public Property LastPresetPath As String

   ' presets from older versions (array of objects); case-insensitive: hand-edited files may use "hostname" / "ipaddress"
   Private ReadOnly OldJsonOptions As New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True}

   ' hand-edited files may have comments or a trailing comma
   Private ReadOnly ReadOptions As New JsonDocumentOptions With {.AllowTrailingCommas = True, .CommentHandling = JsonCommentHandling.Skip}

   ' JSON strings for Save: keep letters such as "ă" readable instead of "ă"
   Private ReadOnly StringOptions As New JsonSerializerOptions With {.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping}

   Private Const FormatHint As String = "A preset must look like: { ""192.168.1.1"": [""hostname"", ""description""], ... }"

   ''' <summary>True if path is a *.cfg file directly in the Presets folder (not in a subfolder,
   ''' not reached through "..", and not a link to a file elsewhere).</summary>
   Public Function IsPresetPath(filePath As String) As Boolean
      If String.IsNullOrWhiteSpace(filePath) Then Return False
      Try
         Dim full = Path.GetFullPath(filePath)
         Dim folder = Path.GetFullPath(PresetsFolder).TrimEnd(Path.DirectorySeparatorChar)
         If Not String.Equals(Path.GetDirectoryName(full), folder, StringComparison.OrdinalIgnoreCase) Then Return False
         If Not String.Equals(Path.GetExtension(full), "." & PresetExt, StringComparison.OrdinalIgnoreCase) Then Return False
         ' a symbolic link / junction in Presets could point anywhere
         If File.Exists(full) AndAlso (File.GetAttributes(full) And FileAttributes.ReparsePoint) <> 0 Then Return False
         Return True
      Catch
         Return False      ' invalid path
      End Try
   End Function

   ''' <summary>Throws if path is not a preset in the Presets folder.</summary>
   Private Sub CheckPresetPath(filePath As String)
      If Not IsPresetPath(filePath) Then
         Throw New UnauthorizedAccessException($"Presets can only be loaded from and saved to {PresetsFolder} (*.{PresetExt}).")
      End If
   End Sub

   ''' <summary>True if the file is password-encrypted.</summary>
   Public Function IsEncrypted(filePath As String) As Boolean
      CheckPresetPath(filePath)
      Dim head(5) As Byte
      Using fs = File.OpenRead(filePath)
         Dim n = fs.Read(head, 0, head.Length)
         Return n = head.Length AndAlso PresetCrypto.IsEncrypted(head)
      End Using
   End Function

   ''' <summary>Loads a preset without asking for a password (monitor): an encrypted preset
   ''' is opened with the key remembered on this PC when its password was last entered.</summary>
   Public Function Load(filePath As String) As List(Of Device)
      CheckPresetPath(filePath)
      Dim data = File.ReadAllBytes(filePath)
      If PresetCrypto.IsEncrypted(data) Then
         Dim key = PresetCrypto.FindKey(PresetCrypto.ReadSalt(data))
         Const NeedPassword = "This preset is encrypted. Open it once in Devices and enter its password, then the monitor can load it."
         If key Is Nothing Then Throw New InvalidOperationException(NeedPassword)
         Try
            data = PresetCrypto.Decrypt(data, key)
         Catch ex As Security.Cryptography.CryptographicException
            ' the remembered key no longer fits (file changed or damaged)
            Throw New InvalidOperationException(NeedPassword, ex)
         End Try
      End If
      Return Parse(data, filePath)
   End Function

   ''' <summary>Loads a preset with its password (Devices). Remembers the key, so the monitor can load it later.
   ''' Throws CryptographicException if the password is wrong.</summary>
   ''' <param name="key">The key of the file, Nothing if the file is plain text.</param>
   Public Function Load(filePath As String, password As String, ByRef key As PresetKey) As List(Of Device)
      CheckPresetPath(filePath)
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
      Dim list As New List(Of Device)
      Using doc = JsonDocument.Parse(text, ReadOptions)
         Dim root = doc.RootElement
         Select Case root.ValueKind
            Case JsonValueKind.Object
               ' a key written twice (hand-edited file): the first one wins
               Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
               For Each entry In root.EnumerateObject()
                  Dim d = ReadEntry(entry)
                  If d IsNot Nothing AndAlso seen.Add(d.Target) Then list.Add(d)
               Next
            Case JsonValueKind.Array
               ' preset from an older version: [ { "Hostname": "...", "IPAddress": "..." }, ... ]; the next Save converts it
               Dim old = JsonSerializer.Deserialize(Of List(Of Device))(root.GetRawText(), OldJsonOptions)
               If old IsNot Nothing Then list.AddRange(old.Where(Function(d) d IsNot Nothing AndAlso d.Target <> ""))
            Case JsonValueKind.Null
               ' empty list
            Case Else
               Throw New JsonException(FormatHint)
         End Select
      End Using
      LastPresetPath = filePath
      Return list
   End Function

   ''' <summary>Reads one "address": ["hostname", "description"] entry. Nothing if the address is empty.
   ''' A plain string value ("address": "hostname") is accepted too.</summary>
   Private Function ReadEntry(entry As JsonProperty) As Device
      Dim address = entry.Name.Trim()
      If address = "" Then Return Nothing
      Dim hostname = "", description = ""
      Dim value = entry.Value
      Select Case value.ValueKind
         Case JsonValueKind.String
            hostname = value.GetString()
         Case JsonValueKind.Array
            Dim items = value.EnumerateArray().ToList()
            If items.Count > 0 Then hostname = ReadString(address, items(0))
            If items.Count > 1 Then description = ReadString(address, items(1))
         Case JsonValueKind.Null
            ' no hostname, no description
         Case Else
            Throw New JsonException($"'{address}': expected [""hostname"", ""description""]. {FormatHint}")
      End Select

      Dim ip As String = Nothing
      If Device.TryParseIP(address, ip) Then Return New Device(hostname, ip, description)
      ' not an IP: the key is the hostname that is pinged (a first item here would be a second hostname: ignored)
      Return New Device(address, "", description)
   End Function

   Private Function ReadString(address As String, item As JsonElement) As String
      Select Case item.ValueKind
         Case JsonValueKind.String : Return item.GetString()
         Case JsonValueKind.Null : Return ""
         Case Else : Throw New JsonException($"'{address}': the hostname and description must be text. {FormatHint}")
      End Select
   End Function

   ''' <summary>The preset text: one "address": ["hostname", "description"] line per device, in list order.</summary>
   Private Function Serialize(devices As IEnumerable(Of Device)) As String
      Dim lines = devices.Select(Function(d) "   " & JsonString(d.Target) & ": [" &
                                             JsonString(If(d.IPAddress <> "", d.Hostname, "")) & ", " &
                                             JsonString(d.Description) & "]").ToList()
      If lines.Count = 0 Then Return "{}" & vbCrLf
      Return "{" & vbCrLf & String.Join("," & vbCrLf, lines) & vbCrLf & "}" & vbCrLf
   End Function

   Private Function JsonString(value As String) As String
      Return JsonSerializer.Serialize(If(value, ""), StringOptions)
   End Function

   ''' <summary>Saves a preset, encrypted with key, or as plain text if key is Nothing.</summary>
   Public Sub Save(filePath As String, devices As IEnumerable(Of Device), Optional key As PresetKey = Nothing)
      CheckPresetPath(filePath)
      Directory.CreateDirectory(PresetsFolder)
      Dim data = Encoding.UTF8.GetBytes(Serialize(devices))
      If key IsNot Nothing Then
         data = PresetCrypto.Encrypt(data, key)
         PresetCrypto.RememberKey(key)
      End If
      File.WriteAllBytes(filePath, data)
      LastPresetPath = filePath
   End Sub

   ''' <summary>File names (with .cfg) of the presets in the Presets folder, sorted by name.</summary>
   Public Function ListPresets() As List(Of String)
      Try
         Directory.CreateDirectory(PresetsFolder)
         Return Directory.EnumerateFiles(PresetsFolder, "*." & PresetExt).
                Where(Function(f) IsPresetPath(f)).
                Select(Function(f) Path.GetFileName(f)).
                OrderBy(Function(n) n, StringComparer.CurrentCultureIgnoreCase).
                ToList()
      Catch
         Return New List(Of String)()     ' folder not readable
      End Try
   End Function

   ''' <summary>Asks for a preset to open (frmLoad lists the presets in the Presets folder). Preselects the last preset.</summary>
   ''' <returns>The chosen file, or Nothing if cancelled.</returns>
   Public Function AskOpenPath(owner As IWin32Window) As String
      If ListPresets().Count = 0 Then
         MessageBox.Show(owner, $"There are no presets in:{vbCrLf}{PresetsFolder}", "Load devices", MessageBoxButtons.OK, MessageBoxIcon.Information)
         Return Nothing
      End If
      Dim last = If(LastPresetPath, AppSettings.LastPreset)
      Using f As New frmLoad(If(IsPresetPath(last), Path.GetFileName(last), Nothing))
         Return If(f.ShowDialog(owner) = DialogResult.OK, f.FilePath, Nothing)
      End Using
   End Function

   ''' <summary>Asks for the name of a preset to save (frmSave), in the Presets folder. Returns Nothing if cancelled.</summary>
   Public Function AskSavePath(owner As IWin32Window, Optional title As String = "Save devices", Optional fileName As String = Nothing) As String
      Directory.CreateDirectory(PresetsFolder)
      Dim name = If(fileName, If(LastPresetPath IsNot Nothing, Path.GetFileName(LastPresetPath), "devices"))
      Using f As New frmSave(title, name)
         Return If(f.ShowDialog(owner) = DialogResult.OK, f.FilePath, Nothing)
      End Using
   End Function

End Module
