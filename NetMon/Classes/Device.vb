'--------------------------------------------------------------------------------------------------
' Device.vb: A class representing a network device
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.Text.Json.Serialization

Public Class Device

   <JsonConstructor>
   Public Sub New(hostname As String, ipAddress As String)
      Me.Hostname = If(hostname, "").Trim()
      Me.IPAddress = If(ipAddress, "").Trim()
   End Sub

   Public ReadOnly Property Hostname As String
   Public ReadOnly Property IPAddress As String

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

End Class
