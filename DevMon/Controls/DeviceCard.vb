'--------------------------------------------------------------------------------------------------
' DeviceCard.vb: A control for displaying device information
'    © 2026 Remus Rigo
'       v1.0.20261216
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D

''' <summary>Card showing a status dot (green online / red offline / grey unknown), the hostname
''' (or the description, see ShowDescription), and below it the IP address and response time.</summary>
Public Class DeviceCard
   Inherits Control

   ' sizes at 100 %
   Private Const BaseWidth As Integer = 200
   Private Const BaseHeight As Integer = 52
   Private Const BaseDot As Integer = 12
   Private Const BaseTitlePt As Single = 10.0F
   Private Const BaseDetailsPt As Single = 8.5F

   Private _widthPct As Integer = 100
   Private _scale As Single = 1.0F      ' height scale: fonts, dot, paddings follow the height
   Private _titleFont As Font
   Private _detailsFont As Font

   Public ReadOnly Property Device As Device

   Private _showDescription As Boolean

   ''' <summary>True: the title is the description (if the device has one) and the tooltip the hostname.
   ''' False: the title is the hostname and the tooltip the description.</summary>
   <ComponentModel.DefaultValue(False)>
   Public Property ShowDescription As Boolean
      Get
         Return _showDescription
      End Get
      Set(value As Boolean)
         If value = _showDescription Then Return
         _showDescription = value
         Invalidate()
      End Set
   End Property

   ''' <summary>The text drawn as the card title.</summary>
   Public ReadOnly Property TitleText As String
      Get
         Return If(_showDescription AndAlso Device.Description <> "", Device.Description, Device.DisplayName)
      End Get
   End Property

   ''' <summary>The text for the card tooltip: whichever of hostname / description is not the title. "" for none.</summary>
   Public ReadOnly Property TooltipText As String
      Get
         If _showDescription AndAlso Device.Description <> "" Then Return Device.DisplayName
         Return Device.Description
      End Get
   End Property

   Public Sub New(device As Device)
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
      Me.Device = device
      SetCardSize(AppSettings.CardWidth, AppSettings.CardHeight)
   End Sub

   ''' <summary>Sets the card size in percent of the base card (200 x 52 px at 100 %).
   ''' The width only gives the text more room; the height also scales fonts, dot and paddings.</summary>
   Public Sub SetCardSize(widthPercent As Integer, heightPercent As Integer)
      _widthPct = widthPercent
      Dim newScale = heightPercent / 100.0F
      If _titleFont Is Nothing OrElse newScale <> _scale Then
         _scale = newScale
         Dim oldTitle = _titleFont, oldDetails = _detailsFont
         _titleFont = New Font("Segoe UI", BaseTitlePt * _scale)
         _detailsFont = New Font("Segoe UI", BaseDetailsPt * _scale)
         Font = _titleFont
         oldTitle?.Dispose()
         oldDetails?.Dispose()
      End If
      Size = New Size(CInt(Math.Round(BaseWidth * _widthPct / 100.0)), S(BaseHeight))
      Margin = New Padding(S(6))
      Invalidate()
   End Sub

   ''' <summary>Scales a 100 % pixel value by the card height.</summary>
   Private Function S(px As Integer) As Integer
      Return CInt(Math.Round(px * _scale))
   End Function

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim p = Theme.Current
      Dim g = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, p.Back))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Using path = Shapes.RoundedRect(New RectangleF(0.5F, 0.5F, Width - 2, Height - 2), S(8)),
            b As New SolidBrush(p.Surface), pen As New Pen(p.Border)
         g.FillPath(b, path)
         g.DrawPath(pen, path)
      End Using

      Dim dotColor = If(Not Device.IsOnline.HasValue, p.Unknown, If(Device.IsOnline.Value, p.Online, p.Offline))
      Using b As New SolidBrush(dotColor)
         Dim dot = S(BaseDot)
         g.FillEllipse(b, S(14), (Height - dot) / 2.0F, dot, dot)
      End Using

      Dim flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
      Dim textLeft = S(14 + BaseDot + 10)
      Dim textWidth = Width - textLeft - S(10)
      Dim details = DetailsText()
      If details = "" Then
         TextRenderer.DrawText(g, TitleText, Font, New Rectangle(textLeft, 0, textWidth, Height), p.Fore, flags)
      Else
         Dim half = Height \ 2
         TextRenderer.DrawText(g, TitleText, Font, New Rectangle(textLeft, S(4), textWidth, half - S(4)), p.Fore, flags)
         TextRenderer.DrawText(g, details, _detailsFont, New Rectangle(textLeft, half, textWidth, half - S(6)), p.ForeDim, flags)
      End If
   End Sub

   ''' <summary>Second line: IP address (if not already the title) and response time.</summary>
   Private Function DetailsText() As String
      Dim parts As New List(Of String)
      If Device.IPAddress <> "" AndAlso Device.IPAddress <> TitleText Then parts.Add(Device.IPAddress)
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
         _titleFont?.Dispose()
         _detailsFont?.Dispose()
      End If
   End Sub

End Class
