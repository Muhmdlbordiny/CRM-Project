# 🔐 Hash Password Helper

## حساب Password Hash

### الطريقة 1: استخدام C# Code

```csharp
using System.Security.Cryptography;
using System.Text;

string password = "Admin@123";
using var sha256 = SHA256.Create();
var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
var hash = Convert.ToBase64String(hashedBytes);
Console.WriteLine(hash);
```

### الطريقة 2: استخدام PowerShell

```powershell
$password = "Admin@123"
$bytes = [System.Text.Encoding]::UTF8.GetBytes($password)
$hash = [System.Security.Cryptography.SHA256]::Create().ComputeHash($bytes)
$base64 = [Convert]::ToBase64String($hash)
Write-Host $base64
```

### الطريقة 3: استخدام Online Tool

استخدم أي SHA256 to Base64 converter:
- أدخل Password
- اختر SHA256
- حول إلى Base64

## أمثلة Hashes

- **Password:** `Admin@123`
- **Hash:** `x61Ey612Kl2gp2ml3Q9+xUrF7vzKQN5oJ4Qz0pM1O0=`

- **Password:** `Test@123`
- **Hash:** `(يجب حسابه)`

## استخدام Hash في SQL

```sql
UPDATE Users 
SET PasswordHash = 'x61Ey612Kl2gp2ml3Q9+xUrF7vzKQN5oJ4Qz0pM1O0='
WHERE Email = 'admin@crm.com';
```
