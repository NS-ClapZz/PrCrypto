using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrCrypto {
    /// <summary>
    /// Класс, реализующий алгоритм шифрования Гронсфельда.
    /// </summary>
    public class GrCipher {
        private const string RuLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string RuUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const string EnLower = "abcdefghijklmnopqrstuvwxyz";
        private const string EnUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>
        /// Зашифровывает строку по алгоритму Гронсфельда.
        /// </summary>
        /// <param name="text">Исходный текст.</param>
        /// <param name="key">Ключ (строка из цифр).</param>
        /// <returns>Зашифрованная строка.</returns>
        /// <exception cref="ArgumentException">Текст пуст или ключ содержит нецифровые символы.</exception>
        public static string Encrypt(string text, string key) {
            return Process(text, key, true);
        }

        /// <summary>
        /// Расшифровывает строку по алгоритму Гронсфельда.
        /// </summary>
        /// <param name="cipherText">Зашифрованный текст.</param>
        /// <param name="key">Ключ (строка из цифр).</param>
        /// <returns>Расшифрованная строка.</returns>
        /// <exception cref="ArgumentException">Текст пуст или ключ содержит нецифровые символы.</exception>
        public static string Decrypt(string cipherText, string key) {
            return Process(cipherText, key, false);
        }

        /// <summary>
        /// Общий метод обработки текста.
        /// </summary>
        private static string Process(string text, string key, bool isEncrypt) {
            if (string.IsNullOrEmpty(text))
                throw new ArgumentException("Текст для обработки не может быть пустым.", nameof(text));

            if (string.IsNullOrEmpty(key) || !key.All(char.IsDigit))
                throw new ArgumentException("Ключ должен состоять только из цифр и не может быть пустым.", nameof(key));

            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++) {
                char currentChar = text[i];
                int shift = int.Parse(key[i % key.Length].ToString());
                if (!isEncrypt)
                    shift = -shift;
                result[i] = ShiftCharacter(currentChar, shift);
            }

            return new string(result);
        }

        /// <summary>
        /// Сдвигает символ по соответствующему алфавиту.
        /// </summary>
        private static char ShiftCharacter(char c, int shift) {
            string at = null;

            if (RuLower.Contains(c)) at = RuLower;
            else if (RuUpper.Contains(c)) at = RuUpper;
            else if (EnLower.Contains(c)) at = EnLower;
            else if (EnUpper.Contains(c)) at = EnUpper;

            if (at == null) return c;

            int currentIndex = at.IndexOf(c);

            int newIndex = (currentIndex + shift) % at.Length;
            if (newIndex < 0)
                newIndex += at.Length;

            return at[newIndex];
        }
    }
}
