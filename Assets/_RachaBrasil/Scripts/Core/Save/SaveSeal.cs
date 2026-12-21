using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RachaBrasil.Save
{
    /// <summary>
    /// Lacre do arquivo de save: o conteúdo vai cifrado (AES) e assinado (HMAC-SHA256), junto com o
    /// dono do save (a conta da loja, quando há). Quem abre o arquivo não lê nem muda o dinheiro, e
    /// qualquer byte trocado faz a assinatura falhar.
    ///
    /// A chave fica dentro do jogo: isto barra quem edita o arquivo à mão ou copia o save de outra
    /// pessoa, não quem desmonta o programa. Proteção completa só com o saldo num servidor.
    /// </summary>
    public static class SaveSeal
    {
        /// <summary>Começo de todo arquivo lacrado; o resto é base64.</summary>
        public const string Header = "RBSAVE1:";

        private const int IvSize = 16;
        private const int MacSize = 32;

        public static bool IsSealed(string text)
        {
            return text != null && text.StartsWith(Header, StringComparison.Ordinal);
        }

        public static string Seal(string json, string owner, bool testBuild = false)
        {
            byte[] plain = Encoding.UTF8.GetBytes((owner ?? "") + "\n" + (json ?? ""));
            byte[] iv = Guid.NewGuid().ToByteArray();
            byte[] cipher;
            using (Aes aes = Aes.Create())
            {
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = Key("cifra", testBuild);
                aes.IV = iv;
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    cipher = encryptor.TransformFinalBlock(plain, 0, plain.Length);
            }

            byte[] body = new byte[IvSize + cipher.Length + MacSize];
            Buffer.BlockCopy(iv, 0, body, 0, IvSize);
            Buffer.BlockCopy(cipher, 0, body, IvSize, cipher.Length);
            byte[] mac = Mac(body, IvSize + cipher.Length, testBuild);
            Buffer.BlockCopy(mac, 0, body, IvSize + cipher.Length, MacSize);
            return Header + Convert.ToBase64String(body);
        }

        /// <summary>
        /// Abre um arquivo lacrado. Falso se não é lacrado, foi cortado ou foi alterado. Build de teste
        /// e jogo de loja usam chaves diferentes: o save de um não abre no outro (a compra de mentira
        /// do build de teste não vira dinheiro no jogo de loja).
        /// </summary>
        public static bool TryOpen(string text, out string json, out string owner, bool testBuild = false)
        {
            json = null;
            owner = null;
            if (!IsSealed(text)) return false;
            try
            {
                byte[] body = Convert.FromBase64String(text.Substring(Header.Length).Trim());
                int cipherLength = body.Length - IvSize - MacSize;
                if (cipherLength <= 0 || cipherLength % 16 != 0) return false;

                byte[] mac = Mac(body, IvSize + cipherLength, testBuild);
                int difference = 0;
                for (int i = 0; i < MacSize; i++) difference |= mac[i] ^ body[IvSize + cipherLength + i];
                if (difference != 0) return false;

                byte[] iv = new byte[IvSize];
                Buffer.BlockCopy(body, 0, iv, 0, IvSize);
                byte[] plain;
                using (Aes aes = Aes.Create())
                {
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.Key = Key("cifra", testBuild);
                    aes.IV = iv;
                    using (ICryptoTransform decryptor = aes.CreateDecryptor())
                        plain = decryptor.TransformFinalBlock(body, IvSize, cipherLength);
                }

                string content = Encoding.UTF8.GetString(plain);
                int split = content.IndexOf('\n');
                if (split < 0) return false;
                owner = content.Substring(0, split);
                json = content.Substring(split + 1);
                return true;
            }
            catch (Exception)
            {
                return false; // base64 quebrado, bloco cortado...
            }
        }

        private static byte[] Mac(byte[] data, int count, bool testBuild)
        {
            using (var hmac = new HMACSHA256(Key("assinatura", testBuild)))
                return hmac.ComputeHash(data, 0, count);
        }

        // A chave sai de pedaços misturados em vez de um texto único, para não aparecer inteira
        // numa busca dentro do executável.
        private static readonly byte[] seedA =
        {
            0x5b, 0xe1, 0x27, 0x9c, 0x40, 0xd3, 0x86, 0x1f, 0xa8, 0x34, 0x6d, 0xf2, 0x0b, 0x97, 0xce, 0x51,
            0x73, 0x2a, 0xbd, 0x08, 0xe6, 0x4f, 0x91, 0x3c, 0xd5, 0x60, 0x1e, 0xab, 0x77, 0xc4, 0x02, 0x89
        };

        private static readonly byte[] seedB =
        {
            0x16, 0x8f, 0xc2, 0x3d, 0x74, 0xa9, 0x50, 0xeb, 0x05, 0xb6, 0x49, 0xdc, 0x21, 0x7a, 0x93, 0x6e,
            0xf7, 0x18, 0x84, 0x3b, 0xa2, 0x5d, 0xc9, 0x66, 0x0f, 0xe0, 0x35, 0x9a, 0x4c, 0xb1, 0x7e, 0xd8
        };

        private static byte[] Key(string purpose, bool testBuild)
        {
            byte[] label = Encoding.UTF8.GetBytes(testBuild ? purpose + "-teste" : purpose);
            byte[] material = new byte[seedA.Length + label.Length];
            for (int i = 0; i < seedA.Length; i++)
                material[i] = (byte)(seedA[i] ^ seedB[(i * 7 + 3) % seedB.Length] ^ (i * 29));
            Buffer.BlockCopy(label, 0, material, seedA.Length, label.Length);
            using (SHA256 sha = SHA256.Create())
                return sha.ComputeHash(material);
        }
    }
}
