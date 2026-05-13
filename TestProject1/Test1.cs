using PrCrypto;

namespace TestProject1 {
    [TestClass]
    public sealed class Test1 {
        [TestMethod]
        public void Encrypt() {
            Assert.AreEqual("БГЕ", GrCipher.Encrypt("АБВ", "123"));
            Assert.AreEqual("БВБВБ", GrCipher.Encrypt("ААААА", "12"));
            Assert.AreEqual("ТЕСТ", GrCipher.Encrypt("ТЕСТ", "0000"));
            Assert.AreEqual("БабВбв!", GrCipher.Encrypt("АааБбб!", "101"));
        }

        [TestMethod]
        public void Decrypt() {
            Assert.AreEqual("АБВ", GrCipher.Decrypt("БГЕ", "123"));
            Assert.AreEqual("ААААА", GrCipher.Decrypt("БВБВБ", "12"));
            Assert.AreEqual("ТЕСТ", GrCipher.Decrypt("ТЕСТ", "0000"));
            Assert.AreEqual("АааБбб!", GrCipher.Decrypt("БабВбв!", "101"));
        }

        [TestMethod]
        public void Encrypt_Empty() {
            Assert.ThrowsException<ArgumentException>(() => GrCipher.Encrypt("", "123"));
        }

        [TestMethod]
        public void Encrypt_InvalidKey() {
            Assert.ThrowsException<ArgumentException>(() => GrCipher.Encrypt("Секрет", ""));
            Assert.ThrowsException<ArgumentException>(() => GrCipher.Encrypt("Секрет", "12a3"));
            Assert.ThrowsException<ArgumentException>(() => GrCipher.Encrypt("Секрет", "12 3"));
        }

        [TestMethod]
        public void EncryptDecrypt_LargeText() {
            string original = new string('А', 5000) + new string('Б', 5000);
            string key = "123456789";

            string encrypted = GrCipher.Encrypt(original, key);

            Assert.AreNotEqual(original, encrypted);
            Assert.AreEqual(original, GrCipher.Decrypt(encrypted, key));
        }
    }
}
