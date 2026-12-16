'--------------------------------------------------------------------------------------------------
' frmMonitor: The main monitoring form
'    © 2026 Remus Rigo
'       v1.0.20261216
'--------------------------------------------------------------------------------------------------

Public Class frmMonitor

   Private Const PingTimeoutMs As Integer = 1000

   Private ReadOnly _devices As New List(Of Device)
   Private ReadOnly _cards As New Dictionary(Of Device, DeviceCard)
   Private WithEvents tmrPing As New System.Windows.Forms.Timer
   Private _pinging As Boolean
   Private _pingAgain As Boolean       ' the list changed during a ping round: ping the new list right after it
   Private _presetPath As String       ' preset being monitored, Nothing if none
   Private _showMode As ShowDevicesMode = ShowDevicesMode.ShowAll
   Private _showDescription As Boolean ' cards: description as title, hostname as tooltip

   Private Sub frmMonitor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = AppIcon
      btnLoad.Glyph = Glyphs.Load
      btnDevices.Glyph = Glyphs.Devices
      btnSettings.Glyph = Glyphs.Settings
      tipCards.SetToolTip(btnSettings, "Settings")
      btnSwitch.Glyph = Glyphs.Switch
      _showDescription = AppSettings.CardShowsDescription
      UpdateSwitchTip()
      AddHandler Theme.Changed, AddressOf Theme_Changed
      ApplyTheme()

      tmrPing.Interval = AppSettings.PingIntervalSeconds * 1000

      ' restore the filter before the handlers are attached, so loading does not write it back
      _showMode = AppSettings.ShowDevices
      Select Case _showMode
         Case ShowDevicesMode.ShowOnline : rbtnOnline.Checked = True
         Case ShowDevicesMode.ShowOffline : rbtnOffline.Checked = True
         Case Else : rbtnAll.Checked = True
      End Select
      AddHandler rbtnAll.CheckedChanged, AddressOf rbtnShow_CheckedChanged
      AddHandler rbtnOnline.CheckedChanged, AddressOf rbtnShow_CheckedChanged
      AddHandler rbtnOffline.CheckedChanged, AddressOf rbtnShow_CheckedChanged

      UpdateCounts()
      UpdateTitle()
      LoadLastPreset()
   End Sub

   ''' <summary>Reopens the preset used last time, if it still exists and is in the Presets folder.</summary>
   Private Sub LoadLastPreset()
      Dim path = AppSettings.LastPreset
      If Not DeviceStore.IsPresetPath(path) OrElse Not IO.File.Exists(path) Then Return
      Try
         SetDevices(DeviceStore.Load(path))
         SetPresetPath(path)
      Catch ex As Exception
         MessageBox.Show(Me, $"Could not load the last preset '{path}':{vbCrLf}{ex.Message}", "Load devices", MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End Try
   End Sub

   Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
      Using f As New frmCfg
         If f.ShowDialog(Me) = DialogResult.OK Then
            tmrPing.Interval = PingIntervalSeconds * 1000   ' setting Interval restarts a running timer
            ApplyCardSize()
         End If
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' System menu (caption right-click): "About" after "Close Alt+F4"
   Private Const SC_ABOUT As UInteger = &H100   ' own command id: low 4 bits clear, below the SC_* range

   Protected Overrides Sub OnHandleCreated(e As EventArgs)
      MyBase.OnHandleCreated(e)
      ' the system menu belongs to the window handle, so add the item each time a handle is created
      Dim hMenu = API.GetSystemMenu(Handle, False)
      If hMenu = IntPtr.Zero Then Return
      API.AppendMenu(hMenu, API.MF_SEPARATOR, 0, Nothing)
      API.AppendMenu(hMenu, API.MF_STRING, SC_ABOUT, "About")
   End Sub

   Protected Overrides Sub WndProc(ByRef m As Message)
      If m.Msg = API.WM_SYSCOMMAND AndAlso (m.WParam.ToInt64() And &HFFF0) = SC_ABOUT Then
         Using f As New frmAbout()
            f.ShowDialog(Me)
         End Using
         Return
      End If
      MyBase.WndProc(m)
   End Sub

   Private Sub frmMonitor_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
      RemoveHandler Theme.Changed, AddressOf Theme_Changed
      tmrPing.Stop()
      tmrPing.Dispose()
   End Sub

   Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
      ' load devices from a preset in <exe folder>\Presets\*.cfg (encrypted ones with their remembered key)
      Dim path = AskOpenPath(Me)
      If path Is Nothing Then Return
      Try
         SetDevices(DeviceStore.Load(path))
         SetPresetPath(path)
         LastPreset = path
      Catch ex As Exception
         MessageBox.Show(Me, $"Could not load '{path}':{vbCrLf}{ex.Message}", "Load devices", MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   Private Sub btnDevices_Click(sender As Object, e As EventArgs) Handles btnDevices.Click
      Using f As New frmDevices(_devices, _presetPath)
         If f.ShowDialog(Me) = DialogResult.OK Then
            SetDevices(f.Devices)
            SetPresetPath(f.FilePath)                ' the file just saved
            LastPreset = f.FilePath
         End If
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Show filter: All / Online / Offline
   Private Sub rbtnShow_CheckedChanged(sender As Object, e As EventArgs)
      Dim rb = DirectCast(sender, RadioButton)
      If Not rb.Checked Then Return            ' the button being unchecked also raises the event
      _showMode = If(rb Is rbtnOnline, ShowDevicesMode.ShowOnline,
                  If(rb Is rbtnOffline, ShowDevicesMode.ShowOffline, ShowDevicesMode.ShowAll))
      AppSettings.ShowDevices = _showMode
      ApplyFilter()
   End Sub

   ''' <summary>Shows only the cards that match the filter. Devices not pinged yet show only under All.</summary>
   Private Sub ApplyFilter()
      pnlDisplay.SuspendLayout()
      For Each kv In _cards
         Dim online = kv.Key.IsOnline
         Select Case _showMode
            Case ShowDevicesMode.ShowOnline : kv.Value.Visible = online.HasValue AndAlso online.Value
            Case ShowDevicesMode.ShowOffline : kv.Value.Visible = online.HasValue AndAlso Not online.Value
            Case Else : kv.Value.Visible = True
         End Select
      Next
      pnlDisplay.ResumeLayout()
   End Sub

   ''' <summary>Resizes all cards to the CardWidth / CardHeight settings.</summary>
   Private Sub ApplyCardSize()
      Dim w = AppSettings.CardWidth, h = AppSettings.CardHeight
      pnlDisplay.SuspendLayout()
      For Each card In _cards.Values
         card.SetCardSize(w, h)
      Next
      pnlDisplay.ResumeLayout()
   End Sub

   Private Sub SetPresetPath(path As String)
      _presetPath = path
      UpdateTitle()
   End Sub

   Private Sub UpdateTitle()
      ' "DevMon - office" for Presets\office.cfg
      'Text = If(_presetPath Is Nothing, "DevMon", $"DevMon - {IO.Path.GetFileNameWithoutExtension(_presetPath)}")
      Text = If(_presetPath Is Nothing, appTitle, $"{appTitle} - {IO.Path.GetFileNameWithoutExtension(_presetPath)}")

   End Sub

   Private Sub btnSwitch_Click(sender As Object, e As EventArgs) Handles btnSwitch.Click
      ' switch the cards between hostname (description as tooltip) and description (hostname as tooltip)
      _showDescription = Not _showDescription
      AppSettings.CardShowsDescription = _showDescription     ' registry: CardShowsDescription
      For Each card In _cards.Values
         card.ShowDescription = _showDescription
         SetCardTip(card)
      Next
      UpdateSwitchTip()
   End Sub

   Private Sub UpdateSwitchTip()
      ' say what a click does
      tipCards.SetToolTip(btnSwitch, If(_showDescription, "Show hostnames on the cards", "Show descriptions on the cards"))
   End Sub

   Private Sub SetCardTip(card As DeviceCard)
      Dim tip = card.TooltipText
      tipCards.SetToolTip(card, If(tip = "", Nothing, tip))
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
         tipCards.SetToolTip(card, Nothing)
         card.Dispose()
      Next
      _cards.Clear()
      For Each d In _devices
         Dim card As New DeviceCard(d)
         card.ShowDescription = _showDescription
         _cards(d) = card
         SetCardTip(card)
         pnlDisplay.Controls.Add(card)
      Next
      pnlDisplay.ResumeLayout()
      ApplyFilter()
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
         ApplyFilter()                          ' a device may have gone online/offline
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
