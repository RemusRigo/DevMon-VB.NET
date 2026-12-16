'--------------------------------------------------------------------------------------------------
' Device.vb: A class representing a network device
'    © 2026 Remus Rigo
'       v1.0.20261216
'--------------------------------------------------------------------------------------------------

Imports System.Text.Json.Serialization

Public Class Device

   ' JsonConstructor: reads presets from older versions ([ { "Hostname": ..., "IPAddress": ... } ])
   <JsonConstructor>
   Public Sub New(hostname As String, ipAddress As String, Optional description As String = "")
      Me.Hostname = If(hostname, "").Trim()
      Me.IPAddress = If(ipAddress, "").Trim()
      Me.Description = If(description, "").Trim()
   End Sub

   Public ReadOnly Property Hostname As String
   Public ReadOnly Property IPAddress As String
   Public ReadOnly Property Description As String

   ''' <summary>Result of the last ping. Nothing = not pinged yet.</summary>
   <JsonIgnore>
   Public Property IsOnline As Boolean?

   ''' <summary>Response time of the last successful ping in ms. Nothing if offline or not pinged yet.</summary>
   <JsonIgnore>
   Public Property RoundtripMs As Long?

   ''' <summary>Address used for pinging: the IP if given, otherwise the hostname.</summary>
   <JsonIgnore>
   Public ReadOnly Property Target As String
      Get
         Return If(IPAddress <> "", IPAddress, Hostname)
      End Get
   End Property

   <JsonIgnore>
   Public ReadOnly Property DisplayName As String
      Get
         Return If(Hostname <> "", Hostname, IPAddress)
      End Get
   End Property

   ''' <summary>True if text is a valid IP address; normalized is its standard form (used to compare duplicates).
   ''' IPv4 must be 4 plain decimal parts: IPAddress.TryParse also accepts short forms
   ''' ("10" = 0.0.0.10, "192.168.1" = 192.168.0.1) and reads leading zeros as octal ("010" = 8).</summary>
   Public Shared Function TryParseIP(text As String, ByRef normalized As String) As Boolean
      normalized = Nothing
      text = If(text, "").Trim()
      Dim parsed As System.Net.IPAddress = Nothing
      If Not System.Net.IPAddress.TryParse(text, parsed) Then Return False
      Dim valid = parsed.AddressFamily = System.Net.Sockets.AddressFamily.InterNetworkV6 OrElse
                  (text.Count(Function(c) c = "."c) = 3 AndAlso text.Split("."c).All(Function(p) p.Length = 1 OrElse p(0) <> "0"c))
      If valid Then normalized = parsed.ToString()
      Return valid
   End Function

End Class
