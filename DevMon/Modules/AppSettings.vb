'--------------------------------------------------------------------------------------------------
' AppSettings.vb: A module for managing application settings
'    © 2026 Remus Rigo
'       v1.0.20261216
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

''' <summary>User settings stored in HKEY_CURRENT_USER\&lt;AppData.appRegKey&gt;.</summary>
Public Module AppSettings

   Enum ShowDevicesMode
      ShowAll
      ShowOnline
      ShowOffline
   End Enum

   Public Const MinPingIntervalSeconds As Integer = 1
   Public Const MaxPingIntervalSeconds As Integer = 3600
   Public Const DefaultPingIntervalSeconds As Integer = 5

   ' device card width / height in percent of the base card (200 x 52 px)
   Public Const MinCardSize As Integer = 75
   Public Const MaxCardSize As Integer = 200
   Public Const DefaultCardSize As Integer = 100

   ''' <summary>True = dark, False = light, Nothing = never chosen (follow Windows).</summary>
   Public Property DarkTheme As Boolean?
      Get
         Dim v = ReadValue("Theme")
         If v Is Nothing Then Return Nothing
         Return String.Equals(CStr(v), "Dark", StringComparison.OrdinalIgnoreCase)
      End Get
      Set(value As Boolean?)
         If value.HasValue Then WriteValue("Theme", If(value.Value, "Dark", "Light"), RegistryValueKind.String)
      End Set
   End Property

   ''' <summary>Preset loaded on startup: full path in the Presets folder, Nothing if none.
   ''' The registry keeps only the file name (an older full path is reduced to its file name).</summary>
   Public Property LastPreset As String
      Get
         Dim name = PresetFileName(TryCast(ReadValue("LastPreset"), String))
         Return If(name Is Nothing, Nothing, IO.Path.Combine(DeviceStore.PresetsFolder, name))
      End Get
      Set(value As String)
         WriteValue("LastPreset", If(PresetFileName(value), ""), RegistryValueKind.String)
      End Set
   End Property

   ''' <summary>The file name of a preset path (or name), Nothing if empty or invalid.</summary>
   Private Function PresetFileName(value As String) As String
      If String.IsNullOrWhiteSpace(value) Then Return Nothing
      Try
         Dim name = IO.Path.GetFileName(value.Trim())
         Return If(name = "", Nothing, name)
      Catch
         Return Nothing      ' invalid characters
      End Try
   End Function

   ''' <summary>Which device cards the main form shows. Default: ShowAll.</summary>
   Public Property ShowDevices As ShowDevicesMode
      Get
         Dim mode As ShowDevicesMode
         If [Enum].TryParse(TryCast(ReadValue("ShowDevices"), String), mode) AndAlso
            [Enum].IsDefined(GetType(ShowDevicesMode), mode) Then Return mode
         Return ShowDevicesMode.ShowAll
      End Get
      Set(value As ShowDevicesMode)
         WriteValue("ShowDevices", value.ToString(), RegistryValueKind.String)
      End Set
   End Property

   ''' <summary>Encrypt presets with a password (Devices: "Encrypt files"). Default: False.</summary>
   Public Property EncryptPresets As Boolean
      Get
         Dim v = ReadValue("EncryptPresets")
         Return TypeOf v Is Integer AndAlso CInt(v) <> 0
      End Get
      Set(value As Boolean)
         WriteValue("EncryptPresets", If(value, 1, 0), RegistryValueKind.DWord)
      End Set
   End Property

   ''' <summary>Device cards show the description as title and the hostname as tooltip (True),
   ''' or the hostname as title and the description as tooltip (False, default).</summary>
   Public Property CardShowsDescription As Boolean
      Get
         Dim v = ReadValue("CardShowsDescription")
         Return TypeOf v Is Integer AndAlso CInt(v) <> 0
      End Get
      Set(value As Boolean)
         WriteValue("CardShowsDescription", If(value, 1, 0), RegistryValueKind.DWord)
      End Set
   End Property

   Public Property PingIntervalSeconds As Integer
      Get
         Dim v = ReadValue("PingInterval")
         If TypeOf v Is Integer Then Return Clamp(CInt(v))
         Return DefaultPingIntervalSeconds
      End Get
      Set(value As Integer)
         WriteValue("PingInterval", Clamp(value), RegistryValueKind.DWord)
      End Set
   End Property

   ''' <summary>Device card width in percent (MinCardSize..MaxCardSize).</summary>
   Public Property CardWidth As Integer
      Get
         Return ReadCardSize("CardWidth")
      End Get
      Set(value As Integer)
         WriteValue("CardWidth", ClampCardSize(value), RegistryValueKind.DWord)
      End Set
   End Property

   ''' <summary>Device card height in percent (MinCardSize..MaxCardSize).</summary>
   Public Property CardHeight As Integer
      Get
         Return ReadCardSize("CardHeight")
      End Get
      Set(value As Integer)
         WriteValue("CardHeight", ClampCardSize(value), RegistryValueKind.DWord)
      End Set
   End Property

   Private Function ReadCardSize(name As String) As Integer
      Dim v = ReadValue(name)
      If TypeOf v Is Integer Then Return ClampCardSize(CInt(v))
      Return DefaultCardSize
   End Function

   Private Function ClampCardSize(percent As Integer) As Integer
      Return Math.Min(MaxCardSize, Math.Max(MinCardSize, percent))
   End Function

   Private Function Clamp(seconds As Integer) As Integer
      Return Math.Min(MaxPingIntervalSeconds, Math.Max(MinPingIntervalSeconds, seconds))
   End Function

   ' Settings are not essential: never let a registry problem crash the app.
   Private Function ReadValue(name As String) As Object
      Try
         Using key = Registry.CurrentUser.OpenSubKey(AppData.appRegKey)
            Return key?.GetValue(name)
         End Using
      Catch
         Return Nothing
      End Try
   End Function

   Private Sub WriteValue(name As String, value As Object, kind As RegistryValueKind)
      Try
         Using key = Registry.CurrentUser.CreateSubKey(AppData.appRegKey)
            key.SetValue(name, value, kind)
         End Using
      Catch
      End Try
   End Sub

End Module
