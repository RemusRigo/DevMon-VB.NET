'--------------------------------------------------------------------------------------------------
' AppSettings.vb: A module for managing application settings
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

''' <summary>User settings stored in HKEY_CURRENT_USER\&lt;AppData.appRegKey&gt;.</summary>
Public Module AppSettings

   Public Const MinPingIntervalSeconds As Integer = 1
   Public Const MaxPingIntervalSeconds As Integer = 3600
   Public Const DefaultPingIntervalSeconds As Integer = 5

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

   ''' <summary>Preset loaded on startup. Nothing if none.</summary>
   Public Property LastPreset As String
      Get
         Return TryCast(ReadValue("LastPreset"), String)
      End Get
      Set(value As String)
         WriteValue("LastPreset", If(value, ""), RegistryValueKind.String)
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
