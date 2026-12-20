using NUnit.Framework;
using RachaBrasil.Career;

namespace RachaBrasil.Tests
{
    /// <summary>Conferência do recibo do Google Play, com um par de chaves feito só para o teste.</summary>
    public class GooglePlayReceiptTests
    {
        private const string Package = "com.cuidedoseumei.rachabrasil";
        private const string PublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA07MCydJmwkLduuz5ZqJsPBdCSyU6qSU7Rdtija4jOJ/YtKd+XED4t8NSnCEYq+Wg543/sXEYDzlT/K3w8RtYWvOoE/0QUavK9cJZSQRNWsbRDnCV/X9TSgiBp90tuyUR9Dk0eTWpWCN2aR+Llug8aCmFfX2GcbTPm6fH4ke95S9sVMA7+BgPYShZhXlic5Y+DeOzK7dQrbhlWE+GxEHe+WWtZWFirbuSnKo63nlRdlb/N/+laGD4H5fMLATlLJdJ0Q493RdYAKi4vOtgG4VfEMo+uSB2sC1RMGPYH/bVjORppjKRYO4d1lWzdT9L2yW3mc5/9e6mEWKOfRzQ8bHR9wIDAQAB";
        private const string Data = "{\"orderId\":\"GPA.3312-0001-0002-00003\",\"packageName\":\"com.cuidedoseumei.rachabrasil\",\"productId\":\"dinheiro_250k\",\"purchaseTime\":1797700000000,\"purchaseState\":0,\"purchaseToken\":\"token-de-teste-abcdefghijklmnop\",\"quantity\":2,\"acknowledged\":false}";
        private const string Signature = "NUMhtZicaxO13tmEyKDLCUp6/5gSiWRp8XevPkHixYkrf47VBegHD1tBnsrGcF2A3NZxSnQR2d42vrEknO7zZ/fKm2RSKD6SEvwrLwk2rL8KewhAWuW9Vzq9I+T3AEUUCMTKMbBixneX0tPRxjhXJZND5+XEie6FuTNB0ZkqWolHhq8TY0/HtrVN5wVQS4I+FS9XGLUZ0hgdfFjkoZMHDrA4vpB+hX5D3rYT4RhhxKZO6Bks6FjRTiAD/e65GCCk5pBUc3opuoSuKSk8FfsNluX1Dy8mS1Ru4lAu5/ydA2Bxa/ARW2NNbyqQx9U1rM9zBCiiNtQiSz+FIN0KeJl77A==";

        private static string UnityReceipt(string data, string signature)
        {
            string payload = "{\"json\":\"" + data.Replace("\"", "\\\"") + "\",\"signature\":\"" + signature + "\"}";
            return "{\"Store\":\"GooglePlay\",\"TransactionID\":\"qualquer\",\"Payload\":\"" +
                   payload.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"}";
        }

        [Test]
        public void SignedReceiptIsAccepted_AndGivesTheSameTransactionEveryTime()
        {
            string error;
            GooglePlayPurchase purchase = GooglePlayReceipt.Validate(UnityReceipt(Data, Signature), PublicKey, Package, out error);

            Assert.IsNotNull(purchase, error);
            Assert.AreEqual("dinheiro_250k", purchase.productId);
            Assert.AreEqual(2, purchase.Units);
            Assert.IsNotNull(MoneyStore.FindByProduct(purchase.productId));

            string first = GooglePlayReceipt.TransactionId(purchase, 0);
            Assert.AreEqual(first, GooglePlayReceipt.TransactionId(purchase, 0));
            Assert.AreNotEqual(first, GooglePlayReceipt.TransactionId(purchase, 1));
            StringAssert.DoesNotContain("token-de-teste", first);
        }

        [Test]
        public void ForgedOrChangedReceiptIsRefused()
        {
            string error;
            // App de fraude: dados "pagos" com assinatura inventada ou vazia.
            Assert.IsNull(GooglePlayReceipt.Validate(Data, "AAAA", PublicKey, Package, out error));
            Assert.IsNull(GooglePlayReceipt.Validate(Data, "", PublicKey, Package, out error));
            // Recibo verdadeiro com o pacote trocado por um mais caro.
            Assert.IsNull(GooglePlayReceipt.Validate(Data.Replace("dinheiro_250k", "dinheiro_1m"), Signature, PublicKey, Package, out error));
            // Recibo verdadeiro de outro aplicativo.
            Assert.IsNull(GooglePlayReceipt.Validate(Data, Signature, PublicKey, "com.outro.jogo", out error));
            // Sem a chave configurada nada passa.
            Assert.IsNull(GooglePlayReceipt.Validate(Data, Signature, "", Package, out error));
            Assert.IsNull(GooglePlayReceipt.Validate("isto não é um recibo", PublicKey, Package, out error));
            Assert.IsNull(GooglePlayReceipt.Validate(null, PublicKey, Package, out error));
        }
    }
}
