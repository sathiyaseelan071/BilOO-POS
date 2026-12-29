using System.Security.Cryptography;
using System.Text;

namespace BilOO_POS
{
    internal static class PasswordCrypto
    {
        private const string EncryptedPrefix = "ENC:";
        private const string KeyPhrase = "BilOO-POS-Password-Key";

        internal static string Encrypt(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return password;
            }

            if (IsEncrypted(password))
            {
                return password;
            }

            using Aes aes = Aes.Create();
            aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes(KeyPhrase));
            aes.GenerateIV();

            using ICryptoTransform encryptor = aes.CreateEncryptor();
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] encryptedBytes = encryptor.TransformFinalBlock(passwordBytes, 0, passwordBytes.Length);
            byte[] result = new byte[aes.IV.Length + encryptedBytes.Length];

            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);

            return EncryptedPrefix + Convert.ToBase64String(result);
        }

        internal static string Decrypt(string encryptedPassword)
        {
            if (string.IsNullOrEmpty(encryptedPassword))
            {
                return encryptedPassword;
            }

            if (!IsEncrypted(encryptedPassword))
            {
                return encryptedPassword;
            }

            try
            {
                byte[] result = Convert.FromBase64String(encryptedPassword[EncryptedPrefix.Length..]);
                using Aes aes = Aes.Create();
                aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes(KeyPhrase));
                aes.IV = result.Take(aes.IV.Length).ToArray();

                using ICryptoTransform decryptor = aes.CreateDecryptor();
                byte[] encryptedBytes = result.Skip(aes.IV.Length).ToArray();
                byte[] passwordBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

                return Encoding.UTF8.GetString(passwordBytes);
            }
            catch
            {
                throw new CryptographicException("The stored password could not be decrypted.");
            }
        }

        private static bool IsEncrypted(string value)
        {
            return value.StartsWith(EncryptedPrefix, StringComparison.Ordinal);
        }
    }
}
