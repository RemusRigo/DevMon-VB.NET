'--------------------------------------------------------------------------------------------------
' frmMonitor: The main monitoring form
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Public Class frmMonitor

   Private Const PingTimeoutMs As Integer = 1000

   Private ReadOnly _devices As New List(Of Device)
   Private ReadOnly _cards As New Dictionary(Of Device, DeviceCard)
   Private WithEvents tmrPing As New System.Windows.Forms.Timer
   Private _pinging As Boolean
   Private _pingAgain As Boolean       ' the list changed during a ping round: ping the new list right after it
   Private _presetPath As String       ' preset being monitored, Nothing if none

   Private Sub frmMonitor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = AppIcon
      btnLoad.Glyph = Glyphs.Load
      btnDevices.Glyph = Glyphs.Devices
      btnSettings.Glyph = Glyphs.Settings
      tipCards.SetToolTip(btnSettings, "Settings")
      AddHandler Theme.Changed, AddressOf Theme_Changed
      ApplyTheme()

      tmrPing.Interval = AppSettings.PingIntervalSeconds * 1000

      UpdateCounts()
      UpdateTitle()
      LoadLastPreset()
   End Sub

   ''' <summary>Reopens the preset used last time, if it still exists.</summary>
   Private Sub LoadLastPreset()
      Dim path = AppSettings.LastPreset
      If String.IsNullOrEmpty(path) OrElse Not IO.File.Exists(path) Then Return
      Try
         SetDevices(DeviceStore.Load(path))
         SetPresetPath(path)
      Catch ex As Exception
         MessageBox.Show(Me, $"Could not load the last preset '{path}':{vbCrLf}{ex.Message}", "Load devices", MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End Try
   End Sub

   Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
      Using f As New frmCfg()
         If f.ShowDialog(Me) = DialogResult.OK Then
            tmrPing.Interval = AppSettings.PingIntervalSeconds * 1000   ' setting Interval restarts a running timer
         End If
      End Using
   End Sub

   Private Sub frmMonitor_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
      RemoveHandler Theme.Changed, AddressOf Theme_Changed
      tmrPing.Stop()
      tmrPing.Dispose()
   End Sub

   Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
      ' load devices from json file in <exe folder>\Presets\*.json
      Dim path = DeviceStore.AskOpenPath(Me)
      If path Is Nothing Then Return
      Try
         SetDevices(DeviceStore.Load(path))
         SetPresetPath(path)
         AppSettings.LastPreset = path
      Catch ex As Exception
         MessageBox.Show(Me, $"Could not load '{path}':{vbCrLf}{ex.Message}", "Load devices", MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   Private Sub btnDevices_Click(sender As Object, e As EventArgs) Handles btnDevices.Click
      Using f As New frmDevices(_devices, _presetPath)
         If f.ShowDialog(Me) = DialogResult.OK Then
            SetDevices(f.Devices)
            SetPresetPath(f.FilePath)                ' the file just saved
            AppSettings.LastPreset = f.FilePath
         End If
      End Using
   End Sub

   Private Sub SetPresetPath(path As String)
      _presetPath = path
      UpdateTitle()
   End Sub

   Private Sub UpdateTitle()
      ' "DevMon - office" for Presets\office.json
      Text = If(_presetPath Is Nothing, "DevMon", $"DevMon - {IO.Path.GetFileNameWithoutExtension(_presetPath)}")
   End Sub

   Private Sub btnTheme_Click(sender As Object, e As EventArgs) Handles btnTheme.Click
      Theme.Toggle()
   End Sub

   Private Sub Theme_Changed(sender As Object, e As EventArgs)
      ApplyTheme()
   End Sub

   Private Sub ApplyTheme()
      Theme.Apply(Me)
      pnlOptions.BackColor = Theme.Current.Bar
      pnlInfo.BackColor = Theme.Current.Bar
      ' show the theme you switch TO
      btnTheme.Glyph = If(Theme.IsDark, Glyphs.Sun, Glyphs.Moon)
      tipCards.SetToolTip(btnTheme, If(Theme.IsDark, "Switch to light theme", "Switch to dark theme"))
   End Sub

   Private Sub SetDevices(devices As IEnumerable(Of Device))
      Dim list = devices.ToList()     ' copy first: devices may be _devices itself
      _devices.Clear()
      _devices.AddRange(list)
      RebuildCards()
      UpdateCounts()
      If _devices.Count > 0 Then
         tmrPing.Start()
         PingNow(newList:=True)
      Else
         tmrPing.Stop()
      End If
   End Sub

   Private Sub RebuildCards()
      pnlDisplay.SuspendLayout()
      For Each card In _cards.Values
         pnlDisplay.Controls.Remove(card)
         card.Dispose()
      Next
      _cards.Clear()
      For Each d In _devices
         Dim card As New DeviceCard(d)
         _cards(d) = card
         pnlDisplay.Controls.Add(card)
      Next
      pnlDisplay.ResumeLayout()
   End Sub

   Private Sub tmrPing_Tick(sender As Object, e As EventArgs) Handles tmrPing.Tick
      PingNow()
   End Sub

   Private Async Sub PingNow(Optional newList As Boolean = False)
      If _devices.Count = 0 Then Return
      If _pinging Then
         ' a timer tick can wait for the next one, but a new list would stay grey for a whole interval
         If newList Then _pingAgain = True
         Return
      End If
      _pinging = True
      Try
         Dim snapshot = _devices.ToArray()
         Await Task.Run(Sub() Pinger.PingAll(snapshot, PingTimeoutMs))
         If IsDisposed Then Return
         ' cards of a list replaced while pinging are gone, so they are skipped
         For Each d In snapshot
            Dim card As DeviceCard = Nothing
            If _cards.TryGetValue(d, card) Then card.Invalidate()
         Next
         UpdateCounts()
      Finally
         _pinging = False
      End Try
      If _pingAgain AndAlso Not IsDisposed Then
         _pingAgain = False
         PingNow()
      End If
   End Sub

   Private Sub UpdateCounts()
      ' IsOnline is Nothing until the first ping; compare explicitly, because in VB
      ' "Nothing = True" is Nothing (not False) and would throw when used as Boolean.
      lblOnline.Text = $"Online: {_devices.Where(Function(d) d.IsOnline.HasValue AndAlso d.IsOnline.Value).Count()}"
      lblOffline.Text = $"Offline: {_devices.Where(Function(d) d.IsOnline.HasValue AndAlso Not d.IsOnline.Value).Count()}"
   End Sub

End Class
