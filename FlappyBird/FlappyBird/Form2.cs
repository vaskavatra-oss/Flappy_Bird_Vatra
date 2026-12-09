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

            dificults.Items.Clear();
            dificults.Items.Add("Легкая / Easy");
            dificults.Items.Add("Средняя / Medium");
            dificults.Items.Add("Тяжелая / Hard");

            ApplySettings();
        }

        private void ApplySettings()
        {
            try
            {
                if (File.Exists("cfg.txt"))
                {
                    string[] lines = File.ReadAllLines("cfg.txt");

                    // Язык
                    if (lines.Length > 0)
                    {
                        if (lines[0] == "en") { radioButton2.Checked = true; language = "en"; }
                        else { radioButton1.Checked = true; language = "ru"; }
                    }
                    // Музыка
                    if (lines.Length > 1)
                    {
                        if (lines[1] == "0") { checkBox1.Checked = false; Switch_Music = false; }
                        else { checkBox1.Checked = true; Switch_Music = true; }
                    }
                    // Громкость
                    if (lines.Length > 2)
                    {
                        Volume_Music = Convert.ToInt32(lines[2]);
                        trackBar1.Value = Volume_Music;
                    }
                    // Сложность
                    if (lines.Length > 3)
                    {
                        if (lines[3] == "1") dificults.SelectedIndex = 0;
                        else if (lines[3] == "2") dificults.SelectedIndex = 1;
                        else if (lines[3] == "3") dificults.SelectedIndex = 2;
                    }
                    // День / Ночь
                    if (lines.Length > 4)
                    {
                        if (lines[4] == "Night") rbNight.Checked = true;
                        else rbDay.Checked = true;
                    }
                    else rbDay.Checked = true;

                    // Скин птицы
                    if (lines.Length > 5)
                    {
                        if (lines[5] == "Bird2") rbBird2.Checked = true;
                        else if (lines[5] == "Bird3") rbBird3.Checked = true;
                        else rbBird1.Checked = true;
                    }
                    else rbBird1.Checked = true;
                }
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cfg = "";

            // Язык
            if (radioButton1.Checked) { cfg += "ru\n"; language = "ru"; }
            else { cfg += "en\n"; language = "en"; }

            // Музыка и громкость
            if (checkBox1.Checked) { cfg += "1\n"; Switch_Music = true; }
            else { cfg += "0\n"; Switch_Music = false; }
            cfg += trackBar1.Value.ToString() + "\n";
            Volume_Music = trackBar1.Value;

            // Сложность
            if (dificults.SelectedIndex == 0) { cfg += "1\n"; Difficult = 1; }
            else if (dificults.SelectedIndex == 1) { cfg += "2\n"; Difficult = 2; }
            else { cfg += "3\n"; Difficult = 3; }

            // День / Ночь
            if (rbNight.Checked) cfg += "Night\n";
            else cfg += "Day\n";

            // Скин птицы
            if (rbBird2.Checked) cfg += "Bird2\n";
            else if (rbBird3.Checked) cfg += "Bird3\n";
            else cfg += "Bird1\n";

            try
            {
                File.WriteAllText("cfg.txt", cfg);
                if (language == "ru") MessageBox.Show("Настройки сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else MessageBox.Show("Settings saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}