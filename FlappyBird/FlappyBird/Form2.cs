using System;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form2 : Form
    {
        SettingsManager settings = new SettingsManager();

        public Form2()
        {
            InitializeComponent();

            // Заполняем списки
            dificults.Items.Clear();
            dificults.Items.Add("Легкая / Easy");
            dificults.Items.Add("Средняя / Medium");
            dificults.Items.Add("Тяжелая / Hard");

            comboSkin.Items.Clear();
            comboSkin.Items.Add("Скин 1");
            comboSkin.Items.Add("Скин 2");
            comboSkin.Items.Add("Скин 3");

            comboTheme.Items.Clear();
            comboTheme.Items.Add("День");
            comboTheme.Items.Add("Ночь");

            // Загружаем текущие настройки
            settings.Load();
            LoadSettingsToUI();
        }

        private void LoadSettingsToUI()
        {
            // Язык
            if (settings.Language == "en") radioButton2.Checked = true;
            else radioButton1.Checked = true;

            // Музыка и громкость
            checkBox1.Checked = settings.SwitchMusic;
            trackBar1.Value = settings.VolumeMusic;

            // Сложность
            dificults.SelectedIndex = settings.Difficulty - 1;

            // Тема
            comboTheme.SelectedIndex = (settings.Theme == "Night") ? 1 : 0;

            // Скин
            comboSkin.SelectedIndex = settings.SelectedSkin - 1;
        }

        private void button1_Click(object sender, EventArgs e) // Кнопка сохранить
        {
            // Записываем выбор пользователя в класс
            settings.Language = radioButton1.Checked ? "ru" : "en";
            settings.SwitchMusic = checkBox1.Checked;
            settings.VolumeMusic = trackBar1.Value;
            settings.Difficulty = dificults.SelectedIndex + 1;
            settings.Theme = (comboTheme.SelectedIndex == 1) ? "Night" : "Day";
            settings.SelectedSkin = comboSkin.SelectedIndex + 1;

            // Сохраняем в файл cfg.txt
            settings.Save();

            MessageBox.Show("Настройки сохранены!", "Успех");
            this.Close(); // Закрываем настройки и возвращаемся в меню
        }

        private void btnExit_Click(object sender, EventArgs e) // Кнопка выхода (назад)
        {
            this.Close();
        }
    }
}