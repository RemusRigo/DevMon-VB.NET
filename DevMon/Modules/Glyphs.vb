'--------------------------------------------------------------------------------------------------
' Glyphs.vb: A module for managing font glyphs
'    © 2026 Remus Rigo
'       v1.0.20261216
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Text

''' <summary>Segoe Fluent Icons / Segoe MDL2 Assets glyphs, drawn by RoundButton.</summary>
Public Module Glyphs

   Public ReadOnly FontFamilyName As String = PickFont()

   Public ReadOnly Add As String = ChrW(&HE710)
   Public ReadOnly Ok As String = ChrW(&HE8FB)
   Public ReadOnly Load As String = ChrW(&HE838)
   Public ReadOnly Delete As String = ChrW(&HE74D)
   Public ReadOnly Edit As String = ChrW(&HE70F)
   Public ReadOnly NewFile As String = ChrW(&HE8A5)
   Public ReadOnly Save As String = ChrW(&HE74E)
   Public ReadOnly CloseFile As String = ChrW(&HE8BB)
   Public ReadOnly Devices As String = ChrW(&HE968)
   Public ReadOnly House As String = ChrW(&HE80F)
   Public ReadOnly Globe As String = ChrW(&HE774)
   Public ReadOnly Settings As String = ChrW(&HE713)
   Public ReadOnly Cancel As String = ChrW(&HE711)
   Public ReadOnly Sun As String = ChrW(&HE706)
   Public ReadOnly Moon As String = ChrW(&HE708)
   Public ReadOnly Up As String = ChrW(&HE74A)
   Public ReadOnly Down As String = ChrW(&HE74B)
   Public ReadOnly Lock As String = ChrW(&HE72E)
   Public ReadOnly Info As String = ChrW(&HE946)
   Public ReadOnly Switch As String = ChrW(&HE8AB)

   Private Function PickFont() As String
      Using fonts As New InstalledFontCollection()
         If fonts.Families.Any(Function(f) f.Name = "Segoe Fluent Icons") Then Return "Segoe Fluent Icons"
      End Using
      Return "Segoe MDL2 Assets"
   End Function

End Module
