'--------------------------------------------------------------------------------------------------
' frmDevices: The form for managing devices
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Public Class frmDevices

   Private Const BaseTitle As String = "Devices"

   Private ReadOnly _devices As New List(Of Device)
   Private _currentPath As String      ' preset (.cfg) being edited, Nothing if none
   Private _dirty As Boolean           ' list changed since the last load / save
   Private _editing As Device          ' device loaded into the textboxes by Edit, Nothing if not editing
   Private ReadOnly _saved As New List(Of Device)   ' the list as last loaded / saved (what is on disk)
   Private _fileChanged As Boolean     ' a file was saved, loaded, created or closed in this window
   Private _key As PresetKey           ' key of the current file, Nothing if it is plain text
   Private _keyPassword As String      ' the password _key was made from
   Private _settingPswUi As Boolean    ' the code is setting the password controls: not a user change

   Public Sub New()
      Me.New(Nothing, Nothing)
   End Sub

   ''' <param name="devices">The list to edit.</param>
   ''' <param name="filePath">The preset file the list came from, Nothing if none.</param>
   Public Sub New(devices As IEnumerable(Of Device), filePath As String)
      InitializeComponent()
      If devices IsNot Nothing Then _devices.AddRange(devices)
      _saved.AddRange(_devices)
      _currentPath = filePath
   End Sub

   ''' <summary>The edited device list (read it after DialogResult.OK).</summary>
   Public ReadOnly Property Devices As IReadOnlyList(Of Device)
      Get
         Return _devices
      End Get
   End Property

   ''' <summary>The file the list was saved to (read it after DialogResult.OK).</summary>
   Public ReadOnly Property FilePath As String
      Get
         Return _currentPath
      End Get
   End Property

   Private Sub frmDevices_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = AppIcon
      lvDevices.Items.Clear()
      lvDevices.View = View.Details
      lvDevices.Columns.Add("HostName", 250, HorizontalAlignment.Left)
      lvDevices.Columns.Add("IP Address", 150, HorizontalAlignment.Left)

      btnAdd.Glyph = Glyphs.Add
      btnEdit.Glyph = Glyphs.Edit
      btnDelete.Glyph = Glyphs.Delete
      btnNew.Glyph = Glyphs.NewFile
      btnSave.Glyph = Glyphs.Save
      btnClose.Glyph = Glyphs.CloseFile
      btnLoad.Glyph = Glyphs.Load
      btnOk.Glyph = Glyphs.Ok
      btnUp.Glyph = Glyphs.Up
      btnDown.Glyph = Glyphs.Down

      txtBoxHostname.Cue = Glyphs.House & " HostName"
      txtBoxIPAddress.Cue = Glyphs.Globe & " IP Address"
      txtBoxPsw.Cue = Glyphs.Lock & " Password"

      ' an encrypted preset (opened by the monitor with its remembered key) needs its password here
      Dim key As PresetKey = Nothing, password As String = Nothing
      If _currentPath IsNot Nothing AndAlso IsEncryptedFile(_currentPath) Then
         Dim loaded As List(Of Device) = Nothing
         If Not AskPassword(_currentPath, loaded, key, password) Then
            DialogResult = DialogResult.Cancel     ' no password: close the form
            Return
         End If
         _devices.Clear()
         _devices.AddRange(loaded)
         _saved.Clear()
         _saved.AddRange(loaded)
      End If
      SetPasswordUi(key, password)

      AcceptButton = btnAdd           ' Enter in the textboxes adds the device
      Theme.Apply(Me)
      RefreshList()
      UpdateTitle()
   End Sub

   Private Sub frmDevices_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
      ' closing with X or Alt+F4 (Ok has already saved and set DialogResult)
      If e.CloseReason <> CloseReason.UserClosing OrElse DialogResult = DialogResult.OK Then Return
      If _dirty Then
         If Not ConfirmSaveChanges() Then
            e.Cancel = True                 ' Cancel, or the save failed / was cancelled: stay in the dialog
            Return
         End If
         If _dirty Then                     ' No: drop the unsaved changes, keep what is on disk
            _devices.Clear()
            _devices.AddRange(_saved)
            _dirty = False
         End If
      End If
      ' a file was saved, loaded, created or closed here: the monitor follows it, as with Ok;
      ' otherwise it would keep showing a list that no longer matches its file
      If _fileChanged Then DialogResult = DialogResult.OK
   End Sub

   Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
      ' add new device
      Dim device = ReadInput(Nothing)
      If device Is Nothing Then Return
      _devices.Add(device)
      MarkDirty()
      RefreshList()
      ClearInput()
   End Sub

   Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
      ' first click loads the selected device into the textboxes, second click applies the changes
      If _editing Is Nothing Then BeginEdit() Else ApplyEdit()
   End Sub

   Private Sub lvDevices_DoubleClick(sender As Object, e As EventArgs) Handles lvDevices.DoubleClick
      BeginEdit()
   End Sub

   Private Sub txtBox_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBoxHostname.KeyDown, txtBoxIPAddress.KeyDown
      ' Esc cancels the edit
      If e.KeyCode = Keys.Escape AndAlso _editing IsNot Nothing Then
         e.SuppressKeyPress = True
         EndEdit()
      End If
   End Sub

   ''' <summary>Loads the selected (or focused) device into the textboxes for editing.</summary>
   Private Sub BeginEdit()
      Dim item = If(lvDevices.SelectedItems.Count > 0, lvDevices.SelectedItems(0), lvDevices.FocusedItem)
      If item Is Nothing Then
         ShowWarning("Select a device to edit.", "Edit device")
         Return
      End If
      _editing = DirectCast(item.Tag, Device)
      txtBoxHostname.Text = _editing.Hostname
      txtBoxIPAddress.Text = _editing.IPAddress
      btnEdit.Text = "&Update"
      btnEdit.Glyph = Glyphs.Ok
      btnAdd.Enabled = False          ' Add would add a copy and leave the edit half done
      AcceptButton = btnEdit         ' Enter in the textboxes now applies the edit
      txtBoxHostname.Focus()
      txtBoxHostname.SelectAll()
   End Sub

   Private Sub ApplyEdit()
      Dim device = ReadInput(_editing)
      If device Is Nothing Then Return
      Dim index = _devices.IndexOf(_editing)
      If index >= 0 Then _devices(index) = device Else _devices.Add(device)
      EndEdit()
      MarkDirty()
      RefreshList()
      SelectDevice(device)
   End Sub

   ''' <summary>Leaves edit mode and clears the textboxes.</summary>
   Private Sub EndEdit()
      _editing = Nothing
      btnEdit.Text = "&Edit"
      btnEdit.Glyph = Glyphs.Edit
      btnAdd.Enabled = True
      AcceptButton = btnAdd
      ClearInput()
   End Sub

   ''' <summary>Validates the textboxes. Returns the device, or Nothing (after a warning) if invalid.</summary>
   ''' <param name="ignore">Device being edited: it is not a duplicate of itself.</param>
   Private Function ReadInput(ignore As Device) As Device
      Dim caption = If(ignore Is Nothing, "Add device", "Edit device")
      Dim host = txtBoxHostname.Text.Trim()
      Dim ip = txtBoxIPAddress.Text.Trim()

      If host = "" AndAlso ip = "" Then
         ShowWarning("Enter a hostname, an IP address or both.", caption)
         txtBoxHostname.Focus()
         Return Nothing
      End If

      If ip <> "" Then
         ' TryParse also accepts short forms ("10" = 0.0.0.10, "192.168.1" = 192.168.0.1) and reads
         ' leading zeros as octal ("010" = 8), so IPv4 must be 4 plain decimal parts;
         ' store the parsed form so duplicates compare correctly
         Dim parsed As System.Net.IPAddress = Nothing
         Dim valid = System.Net.IPAddress.TryParse(ip, parsed) AndAlso
                     (parsed.AddressFamily = System.Net.Sockets.AddressFamily.InterNetworkV6 OrElse
                      (ip.Count(Function(c) c = "."c) = 3 AndAlso ip.Split("."c).All(Function(p) p.Length = 1 OrElse p(0) <> "0"c)))
         If Not valid Then
            ShowWarning($"'{ip}' is not a valid IP address.", caption)
            txtBoxIPAddress.Focus()
            txtBoxIPAddress.SelectAll()
            Return Nothing
         End If
         ip = parsed.ToString()
      End If

      Dim duplicate = _devices.FirstOrDefault(Function(d) d IsNot ignore AndAlso
                                                 ((host <> "" AndAlso String.Equals(d.Hostname, host, StringComparison.OrdinalIgnoreCase)) OrElse
                                                  (ip <> "" AndAlso d.IPAddress = ip)))
      If duplicate IsNot Nothing Then
         ShowWarning($"This device is already in the list: {duplicate.DisplayName}", caption)
         Return Nothing
      End If

      Return New Device(host, ip)
   End Function

   Private Sub ClearInput()
      txtBoxHostname.Clear()
      txtBoxIPAddress.Clear()
      txtBoxHostname.Focus()
   End Sub

   Private Sub SelectDevice(device As Device)
      For Each item As ListViewItem In lvDevices.Items
         If item.Tag Is device Then
            item.Selected = True
            item.Focused = True
            item.EnsureVisible()
            Exit For
         End If
      Next
   End Sub

   Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
      DeleteSelected()
   End Sub

   Private Sub lvDevices_KeyDown(sender As Object, e As KeyEventArgs) Handles lvDevices.KeyDown
      If e.KeyCode = Keys.Delete Then DeleteSelected()
   End Sub

   Private Sub DeleteSelected()
      ' delete selected device(s)
      If lvDevices.SelectedItems.Count = 0 Then Return
      For Each item As ListViewItem In lvDevices.SelectedItems
         _devices.Remove(DirectCast(item.Tag, Device))
      Next
      MarkDirty()
      RefreshList()
   End Sub

   Private Sub btnUp_Click(sender As Object, e As EventArgs) Handles btnUp.Click
      MoveSelected(-1)
   End Sub

   Private Sub btnDown_Click(sender As Object, e As EventArgs) Handles btnDown.Click
      MoveSelected(1)
   End Sub

   ''' <summary>Moves the selected device(s) one place up (-1) or down (+1), keeping them selected.</summary>
   Private Sub MoveSelected(direction As Integer)
      If lvDevices.SelectedItems.Count = 0 Then Return
      Dim selected = lvDevices.SelectedItems.Cast(Of ListViewItem)().Select(Function(i) DirectCast(i.Tag, Device)).ToList()
      Dim moved = False
      ' walk from the side we move towards, so a block of selected items moves together
      ' and an item stops when the one ahead of it is selected and could not move
      Dim first = If(direction < 0, 0, _devices.Count - 1)
      Dim last = If(direction < 0, _devices.Count - 1, 0)
      For i = first To last Step -direction
         Dim target = i + direction
         If target < 0 OrElse target >= _devices.Count Then Continue For
         If Not selected.Contains(_devices(i)) OrElse selected.Contains(_devices(target)) Then Continue For
         Dim d = _devices(i)
         _devices(i) = _devices(target)
         _devices(target) = d
         moved = True
      Next
      If Not moved Then Return
      MarkDirty()
      RefreshList()
      For Each item As ListViewItem In lvDevices.Items
         item.Selected = selected.Contains(DirectCast(item.Tag, Device))
      Next
      Dim lead = lvDevices.SelectedItems(If(direction < 0, 0, lvDevices.SelectedItems.Count - 1))
      lead.Focused = True
      lead.EnsureVisible()
      lvDevices.Focus()
   End Sub

   Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
      ' create a new, empty preset and start editing it (encrypted if "Encrypt files" is checked)
      If Not ConfirmSaveChanges() Then Return
      Dim path = DeviceStore.AskSavePath(Me, "New devices file", "new devices." & DeviceStore.PresetExt)
      If path Is Nothing Then Return
      Dim previous = _devices.ToList()
      _devices.Clear()
      If Not SaveTo(path) Then
         _devices.AddRange(previous)     ' could not create the file: keep what was there
         Return
      End If
      RefreshList()
      txtBoxHostname.Focus()
   End Sub

   Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
      SaveCurrent()
   End Sub

   Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
      ' save and close the current file
      If _currentPath Is Nothing AndAlso _devices.Count = 0 Then Return    ' nothing open
      If Not SaveCurrent() Then Return
      _devices.Clear()
      _saved.Clear()
      _currentPath = Nothing
      _dirty = False
      SetPasswordUi(Nothing, Nothing)
      RefreshList()
      UpdateTitle()
   End Sub

   Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
      ' load devices from a preset in <exe folder>\Presets\*.cfg (asks for the password if it is encrypted)
      If Not ConfirmSaveChanges() Then Return
      Dim path = DeviceStore.AskOpenPath(Me)
      If path Is Nothing Then Return
      Try
         Dim loaded As List(Of Device) = Nothing
         Dim key As PresetKey = Nothing, password As String = Nothing
         If DeviceStore.IsEncrypted(path) Then
            If Not AskPassword(path, loaded, key, password) Then Return
         Else
            loaded = DeviceStore.Load(path)
         End If
         _devices.Clear()
         _devices.AddRange(loaded)
         _saved.Clear()
         _saved.AddRange(loaded)
         _fileChanged = True
         _currentPath = path
         _dirty = False
         SetPasswordUi(key, password)
         RefreshList()
         UpdateTitle()
      Catch ex As Exception
         MessageBox.Show(Me, $"Could not load '{path}':{vbCrLf}{ex.Message}", "Load devices", MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
      ' save devices to the current preset (asks for one if none is open)
      If Not SaveCurrent() Then Return    ' save cancelled or failed: stay in the dialog
      DialogResult = DialogResult.OK
   End Sub

   ''' <summary>Saves to the current file, asking for a path if none is open. False if cancelled or failed.</summary>
   Private Function SaveCurrent() As Boolean
      Dim path = If(_currentPath, DeviceStore.AskSavePath(Me))
      If path Is Nothing Then Return False
      Return SaveTo(path)
   End Function

   Private Function SaveTo(path As String) As Boolean
      Dim key As PresetKey = Nothing
      If chkBoxEncryptPresets.Checked Then
         Dim password = txtBoxPsw.Text
         If password = "" Then
            ShowWarning("Enter a password to encrypt the file, or uncheck 'Encrypt files'.", "Save devices")
            txtBoxPsw.Focus()
            Return False
         End If
         ' same password: keep the key (and its salt), so the remembered key stays valid
         key = If(_key IsNot Nothing AndAlso password = _keyPassword, _key, PresetKey.Create(password))
      End If
      Try
         DeviceStore.Save(path, _devices, key)
      Catch ex As Exception
         MessageBox.Show(Me, $"Could not save '{path}':{vbCrLf}{ex.Message}", "Save devices", MessageBoxButtons.OK, MessageBoxIcon.Error)
         Return False
      End Try
      _saved.Clear()
      _saved.AddRange(_devices)
      _fileChanged = True
      _currentPath = path
      _dirty = False
      _key = key
      _keyPassword = If(key Is Nothing, Nothing, txtBoxPsw.Text)
      UpdateTitle()
      Return True
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Encryption

   ''' <summary>True if the file exists and is encrypted; False if it cannot be read (it is then treated as plain).</summary>
   Private Shared Function IsEncryptedFile(path As String) As Boolean
      Try
         Return IO.File.Exists(path) AndAlso DeviceStore.IsEncrypted(path)
      Catch
         Return False
      End Try
   End Function

   ' Enter in the password box must not press Add / Update (AcceptButton)
   Private Sub txtBoxPsw_Enter(sender As Object, e As EventArgs) Handles txtBoxPsw.Enter
      AcceptButton = Nothing
   End Sub

   Private Sub txtBoxPsw_Leave(sender As Object, e As EventArgs) Handles txtBoxPsw.Leave
      AcceptButton = If(_editing IsNot Nothing, btnEdit, btnAdd)
   End Sub

   ''' <summary>Asks for the password of an encrypted preset and loads it. False if cancelled.</summary>
   Private Function AskPassword(path As String, ByRef devices As List(Of Device), ByRef key As PresetKey, ByRef password As String) As Boolean
      Dim loaded As List(Of Device) = Nothing
      Dim fileKey As PresetKey = Nothing
      Dim check = Function(pw As String) As String
                     Try
                        loaded = DeviceStore.Load(path, pw, fileKey)
                        Return Nothing
                     Catch ex As Security.Cryptography.CryptographicException
                        Return "Wrong password."
                     Catch ex As Exception
                        Return ex.Message
                     End Try
                  End Function
      Using f As New frmPassword(IO.Path.GetFileName(path), check)
         If f.ShowDialog(Me) <> DialogResult.OK Then Return False
         devices = loaded
         key = fileKey
         password = f.Password
      End Using
      Return True
   End Function

   ''' <summary>Shows the encryption state of the current file: an encrypted file shows its password;
   ''' a plain file is unchecked; with no file open the last choice (registry) is used.</summary>
   Private Sub SetPasswordUi(key As PresetKey, password As String)
      _key = key
      _keyPassword = password
      _settingPswUi = True
      If key IsNot Nothing Then
         chkBoxEncryptPresets.Checked = True
      ElseIf _currentPath IsNot Nothing Then
         chkBoxEncryptPresets.Checked = False
      Else
         chkBoxEncryptPresets.Checked = AppSettings.EncryptPresets
      End If
      txtBoxPsw.Text = If(password, "")
      txtBoxPsw.Enabled = chkBoxEncryptPresets.Checked
      _settingPswUi = False
   End Sub

   Private Sub chkBoxEncryptPresets_CheckedChanged(sender As Object, e As EventArgs) Handles chkBoxEncryptPresets.CheckedChanged
      txtBoxPsw.Enabled = chkBoxEncryptPresets.Checked
      If _settingPswUi Then Return
      AppSettings.EncryptPresets = chkBoxEncryptPresets.Checked     ' registry: EncryptPresets
      If chkBoxEncryptPresets.Checked AndAlso txtBoxPsw.Text = "" Then txtBoxPsw.Focus()
      If _currentPath IsNot Nothing Then MarkDirty()               ' saving will (de)crypt the file
   End Sub

   Private Sub txtBoxPsw_TextChanged(sender As Object, e As EventArgs) Handles txtBoxPsw.TextChanged
      If _settingPswUi OrElse Not chkBoxEncryptPresets.Checked Then Return
      If _currentPath IsNot Nothing Then MarkDirty()               ' saving will use the new password
   End Sub

   ''' <summary>If there are unsaved changes, asks to save them. False if the user cancelled.</summary>
   Private Function ConfirmSaveChanges() As Boolean
      If Not _dirty Then Return True
      Dim name = If(_currentPath IsNot Nothing, IO.Path.GetFileName(_currentPath), "the device list")
      Select Case MessageBox.Show(Me, $"Save changes to {name}?", BaseTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
         Case DialogResult.Yes : Return SaveCurrent()
         Case DialogResult.No : Return True
         Case Else : Return False
      End Select
   End Function

   Private Sub MarkDirty()
      _dirty = True
      UpdateTitle()
   End Sub

   Private Sub UpdateTitle()
      Dim mark = If(_dirty, " *", "")
      Text = If(_currentPath Is Nothing, BaseTitle & mark, $"{BaseTitle} - {IO.Path.GetFileNameWithoutExtension(_currentPath)}{mark}")
   End Sub

   Private Sub RefreshList()
      ' leave edit mode if the edited device is gone (deleted, New, Load, Close)
      If _editing IsNot Nothing AndAlso Not _devices.Contains(_editing) Then EndEdit()
      lvDevices.BeginUpdate()
      lvDevices.Items.Clear()
      For Each d In _devices
         Dim item As New ListViewItem(d.Hostname) With {.Tag = d}
         item.SubItems.Add(d.IPAddress)
         lvDevices.Items.Add(item)
      Next
      lvDevices.EndUpdate()
   End Sub

   Private Sub ShowWarning(message As String, Optional caption As String = "Add device")
      MessageBox.Show(Me, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
   End Sub

End Class
