'--------------------------------------------------------------------------------------------------
' frmCfg: Settings dialog
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

''' <summary>Settings dialog. Values are stored in the registry (AppSettings) when Ok is pressed.</summary>
Public Class frmCfg

   Private Sub frmCfg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      btnOk.Glyph = Glyphs.Ok
      btnCancel.Glyph = Glyphs.Cancel
      nudInterval.Minimum = AppSettings.MinPingIntervalSeconds
      nudInterval.Maximum = AppSettings.MaxPingIntervalSeconds
      nudInterval.Value = AppSettings.PingIntervalSeconds
      Theme.Apply(Me)
   End Sub

   Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
      AppSettings.PingIntervalSeconds = CInt(nudInterval.Value)    ' registry: PingInterval
      DialogResult = DialogResult.OK
   End Sub

End Class
