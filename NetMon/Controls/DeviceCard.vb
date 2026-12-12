'--------------------------------------------------------------------------------------------------
' DeviceCard.vb: A control for displaying device information
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D

''' <summary>Card showing a status dot (green online / red offline / grey unknown), the hostname,
''' and below it the IP address and response time.</summary>
Public Class DeviceCard
   Inherits Control

   Private Const DotSize As Integer = 12

   Private ReadOnly _titleFont As New Font("Segoe UI", 10.0F)
   Private ReadOnly _detailsFont As New Font("Segoe UI", 8.5F)

   Public ReadOnly Property Device As Device

   Public Sub New(device As Device)
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
      Me.Device = device
      Size = New Size(200, 52)
      Margin = New Padding(6)
      Font = _titleFont
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim p = Theme.Current
      Dim g = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, p.Back))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Using path = Shapes.RoundedRect(New RectangleF(0.5F, 0.5F, Width - 2, Height - 2), 8),
            b As New SolidBrush(p.Surface), pen As New Pen(p.Border)
         g.FillPath(b, path)
         g.DrawPath(pen, path)
      End Using

      Dim dotColor = If(Not Device.IsOnline.HasValue, p.Unknown, If(Device.IsOnline.Value, p.Online, p.Offline))
      Using b As New SolidBrush(dotColor)
         g.FillEllipse(b, 14, (Height - DotSize) / 2.0F, DotSize, DotSize)
      End Using

      Dim flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
      Dim textLeft = 14 + DotSize + 10
      Dim textWidth = Width - textLeft - 10
      Dim details = DetailsText()
      If details = "" Then
         TextRenderer.DrawText(g, Device.DisplayName, Font, New Rectangle(textLeft, 0, textWidth, Height), p.Fore, flags)
      Else
         Dim half = Height \ 2
         TextRenderer.DrawText(g, Device.DisplayName, Font, New Rectangle(textLeft, 4, textWidth, half - 4), p.Fore, flags)
         TextRenderer.DrawText(g, details, _detailsFont, New Rectangle(textLeft, half, textWidth, half - 6), p.ForeDim, flags)
      End If
   End Sub

   ''' <summary>Second line: IP address (if not already the title) and response time.</summary>
   Private Function DetailsText() As String
      Dim parts As New List(Of String)
      If Device.IPAddress <> "" AndAlso Device.IPAddress <> Device.DisplayName Then parts.Add(Device.IPAddress)
      If Device.RoundtripMs.HasValue Then
         parts.Add(If(Device.RoundtripMs.Value < 1, "<1 ms", $"{Device.RoundtripMs.Value} ms"))
      ElseIf Device.IsOnline.HasValue AndAlso Not Device.IsOnline.Value Then
         parts.Add("offline")
      End If
      Return String.Join(" · ", parts)
   End Function

   Protected Overrides Sub Dispose(disposing As Boolean)
      MyBase.Dispose(disposing)
      ' a Control does not dispose a Font assigned to it; free both after the base is done
      If disposing Then
         _titleFont.Dispose()
         _detailsFont.Dispose()
      End If
   End Sub

End Class
