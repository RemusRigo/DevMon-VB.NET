'--------------------------------------------------------------------------------------------------
' PresetCrypto.vb: Password encryption of preset files (.cfg)
'    © 2026 Remus Rigo
'       v1.0.20261213
'--------------------------------------------------------------------------------------------------

Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.Win32

''' <summary>A key derived from a preset password (PBKDF2-SHA256) and the file's salt.</summary>
Public NotInheritable Class PresetKey

   Friend Const SaltSize As Integer = 16
   Private Const Iterations As Integer = 200000
   Private Const MaterialSize As Integer = 64      ' 32 bytes AES-256 key + 32 bytes HMAC-SHA256 key

   Private ReadOnly _material As Byte()

   ''' <summary>Random salt stored at the start of the file; also identifies the remembered key.</summary>
   Public ReadOnly Property Salt As Byte()

   Private Sub New(salt As Byte(), material As Byte())
      Me.Salt = salt
      _material = material
   End Sub

   Friend ReadOnly Property EncKey As Byte()
      Get
         Return _material.Take(32).ToArray()
      End Get
   End Property

   Friend ReadOnly Property MacKey As Byte()
      Get
         Return _material.Skip(32).ToArray()
      End Get
   End Property

   Friend ReadOnly Property Material As Byte()
      Get
         Return _material
      End Get
   End Property

   ''' <summary>New key with a new random salt (a new password, or a file encrypted for the first time).</summary>
   Public Shared Function Create(password As String) As PresetKey
      Return Derive(password, PresetCrypto.RandomBytes(SaltSize))
   End Function

   ''' <summary>The key for a password and the salt read from a file.</summary>
   Public Shared Function Derive(password As String, salt As Byte()) As PresetKey
#If NET Then
      Return New PresetKey(salt, Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256, MaterialSize))
#Else
      ' .NET Framework 4.8 has no static Pbkdf2; the constructor gives the same bytes
      Using kdf As New Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256)
         Return New PresetKey(salt, kdf.GetBytes(MaterialSize))
      End Using
#End If
   End Function

   Friend Shared Function FromMaterial(salt As Byte(), material As Byte()) As PresetKey
      If material Is Nothing OrElse material.Length <> MaterialSize Then Return Nothing
      Return New PresetKey(salt, material)
   End Function

End Class

