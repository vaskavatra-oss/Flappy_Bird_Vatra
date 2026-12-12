using System;
using System.Windows.Forms;

namespace FlappyBird
{
    /// <summary>
    /// Форма настроек игры. Позволяет пользователю изменять параметры игры и сохранять их.
    /// </summary>
    public partial class Form2 : Form
    {
        /// <summary>
        /// Экземпляр менеджера настроек для работы с конфигурацией.
        /// </summary>
        private SettingsManager settings = new SettingsManager();

        /// <summary>
        /// Инициализирует форму, заполняет списки и загружает текущие настройки.
        /// </summary>
        public Form2()
        {
            InitializeComponent();

            // Заполняем списки доступными вариантами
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

            settings.Load();
            LoadSettingsToUI();
        }

        /// <summary>
        /// Применяет загруженные настройки к элементам управления на форме.
        /// </summary>
        private void LoadSettingsToUI()
        {
            if (settings.Language == "en") radioButton2.Checked = true;
            else radioButton1.Checked = true;

            checkBox1.Checked = settings.SwitchMusic;
            trackBar1.Value = settings.VolumeMusic;

            dificults.SelectedIndex = settings.Difficulty - 1;
            comboTheme.SelectedIndex = (settings.Theme == "Night") ? 1 : 0;
            comboSkin.SelectedIndex = settings.SelectedSkin - 1;
        }

        /// <summary>
        /// Обработчик кнопки "Сохранить". Считывает выбранные настройки и сохраняет их в файл.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            settings.Language = radioButton1.Checked ? "ru" : "en";
            settings.SwitchMusic = checkBox1.Checked;
            settings.VolumeMusic = trackBar1.Value;
            settings.Difficulty = dificults.SelectedIndex + 1;
            settings.Theme = (comboTheme.SelectedIndex == 1) ? "Night" : "Day";
            settings.SelectedSkin = comboSkin.SelectedIndex + 1;

            settings.Save();

            MessageBox.Show("Настройки сохранены!", "Успех");
            this.Close();
        }

        /// <summary>
        /// Обработчик кнопки "Выход". Закрывает форму настроек без применения изменений.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}