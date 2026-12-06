using System.Security.Cryptography;
using System;
using System.IO;

namespace Crypto
{

    public class RFC2898
    {
        // Generate a key k1 with password pwd1 and salt salt1.
        // Generate a key k2 with password pwd1 and salt salt1.
        // Encrypt data1 with key k1 using symmetric encryption, creating edata1.
        // Decrypt edata1 with key k2 using symmetric decryption, creating data2.
        // data2 should equal data1.

        private const string defaultData = "Some test data";

        public static int Main(string[] args)
        {
            int result = -1;

            string usageText = $"Usage: RFC2898 <password>\n" +
            "You must specify the password for encryption and some input to be encrypted (Default input: {defaultData} )";
            //If no file name is specified, write usage text.
            if (args.Length == 0)
            {
                Console.WriteLine(usageText);
            }
            else
            {
                string pwd1 = args[0];
                // Create a byte array to hold the random value.
                byte[] salt1 = new byte[8];                
                using (var rngCsp = RandomNumberGenerator.Create())
                {
                    // Fill the array with a random value.
                    rngCsp.GetBytes(salt1);
                }

                //data1 can be a string or contents of a file.
                string data1 = defaultData;
                if (args.Length >= 2)
                {
                    data1 = args[1];
                }

                //The default iteration count is 1000 so the two methods use the same iteration count.
                int myIterations = 1000;
                try
                {
                    //Rfc2898DeriveBytes k1 = new Rfc2898DeriveBytes(pwd1, salt1, myIterations);
                    //Rfc2898DeriveBytes k2 = new Rfc2898DeriveBytes(pwd1, salt1);
                    byte[] k1 = Rfc2898DeriveBytes.Pbkdf2(pwd1, salt1, myIterations, HashAlgorithmName.SHA256, 64);
                    byte[] k2 = Rfc2898DeriveBytes.Pbkdf2(pwd1, salt1, myIterations, HashAlgorithmName.SHA256, 64);

                    // Encrypt the data.
                    Aes encAlg = Aes.Create();
                    encAlg.Key = k1;            
                    Console.WriteLine($" Llave 1 hasheada: {Convert.ToBase64String(encAlg.Key)}");

                    MemoryStream encryptionStream = new();
                    CryptoStream encrypt = new(encryptionStream,
                                            encAlg.CreateEncryptor(),
                                            CryptoStreamMode.Write);
                    byte[] utfD1 = new System.Text.UTF8Encoding(false).GetBytes(data1);

                    encrypt.Write(utfD1, 0, utfD1.Length);
                    encrypt.FlushFinalBlock();
                    encrypt.Close();
                    byte[] edata1 = encryptionStream.ToArray();
                    //k1.Reset();

                    // Try to decrypt, thus showing it can be round-tripped.
                    Aes decAlg = Aes.Create();
                    decAlg.Key = k2;
                    Console.WriteLine($" Llave 1 encontrada: {Convert.ToBase64String(decAlg.Key) }");
                                      
                    decAlg.IV = encAlg.IV;
                    MemoryStream decryptionStreamBacking = new();
                    CryptoStream decrypt = new CryptoStream(decryptionStreamBacking,
                                                            decAlg.CreateDecryptor(),
                                                            CryptoStreamMode.Write);
                    decrypt.Write(edata1, 0, edata1.Length);
                    decrypt.Flush();
                    decrypt.Close();

                    //2.Reset();
                    string data2 = new System.Text.UTF8Encoding(false).GetString(decryptionStreamBacking.ToArray());

                    if (!data1.Equals(data2))
                    {
                        Console.WriteLine("Error: The two values are not equal.");
                    }
                    else
                    {
                        Console.WriteLine("The two values are equal.");                   
                        result = 0;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error: {0}", e);
                }
            }

            return result;
        }
    }

}
