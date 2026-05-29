using DB_Lab.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DB_Lab.Database;
namespace DB_Lab.Forms
{

    public static class ReportDefs
    {
        public static readonly string R1_Publications = @"
        SELECT p.publication_id          AS [ID],
               p.title                   AS [Назва],
               p.type                    AS [Тип],
               COUNT(DISTINCT c.copy_number)  AS [Примірників],
               SUM(CASE WHEN c.status='Доступно' THEN 1 ELSE 0 END) AS [Доступно],
               COUNT(DISTINCT u.usage_id)     AS [Разів видавалось],
               CAST(AVG(CAST(
                   DATEDIFF(day, u.issue_date, ISNULL(u.return_date, GETDATE())) AS FLOAT))
               AS DECIMAL(6,1))              AS [Середній термін (дні)]
        FROM Publication p
        LEFT JOIN Copy  c ON c.publication_id = p.publication_id
        LEFT JOIN Usage u ON u.publication_id = p.publication_id
                         AND u.copy_number   = c.copy_number
        GROUP BY p.publication_id, p.title, p.type
        ORDER BY [Разів видавалось] DESC";

        public static readonly string R2_Readers = @"
        SELECT r.reader_id  AS [ID],
               r.full_name  AS [ПІБ],
               r.faculty    AS [Факультет],
               CASE WHEN s.reader_id IS NOT NULL THEN 'Студент' ELSE 'Викладач' END AS [Тип],
               COALESCE(CAST(s.course AS NVARCHAR),'—')       AS [Курс],
               COALESCE(s.group_name, t.position, '—')        AS [Група/Посада],
               COUNT(u.usage_id)                              AS [Всього видач],
               SUM(CASE WHEN u.return_date IS NULL THEN 1 ELSE 0 END) AS [Зараз на руках],
               SUM(CASE WHEN u.return_date IS NULL
                         AND u.issue_date < DATEADD(day,-30,GETDATE()) THEN 1 ELSE 0 END) AS [Прострочено]
        FROM Reader r
        LEFT JOIN Student s ON s.reader_id = r.reader_id
        LEFT JOIN Teacher t ON t.reader_id = r.reader_id
        LEFT JOIN Usage   u ON u.reader_id = r.reader_id
        GROUP BY r.reader_id, r.full_name, r.faculty, s.reader_id,
                 s.course, s.group_name, t.position
        ORDER BY [Всього видач] DESC";

        public static readonly string R3_Librarians = @"
        SELECT l.passport_number      AS [Паспорт],
               l.full_name            AS [Бібліотекар],
               ISNULL(CAST(YEAR(u.issue_date)  AS NVARCHAR),'—') AS [Рік],
               ISNULL(CAST(MONTH(u.issue_date) AS NVARCHAR),'—') AS [Місяць],
               COUNT(u.usage_id)      AS [Видач],
               COUNT(DISTINCT u.reader_id) AS [Унікальних читачів]
        FROM Librarian l
        LEFT JOIN Usage u ON u.librarian_passport = l.passport_number
        GROUP BY l.passport_number, l.full_name,
                 YEAR(u.issue_date), MONTH(u.issue_date)
        ORDER BY l.full_name, [Рік], [Місяць]";

        public static readonly string R4_Authors = @"
        SELECT a.author_id            AS [ID],
               a.full_name            AS [Автор],
               ISNULL(mgr.full_name,'—') AS [Науковий керівник],
               COUNT(DISTINCT ap.publication_id) AS [Кількість видань],
               ISNULL(STRING_AGG(p.title, '; ') WITHIN GROUP (ORDER BY p.title),'—') AS [Видання]
        FROM Author a
        LEFT JOIN AuthorManagement am ON am.subordinate_id = a.author_id
        LEFT JOIN Author mgr           ON mgr.author_id    = am.manager_id
        LEFT JOIN AuthorPublication ap ON ap.author_id     = a.author_id
        LEFT JOIN Publication p        ON p.publication_id = ap.publication_id
        GROUP BY a.author_id, a.full_name, mgr.full_name
        ORDER BY a.full_name";
    }

    // ── Форма звіту ───────────────────────────────────────────────────
    public partial class ReportForm : Form
    {
        private readonly string _sql;
        private readonly string _reportTitle;
        private DataGridView _grid = null!;
        private Label _lblStatus = null!;

        public ReportForm(string sql, string reportTitle)
        {
            _sql = sql;
            _reportTitle = reportTitle;
            Text = "Звіт: " + reportTitle;
            Size = new Size(1000, 580);
            StartPosition = FormStartPosition.CenterScreen;
            Build();
            LoadReport();
        }

        private void Build()
        {
            // ── Заголовок ──────────────────────────────────────────────
            var lblTitle = new Label
            {
                Text = "📊 " + _reportTitle,
                Dock = DockStyle.Top,
                Height = 44,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(230, 240, 255)
            };

            // ── Кнопки ─────────────────────────────────────────────────
            var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.FromArgb(240, 244, 250) };

            Button Btn(string t, Color c, int x) => new Button
            {
                Text = t,
                Location = new Point(x, 6),
                Width = 130,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = c,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            var btnRefresh = Btn("🔄 Оновити", Color.FromArgb(70, 130, 180), 8);
            var btnExport = Btn("💾 Експорт CSV", Color.FromArgb(46, 139, 87), 146);
            var btnBack = Btn("⬅ Меню", Color.FromArgb(80, 80, 110), 284);

            btnRefresh.Click += (s, e) => LoadReport();
            btnExport.Click += ExportCsv;
            btnBack.Click += (s, e) => Close();
            btnPanel.Controls.AddRange(new Control[] { btnRefresh, btnExport, btnBack });

            _lblStatus = new Label { Dock = DockStyle.Bottom, Height = 24, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 0, 0), Font = new Font("Segoe UI", 9f), ForeColor = Color.Gray };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9.5f),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 100, 160),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                },
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(240, 246, 255) }
            };

            Controls.Add(_grid);
            Controls.Add(_lblStatus);
            Controls.Add(btnPanel);
            Controls.Add(lblTitle);
        }

        private void LoadReport()
        {
            try
            {
                var dt = DbHelper.ExecuteQuery(_sql);
                _grid.DataSource = dt;
                _lblStatus.Text = $"Записів: {dt.Rows.Count}  •  Сформовано: {DateTime.Now:dd.MM.yyyy HH:mm}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка формування звіту:\n{ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv(object? s, EventArgs e)
        {
            if (_grid.DataSource == null) return;
            var dt = (DataTable)_grid.DataSource;

            using var dlg = new SaveFileDialog
            {
                Filter = "CSV файли (*.csv)|*.csv",
                FileName = $"Звіт_{_reportTitle.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                // Заголовки
                sb.AppendLine(string.Join(";", dt.Columns.Cast<DataColumn>().Select(c => $"\"{c.ColumnName}\"")));
                // Дані
                foreach (DataRow row in dt.Rows)
                    sb.AppendLine(string.Join(";", row.ItemArray.Select(v => $"\"{v?.ToString()?.Replace("\"", "'")}\"")));

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show($"Збережено: {dlg.FileName}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
