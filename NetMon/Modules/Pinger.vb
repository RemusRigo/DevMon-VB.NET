'--------------------------------------------------------------------------------------------------
' Pinger.vb: A module for pinging devices
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.Net.NetworkInformation
Imports System.Threading

Public Module Pinger

   Private _poolReady As Boolean

   ''' <summary>Pings all devices in parallel (blocking) and stores the result in Device.IsOnline / RoundtripMs.</summary>
   Public Sub PingAll(devices As IList(Of Device), timeoutMs As Integer)
      EnsureThreads()
      Dim options As New ParallelOptions With {.MaxDegreeOfParallelism = 64}
      Parallel.For(0, devices.Count, options,
         Sub(i)
            Dim rtt = PingOne(devices(i).Target, timeoutMs)
            devices(i).RoundtripMs = rtt
            devices(i).IsOnline = rtt.HasValue
         End Sub)
   End Sub

   ''' <summary>Returns the response time in ms, or Nothing if the device did not answer.</summary>
   Private Function PingOne(target As String, timeoutMs As Integer) As Long?
      If String.IsNullOrWhiteSpace(target) Then Return Nothing
      Try
         Using p As New Ping()
            Dim reply = p.Send(target, timeoutMs)
            If reply.Status = IPStatus.Success Then Return reply.RoundtripTime
            Return Nothing
         End Using
      Catch ex As Exception
         ' PingException (e.g. hostname cannot be resolved), ArgumentException (bad name), ...
         ' Any exception escaping Parallel.For would crash the app, so treat it as offline.
         Return Nothing
      End Try
   End Function

   ' Ping.Send blocks its thread until it times out, so let the pool start enough
   ' threads right away; otherwise offline devices are pinged a few at a time.
   Private Sub EnsureThreads()
      If _poolReady Then Return
      Dim workers, io As Integer
      ThreadPool.GetMinThreads(workers, io)
      ThreadPool.SetMinThreads(Math.Max(workers, 64), io)
      _poolReady = True
   End Sub

End Module
