using System.Security.Cryptography;
using System.Text;

namespace GenerateSecurityKey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var parameters = new Dictionary<string, string>
        {
                #region Tokenization
                 { "access_code", "Yn1xMAd5xs8DCHW6izdG " },
                 { "merchant_identifier", "ZFKHMfeq" },
                 {"return_url","http://localhost:8290/payment/100" },


                { "language", "en" },

                 { "service_command", "TOKENIZATION" },  // Specify the command type (e.g., SALE, AUTHORIZATION)
                 {"merchant_reference","haidy01" },

                #endregion
                #region purchase new customer
                //{ "access_code", "Yn1xMAd5xs8DCHW6izdG" },
                //{ "merchant_identifier", "ZFKHMfeq" },


                //{ "language", "en" },

                //{ "command", "PURCHASE" },  // Specify the command type (e.g., SALE, AUTHORIZATION)
                //{"merchant_reference","haidy38" },
                //{"amount","200" },
                //{"currency","USD" },
                //{"customer_email" ,"test@merchantdomain.com"},
                //{"token_name" ,"254da6b1486a405e9db787aee7c2f805"},

                #endregion
                #region existingPurchase
                //  { "access_code", "Yn1xMAd5xs8DCHW6izdG" },
                //    { "merchant_identifier", "ZFKHMfeq" },
                //     {"amount" ,"200"},
                //{"currency","USD" },
                //{"language","en" },
                //{"customer_email","test@merchantdomain.com" },
                //{"token_name","8099cda2d3a642d78ee652bf58024526" },
                //{"card_security_code","123" },



                //    { "command", "PURCHASE" },  // Specify the command type (e.g., SALE, AUTHORIZATION)
                //    {"merchant_reference","XYZ-1732884677588-gdy0an3hxe" },
                #endregion
                #region Refund
                //{ "access_code", "Yn1xMAd5xs8DCHW6izdG" },
                //{ "merchant_identifier", "ZFKHMfeq" },


                //{ "language", "en" },

                //{ "command", "REFUND" },  // Specify the command type (e.g., SALE, AUTHORIZATION)
                //{"merchant_reference","XYZ-1733926188492-xffr62tyhea" },
                //{"amount","200" },
                //{"currency","USD" },
                #endregion

            };

            //string secretKey = "79vdgHd4ISb2oIOVrfBSov*#";
            string signature = GenerateSignature(parameters);

            Console.WriteLine("Generated Signature: " + signature);
        }
        public static string GenerateSignature(Dictionary<string, string> parameters)
        {
            // Sort the parameters alphabetically by key
            var sortedParams = new SortedDictionary<string, string>(parameters);

            // Start with the secret key, concatenate each key=value pair, and end with the secret key
            string secretKey = "79vdgHd4ISb2oIOVrfBSov*#";

            var signatureString = new StringBuilder(secretKey);
            foreach (var kvp in sortedParams)
            {
                signatureString.Append($"{kvp.Key}={kvp.Value}");
            }
            signatureString.Append(secretKey);
            Console.WriteLine(signatureString);

            // Hash the concatenated string using SHA-256
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(signatureString.ToString()));

                // Convert hash bytes to hexadecimal string
                StringBuilder hashString = new StringBuilder();
                foreach (byte b in bytes)
                {
                    hashString.Append(b.ToString("x2"));
                }
                return hashString.ToString().ToUpper();
            }
        }
    }
}
