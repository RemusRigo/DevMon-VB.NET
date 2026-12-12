'--------------------------------------------------------------------------------------------------
' RoundButton: A custom button control with a rounded shape
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>Pill-shaped (or circular when square) button with an optional glyph. Colors follow Theme.</summary>
Public Class RoundButton
   Inherits Button

   Private _glyph As String = ""
   Private _glyphFont As Font
   Private _hover As Boolean
   Private _pressed As Boolean

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
      FlatStyle = FlatStyle.Flat
      FlatAppearance.BorderSize = 0
      Cursor = Cursors.Hand
   End Sub

   <Category("Appearance"), DefaultValue("")>
   Public Property Glyph As String
      Get
         Return _glyph
      End Get
      Set(value As String)
         _glyph = If(value, "")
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

   Protected Overrides Sub OnMouseEnter(e As EventArgs)
      _hover = True : Invalidate()
      MyBase.OnMouseEnter(e)
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      _hover = False : _pressed = False : Invalidate()
      MyBase.OnMouseLeave(e)
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      If e.Button = MouseButtons.Left Then _pressed = True : Invalidate()
      MyBase.OnMouseDown(e)
   End Sub

   Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
      _pressed = False : Invalidate()
      MyBase.OnMouseUp(e)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim p = Theme.Current
      Dim g = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, p.Back))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim fill = If(Not Enabled, p.ButtonBack, If(_pressed, p.ButtonPressed, If(_hover, p.ButtonHover, p.ButtonBack)))
      Dim border = If(Focused AndAlso ShowFocusCues, p.Accent, p.Border)
      Dim r As New RectangleF(0.5F, 0.5F, Width - 2, Height - 2)
      Using path = Shapes.RoundedRect(r, r.Height / 2), b As New SolidBrush(fill), pen As New Pen(border)
         g.FillPath(b, path)
         g.DrawPath(pen, path)
      End Using

      Dim fore = If(Enabled, p.Fore, p.ForeDim)
      Dim flags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter
      Dim hasGlyph = _glyph <> ""
      Dim hasText = Not String.IsNullOrEmpty(Text)
      Dim gs = If(hasGlyph, TextRenderer.MeasureText(g, _glyph, GlyphFont, Size.Empty, flags), Size.Empty)
      Dim ts = If(hasText, TextRenderer.MeasureText(g, Text, Font, Size.Empty, flags), Size.Empty)
      Dim gap = If(hasGlyph AndAlso hasText, 6, 0)
      Dim x = (Width - (gs.Width + gap + ts.Width)) \ 2
      If hasGlyph Then TextRenderer.DrawText(g, _glyph, GlyphFont, New Rectangle(x, 0, gs.Width, Height), fore, flags)
      If hasText Then TextRenderer.DrawText(g, Text, Font, New Rectangle(x + gs.Width + gap, 0, ts.Width, Height), fore, flags)
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then _glyphFont?.Dispose()
      MyBase.Dispose(disposing)
   End Sub

End Class