''' <summary>Encrypted preset file layout:
''' "DMCFG1" | salt (16) | IV (16) | AES-256-CBC ciphertext of the JSON | HMAC-SHA256 (32) of everything before it.
''' Keys of presets opened on this PC are remembered in the registry, protected with DPAPI
''' (only the current Windows user can read them), so the monitor can load them without a password.</summary>
Public Module PresetCrypto

   Private ReadOnly Magic As Byte() = Encoding.ASCII.GetBytes("DMCFG1")
   Private Const IvSize As Integer = 16
   Private Const MacSize As Integer = 32
   Private ReadOnly KeysRegKey As String = AppData.appRegKey & "\Keys"

   Public Function IsEncrypted(data As Byte()) As Boolean
      If data Is Nothing OrElse data.Length < Magic.Length Then Return False
      For i = 0 To Magic.Length - 1
         If data(i) <> Magic(i) Then Return False
      Next
      Return True
   End Function

   ''' <summary>The salt of an encrypted file.</summary>
   Public Function ReadSalt(data As Byte()) As Byte()
      CheckLength(data)
      Return data.Skip(Magic.Length).Take(PresetKey.SaltSize).ToArray()
   End Function

   Public Function Encrypt(plain As Byte(), key As PresetKey) As Byte()
      Dim iv = RandomBytes(IvSize)
      Dim cipher As Byte()
      Using aes = System.Security.Cryptography.Aes.Create()
         aes.Mode = CipherMode.CBC
         aes.Padding = PaddingMode.PKCS7
         aes.Key = key.EncKey
         aes.IV = iv
         Using enc = aes.CreateEncryptor()
            cipher = enc.TransformFinalBlock(plain, 0, plain.Length)
         End Using
      End Using
      Dim body = Magic.Concat(key.Salt).Concat(iv).Concat(cipher).ToArray()
      Return body.Concat(Mac(body, key)).ToArray()
   End Function

   ''' <summary>Decrypts a file. Throws CryptographicException if the key (password) is wrong or the file was changed.</summary>
   Public Function Decrypt(data As Byte(), key As PresetKey) As Byte()
      CheckLength(data)
      Dim bodyLength = data.Length - MacSize
      Dim body = data.Take(bodyLength).ToArray()
      If Not SameBytes(Mac(body, key), data.Skip(bodyLength).ToArray()) Then
         Throw New CryptographicException("Wrong password, or the file is damaged.")
      End If
      Dim ivStart = Magic.Length + PresetKey.SaltSize
      Dim cipherStart = ivStart + IvSize
      Using aes = System.Security.Cryptography.Aes.Create()
         aes.Mode = CipherMode.CBC
         aes.Padding = PaddingMode.PKCS7
         aes.Key = key.EncKey
         aes.IV = data.Skip(ivStart).Take(IvSize).ToArray()
         Using dec = aes.CreateDecryptor()
            Return dec.TransformFinalBlock(data, cipherStart, bodyLength - cipherStart)
         End Using
      End Using
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Remembered keys: HKCU\<appRegKey>\Keys, value name = salt (hex), data = DPAPI-protected key

   ''' <summary>Remembers a key on this PC for the current Windows user.</summary>
   Public Sub RememberKey(key As PresetKey)
      Try
         Dim protectedKey = ProtectedData.Protect(key.Material, key.Salt, DataProtectionScope.CurrentUser)
         Using rk = Registry.CurrentUser.CreateSubKey(KeysRegKey)
            rk.SetValue(ToHex(key.Salt), protectedKey, RegistryValueKind.Binary)
         End Using
      Catch
         ' not essential: the monitor will just not be able to open the file without its password
      End Try
   End Sub

   ''' <summary>The remembered key for a salt, or Nothing.</summary>
   Public Function FindKey(salt As Byte()) As PresetKey
      Try
         Using rk = Registry.CurrentUser.OpenSubKey(KeysRegKey)
            Dim protectedKey = TryCast(rk?.GetValue(ToHex(salt)), Byte())
            If protectedKey Is Nothing Then Return Nothing
            Return PresetKey.FromMaterial(salt, ProtectedData.Unprotect(protectedKey, salt, DataProtectionScope.CurrentUser))
         End Using
      Catch
         Return Nothing
      End Try
   End Function

   '-----------------------------------------------------------------------------------------------

   Friend Function RandomBytes(count As Integer) As Byte()
      Dim b(count - 1) As Byte
      Using rng = RandomNumberGenerator.Create()
         rng.GetBytes(b)
      End Using
      Return b
   End Function

   Private Function Mac(body As Byte(), key As PresetKey) As Byte()
      Using h As New HMACSHA256(key.MacKey)
         Return h.ComputeHash(body)
      End Using
   End Function

   ''' <summary>Constant-time compare, so the check does not leak how many bytes matched.</summary>
   Private Function SameBytes(a As Byte(), b As Byte()) As Boolean
      If a.Length <> b.Length Then Return False
      Dim diff = 0
      For i = 0 To a.Length - 1
         diff = diff Or (CInt(a(i)) Xor CInt(b(i)))
      Next
      Return diff = 0
   End Function

   Private Sub CheckLength(data As Byte())
      If data.Length < Magic.Length + PresetKey.SaltSize + IvSize + 16 + MacSize Then
         Throw New CryptographicException("The file is damaged.")
      End If
   End Sub

   Private Function ToHex(bytes As Byte()) As String
      Return String.Concat(bytes.Select(Function(b) b.ToString("x2")))
   End Function

End Module
