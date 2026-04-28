using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public class DataManager
    {
        public List<Gender> Genders { get; private set; }
        public List<Race> Races { get; private set; }

        public DataManager()
        {
            InitializeGenders();
            InitializeRaces();
        }

        private void InitializeGenders()
        {
            Genders = new List<Gender>
            {
            new Gender(1, "Male", "Мужской"),
            new Gender(2, "Female", "Женский"),
            new Gender(3, "Other", "Другой")
            };
        }

        private void InitializeRaces()
        {
            Races = new List<Race>
            {
            new Race(1, "Human", "Человек"),
            new Race(2, "Elf", "Эльф"),
            new Race(3, "Dwarf", "Гном"),
            new Race(4, "Orc", "Орк")
            };
        }

        public Gender GetGenderById(int id)
        {
            return Genders.FirstOrDefault(g => g.Id == id);
        }

        public Race GetRaceById(int id)
        {
            return Races.FirstOrDefault(r => r.Id == id);
        }

        public void BindComboBoxes(ComboBox genderBox, ComboBox raceBox)
        {
            // Настройка ComboBox для пола
            genderBox.DataSource = Genders;
            genderBox.DisplayMember = "DisplayName";
            genderBox.ValueMember = "Id";

            // Настройка ComboBox для расы
            raceBox.DataSource = Races;
            raceBox.DisplayMember = "DisplayName";
            raceBox.ValueMember = "Id";
        }
    }
}
