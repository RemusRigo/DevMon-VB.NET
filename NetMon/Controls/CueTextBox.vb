'--------------------------------------------------------------------------------------------------
' CueTextBox.vb: A custom TextBox control with a placeholder (cue) feature
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel

''' <summary>TextBox with a placeholder (cue) drawn while it is empty. The cue may mix glyphs
''' (Private Use Area chars, drawn with the icon font) and normal text, e.g. Glyphs.House &amp; " HostName".
''' Works on .NET Framework 4.8 too, where TextBox.PlaceholderText does not exist.</summary>
Public Class CueTextBox
   Inherits TextBox

   Private Const WM_PAINT As Integer = &HF

   Private _cue As String = ""
   Private _glyphFont As Font

   <Category("Appearance"), DefaultValue("")>
   Public Property Cue As String
      Get
         Return _cue
      End Get
      Set(value As String)
         _cue = If(value, "")
         Invalidate()
      End Set
   End Property

   Private ReadOnly Property GlyphFont As Font
      Get
         If _glyphFont Is Nothing Then _glyphFont = New Font(Glyphs.FontFamilyName, Font.SizeInPoints, GraphicsUnit.Point)
         Return _glyphFont
      End Get
   End Property

   Protected Overrides Sub OnFontChanged(e As EventArgs)
      _glyphFont?.Dispose()
      _glyphFont = Nothing
      MyBase.OnFontChanged(e)
   End Sub

   ' the edit control repaints itself in these cases, so redraw the cue afterwards
   Protected Overrides Sub OnTextChanged(e As EventArgs)
      MyBase.OnTextChanged(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnGotFocus(e As EventArgs)
      MyBase.OnGotFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnLostFocus(e As EventArgs)
      MyBase.OnLostFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub WndProc(ByRef m As Message)
      MyBase.WndProc(m)
      If m.Msg = WM_PAINT AndAlso TextLength = 0 AndAlso _cue <> "" Then DrawCue()
   End Sub

   Private Sub DrawCue()
      Dim color = Theme.Current.ForeDim
      Dim flags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or
                  TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix
      Dim height = ClientSize.Height
      Dim x = 2                                 ' same left margin the edit control uses for text
      Using g = CreateGraphics()
         For Each run In SplitRuns(_cue)
            Dim f = If(run.IsGlyph, GlyphFont, Font)
            Dim w = TextRenderer.MeasureText(g, run.Text, f, Size.Empty, flags).Width
            TextRenderer.DrawText(g, run.Text, f, New Rectangle(x, 0, Math.Max(0, ClientSize.Width - x), height), color, flags Or TextFormatFlags.EndEllipsis)
            x += w
            If x >= ClientSize.Width Then Exit For
         Next
      End Using
   End Sub

   ''' <summary>Splits the cue into runs of glyph chars (U+E000–U+F8FF) and normal text.</summary>
   Private Shared Iterator Function SplitRuns(s As String) As IEnumerable(Of (Text As String, IsGlyph As Boolean))
      Dim start = 0
      For i = 1 To s.Length
         If i = s.Length OrElse IsGlyphChar(s(i)) <> IsGlyphChar(s(start)) Then
            Yield (s.Substring(start, i - start), IsGlyphChar(s(start)))
            start = i
         End If
      Next
   End Function

   Private Shared Function IsGlyphChar(c As Char) As Boolean
      Return c >= ChrW(&HE000) AndAlso c <= ChrW(&HF8FF)
   End Function

   Protected Overrides Sub Dispose(disposing As Boolean)
      MyBase.Dispose(disposing)
      If disposing Then _glyphFont?.Dispose()
   End Sub

End Class
