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

namespace Lab6_SentenceBuilder
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            listBoxAdjective.Items.Add("красивом");
            listBoxAdjective.Items.Add("красивый");
            listBoxAdjective.Items.Add("красочном");
            listBoxAdjective.Items.Add("красочный");
            listBoxAdjective.Items.Add("живописном");
            listBoxAdjective.Items.Add("живописный");
            listBoxAdjective.Items.Add("ярком");
            listBoxAdjective.Items.Add("яркий");
            listBoxAdjective.Items.Add("тусклом");
            listBoxAdjective.Items.Add("тусклый");

            listBoxAdjective.SelectedIndex = 0;
            comboBoxPreposition.SelectedIndex = 0;
        }

        private void ButtonBuild_Click(object sender, RoutedEventArgs e)
        {
            string preposition = comboBoxPreposition.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(preposition))
                preposition = comboBoxPreposition.Text.Trim();

            if (string.IsNullOrWhiteSpace(preposition))
            {
                MessageBox.Show("Выберите или введите предлог", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string adjective = listBoxAdjective.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(adjective))
            {
                MessageBox.Show("Выберите прилагательное", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RadioButton selectedNoun = stackPanelNoun.Children.OfType<RadioButton>().FirstOrDefault(rb => rb.IsChecked == true);

            if (selectedNoun == null)
            {
                MessageBox.Show("Выберите существительное", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string sentence = $"{preposition} {adjective} {selectedNoun.Content}";

            if (checkBoxUppercase.IsChecked == true)
                sentence = sentence.ToUpper();

            labelResult.Content = sentence;
        }

        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            labelResult.Content = string.Empty;
        }

        private void ComboBoxPreposition_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (comboBoxPreposition.SelectedItem is string selected)
                textBoxPreposition.Text = selected;
        }

        private void ButtonAddPreposition_Click(object sender, RoutedEventArgs e)
        {
            string value = textBoxPreposition.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show("Введите предлог для добавления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool alreadyExists = comboBoxPreposition.Items.Cast<object>().Any(item => item.ToString().Equals(value, StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                MessageBox.Show("Такой предлог уже есть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            comboBoxPreposition.Items.Add(value);
            comboBoxPreposition.SelectedItem = value;
            textBoxPreposition.Text = value;
            textBlockStatus.Text = $"Предлог добавлен: {value}";
        }

        private void ButtonChangePreposition_Click(object sender, RoutedEventArgs e)
        {
            if (comboBoxPreposition.SelectedIndex < 0)
            {
                MessageBox.Show("Сначала выберите предлог в ComboBox.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string value = textBoxPreposition.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show("Введите новое значение предлога.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int index = comboBoxPreposition.SelectedIndex;
            comboBoxPreposition.Items[index] = value;
            comboBoxPreposition.SelectedIndex = index;
            textBlockStatus.Text = $"Предлог изменён: {value}";
        }

        private void ButtonDeletePreposition_Click(object sender, RoutedEventArgs e)
        {
            if (comboBoxPreposition.SelectedIndex < 0)
            {
                MessageBox.Show("Сначала выберите предлог в ComboBox.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string removed = comboBoxPreposition.SelectedItem?.ToString() ?? "";
            comboBoxPreposition.Items.RemoveAt(comboBoxPreposition.SelectedIndex);
            textBoxPreposition.Text = string.Empty;
            textBlockStatus.Text = $"Предлог удалён: {removed}";
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                return;

            Key realKey = e.Key;
            if (e.Key == Key.System) realKey = e.SystemKey;
            if (e.Key == Key.ImeProcessed) realKey = e.ImeProcessedKey;

            bool isAllowed =
                realKey == Key.Back || realKey == Key.Delete ||
                realKey == Key.Left || realKey == Key.Right ||
                realKey == Key.Home || realKey == Key.End ||
                realKey == Key.Tab || realKey == Key.Enter ||
                realKey == Key.Space || realKey == Key.OemMinus ||
                realKey == Key.OemTilde ||
                (realKey >= Key.A && realKey <= Key.Z);

            if (!isAllowed)
            {
                e.Handled = true;
                textBlockStatus.Text = "В поле можно вводить только буквы, пробел и дефис";
            }
        }
    }
}
