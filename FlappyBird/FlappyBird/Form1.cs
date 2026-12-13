using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WMPLib;

namespace FlappyBird
{
    /// <summary>
    /// Главная форма игры, содержащая основную игровую логику и интерфейс.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Плеер для воспроизведения фоновой музыки.
        /// </summary>
        private WindowsMediaPlayer wmp = new WindowsMediaPlayer();

        /// <summary>
        /// Плеер для воспроизведения коротких звуковых эффектов (прыжок, удар, монета).
        /// </summary>
        private WindowsMediaPlayer soundPlayer = new WindowsMediaPlayer();

        /// <summary>
        /// Менеджер настроек игры.
        /// </summary>
        private SettingsManager settings = new SettingsManager();

        /// <summary>
        /// Массив параметров сложности: высоты проемов, скорости и т.д.
        /// </summary>
        static int[] difficults = { 50, 150, 1, -9, 150, 80, 150, 1, -9, 130, 100, 150, 1, -9, 110 };

        /// <summary>Сила гравитации.</summary>
        int gravityspeed = 1;
        /// <summary>Сила прыжка птицы.</summary>
        int jumpspeed = -9;
        /// <summary>Текущая скорость птицы.</summary>
        int birdvelocity = 0;
        /// <summary>Скорость движения земли и труб.</summary>
        int groundspeed = 0;
        /// <summary>Флаг, указывающий, идет ли игра прямо сейчас.</summary>
        bool Gamestarted = false;

        /// <summary>Текущий счет игрока.</summary>
        int game_score = 0;

        /// <summary>Флаг для подсчета очков за первую трубу.</summary>
        bool score_count1 = true;
        /// <summary>Флаг для подсчета очков за вторую трубу.</summary>
        bool score_count2 = true;
        /// <summary>Флаг для подсчета очков за третью трубу.</summary>
        bool score_count3 = true;

        /// <summary>Текущий язык игры.</summary>
        string language = "ru";
        /// <summary>Флаг включения музыки.</summary>
        bool Switch_Music = true;
        /// <summary>Громкость музыки.</summary>
        int Volume_Music = 50;
        /// <summary>Текущий уровень сложности.</summary>
        int Difficult = 1;
        /// <summary>Размер проема между трубами.</summary>
        int flyby = 150;
        /// <summary>Минимальная высота верхней трубы.</summary>
        int min_height = difficults[0];
        /// <summary>Максимальная высота верхней трубы.</summary>
        int max_height = difficults[1];
        /// <summary>Выбранный скин птицы.</summary>
        int selectedSkin = 1;

        /// <summary>Флаг активности монетки на экране.</summary>
        bool coin_active = false;

