'--------------------------------------------------------------------------------------------------
' Theme.vb: A module for managing application themes
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices
Imports Microsoft.Win32

Public Class Palette
   Public Property Back As Color
   Public Property Surface As Color
   Public Property Bar As Color          ' toolbar / status bar panels, a little brighter than Back
   Public Property Border As Color
   Public Property Fore As Color
   Public Property ForeDim As Color
   Public Property InputBack As Color
   Public Property ButtonBack As Color
   Public Property ButtonHover As Color
   Public Property ButtonPressed As Color
   Public Property Accent As Color
   Public Property Online As Color
   Public Property Offline As Color
   Public Property Unknown As Color
End Class

Public NotInheritable Class Theme

   Private Sub New()
   End Sub

   Public Shared ReadOnly Dark As New Palette With {
      .Back = Color.FromArgb(32, 32, 32),
      .Surface = Color.FromArgb(45, 45, 45),
      .Bar = Color.FromArgb(40, 40, 40),
      .Border = Color.FromArgb(64, 64, 64),
      .Fore = Color.FromArgb(240, 240, 240),
      .ForeDim = Color.FromArgb(140, 140, 140),
      .InputBack = Color.FromArgb(45, 45, 45),
      .ButtonBack = Color.FromArgb(55, 55, 55),
      .ButtonHover = Color.FromArgb(70, 70, 70),
      .ButtonPressed = Color.FromArgb(85, 85, 85),
      .Accent = Color.FromArgb(76, 194, 255),
      .Online = Color.FromArgb(46, 204, 113),
      .Offline = Color.FromArgb(231, 76, 60),
      .Unknown = Color.FromArgb(120, 120, 120)
   }

   Public Shared ReadOnly Light As New Palette With {
      .Back = Color.FromArgb(243, 243, 243),
      .Surface = Color.White,
      .Bar = Color.FromArgb(250, 250, 250),
      .Border = Color.FromArgb(210, 210, 210),
      .Fore = Color.FromArgb(28, 28, 28),
      .ForeDim = Color.FromArgb(150, 150, 150),
      .InputBack = Color.White,
      .ButtonBack = Color.FromArgb(253, 253, 253),
      .ButtonHover = Color.FromArgb(232, 232, 232),
      .ButtonPressed = Color.FromArgb(218, 218, 218),
      .Accent = Color.FromArgb(0, 95, 184),
      .Online = Color.FromArgb(22, 163, 74),
      .Offline = Color.FromArgb(220, 38, 38),
      .Unknown = Color.FromArgb(160, 160, 160)
   }

   ' saved choice, or the Windows app theme if the user never toggled
   Private Shared _isDark As Boolean = If(AppSettings.DarkTheme.HasValue, AppSettings.DarkTheme.Value, SystemUsesDarkTheme())

   Public Shared Event Changed As EventHandler

   Public Shared ReadOnly Property IsDark As Boolean
      Get
         Return _isDark
      End Get
   End Property

   Public Shared ReadOnly Property Current As Palette
      Get
         Return If(_isDark, Dark, Light)
      End Get
   End Property

   Public Shared Sub Toggle()
      _isDark = Not _isDark
      AppSettings.DarkTheme = _isDark
      RaiseEvent Changed(Nothing, EventArgs.Empty)
   End Sub

   ''' <summary>Applies the current palette to a form and all its controls.</summary>
   Public Shared Sub Apply(form As Form)
      Dim p = Current
      form.BackColor = p.Back
      form.ForeColor = p.Fore
      ApplyTo(form.Controls, p)
      SetDarkTitleBar(form, _isDark)
      form.Invalidate(True)
   End Sub

   Private Shared Sub ApplyTo(controls As Control.ControlCollection, p As Palette)
      For Each c As Control In controls
         If TypeOf c Is TextBox Then
            c.BackColor = p.InputBack
            c.ForeColor = p.Fore
            DirectCast(c, TextBox).BorderStyle = BorderStyle.FixedSingle
         ElseIf TypeOf c Is ListView OrElse TypeOf c Is ListBox OrElse TypeOf c Is NumericUpDown Then
            c.BackColor = p.InputBack
            c.ForeColor = p.Fore
         End If
         ApplyTo(c.Controls, p)
      Next
   End Sub

   Private Shared Function SystemUsesDarkTheme() As Boolean
      Try
         Dim v = Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1)
         Return v IsNot Nothing AndAlso CInt(v) = 0
      Catch
         Return False
      End Try
   End Function

   <DllImport("dwmapi.dll")>
   Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef value As Integer, size As Integer) As Integer
   End Function

   Private Shared Sub SetDarkTitleBar(form As Form, dark As Boolean)
      If Not form.IsHandleCreated Then Return
      Const DWMWA_USE_IMMERSIVE_DARK_MODE As Integer = 20
      Dim value = If(dark, 1, 0)
      DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, value, 4)
   End Sub

End Class
