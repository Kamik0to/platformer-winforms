using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public partial class Form1 : Form
    {
        private DataManager dataManager;
        public Form1(Image avatarImage)
        {
            InitializeComponent();
            InitializeApplication();
            AvatarBox.Image = avatarImage;
        }

        private void InitializeApplication()
        {
            dataManager = new DataManager();
            dataManager.BindComboBoxes(GenderBox, RaceBox);
        }

        private CharacterData CreateCharacterFromInput()
        {
            string name = NameBox.Text.Trim();
            int age = ParseIntWithDefault(AgeBox.Text, 0);
            int power = ParseIntWithDefault(PowerBox.Text, 0);
            int stamina = ParseIntWithDefault(staminaBox.Text, 0);

            // Получаем выбранные объекты Gender и Race
            Gender selectedGender = GenderBox.SelectedItem as Gender;
            Race selectedRace = RaceBox.SelectedItem as Race;

            return new CharacterData(name, age, selectedGender, selectedRace, power, stamina);
        }

        private int ParseIntWithDefault(string input, int defaultValue)
        {
            return string.IsNullOrWhiteSpace(input) ? defaultValue : int.Parse(input);
        }

        private ValidationResult ValidateInput()
        {
            var result = new ValidationResult { IsValid = true };
            var errors = new List<string>();

            // Проверка имени
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                errors.Add("• Введите имя персонажа");
            }
            else if (NameBox.Text.Trim().Length < 2)
            {
                errors.Add("• Имя должно содержать минимум 2 символа");
            }

            // Проверка числовых полей
            if (!string.IsNullOrWhiteSpace(AgeBox.Text) && !int.TryParse(AgeBox.Text, out _))
            {
                errors.Add("• Возраст должен быть числом");
            }

            if (!string.IsNullOrWhiteSpace(PowerBox.Text) && !int.TryParse(PowerBox.Text, out _))
            {
                errors.Add("• Сила должна быть числом");
            }

            if (!string.IsNullOrWhiteSpace(staminaBox.Text) && !int.TryParse(staminaBox.Text, out _))
            {
                errors.Add("• Выносливость должна быть числом");
            }

            // Проверка диапазонов
            if (int.TryParse(AgeBox.Text, out int age) && (age < 0 || age > 150))
            {
                errors.Add("• Возраст должен быть от 0 до 150");
            }

            if (int.TryParse(PowerBox.Text, out int power) && (power < 0 || power > 100))
            {
                errors.Add("• Сила должна быть от 0 до 100");
            }

            if (int.TryParse(staminaBox.Text, out int stamina) && (stamina < 0 || stamina > 100))
            {
                errors.Add("• Выносливость должна быть от 0 до 100");
            }

            if (errors.Count > 0)
            {
                result.IsValid = false;
                result.ErrorMessage = "Обнаружены ошибки:\n" + string.Join("\n", errors);
            }

            return result;
        }

        private void ClearInputs()
        {
            NameBox.Clear();
            AgeBox.Clear();
            PowerBox.Clear();
            staminaBox.Clear();

            // Сбрасываем ComboBox к первому элементу
            if (GenderBox.Items.Count > 0)
                GenderBox.SelectedIndex = 0;
            if (RaceBox.Items.Count > 0)
                RaceBox.SelectedIndex = 0;

            NameBox.Focus();
        }

        // Вспомогательный класс для валидации
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; } = string.Empty;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void StartButton_Click_1(object sender, EventArgs e)
        {
            var validationResult = ValidateInput();
            if (!validationResult.IsValid)
            {
                MessageBox.Show(validationResult.ErrorMessage, "Ошибка ввода",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CharacterData newCharacter = CreateCharacterFromInput();
                ResultBox.Clear();
                ResultBox.Text += newCharacter.GetInformation() + Environment.NewLine + Environment.NewLine;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании персонажа: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void GameButton_Click(object sender, EventArgs e)
        {
            var validationResult = ValidateInput();
            if (!validationResult.IsValid)
            {
                MessageBox.Show(validationResult.ErrorMessage, "Ошибка ввода",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаём данные персонажа
            var characterData = new CharacterData(
                NameBox.Text.Trim(),
                ParseIntWithDefault(AgeBox.Text, 18),
                GenderBox.SelectedItem as Gender,
                RaceBox.SelectedItem as Race,
                ParseIntWithDefault(PowerBox.Text, 50),
                ParseIntWithDefault(staminaBox.Text, 50)
            );

            this.Hide(); // Скрываем форму входа
            var Form4 = new Form4(characterData);
            Form4.Icon = Properties.Resources.fairy;
            Form4.ShowDialog(); // Показываем главную форму модально
            this.Close(); // Закрываем приложение после закрытия MainForm
        }
    }
}
