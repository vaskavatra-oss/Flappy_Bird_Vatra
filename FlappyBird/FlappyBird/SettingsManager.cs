using System;
using System.IO;

namespace FlappyBird
{
    /// <summary>
    /// Класс для управления настройками игры. Отвечает за загрузку и сохранение конфигурации в файл.
    /// </summary>
    public class SettingsManager
    {
        /// <summary>
        /// Язык интерфейса игры (например, "ru" или "en").
        /// </summary>
        public string Language { get; set; } = "ru";

        /// <summary>
        /// Флаг, указывающий, включена ли фоновая музыка.
        /// </summary>
        public bool SwitchMusic { get; set; } = true;

        /// <summary>
        /// Уровень громкости музыки (от 0 до 100).
        /// </summary>
        public int VolumeMusic { get; set; } = 50;

        /// <summary>
        /// Выбранный уровень сложности игры (1 - легкий, 2 - средний, 3 - тяжелый).
        /// </summary>
        public int Difficulty { get; set; } = 1;

        /// <summary>
        /// Текущая тема оформления (Day - день, Night - ночь).
        /// </summary>
        public string Theme { get; set; } = "Day";

        /// <summary>
        /// Выбранный скин птички (1, 2 или 3).
        /// </summary>
        public int SelectedSkin { get; set; } = 1;

        /// <summary>
        /// Загружает настройки из текстового файла cfg.txt.
        /// Если файл не найден или поврежден, используются значения по умолчанию.
        /// </summary>
        public void Load()
        {
            try
            {
                if (File.Exists("cfg.txt"))
                {
                    string[] lines = File.ReadAllLines("cfg.txt");
                    if (lines.Length > 0) Language = lines[0].Trim();
                    if (lines.Length > 1) SwitchMusic = (lines[1].Trim() == "1");
                    if (lines.Length > 2 && int.TryParse(lines[2].Trim(), out int vol)) VolumeMusic = vol;
                    if (lines.Length > 3 && int.TryParse(lines[3].Trim(), out int diff)) Difficulty = diff;
                    if (lines.Length > 4) Theme = lines[4].Trim();
                    if (lines.Length > 5)
                    {
                        if (lines[5].Trim() == "Bird2") SelectedSkin = 2;
                        else if (lines[5].Trim() == "Bird3") SelectedSkin = 3;
                        else SelectedSkin = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки настроек: " + ex.Message);
            }
        }

        /// <summary>
        /// Сохраняет текущие настройки в текстовый файл cfg.txt.
        /// </summary>
        public void Save()
        {
            try
            {
                string cfg = $"{Language}\n";
                cfg += (SwitchMusic ? "1" : "0") + "\n";
                cfg += VolumeMusic.ToString() + "\n";
                cfg += Difficulty.ToString() + "\n";
                cfg += Theme + "\n";
                cfg += "Bird" + SelectedSkin.ToString() + "\n";

                File.WriteAllText("cfg.txt", cfg);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка сохранения настроек: " + ex.Message);
            }
        }
    }
}