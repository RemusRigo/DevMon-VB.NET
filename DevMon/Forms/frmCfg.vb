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
      For Each tb In {tbCardWidth, tbCardHeight}
         tb.Minimum = AppSettings.MinCardSize
         tb.Maximum = AppSettings.MaxCardSize
      Next
      tbCardWidth.Value = AppSettings.CardWidth
      tbCardHeight.Value = AppSettings.CardHeight
      UpdateCardSizeLabels()
      Theme.Apply(Me)
   End Sub

   Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
      AppSettings.PingIntervalSeconds = CInt(nudInterval.Value)    ' registry: PingInterval
      AppSettings.CardWidth = tbCardWidth.Value                     ' registry: CardWidth
      AppSettings.CardHeight = tbCardHeight.Value                   ' registry: CardHeight
      DialogResult = DialogResult.OK
   End Sub

   Private Sub tbCardSize_ValueChanged(sender As Object, e As EventArgs) Handles tbCardWidth.ValueChanged, tbCardHeight.ValueChanged
      UpdateCardSizeLabels()
   End Sub

   Private Sub UpdateCardSizeLabels()
      lblCardWidth.Text = $"Card width: {tbCardWidth.Value}%"
      lblCardHeight.Text = $"Card height: {tbCardHeight.Value}%"
   End Sub

End Class
