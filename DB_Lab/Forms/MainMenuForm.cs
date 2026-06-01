namespace DB_Lab.Forms
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private FlowLayoutPanel BuildFormsPanel()
        {
            var items = new (string emoji, string label, Action action)[]
            {
        ("👤", "Автори",         () => new AuthorForm().ShowDialog()),
        ("📖", "Видання",       () => new PublicationForm().ShowDialog()),
        ("📋", "Примірники",    () => new CopyForm().ShowDialog()),
        ("🙋", "Читачі",        () => new ReaderForm().ShowDialog()),
        ("🔗", "Керівництво",     () => new AuthorManagementForm().ShowDialog()),
        ("👩‍💼","Бібліотекарі",  () => new LibrarianForm().ShowDialog()),
        ("🔑", "Облікові записи",() => new AccountForm().ShowDialog()),
        ("🔄", "Користування",  () => new UsageForm().ShowDialog()),
            };
            return BuildSection("📂 Форми введення", Color.FromArgb(200, 230, 210), items);
        }

        private FlowLayoutPanel BuildQueriesPanel()
        {
            var items = new (string emoji, string label, Action action)[]
            {
            ("🔍","Видання за типом",          () => new QueryForm(QueryDefs.Q1_ByType, "Видання за типом").Show()),
            ("📅","Читачі за датою видачі",    () => new QueryForm(QueryDefs.Q2_ReadersByDate, "Читачі за датою видачі").Show()),
            ("🔎","Видання за назвою",       () => new QueryForm(QueryDefs.Q3_CopiesByTitle, "Видання за назвою").Show()),
            ("📊","Видачі бібліотекаря",        () => new QueryForm(QueryDefs.Q4_LibrarianLoad, "Видачі бібліотекаря").Show()),
            ("🎓","Студенти за курсом",         () => new QueryForm(QueryDefs.Q5_StudentsByCourse, "Студенти за курсом").Show()),
            ("✍️","Автори читача",              () => new QueryForm(QueryDefs.Q6_AuthorsByReader, "Автори читача").Show()),
            ("📚","Автори всіх типів видань",   () => new QueryForm(QueryDefs.QM1_AllTypes, "Автори всіх типів видань").Show()),
            ("🔁","Читачі з тим самим набором",  () => new QueryForm(QueryDefs.QM2_SameBooks,      "Читачі з тим самим набором").Show()),
            };
            return BuildSection("🔍 Запити", Color.FromArgb(210, 225, 240), items);
        }

        private FlowLayoutPanel BuildSection(string title, Color bg, (string emoji, string label, Action action)[] items)
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(50, 50, 50)
            };
            panel.Controls.Add(lbl);

            foreach (var (emoji, label, action) in items)
            {
                var btn = new Button
                {
                    Text = $"{emoji}  {label}",
                    Width = 200,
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
