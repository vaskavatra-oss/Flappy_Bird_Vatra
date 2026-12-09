using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        // --- МУЗЫКА ---
        WindowsMediaPlayer wmp = new WindowsMediaPlayer();

        // --- МАССИВЫ СЛОЖНОСТИ ---
        static int[] difficults = { -60, -200, 1, -9, 350, -10, -250, 1, -9, 325, 0, -200, 1, -9, 300 };

        // --- ТЕКСТЫ ПОРАЖЕНИЯ ---
        static string[] losetextes_ru = { "Эх, неудача!", "Не повезло!", "С кем не бывает", "Не беда, прорвёмся", "Такова жизнь", "Это судьба!", "Ошибки - часть пути!" };
        static string[] losetextes_en = { "Nice try", "Unluck", "Well, that's life", "Better luck next time!", "Not your lucky day!" };

        // --- ПЕРЕМЕННЫЕ ИГРЫ ---
        int gravityspeed = 1;
        int jumpspeed = -9;
        int birdvelocity = 0;
        int groundspeed = 0;
        bool Gamestarted = false;
        int game_score = 0;
        int pipescorer = 0;
        bool score_count = true;

        // --- НОВЫЕ ПЕРЕМЕННЫЕ ДЛЯ НАСТРОЕК ---
        string language = "ru";
        bool Switch_Music = true;
        int Volume_Music = 50;
        int Difficult = 1;
        int flyby = 350;
        int min_height = difficults[0];
        int max_height = difficults[1];
        int selectedSkin = 1; // 1, 2 или 3

        public Form1()
        {
            InitializeComponent();
            ApplySettings(); // Загружаем настройки при старте
        }
        // 1. ЧТЕНИЕ НАСТРОЕК (День/Ночь и Скин)
        private void ApplySettings()
        {
            try
            {
                if (File.Exists("cfg.txt"))
                {
                    string[] lines = File.ReadAllLines("cfg.txt");

                    // Читаем то, что есть, не вызывая ошибок
                    if (lines.Length > 0) language = lines[0];
                    if (lines.Length > 1) Switch_Music = (lines[1] == "1" || lines[1] == "on");
                    if (lines.Length > 2 && int.TryParse(lines[2], out int vol)) Volume_Music = vol;
                    if (lines.Length > 3 && int.TryParse(lines[3], out int diff)) Difficult = diff;

                    // Читаем День/Ночь
                    if (lines.Length > 4)
                    {
                        if (lines[4] == "Night")
                            this.BackColor = Color.FromArgb(20, 24, 50); // Темный фон
                        else
                            this.BackColor = Color.FromArgb(78, 192, 202); // Голубой день
                    }

                    // Читаем Скин
                    if (lines.Length > 5)
                    {
                        if (lines[5] == "Bird2") selectedSkin = 2;
                        else if (lines[5] == "Bird3") selectedSkin = 3;
                        else selectedSkin = 1;
                    }
                }
            }
            catch { /* Игнорируем ошибки, если файл пуст или не читается */ }

            // Применяем язык кнопок
            if (language == "ru")
            {
                StartGame.Text = "Играть"; SettingsButton.Text = "Настройки";
                ExitButton.Text = "Выход"; PlayAgain.Text = "Играть снова"; menu.Text = "Меню";
            }
            else if (language == "en")
            {
                StartGame.Text = "Play"; SettingsButton.Text = "Settings";
                ExitButton.Text = "Exit"; PlayAgain.Text = "Play again"; menu.Text = "Menu";
            }

            // Применяем музыку
            try
            {
                if (Switch_Music && Volume_Music > 0)
                {
                    wmp.URL = "Home-Resonance.wav";
                    wmp.settings.volume = Volume_Music;
                    wmp.controls.play();
                }
                else { wmp.controls.stop(); }
            }
            catch { }
        }

        // =========================================================
        // 2. ТАЙМЕР ИГРЫ
        // =========================================================
        private void gametimer_Tick(object sender, EventArgs e)
        {
            // Движение земли
            fb_ground.Left -= groundspeed;
            if (fb_ground.Left < -200) fb_ground.Left = -5;

            // Физика птички
            fb_bird.Top += gravityspeed;

            // Двигаем трубы
            fb_pipeup.Left -= groundspeed; fb_pipedown.Left -= groundspeed;
            fb_pipeup2.Left -= groundspeed; fb_pipedown2.Left -= groundspeed;
            fb_pipeup3.Left -= groundspeed; fb_pipedown3.Left -= groundspeed;

            Random rand = new Random();

            // Сложность
            if (Difficult == 1) { min_height = difficults[5]; max_height = difficults[6]; flyby = difficults[4]; level.Text = Difficult.ToString(); }
            else if (Difficult == 2) { min_height = difficults[8]; max_height = difficults[9]; flyby = difficults[7]; level.Text = Difficult.ToString(); }
            else if (Difficult == 3) { min_height = difficults[10]; max_height = difficults[11]; flyby = difficults[14]; level.Text = Difficult.ToString(); }

            // Респавн труб
            if (fb_pipeup.Left < -80)
            {
                int random_pipes_height = rand.Next(max_height, min_height);
                fb_pipeup.Left = 600; fb_pipeup.Top = random_pipes_height;
                fb_pipedown.Left = 600; fb_pipedown.Top = random_pipes_height + flyby;
                pipescorer++; pipescore.Text = $"{pipescorer}"; score_count = true;
            }
            if (fb_pipeup2.Left < -80)
            {
                int random_pipes_height = rand.Next(max_height, min_height);
                fb_pipeup2.Left = 600; fb_pipeup2.Top = random_pipes_height;
                fb_pipedown2.Left = 600; fb_pipedown2.Top = random_pipes_height + flyby;
                pipescorer++; pipescore.Text = $"{pipescorer}"; score_count = true;
            }
            if (fb_pipeup3.Left < -80)
            {
                int random_pipes_height = rand.Next(max_height, min_height);
                fb_pipeup3.Left = 600; fb_pipeup3.Top = random_pipes_height;
                fb_pipedown3.Left = 600; fb_pipedown3.Top = random_pipes_height + flyby;
                pipescorer++; pipescore.Text = $"{pipescorer}"; score_count = true;
            }

            // Подсчет очков
            if (fb_pipedown.Left <= 35 || fb_pipedown2.Left <= 35 || fb_pipedown3.Left <= 35)
            {
                if (score_count)
                {
                    game_score++; score.Text = Convert.ToString(game_score); score_count = false;
                }
            }

            // Гравитация и потолок
            fb_bird.Top += birdvelocity;
            birdvelocity += gravityspeed;
            if (fb_bird.Top < 0) { fb_bird.Top = 0; birdvelocity = 0; }

            // Столкновение с землей
            if (fb_bird.Top + fb_bird.Height > fb_ground.Top)
            {
                fb_bird.Top = fb_ground.Top - fb_bird.Height;
                birdvelocity = 0; groundspeed = 0; gametimer.Stop();
                if (Gamestarted)
                {
                    losetext.Visible = true;
                    if (language == "ru") losetext.Text = $"{losetextes_ru[rand.Next(0, losetextes_ru.Length)]}";
                    else if (language == "en") losetext.Text = $"{losetextes_en[rand.Next(0, losetextes_en.Length)]}";

                    PlayAgain.Visible = true; PlayAgain.Enabled = true;
                    menu.Enabled = true; menu.Visible = true;
                }
                Gamestarted = false;
                Game_Score_Check(game_score);
            }

            // Столкновение с трубами
            if (fb_bird.Bounds.IntersectsWith(fb_pipedown.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipedown2.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipedown3.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup2.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup3.Bounds))
            {
                birdvelocity = 0; groundspeed = 0; gametimer.Stop();
                if (Gamestarted)
                {
                    losetext.Visible = true;
                    if (language == "ru") losetext.Text = $"{losetextes_ru[rand.Next(0, losetextes_ru.Length)]}";
                    else if (language == "en") losetext.Text = $"{losetextes_en[rand.Next(0, losetextes_en.Length)]}";

                    PlayAgain.Visible = true; PlayAgain.Enabled = true;
                    menu.Enabled = true; menu.Visible = true;
                }
                Gamestarted = false;
                Game_Score_Check(game_score);
            }

            // Ускорение игры
            if (game_score > 50) groundspeed = 6;
            if (game_score > 100) groundspeed = 7;

            BidrJump(); // Смена картинки птицы
        }

        // =========================================================
        // 3. СМЕНА КАРТИНКИ ПТИЦЫ (С УЧЕТОМ СКИНА)
        // =========================================================
        private void BidrJump()
        {
            // Подставляем префикс в зависимости от выбранного скина
            string prefix = "bird";
            if (selectedSkin == 2) prefix = "bird2";
            if (selectedSkin == 3) prefix = "bird3";

            try
            {
                if (birdvelocity < -5)
                    fb_bird.Image = Image.FromFile($"{prefix}_up.png");
                else if (birdvelocity > 5)
                    fb_bird.Image = Image.FromFile($"{prefix}_down.png");
                else
                    fb_bird.Image = Image.FromFile($"{prefix}.png");
            }
            catch { /* Если картинок нет, игра не вылетает */ }
        }

        // =========================================================
        // 4. УПРАВЛЕНИЕ
        // =========================================================
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) birdvelocity = jumpspeed;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Gamestarted == true) birdvelocity = jumpspeed;
        }

        // =========================================================
        // 5. КНОПКИ
        // =========================================================
        private void StartGame_Click(object sender, EventArgs e)
        {
            game_score = 0; Gamestarted = true; Random rand = new Random();
            score.Text = Convert.ToString(game_score);
            PlayAgain.Visible = false; PlayAgain.Enabled = false;
            menu.Visible = false; menu.Enabled = false;
            fb_bird.Top = this.Height / 2; birdvelocity = 0; groundspeed = 5;
            fb_bird.Visible = true; StartGame.Enabled = false;
            fb_pipeup.Visible = true; fb_pipedown.Visible = true;
            fb_pipeup2.Visible = true; fb_pipedown2.Visible = true;
            fb_pipeup3.Visible = true; fb_pipedown3.Visible = true;
            gametimer.Start(); StartGame.Visible = false;
            this.Focus(); SettingsButton.Visible = false; ExitButton.Visible = false;
            score.Visible = true;

            fb_pipedown.Left = 828; fb_pipedown2.Left = 1057; fb_pipedown3.Left = 1282;
            fb_pipeup.Left = 828; fb_pipeup2.Left = 1057; fb_pipeup3.Left = 1282;

            if (Difficult == 1)
            {
                min_height = difficults[5]; max_height = difficults[6];
                fb_pipeup3.Top = rand.Next(max_height, min_height); fb_pipedown3.Top = fb_pipeup3.Top + difficults[4];
                fb_pipeup2.Top = rand.Next(max_height, min_height); fb_pipedown2.Top = fb_pipeup2.Top + difficults[4];
                fb_pipeup.Top = rand.Next(max_height, min_height); fb_pipedown.Top = fb_pipeup.Top + difficults[4];
            }
            else if (Difficult == 2)
            {
                min_height = difficults[8]; max_height = difficults[9];
                fb_pipeup3.Top = rand.Next(max_height, min_height); fb_pipedown3.Top = fb_pipeup3.Top + difficults[9];
                fb_pipeup2.Top = rand.Next(max_height, min_height); fb_pipedown2.Top = fb_pipeup2.Top + difficults[9];
                fb_pipeup.Top = rand.Next(max_height, min_height); fb_pipedown.Top = fb_pipeup.Top + difficults[9];
            }
            else if (Difficult == 3)
            {
                min_height = difficults[10]; max_height = difficults[11];
                fb_pipeup3.Top = rand.Next(max_height, min_height); fb_pipedown3.Top = fb_pipeup3.Top + difficults[14];
                fb_pipeup2.Top = rand.Next(max_height, min_height); fb_pipedown2.Top = fb_pipeup2.Top + difficults[14];
                fb_pipeup.Top = rand.Next(max_height, min_height); fb_pipedown.Top = fb_pipeup.Top + difficults[14];
            }
            score_count = true;
            OnKeyDown(new KeyEventArgs(Keys.Space));
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
            ApplySettings();
        }

        private void menu_Click(object sender, EventArgs e)
        {
            losetext.Visible = false; StartGame.Visible = true; StartGame.Enabled = true;
            SettingsButton.Enabled = true; SettingsButton.Visible = true;
            ExitButton.Visible = true; ExitButton.Enabled = true;
            menu.Visible = false; menu.Enabled = false;
            PlayAgain.Enabled = false; PlayAgain.Visible = false;
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            if (language == "ru")
            {
                DialogResult exit = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (exit == DialogResult.Yes) Application.Exit();
            }
            else if (language == "en")
            {
                DialogResult exit = MessageBox.Show("You want exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (exit == DialogResult.Yes) Application.Exit();
            }
        }

        private void PlayAgain_Click(object sender, EventArgs e)
        {
            losetext.Visible = false; Gamestarted = true;
            Random rand = new Random();
            game_score = 0; score.Text = Convert.ToString(game_score);
            PlayAgain.Visible = false; PlayAgain.Enabled = false;
            menu.Visible = false; menu.Enabled = false;
            fb_bird.Top = this.Height / 2; birdvelocity = 0; groundspeed = 5;
            fb_bird.Visible = true; StartGame.Enabled = false;
            fb_pipeup.Visible = true; fb_pipedown.Visible = true;
            fb_pipeup2.Visible = true; fb_pipedown2.Visible = true;
            fb_pipeup3.Visible = true; fb_pipedown3.Visible = true;
            gametimer.Start(); StartGame.Visible = false;
            SettingsButton.Visible = false; ExitButton.Visible = false;
            score.Visible = true;

            fb_pipedown.Left = 828; fb_pipedown2.Left = 1057; fb_pipedown3.Left = 1282;
            fb_pipeup.Left = 828; fb_pipeup2.Left = 1057; fb_pipeup3.Left = 1282;

            if (Difficult == 1)
            {
                min_height = difficults[5]; max_height = difficults[6];
                fb_pipeup3.Top = rand.Next(max_height, min_height); fb_pipedown3.Top = fb_pipeup3.Top + difficults[4];
                fb_pipeup2.Top = rand.Next(max_height, min_height); fb_pipedown2.Top = fb_pipeup2.Top + difficults[4];
                fb_pipeup.Top = rand.Next(max_height, min_height); fb_pipedown.Top = fb_pipeup.Top + difficults[4];
            }
            else if (Difficult == 2)
            {
                min_height = difficults[8]; max_height = difficults[9];
                fb_pipeup3.Top = rand.Next(max_height, min_height); fb_pipedown3.Top = fb_pipeup3.Top + difficults[9];
                fb_pipeup2.Top = rand.Next(max_height, min_height); fb_pipedown2.Top = fb_pipeup2.Top + difficults[9];
                fb_pipeup.Top = rand.Next(max_height, min_height); fb_pipedown.Top = fb_pipeup.Top + difficults[9];
            }
            else if (Difficult == 3)
            {
                min_height = difficults[10]; max_height = difficults[11];
                fb_pipeup3.Top = rand.Next(max_height, min_height); fb_pipedown3.Top = fb_pipeup3.Top + difficults[14];
                fb_pipeup2.Top = rand.Next(max_height, min_height); fb_pipedown2.Top = fb_pipeup2.Top + difficults[14];
                fb_pipeup.Top = rand.Next(max_height, min_height); fb_pipedown.Top = fb_pipeup.Top + difficults[14];
            }
            score_count = true;
            OnKeyDown(new KeyEventArgs(Keys.Space));
        }

        private void Game_Score_Check(int score)
        {
            // Оставили как было
        }
    }
}