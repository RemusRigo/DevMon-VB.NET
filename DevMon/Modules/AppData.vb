'--------------------------------------------------------------------------------------------------
' AppData - A module for storing application data
'    © 2026 Remus Rigo
'       v1.2.20261213
'--------------------------------------------------------------------------------------------------

Module AppData

   Public Const appName As String = "DevMon"
   Public Const appVersion As String = "v1.0"
   Public Const appBuild As String = "20261213"
   Public Const appAuthor As String = "Remus Rigo"
   Public Const appLink As String = "© 2026 " & appAuthor
   Public Const appTitle As String = appName & " " & appVersion & "." & appBuild

   Public Const appRegKey As String = "Software\Remus RIGO\DevMon-VB.NET"

   ''' <summary>The application icon (ApplicationIcon in DevMon.vbproj), shared by all forms.</summary>
   Public ReadOnly Property AppIcon As Icon
      Get
         Static ico As Icon = LoadAppIcon()
         Return ico
      End Get
   End Property

   Private Function LoadAppIcon() As Icon
      Using s = GetType(AppData).Assembly.GetManifestResourceStream("AppIcon.ico")
         Return New Icon(s)
      End Using
   End Function

End Module
