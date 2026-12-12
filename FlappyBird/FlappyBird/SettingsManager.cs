using System;
using System.IO;

namespace FlappyBird
{
    /// <summary>
    /// Класс для загрузки и сохранения настроек игры в файл cfg.txt.
    /// </summary>
    public class SettingsManager
    {
        public string Language { get; set; } = "ru";
        public bool SwitchMusic { get; set; } = true;
        public int VolumeMusic { get; set; } = 50;
        public int Difficulty { get; set; } = 1;
        public string Theme { get; set; } = "Day";
        public int SelectedSkin { get; set; } = 1;

        /// <summary>
        /// Загружает настройки из файла cfg.txt.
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
        /// Сохраняет текущие настройки в файл cfg.txt.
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