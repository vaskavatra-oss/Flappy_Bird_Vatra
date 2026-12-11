using System;
using System.IO;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form2 : Form
    {
        string language = "ru";
        int Volume_Music = 50;
        bool Switch_Music = true;
        int Difficult = 1;

        public Form2()
        {
            InitializeComponent();

            // Заполняем список сложности
            dificults.Items.Clear();
            dificults.Items.Add("Легкая / Easy");
            dificults.Items.Add("Средняя / Medium");
            dificults.Items.Add("Тяжелая / Hard");

            // Заполняем списки скинов и времени суток
            if (comboSkin.Items.Count == 0)
            {
                comboSkin.Items.Add("Скин 1");
                comboSkin.Items.Add("Скин 2");
                comboSkin.Items.Add("Скин 3");
            }

            if (comboTheme.Items.Count == 0)
            {
                comboTheme.Items.Add("День");
                comboTheme.Items.Add("Ночь");
            }

            ApplySettings();
        }

        private void ApplySettings()
        {
            try
            {
                if (File.Exists("cfg.txt"))
                {
                    string[] lines = File.ReadAllLines("cfg.txt");

                    if (lines.Length > 0)
                    {
                        if (lines[0] == "en") { radioButton2.Checked = true; language = "en"; }
                        else { radioButton1.Checked = true; language = "ru"; }
                    }
                    if (lines.Length > 1)
                    {
                        if (lines[1] == "0") { checkBox1.Checked = false; Switch_Music = false; }
                        else { checkBox1.Checked = true; Switch_Music = true; }
                    }
                    if (lines.Length > 2)
                    {
                        if (int.TryParse(lines[2], out int vol))
                        {
                            Volume_Music = vol;
                            trackBar1.Value = Volume_Music;
                        }
                    }
                    if (lines.Length > 3)
                    {
                        if (lines[3] == "1") dificults.SelectedIndex = 0;
                        else if (lines[3] == "2") dificults.SelectedIndex = 1;
                        else if (lines[3] == "3") dificults.SelectedIndex = 2;
                    }

                    if (lines.Length > 4)
                    {
                        if (lines[4] == "Night") comboTheme.SelectedIndex = 1;
                        else comboTheme.SelectedIndex = 0;
                    }
                    else comboTheme.SelectedIndex = 0;

                    if (lines.Length > 5)
                    {
                        if (lines[5] == "Bird2") comboSkin.SelectedIndex = 1;
                        else if (lines[5] == "Bird3") comboSkin.SelectedIndex = 2;
                        else comboSkin.SelectedIndex = 0;
                    }
                    else comboSkin.SelectedIndex = 0;
                }
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cfg = "";

            if (radioButton1.Checked) { cfg += "ru\n"; language = "ru"; }
            else { cfg += "en\n"; language = "en"; }

            if (checkBox1.Checked) { cfg += "1\n"; Switch_Music = true; }
            else { cfg += "0\n"; Switch_Music = false; }
            cfg += trackBar1.Value.ToString() + "\n";
            Volume_Music = trackBar1.Value;

            if (dificults.SelectedIndex == 0) { cfg += "1\n"; Difficult = 1; }
            else if (dificults.SelectedIndex == 1) { cfg += "2\n"; Difficult = 2; }
            else { cfg += "3\n"; Difficult = 3; }

            if (comboTheme.SelectedIndex == 1) cfg += "Night\n";
            else cfg += "Day\n";

            if (comboSkin.SelectedIndex == 1) cfg += "Bird2\n";
            else if (comboSkin.SelectedIndex == 2) cfg += "Bird3\n";
            else cfg += "Bird1\n";

            try
            {
                File.WriteAllText("cfg.txt", cfg);
                if (language == "ru") MessageBox.Show("Настройки сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else MessageBox.Show("Settings saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // =========================================================
        // КНОПКА ВЫХОДА (ТЕПЕРЬ ВОЗВРАЩАЕТ НА 1 ФОРМУ)
        // =========================================================
        private void btnExit_Click(object sender, EventArgs e)
        {
            // this.Close() закрывает только 2-ю форму (Настройки), 
            // а 1-я форма (Меню) остается открытой и появляется снова.
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}