'--------------------------------------------------------------------------------------------------
' Shapes.vb: A module for creating custom shapes
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D

Public Module Shapes

   Public Function RoundedRect(r As RectangleF, radius As Single) As GraphicsPath
      Dim d = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
      Dim path As New GraphicsPath()
      If d <= 0 Then
         path.AddRectangle(r)
         Return path
      End If
      path.AddArc(r.X, r.Y, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

End Module
