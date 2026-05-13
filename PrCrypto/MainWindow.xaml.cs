using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PrCrypto {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Зашифровать".
        /// </summary>
        private void EncryptButton_Click(object sender, RoutedEventArgs e) {
            ProcessCipher(true);
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Расшифровать".
        /// </summary>
        private void DecryptButton_Click(object sender, RoutedEventArgs e) {
            ProcessCipher(false);
        }

        /// <summary>
        /// Метод для обработки шифрования и дешифрования.
        /// </summary>
        /// <param name="isEncrypt">true - шифрование, false - дешифрование.</param>
        private void ProcessCipher(bool isEncrypt) {
            try {
                string text = InputTextBox.Text;
                string key = KeyTextBox.Text;

                if (string.IsNullOrEmpty(text)) {
                    MessageBox.Show("Введите текст для шифрования/дешифрования.", "!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(key)) {
                    MessageBox.Show("Ключ не может быть пустым.", "!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (isEncrypt) {
                    OutputTextBox.Text = GrCipher.Encrypt(text, key);
                } else {
                    OutputTextBox.Text = GrCipher.Decrypt(text, key);
                }
            } catch (ArgumentException ex) {
                MessageBox.Show("Ошибка параметров");
            } catch (Exception ex) {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Валидация ввода ключа.
        /// </summary>
        private void KeyTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e) {
            e.Handled = !e.Text.All(c => Char.IsDigit(c));
        }
    }
}