        /// <summary>
        /// Конструктор главной формы. Запускает инициализацию и загрузку настроек.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            ApplySettings();
        }

        /// <summary>
        /// Загружает настройки из файла и применяет их к игре (цвета, музыка, скин).
        /// </summary>
        private void ApplySettings()
        {
            string theme = "Day";
            try
            {
                if (File.Exists("cfg.txt"))
                {
                    string[] lines = File.ReadAllLines("cfg.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
                    if (lines.Length > 0) language = lines[0].Trim();
                    if (lines.Length > 1) Switch_Music = (lines[1].Trim() == "1" || lines[1].Trim() == "on");
                    if (lines.Length > 2 && int.TryParse(lines[2].Trim(), out int vol)) Volume_Music = vol;
                    if (lines.Length > 3 && int.TryParse(lines[3].Trim(), out int diff)) Difficult = diff;
                    if (lines.Length > 4) theme = lines[4].Trim();

                    if (lines.Length > 5)
                    {
                        string skinLine = lines[5].Trim();
                        if (skinLine == "Bird2") selectedSkin = 2;
                        else if (skinLine == "Bird3") selectedSkin = 3;
                        else selectedSkin = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка чтения cfg: " + ex.Message);
            }

            // Применение текста кнопок в зависимости от языка
            if (language == "ru")
            {
                StartGame.Text = "Играть"; SettingsButton.Text = "Настройки"; ExitButton.Text = "Выход"; PlayAgain.Text = "Играть снова"; menu.Text = "Меню";
            }
            else
            {
                StartGame.Text = "Play"; SettingsButton.Text = "Settings"; ExitButton.Text = "Exit"; PlayAgain.Text = "Play again"; menu.Text = "Menu";
            }

            // Применение темы (фона)
            try
            {
                if (theme == "Night") this.BackgroundImage = Image.FromFile("flappy-bird-bg2.png");
                else this.BackgroundImage = Image.FromFile("flappy-bird-bg1.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки фона: " + ex.Message);
            }

            // Запуск фоновой музыки
            try
            {
                if (Switch_Music && Volume_Music > 0)
                {
                    wmp.URL = "Home-Resonance.wav"; // ИСПРАВЛЕНО НАЗВАНИЕ МУЗЫКИ
                    wmp.settings.volume = Volume_Music;
                    wmp.controls.play();
                }
                else { wmp.controls.stop(); }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка музыки: " + ex.Message);
            }
        }

        /// <summary>
        /// Воспроизводит короткий звуковой эффект.
        /// </summary>
        /// <param name="soundFile">Имя файла со звуком (например, "jump.wav").</param>
        private void PlaySound(string soundFile)
        {
            try
            {
                soundPlayer.URL = soundFile;
                soundPlayer.controls.play();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка звука: " + ex.Message);
            }
        }

        /// <summary>
        /// Основной игровой цикл. Вызывается таймером для обновления физики, спавна труб и подсчета очков.
        /// </summary>
        private void gametimer_Tick(object sender, EventArgs e)
        {
            if (!Gamestarted) return;

            // Движение земли и птички
            fb_ground.Left -= groundspeed;
            if (fb_ground.Left < -200) fb_ground.Left = -5;
            fb_bird.Top += gravityspeed;

            // Движение труб
            fb_pipeup.Left -= groundspeed; fb_pipedown.Left -= groundspeed;
            fb_pipeup2.Left -= groundspeed; fb_pipedown2.Left -= groundspeed;
            fb_pipeup3.Left -= groundspeed; fb_pipedown3.Left -= groundspeed;

            // Логика сбора монеток
            if (coin_active)
            {
                pb_coin.Left -= groundspeed;
                if (fb_bird.Bounds.IntersectsWith(pb_coin.Bounds))
                {
                    coin_active = false; pb_coin.Visible = false; game_score += 5; score.Text = Convert.ToString(game_score);
                    PlaySound("coin.wav"); // ЗВУК МОНЕТКИ
                }
                if (pb_coin.Left < -50) { coin_active = false; pb_coin.Visible = false; }
            }

            Random rand = new Random();

            // Установка параметров сложности
            if (Difficult == 1) { flyby = difficults[4]; min_height = difficults[5]; max_height = difficults[6]; }
            else if (Difficult == 2) { flyby = difficults[7]; min_height = difficults[8]; max_height = difficults[9]; }
            else if (Difficult == 3) { flyby = difficults[14]; min_height = difficults[10]; max_height = difficults[11]; }

            // Спавн труб и монеток
            if (fb_pipeup.Left < -80)
            {
                int rh = rand.Next(min_height, max_height);
                int gap = 150;
                fb_pipeup.Left = 800; fb_pipeup.Top = 0; fb_pipeup.Height = rh;
                fb_pipedown.Left = 800; fb_pipedown.Top = rh + gap; fb_pipedown.Height = 400 - (rh + gap);

                score_count1 = true;

                if (!coin_active)
                {
                    pb_coin.Top = rh + (gap / 2) - (pb_coin.Height / 2);
                    pb_coin.Left = 800;
                    pb_coin.Visible = true;
                    coin_active = true;
                }
            }
            if (fb_pipeup2.Left < -80)
            {
                int rh = rand.Next(min_height, max_height);
                int gap = 150;
                fb_pipeup2.Left = 1150; fb_pipeup2.Top = 0; fb_pipeup2.Height = rh;
                fb_pipedown2.Left = 1150; fb_pipedown2.Top = rh + gap; fb_pipedown2.Height = 400 - (rh + gap);
                score_count2 = true;
            }
            if (fb_pipeup3.Left < -80)
            {
                int rh = rand.Next(min_height, max_height);
                int gap = 150;
                fb_pipeup3.Left = 1500; fb_pipeup3.Top = 0; fb_pipeup3.Height = rh;
                fb_pipedown3.Left = 1500; fb_pipedown3.Top = rh + gap; fb_pipedown3.Height = 400 - (rh + gap);
                score_count3 = true;
            }

            // Начисление очков за пройденные трубы
            if (fb_pipeup.Left + fb_pipeup.Width < fb_bird.Left && score_count1)
            {
                game_score++; score.Text = Convert.ToString(game_score); score_count1 = false;
            }
            if (fb_pipeup2.Left + fb_pipeup2.Width < fb_bird.Left && score_count2)
            {
                game_score++; score.Text = Convert.ToString(game_score); score_count2 = false;
            }
            if (fb_pipeup3.Left + fb_pipeup3.Width < fb_bird.Left && score_count3)
            {
                game_score++; score.Text = Convert.ToString(game_score); score_count3 = false;
            }

            // Гравитация птицы и ограничение сверху
            fb_bird.Top += birdvelocity;
            birdvelocity += gravityspeed;
            if (fb_bird.Top < 0) { fb_bird.Top = 0; birdvelocity = 0; }

            // Проверка столкновения с землей
            if (fb_bird.Top + fb_bird.Height > fb_ground.Top)
            {
                fb_bird.Top = fb_ground.Top - fb_bird.Height;
                birdvelocity = 0; groundspeed = 0; gametimer.Stop();
                PlaySound("hit.wav"); // ЗВУК СМЕРТИ
                PlayAgain.Visible = true; menu.Visible = true;
                Gamestarted = false;
            }
            // Проверка столкновения с трубами
            if (fb_bird.Bounds.IntersectsWith(fb_pipedown.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipedown2.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipedown3.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup2.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup3.Bounds))
            {
                birdvelocity = 0; groundspeed = 0; gametimer.Stop();
                PlaySound("hit.wav"); // ЗВУК СМЕРТИ
                PlayAgain.Visible = true; menu.Visible = true;
                Gamestarted = false;
            }

            // Анимация смены скина птицы
            string prefix = "bird"; if (selectedSkin == 2) prefix = "redbird"; if (selectedSkin == 3) prefix = "bluebird";
            try
            {
                if (birdvelocity < 0) fb_bird.Image = Image.FromFile($"{prefix}-up.png");
                else fb_bird.Image = Image.FromFile($"{prefix}-down.png");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки птицы: " + ex.Message);
            }
        }

        /// <summary>
        /// Обработчик нажатия клавиши пробел для прыжка птицы.
        /// </summary>
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                birdvelocity = jumpspeed;
                PlaySound("jump.wav"); // ЗВУК ПРЫЖКА
            }
        }

        /// <summary>
        /// Обработчик клика мыши для прыжка птицы.
        /// </summary>
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Gamestarted)
            {
                birdvelocity = jumpspeed;
                PlaySound("jump.wav"); // ЗВУК ПРЫЖКА
            }
        }

        /// <summary>
        /// Запускает новую игру, сбрасывает счет и скрывает элементы меню.
        /// </summary>
        private void StartGame_Click(object sender, EventArgs e)
        {
            ApplySettings();
            game_score = 0; Gamestarted = true;
            score_count1 = true; score_count2 = true; score_count3 = true;

            score.Text = "0";

            PlayAgain.Visible = false; menu.Visible = false; StartGame.Visible = false;
            SettingsButton.Visible = false; ExitButton.Visible = false;

            fb_bird.Visible = true;
            fb_pipeup.Visible = true; fb_pipedown.Visible = true;
            fb_pipeup2.Visible = true; fb_pipedown2.Visible = true;
            fb_pipeup3.Visible = true; fb_pipedown3.Visible = true;
            fb_ground.Visible = true;
            score.Visible = true;

            fb_bird.Top = this.Height / 2; fb_bird.Left = 100; birdvelocity = 0; groundspeed = 5;
            pb_coin.Visible = false; coin_active = false;

            fb_pipeup.Left = 800; fb_pipedown.Left = 800;
            fb_pipeup2.Left = 1150; fb_pipedown2.Left = 1150;
            fb_pipeup3.Left = 1500; fb_pipedown3.Left = 1500;

            gametimer.Start();
            this.Focus();
            OnKeyDown(new KeyEventArgs(Keys.Space));
        }

        /// <summary>
        /// Открывает форму настроек и применяет изменения после ее закрытия.
        /// </summary>
        private void SettingsButton_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
            ApplySettings();
        }

        /// <summary>
        /// Перезапускает игру после проигрыша, вызывая метод старта.
        /// </summary>
        private void PlayAgain_Click(object sender, EventArgs e) { StartGame_Click(sender, e); }

        /// <summary>
        /// Возвращает игрока в главное меню, скрывая игровые элементы.
        /// </summary>
        private void menu_Click(object sender, EventArgs e)
        {
            Gamestarted = false;
            PlayAgain.Visible = false; menu.Visible = false;
            StartGame.Visible = true; SettingsButton.Visible = true; ExitButton.Visible = true;

            fb_bird.Visible = false;
            fb_pipeup.Visible = false; fb_pipedown.Visible = false;
            fb_pipeup2.Visible = false; fb_pipedown2.Visible = false;
            fb_pipeup3.Visible = false; fb_pipedown3.Visible = false;
            pb_coin.Visible = false;
        }

        /// <summary>
        /// Полностью закрывает приложение.
        /// </summary>
        private void ExitButton_Click(object sender, EventArgs e) { Application.Exit(); }
    }
}