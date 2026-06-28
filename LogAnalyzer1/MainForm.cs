using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LogAnalyzer.Models;
using LogAnalyzer.Services;

namespace LogAnalyzer
{
    public partial class MainForm : Form
    {
        private readonly LogAnalyzerService _service = new LogAnalyzerService();
        private readonly LogParser _parser = new LogParser();

        private TextBox txtStats;
        private DataGridView dgv;
        private Label lblStatus;

        public MainForm()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Система анализа логов";
            this.Size = new Size(1350, 920);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;

            // Заголовок
            Label title = new Label
            {
                Text = "СИСТЕМА АНАЛИЗА ЛОГОВ",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.Cyan,
                Location = new Point(30, 20),
                AutoSize = true
            };
            this.Controls.Add(title);

            // Кнопки
            Button btnLoad = new Button
            {
                Text = "📂 Загрузить лог-файл",
                Location = new Point(30, 80),
                Size = new Size(300, 55),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White
            };
            btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(btnLoad);

            Button btnAnalyze = new Button
            {
                Text = "🔍 Анализировать",
                Location = new Point(350, 80),
                Size = new Size(220, 55),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.LimeGreen,
                ForeColor = Color.Black
            };
            btnAnalyze.Click += BtnAnalyze_Click;
            this.Controls.Add(btnAnalyze);

            lblStatus = new Label
            {
                Location = new Point(600, 95),
                Size = new Size(700, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.LightYellow
            };
            this.Controls.Add(lblStatus);

            // Поле статистики
            txtStats = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(30, 160),
                Size = new Size(1290, 260),
                Font = new Font("Consolas", 11.5f),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.LightGreen,
                ReadOnly = true
            };
            this.Controls.Add(txtStats);

            // Таблица
            Label lblTable = new Label
            {
                Text = "📋 Все записи:",
                Location = new Point(30, 440),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White
            };
            this.Controls.Add(lblTable);

            dgv = new DataGridView
            {
                Location = new Point(30, 470),
                Size = new Size(1290, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(60, 60, 65),
                ForeColor = Color.White,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            // Важные настройки для читаемости
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 55);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(65, 65, 70);
            this.Controls.Add(dgv);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Log files|*.log;*.txt|All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string content = System.IO.File.ReadAllText(ofd.FileName);
                        List<LogEntry> entries = _parser.Parse(content, System.IO.Path.GetFileName(ofd.FileName));

                        _service.AddLogs(entries);
                        lblStatus.Text = $"✅ Загружено {entries.Count} записей";
                        MessageBox.Show($"Успешно загружено {entries.Count} записей!", "Готово");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            if (_service.GetAll().Count == 0)
            {
                MessageBox.Show("Сначала загрузите файл!");
                return;
            }

            var stats = _service.GetLevelStats();
            double avg = _service.GetAvgPerHour();
            var allLogs = _service.GetAll();

            string report = "=== РЕЗУЛЬТАТЫ АНАЛИЗА ===\r\n\r\n" +
                           $"Всего записей: {allLogs.Count}\r\n" +
                           $"Период: {allLogs.Min(l => l.Timestamp):yyyy-MM-dd HH:mm} — {allLogs.Max(l => l.Timestamp):yyyy-MM-dd HH:mm}\r\n\r\n" +
                           $"ERROR   : {GetStat(stats, "ERROR")}\r\n" +
                           $"WARNING : {GetStat(stats, "WARNING")}\r\n" +
                           $"INFO    : {GetStat(stats, "INFO")}\r\n\r\n" +
                           $"Средняя частота: {avg} записей в час";

            txtStats.Text = report;

            dgv.DataSource = null;
            dgv.DataSource = allLogs;
        }

        private int GetStat(Dictionary<string, int> dict, string key)
        {
            return dict.ContainsKey(key) ? dict[key] : 0;
        }
    }
}