# CRYPTNET

CryptNet is an encryption tool designed for learning purposes.

## 🔒 Security

> This encryption program is simple and should not be used to protect sensitive or critical information.
> It generates random and unique keys for each user, but does not implement robust security standards such as recognized algorithms (AES, RSA, etc.).

> **Important risks:**
>
> - The generated encryption may be vulnerable to brute force attacks or simple analysis.
> - There is no guarantee of confidentiality, integrity, or authenticity of the data.
> - Use this program only for educational, experimental, or low-risk purposes.
> - To protect important information, use reliable and tested encryption algorithms.
>   By continuing, you acknowledge that you are using this program at your own risk.

## 📦 Installation

### Requires [Git](https://git-scm.com/downloads) installed

### Requires [.NET SDK](https://dotnet.microsoft.com/en-us/download) installed

**Run it in your terminal:**

```bash
git clone https://github.com/Athumjs/cryptnet.git
```

```bash
cd cryptnet
```

To encrypt a text, run:

```bash
dotnet run crypt
```

To decrypt a text, run:

```bash
dotnet run decrypt
```

> The encryption will generate a random alphabet based on your key, you can see it in `src/crypt.json`
