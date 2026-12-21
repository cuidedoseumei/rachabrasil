using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>Os dados de uma compra do Google Play, como o Google os assinou.</summary>
    [Serializable]
    public sealed class GooglePlayPurchase
    {
        public string orderId;
        public string packageName;
        public string productId;
        public string purchaseToken;
        /// <summary>0 = paga. Qualquer outro valor (cancelada, aguardando pagamento) não entrega.</summary>
        public int purchaseState = -1;
        /// <summary>Ausente em compra de uma unidade.</summary>
        public int quantity;

        public int Units
        {
            get { return quantity > 1 ? quantity : 1; }
        }
    }

    /// <summary>
    /// Confere o recibo do Google Play dentro do jogo: o Google assina os dados de cada compra com a
    /// chave do aplicativo, e a metade pública dessa chave (Play Console → Monetização → Licenciamento)
    /// confere a assinatura. Aplicativo de fraude que responde "pago" no lugar do Google não tem como
    /// assinar, então a compra dele é recusada.
    ///
    /// Não barra quem altera o próprio jogo para pular esta conferência: isso só um servidor resolve.
    /// </summary>
    public static class GooglePlayReceipt
    {
        [Serializable]
        private sealed class UnityReceipt
        {
            public string Store;
            public string Payload;
        }

        [Serializable]
        private sealed class GooglePayload
        {
            public string json;
            public string signature;
        }

        /// <summary>
        /// Lê o recibo que o Unity IAP entrega, confere a assinatura e devolve a compra. Nulo (com o
        /// motivo) se o recibo não é do Google, a assinatura não confere, a compra é de outro
        /// aplicativo ou ainda não foi paga.
        /// </summary>
        public static GooglePlayPurchase Validate(string unityReceipt, string publicKeyBase64, string packageName, out string error)
        {
            string json, signature;
            if (!TryReadUnityReceipt(unityReceipt, out json, out signature))
            {
                error = "recibo sem os dados do Google";
                return null;
            }

            return Validate(json, signature, publicKeyBase64, packageName, out error);
        }

        public static GooglePlayPurchase Validate(string purchaseJson, string signatureBase64, string publicKeyBase64,
            string packageName, out string error)
        {
            if (!VerifySignature(publicKeyBase64, purchaseJson, signatureBase64))
            {
                error = "assinatura do recibo não confere";
                return null;
            }

            GooglePlayPurchase purchase;
            try
            {
                purchase = JsonUtility.FromJson<GooglePlayPurchase>(purchaseJson);
            }
            catch (Exception)
            {
                purchase = null;
            }

            if (purchase == null || string.IsNullOrEmpty(purchase.purchaseToken) || string.IsNullOrEmpty(purchase.productId))
            {
                error = "recibo incompleto";
                return null;
            }

            if (purchase.packageName != packageName)
            {
                error = "recibo de outro aplicativo";
                return null;
            }

            if (purchase.purchaseState != 0)
            {
                error = "compra ainda não paga";
                return null;
            }

            error = null;
            return purchase;
        }

        /// <summary>
        /// Identificação da unidade <paramref name="unit"/> (0, 1...) da compra, tirada dos dados
        /// assinados: recibo repetido dá sempre a mesma, então não rende duas vezes.
        /// </summary>
        public static string TransactionId(GooglePlayPurchase purchase, int unit)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(purchase.purchaseToken));
                var text = new StringBuilder("gp-");
                for (int i = 0; i < 16; i++) text.Append(hash[i].ToString("x2"));
                if (unit > 0) text.Append('#').Append(unit);
                return text.ToString();
            }
        }

        /// <summary>Separa os dados da compra e a assinatura dentro do recibo do Unity IAP.</summary>
        public static bool TryReadUnityReceipt(string unityReceipt, out string purchaseJson, out string signature)
        {
            purchaseJson = null;
            signature = null;
            if (string.IsNullOrEmpty(unityReceipt)) return false;
            try
            {
                UnityReceipt receipt = JsonUtility.FromJson<UnityReceipt>(unityReceipt);
                if (receipt == null || string.IsNullOrEmpty(receipt.Payload)) return false;
                GooglePayload payload = JsonUtility.FromJson<GooglePayload>(receipt.Payload);
                if (payload == null) return false;
                purchaseJson = payload.json;
                signature = payload.signature;
                return !string.IsNullOrEmpty(purchaseJson) && !string.IsNullOrEmpty(signature);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Assinatura do Google: RSA com SHA-1 sobre o texto exato dos dados da compra.</summary>
        public static bool VerifySignature(string publicKeyBase64, string data, string signatureBase64)
        {
            if (string.IsNullOrEmpty(publicKeyBase64) || string.IsNullOrEmpty(data) || string.IsNullOrEmpty(signatureBase64))
                return false;
            try
            {
                RSAParameters key;
                if (!TryReadPublicKey(Convert.FromBase64String(publicKeyBase64.Trim()), out key)) return false;
                using (RSA rsa = RSA.Create())
                {
                    rsa.ImportParameters(key);
                    return rsa.VerifyData(Encoding.UTF8.GetBytes(data), Convert.FromBase64String(signatureBase64.Trim()),
                        HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
                }
            }
            catch (Exception)
            {
                return false; // chave ou assinatura malformada
            }
        }

        // ---- leitura da chave pública (X.509 SubjectPublicKeyInfo em DER), feita à mão para não
        // depender de funções que nem toda plataforma do Unity tem.

        private static bool TryReadPublicKey(byte[] der, out RSAParameters key)
        {
            key = new RSAParameters();
            int position = 0;
            int end;
            if (!Enter(der, ref position, 0x30, out end)) return false;          // SubjectPublicKeyInfo
            int algorithmEnd;
            if (!Enter(der, ref position, 0x30, out algorithmEnd)) return false; // algoritmo (pulado)
            position = algorithmEnd;
            int bitsEnd;
            if (!Enter(der, ref position, 0x03, out bitsEnd)) return false;      // BIT STRING
            if (position >= der.Length || der[position] != 0) return false;
            position++;
            int keyEnd;
            if (!Enter(der, ref position, 0x30, out keyEnd)) return false;       // RSAPublicKey
            byte[] modulus, exponent;
            if (!ReadInteger(der, ref position, out modulus) || !ReadInteger(der, ref position, out exponent)) return false;
            key.Modulus = modulus;
            key.Exponent = exponent;
            return modulus.Length >= 128;
        }

        /// <summary>Entra em um elemento DER do tipo esperado; <paramref name="end"/> é onde ele termina.</summary>
        private static bool Enter(byte[] der, ref int position, byte tag, out int end)
        {
            end = 0;
            if (position + 2 > der.Length || der[position] != tag) return false;
            position++;
            int length = der[position++];
            if ((length & 0x80) != 0)
            {
                int count = length & 0x7f;
                if (count < 1 || count > 3 || position + count > der.Length) return false;
                length = 0;
                for (int i = 0; i < count; i++) length = (length << 8) | der[position++];
            }

            end = position + length;
            return end <= der.Length;
        }

        private static bool ReadInteger(byte[] der, ref int position, out byte[] value)
        {
            value = null;
            int end;
            if (!Enter(der, ref position, 0x02, out end)) return false;
            while (position < end - 1 && der[position] == 0) position++; // zero de sinal
            value = new byte[end - position];
            Buffer.BlockCopy(der, position, value, 0, value.Length);
            position = end;
            return value.Length > 0;
        }
    }
}
