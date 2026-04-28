using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public class Player : Character
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public Race Race { get; set; }
        public int Power { get; set; }
        public int Stamina { get; set; }

        // === Игровые поля (движение, атака) ===
        public bool IsAttacking { get; private set; } = false; // Находится ли игрок в состоянии атаки
        public bool FacingRight { get; private set; } = true; // Направление взгляда: true — вправо, false — влево
        public bool IsAttackingHandled { get; set; } = false; // Флаг, чтобы урон от атаки наносился только один раз за нажатие клавиши

        private int _walkFrame = 0; // Счётчик кадров ходьбы для анимации (переключает между knight_walk и knight_walk3)
        private int _attackTimer = 0; // Сколько ещё кадров длится анимация атаки
        private int _walkFrameIndex = 0;         // текущий кадр (0 или 1)
        public bool IsMoving { get; private set; } = false; // Текущее состояние движения (лево/право)
        private List<HealingPotion> _inventory = new List<HealingPotion>();
        public IReadOnlyList<HealingPotion> Inventory => _inventory.AsReadOnly(); // для чтения извне


        public Player(PictureBox sprite, string name, int age,
                      Gender gender, Race race, int power, int stamina)
        {
            Sprite = sprite;

            Health = 100;
            _x = sprite.Left;
            _y = sprite.Top;

            // Характеристики персонажа
            Name = name;
            Age = age;
            Gender = gender ?? new Gender(0, "Unknown", "Не указан");
            Race = race ?? new Race(0, "Unknown", "Не указана");
            Power = power;
            Stamina = stamina;
            // Инициализация полоски
            
        }

        // Урон: player -= 20
        public static Player operator -(Player p, int damage)
        {
            if (p != null)
            {
                p.TakeDamage(damage);
            }
            return p;
        }

        // Исцеление: player += 10
        public static Player operator +(Player p, int heal)
        {
            if (p != null)
            {
                p.Health = Math.Min(p.MaxHealth, p.Health + heal);
            }
            return p;
        }

        public void Move(bool left, bool right)
        {
            const float speed = 5f;
            if (left) { _x -= speed; FacingRight = false; IsMoving = true; } // Двигает игрока влево/вправо на speed пикселей за кадр
            if (right) { _x += speed; FacingRight = true; IsMoving = true; } // Меняет направление взгляда (FacingRight)
            // Если ни одна клавиша не нажата — остановка
            if (!left && !right) IsMoving = false;
        }

        public void Jump()
        {
            if (_physicallyOnGround) // ← правильно
            {
                _velocityY = -15f;
                _physicallyOnGround = false;
                _groundStability = 0; // ← сброс, чтобы анимация сразу переключилась
            }
        }

        public void StartAttack()
        {
            if (!IsAttacking) // Запускает атаку, если не атакует уже
            {
                IsAttacking = true;
                _attackTimer = 5; // Устанавливает таймер анимации (~300 мс) 
                UpdateSprite(Properties.Resources.knight_attack); // Меняет спрайт на атакующий
            }
        }

        public void AddPotion(HealingPotion potion)
        {
            _inventory.Add(potion);
            Debug.WriteLine($"[ИНВЕНТАРЬ] Зелье добавлено. Всего: {_inventory.Count}");
        }

        // Метод использования первого зелья
        public void UsePotion()
        {
            if (_inventory.Count > 0)
            {
                var potion = _inventory[0];
                potion.Use(this);
                _inventory.RemoveAt(0);
                Debug.WriteLine($"[ИНВЕНТАРЬ] Зелье использовано. Осталось: {_inventory.Count}");
            }
            else
            {
                Debug.WriteLine("[ИНВЕНТАРЬ] Зелий нет!");
            }
        }

        // Обновлённый метод анимации ходьбы
        public void SetWalking(bool isWalking)
        {
            if (IsAttacking) return;

            if (isWalking)
            {
                _walkFrameIndex = 1 - _walkFrameIndex;

                Image frame;
                string name;
                if (FacingRight)
                {
                    if (_walkFrameIndex == 0)
                    { frame = Properties.Resources.knight_walk; name = "walk"; }
                    else
                    { frame = Properties.Resources.knight_walk2; name = "walk2"; }
                }
                else
                {
                    if (_walkFrameIndex == 0)
                    { frame = Properties.Resources.knight_walk3; name = "walk3"; }
                    else
                    { frame = Properties.Resources.knight_walk4; name = "walk4"; }
                }

                Debug.WriteLine($"→ Анимация: FacingRight={FacingRight}, кадр={_walkFrameIndex}, ресурс={name}, frame={(frame != null ? "OK" : "NULL!")}");
                UpdateSprite(frame ?? Properties.Resources.knight_stay);
            }
            else
            {
                UpdateSprite(Properties.Resources.knight_stay);
            }
        }


        // Обновлённый Update — учёт прыжка/падения
        public override void Update(Form form)
        {
            ApplyGravityAndCollisions(form);

            // Анимация
            if (IsAttacking)
            {
                _attackTimer--;
                if (_attackTimer <= 0)
                    IsAttacking = false;
            }
            
            // Иначе — анимация уже управляется SetWalking()

            Sprite.Left = (int)_x;
            Sprite.Top = (int)_y;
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
