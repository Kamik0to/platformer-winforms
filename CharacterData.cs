using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_D
{
    public class CharacterData
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public Race Race { get; set; }
        public int Power { get; set; }
        public int Stamina { get; set; }
        public Dictionary<string, int> Collection { get; set; } = new Dictionary<string, int>();
        public int CoinCount { get; set; } = 0;
        public int PotionCount { get; set; } = 0;

        public CharacterData(string name, int age, Gender gender, Race race, int power, int stamina)
        {
            Name = name;
            Age = age;
            Gender = gender;
            Race = race;
            Power = power;
            Stamina = stamina;
        }

        public void AddToCollection(string typeId, int count = 1)
        {
            if (Collection.ContainsKey(typeId))
                Collection[typeId] += count;
            else
                Collection[typeId] = count;
        }

        public bool HasInCollection(string typeId, int requiredCount = 1)
        {
            return Collection.TryGetValue(typeId, out int current) && current >= requiredCount;
        }

        public void RemoveFromCollection(string typeId, int count = 1)
        {
            if (Collection.TryGetValue(typeId, out int current) && current >= count)
            {
                Collection[typeId] = current - count;
                if (Collection[typeId] == 0)
                    Collection.Remove(typeId);
            }
        }


        public string GetInformation()
        {
            return $"Персонаж: {Name}\r\n" +
                   $"Возраст: {Age}\r\n" +
                   $"Пол: {Gender?.DisplayName ?? "Не указан"}\r\n" +
                   $"Раса: {Race?.DisplayName ?? "Не указана"}\r\n" +
                   $"Сила: {Power}\r\n" +
                   $"Выносливость: {Stamina}";
        }
    }
}
