using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WMPLib;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private WindowsMediaPlayer wmp = new WindowsMediaPlayer();
        private SettingsManager settings = new SettingsManager();

        static int[] difficults = { 50, 150, 1, -9, 150, 80, 150, 1, -9, 130, 100, 150, 1, -9, 110 };

        int gravityspeed = 1;
        int jumpspeed = -9;
        int birdvelocity = 0;
        int groundspeed = 0;
        bool Gamestarted = false;

        int game_score = 0;

        bool score_count1 = true;
        bool score_count2 = true;
        bool score_count3 = true;

        string language = "ru";
        bool Switch_Music = true;
        int Volume_Music = 50;
        int Difficult = 1;
        int flyby = 150;
        int min_height = difficults[0];
        int max_height = difficults[1];
        int selectedSkin = 1;

        bool coin_active = false;

        public Form1()
        {
            InitializeComponent();
            ApplySettings();
        }

        /// <summary>
        /// Загружает настройки из файла и применяет их к игре.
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

            if (language == "ru")
            {
                StartGame.Text = "Играть"; SettingsButton.Text = "Настройки"; ExitButton.Text = "Выход"; PlayAgain.Text = "Играть снова"; menu.Text = "Меню";
            }
            else
            {
                StartGame.Text = "Play"; SettingsButton.Text = "Settings"; ExitButton.Text = "Exit"; PlayAgain.Text = "Play again"; menu.Text = "Menu";
            }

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

            try
            {
                if (Switch_Music && Volume_Music > 0) { wmp.URL = "Home-Resonance.wav"; wmp.settings.volume = Volume_Music; wmp.controls.play(); }
                else { wmp.controls.stop(); }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка музыки: " + ex.Message);
            }
        }

        /// <summary>
        /// Основной игровой цикл.
        /// </summary>
        private void gametimer_Tick(object sender, EventArgs e)
        {
            if (!Gamestarted) return;

            fb_ground.Left -= groundspeed;
            if (fb_ground.Left < -200) fb_ground.Left = -5;
            fb_bird.Top += gravityspeed;

            fb_pipeup.Left -= groundspeed; fb_pipedown.Left -= groundspeed;
            fb_pipeup2.Left -= groundspeed; fb_pipedown2.Left -= groundspeed;
            fb_pipeup3.Left -= groundspeed; fb_pipedown3.Left -= groundspeed;

            if (coin_active)
            {
                pb_coin.Left -= groundspeed;
                if (fb_bird.Bounds.IntersectsWith(pb_coin.Bounds))
                {
                    coin_active = false; pb_coin.Visible = false; game_score += 5; score.Text = Convert.ToString(game_score);
                }
                if (pb_coin.Left < -50) { coin_active = false; pb_coin.Visible = false; }
            }

            Random rand = new Random();

            if (Difficult == 1) { flyby = difficults[4]; min_height = difficults[5]; max_height = difficults[6]; }
            else if (Difficult == 2) { flyby = difficults[7]; min_height = difficults[8]; max_height = difficults[9]; }
            else if (Difficult == 3) { flyby = difficults[14]; min_height = difficults[10]; max_height = difficults[11]; }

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

            fb_bird.Top += birdvelocity;
            birdvelocity += gravityspeed;
            if (fb_bird.Top < 0) { fb_bird.Top = 0; birdvelocity = 0; }

            if (fb_bird.Top + fb_bird.Height > fb_ground.Top)
            {
                fb_bird.Top = fb_ground.Top - fb_bird.Height;
                birdvelocity = 0; groundspeed = 0; gametimer.Stop();
                PlayAgain.Visible = true; menu.Visible = true;
                Gamestarted = false;
            }
            if (fb_bird.Bounds.IntersectsWith(fb_pipedown.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipedown2.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipedown3.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup2.Bounds) || fb_bird.Bounds.IntersectsWith(fb_pipeup3.Bounds))
            {
                birdvelocity = 0; groundspeed = 0; gametimer.Stop();
                PlayAgain.Visible = true; menu.Visible = true;
                Gamestarted = false;
            }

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

        private void Form1_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Space) birdvelocity = jumpspeed; }
        private void Form1_MouseDown(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left && Gamestarted) birdvelocity = jumpspeed; }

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

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
            ApplySettings();
        }

        private void PlayAgain_Click(object sender, EventArgs e) { StartGame_Click(sender, e); }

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

        private void ExitButton_Click(object sender, EventArgs e) { Application.Exit(); }
    }
}