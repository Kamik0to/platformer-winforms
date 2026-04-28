using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public partial class Form4 : Form
    {
        private Player player;
        private List<Enemy> enemies = new List<Enemy>();
        private bool moveLeft, moveRight;
        private bool isWalking = false;
        private CharacterData _characterData;
        private int _damageCooldown = 0;
        private List<IInteractable> _interactables = new List<IInteractable>();

        public Form4(CharacterData data)
        {
            InitializeComponent();
            _characterData = data;
            DoubleBuffered = true;
            KeyPreview = true;

            // Инициализация игрока
            player = new Player(playerBox,_characterData.Name,_characterData.Age,_characterData.Gender,
               _characterData.Race,_characterData.Power,_characterData.Stamina); // playerSprite — PictureBox на форме

            // Инициализация врагов
            var enemy1 = new Skeleton(enemyBox, 800, 300);
            enemies.Add(enemy1);
            GameTimer.Interval = 60;
            GameTimer.Start();

            var coin1 = new Coin(coinBox1);
            coin1.OnCollect = player =>
            {
                _characterData.CoinCount++; // ← увеличиваем счётчик
                Debug.WriteLine($"[КОЛЛЕКЦИЯ] Монет: {_characterData.CoinCount}");
            };
            _interactables.Add(coin1);

            var potion1 = new HealingPotion(potionBox);
            potion1.OnCollect = player =>
            {
                _characterData.PotionCount++; // ← увеличиваем счётчик
                Debug.WriteLine($"[ИНВЕНТАРЬ] Зелий: {_characterData.PotionCount}");
            };
            _interactables.Add(potion1);

            GameTimer.Start();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) moveLeft = true;
            if (e.KeyCode == Keys.Right) moveRight = true;
            if (e.KeyCode == Keys.Space) player.Jump();
            if (e.KeyCode == Keys.Enter) player.StartAttack();
            // 🔹 Использовать зелье по клавише 1
            if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1)
            {
                if (_characterData.PotionCount > 0)
                {
                    player += 25;
                    _characterData.PotionCount--; // ← ЭТА СТРОКА
                    Debug.WriteLine($"[ИСПОЛЬЗОВАНО] Зелье. Осталось: {_characterData.PotionCount}");
                }
                else
                {
                    Debug.WriteLine("[ИНВЕНТАРЬ] Зелий нет!");
                }
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) moveLeft = false;
            if (e.KeyCode == Keys.Right) moveRight = false;
            base.OnKeyUp(e);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Управление игроком
            player.Move(moveLeft, moveRight);
            bool isWalking = player.IsMoving && !player.IsAttacking; // ← Только движение + не атака

            // ОБРАБОТКА АТАКИ
            if (player.IsAttacking && !player.IsAttackingHandled) // находится ли игрок в состоянии атаки и не была ли эта атака уже обработана ранее
            {
                var attackableTargets = enemies.OfType<Character>().Where(t => t.IsAlive); // преобразует каждый Enemy в интерфейс IDamagable
                                                                                          // фильтрует только живых врагов
                foreach (var target in attackableTargets) // Цикл по всем живым, атакуемым целям
                {
                    if (player.Bounds.IntersectsWith(target.Bounds))
                    {
                        target.TakeDamage(25); // нанесение урона
                    }
                }
                player.IsAttackingHandled = true; // Блокирует повторную обработку этой атаки в последующих кадрах
            }

            // ОБНОВЛЕНИЕ ФИЗИКИ И АНИМАЦИИ
            player.SetWalking(isWalking);
            player.Update(this); // ← только теперь анимация может закончиться
            foreach (var enemy in enemies) enemy.Update(this);

            // СБРОС ФЛАГА — ТОЛЬКО ЕСЛИ атака завершена
            if (!player.IsAttacking)
            {
                player.IsAttackingHandled = false; // ← разрешить новую атаку
            }

            // Коллизия: враги наносят урон
            foreach (var enemy in enemies.Where(enemy => enemy.IsAlive))
            {
                // Урон с задержкой (раз в 30 кадров = ~1 сек)
                if (_damageCooldown > 0)
                    _damageCooldown--;

                if (player.Bounds.IntersectsWith(enemy.Bounds) && _damageCooldown == 0)
                {
                    player -= 20;
                    _damageCooldown = 30;
                }
            }

            // Обновление UI (здоровье)
            healthLabel.Text = $"HP: {player.Health}";
            if (!player.IsAlive)
            {
                GameTimer.Stop();
                MessageBox.Show("Вы погибли!");
                Application.Restart();
            }

            // Подбор предметов
            foreach (var item in _interactables.Where(i => i.IsAlive))
            {
                if (player.Bounds.IntersectsWith(item.Bounds))
                {
                    item.Interact(player);
                }
                item.Update(this);
            }
            coinsLabel.Text = $"Монет: {_characterData.CoinCount}";
            potionsLabel.Text = $"Зелий: {_characterData.PotionCount}";
        }

        private void Form4_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void Form4_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
