using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DB_Lab.Forms
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        // ── ФОРМИ ─────────────────────────────────────────────────────
        private FlowLayoutPanel BuildFormsPanel()
        {
            var items = new (string emoji, string label, Action action)[]
            {
            ("👤", "Автори",        () => new CrudForm("Author",       "Автори").Show()),
            ("📖", "Видання",       () => new PublicationForm().Show()),
            ("📋", "Примірники",    () => new CopyForm().Show()),
            ("🙋", "Читачі",        () => new ReaderForm().Show()),
            ("👩‍💼","Бібліотекарі",  () => new LibrarianForm().Show()),
            ("🔑", "Облікові записи",() => new AccountForm().Show()),
            ("🔄", "Користування",  () => new UsageForm().Show()),
            };
            return BuildSection("📂 Форми введення", Color.FromArgb(200, 230, 210), items);
        }

        // ── ЗАПИТИ ────────────────────────────────────────────────────
        private FlowLayoutPanel BuildQueriesPanel()
        {
            var items = new (string emoji, string label, Action action)[]
            {
            ("🔍","Видання за типом",          () => new QueryForm(QueryDefs.Q1_ByType, "Видання за типом").Show()),
            ("📅","Читачі за датою видачі",    () => new QueryForm(QueryDefs.Q2_ReadersByDate, "Читачі за датою видачі").Show()),
            ("🔎","Примірники за назвою",       () => new QueryForm(QueryDefs.Q3_CopiesByTitle, "Примірники за назвою").Show()),
            ("📊","Видачі бібліотекаря",        () => new QueryForm(QueryDefs.Q4_LibrarianLoad, "Видачі бібліотекаря").Show()),
            ("🎓","Студенти за курсом",         () => new QueryForm(QueryDefs.Q5_StudentsByCourse, "Студенти за курсом").Show()),
            ("✍️","Автори читача",              () => new QueryForm(QueryDefs.Q6_AuthorsByReader, "Автори читача").Show()),
            ("🔁","Читачі з тим самим набором", () => new QueryForm(QueryDefs.QM1_SameBooks, "Читачі з тим самим набором").Show()),
            ("📚","Автори всіх типів видань",   () => new QueryForm(QueryDefs.QM2_AllTypes, "Автори всіх типів видань").Show()),
            };
            return BuildSection("🔍 Запити", Color.FromArgb(210, 225, 245), items);
        }

        // ── ЗВІТИ ─────────────────────────────────────────────────────
        private FlowLayoutPanel BuildReportsPanel()
        {
            var items = new (string emoji, string label, Action action)[]
            {
            ("📗","Звіт по виданнях",     () => new ReportForm(ReportDefs.R1_Publications, "Видання — примірники та видачі").Show()),
            ("👥","Звіт по читачах",      () => new ReportForm(ReportDefs.R2_Readers,      "Активність читачів").Show()),
            ("🧑‍💼","Звіт по бібліотекарях",() => new ReportForm(ReportDefs.R3_Librarians,  "Навантаження бібліотекарів").Show()),
            ("✍️","Звіт по авторах",       () => new ReportForm(ReportDefs.R4_Authors,      "Автори та їх видання").Show()),
            };
            return BuildSection("📊 Звіти", Color.FromArgb(245, 230, 210), items);
        }

        // ── Допоміжний метод побудови панелі секції ───────────────────
        private FlowLayoutPanel BuildSection(string title, Color bg, (string emoji, string label, Action action)[] items)
        {
            // Створюємо ОДНУ панель для всієї колонки
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true, // Вмикаємо прокрутку для всієї колонки
                Padding = new Padding(10),
                BackColor = Color.FromArgb(240, 240, 240) // Можна задати колір фону секції
            };

            // Додаємо заголовок секції
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(50, 50, 50)
            };
            panel.Controls.Add(lbl);

            // Додаємо кнопки безпосередньо в панель
            foreach (var (emoji, label, action) in items)
            {
                var btn = new Button
                {
                    Text = $"{emoji}  {label}",
                    Width = 200, // Фіксуємо ширину для зручності
                    Height = 35,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.White,
                    Cursor = Cursors.Hand
                };

                btn.FlatAppearance.BorderColor = Color.LightGray;
                var localAction = action;
                btn.Click += (s, e) => { try { localAction(); } catch (Exception ex) { MessageBox.Show(ex.Message); } };

                panel.Controls.Add(btn);
            }

            return panel;
        }
    }
}
