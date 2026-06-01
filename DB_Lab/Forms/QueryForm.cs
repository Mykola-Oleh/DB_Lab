using DB_Lab.Database;

namespace DB_Lab.Forms
{

    public static class QueryDefs
    {
        public static readonly QueryDefinition Q1_ByType = new(
            "Видання певного типу з авторами",
            "Список видань обраного типу та їх примірників.\nПараметр: тип видання.",
            new[] { new QueryParam("Тип видання", "type", QueryParamType.ComboBox,
                "SELECT DISTINCT type AS type FROM Publication ORDER BY type", "type", "type") },
            @"SELECT p.publication_id AS [ID],
                p.title AS [Назва],
                p.type AS [Тип],
                COUNT(c.copy_number) AS [Кількість примірників]
            FROM Publication p
            LEFT JOIN Copy c
                ON c.publication_id = p.publication_id
            WHERE p.type = @type
            GROUP BY p.publication_id,
                p.title,
                p.type
            ORDER BY p.title");

        public static readonly QueryDefinition Q2_ReadersByDate = new(
            "Читачі, які брали книги після дати",
            "Читачі які брали хоча б одне видання після заданої дати.\nПараметр: дата видачі (від).",
            new[] { new QueryParam("Дата видачі (від)", "issue_date", QueryParamType.Date) },
            @"SELECT DISTINCT
                r.reader_id AS [ID],
                r.full_name AS [Читач],
                r.faculty AS [Факультет]
            FROM Reader r
            WHERE r.reader_id IN
            (           
                SELECT u.reader_id
                FROM Usage u
                WHERE u.issue_date >= @issue_date
            )
            ORDER BY r.full_name");

        public static readonly QueryDefinition Q3_CopiesByTitle = new(
            "Примірники за назвою видання",
            "Пошук видання за фрагментом назви та кількість видач.\nПараметр: ключове слово.",
            new[] { new QueryParam("Ключове слово в назві", "keyword", QueryParamType.Text) },
            @"SELECT p.title AS [Назва],
                COUNT(u.usage_id) AS [Кількість видач]
            FROM Publication p
            LEFT JOIN Usage u
                ON u.publication_id = p.publication_id
            WHERE p.title LIKE '%' + @keyword + '%'
            GROUP BY p.title
            ORDER BY [Кількість видач] DESC");

        public static readonly QueryDefinition Q4_LibrarianLoad = new(
            "Навантаження бібліотекаря за місяць",
            "Кількість видач кожного бібліотекаря у вказаному місяці.\nПараметри: рік і місяць.",
            new[] {
            new QueryParam("Рік", "year", QueryParamType.Number),
            new QueryParam("Місяць (1-12)", "month", QueryParamType.Number) },
            @"SELECT l.passport_number AS [Паспорт],
                l.full_name AS [Бібліотекар],
                COUNT(*) AS [Кількість видач]
            FROM Librarian l
            JOIN Usage u
                ON u.librarian_passport = l.passport_number
            WHERE YEAR(u.issue_date) = @year
                AND MONTH(u.issue_date) = @month
            GROUP BY l.passport_number,
                l.full_name
            ORDER BY COUNT(*) DESC");

        public static readonly QueryDefinition Q5_StudentsByCourse = new(
            "Студенти певного курсу які взяли хоча б одне видання",
            "Список студентів обраного курсу та кількість взятих ними книг.\nПараметр: курс.",
            new[] { new QueryParam("Курс (1-6)", "course", QueryParamType.Number) },
            @"SELECT r.reader_id AS [ID],
                r.full_name AS [ПІБ],
                COUNT(u.usage_id) AS [Кількість видач]
            FROM Reader r
            JOIN Student s
                ON s.reader_id = r.reader_id
            JOIN Usage u
                ON u.reader_id = r.reader_id
            WHERE s.course = @course
            GROUP BY r.reader_id,
                r.full_name
            ORDER BY COUNT(u.usage_id) DESC");

        public static readonly QueryDefinition Q6_AuthorsByReader = new(
            "Автори, чиї книги брав читач",
            "Перелік авторів видань, які видавались вказаному читачу.\nПараметр: ID читача.",
            new[] { new QueryParam("ID читача", "reader_id", QueryParamType.ComboBox,
            "SELECT reader_id, full_name FROM Reader ORDER BY full_name",
            "full_name", "reader_id") },
            @"SELECT DISTINCT a.full_name AS [Автор]
            FROM Author a
            WHERE a.author_id IN
            (
                SELECT ap.author_id
                FROM AuthorPublication ap
                WHERE ap.publication_id IN
                (
                    SELECT u.publication_id
                    FROM Usage u
                    WHERE u.reader_id = @reader_id
                )
            )
            ORDER BY a.full_name");

        public static readonly QueryDefinition QM1_AllTypes = new(
            "Автори, що написали видання всіх типів",
            "Автори, у яких є публікації кожного типу",
            Array.Empty<QueryParam>(),
            @"SELECT a.author_id AS [ID], a.full_name AS [Автор]
          FROM Author a
          WHERE NOT EXISTS (
              SELECT p2.type FROM Publication p2
              EXCEPT
              SELECT p3.type FROM Publication p3
              JOIN AuthorPublication ap2 ON ap2.publication_id=p3.publication_id
              WHERE ap2.author_id=a.author_id)");

        public static readonly QueryDefinition QM2_SameBooks = new(
            "Читачі з точно тим самим набором видань",
            "Читачі, які брали ТОЧНО такі ж видання, що й обраний читач\n(не більше і не менше — повний збіг множини).",
            new[] { new QueryParam("Читач", "reader_id", QueryParamType.ComboBox,
                "SELECT reader_id, full_name FROM Reader ORDER BY full_name",
                "full_name", "reader_id") },
            @"SELECT r.reader_id AS [ID], r.full_name AS [Читач], r.faculty AS [Факультет]
          FROM Reader r
          WHERE r.reader_id <> @reader_id
            AND NOT EXISTS (
                SELECT u1.publication_id FROM Usage u1 WHERE u1.reader_id = @reader_id
                EXCEPT
                SELECT u2.publication_id FROM Usage u2 WHERE u2.reader_id = r.reader_id
            )
            AND NOT EXISTS (
                SELECT u3.publication_id FROM Usage u3 WHERE u3.reader_id = r.reader_id
                EXCEPT
                SELECT u4.publication_id FROM Usage u4 WHERE u4.reader_id = @reader_id
            )");
    }

    public enum QueryParamType { Text, Number, Date, ComboBox }

    public record QueryParam(string Label, string ParamName, QueryParamType ParamType,
        string? ComboSql = null, string? DisplayMember = "full_name", string? ValueMember = null);

    public record QueryDefinition(string Title, string Description,
        QueryParam[] Params, string Sql);

    public partial class QueryForm : Form
    {
        private readonly QueryDefinition _def;
        private readonly List<(QueryParam param, Control input)> _inputs = new();
        private DataGridView _grid = null!;

        public QueryForm(QueryDefinition def, string title)
        {
            _def = def;
            Text = title;
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Build();
        }

        private void Build()
        {
            var lblDesc = new Label
            {
                Text = _def.Description,
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(230, 240, 255),
                Padding = new Padding(8, 6, 8, 6),
                Font = new Font("Segoe UI", 9.5f)
            };

            var paramPanel = new Panel { Dock = DockStyle.Top, Height = _def.Params.Length > 0 ? 48 : 0, BackColor = Color.FromArgb(245, 248, 252), Padding = new Padding(8, 8, 8, 0) };
            int x = 4;
            foreach (var p in _def.Params)
            {
                paramPanel.Controls.Add(new Label { Text = p.Label + ":", Location = new Point(x, 12), AutoSize = true });
                x += 120;
                Control ctrl;
                if (p.ParamType == QueryParamType.Date)
                {
                    ctrl = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Width = 130, Location = new Point(x, 8) };
                }
                else if (p.ParamType == QueryParamType.Number)
                {
                    ctrl = new NumericUpDown { Width = 80, Location = new Point(x, 8), Minimum = 1, Maximum = 9999, Value = DateTime.Today.Year };
                }
                else if (p.ParamType == QueryParamType.ComboBox && p.ComboSql != null)
                {
                    var dt = DbHelper.ExecuteQuery(p.ComboSql);
                    var cmb = new ComboBox { Width = 200, Location = new Point(x, 8), DropDownStyle = ComboBoxStyle.DropDownList, DataSource = dt };
                    if (p.DisplayMember != null) cmb.DisplayMember = p.DisplayMember;
                    if (p.ValueMember != null) cmb.ValueMember = p.ValueMember;
                    ctrl = cmb;
                }
                else
                {
                    ctrl = new TextBox { Width = 160, Location = new Point(x, 10) };
                }
                paramPanel.Controls.Add(ctrl);
                _inputs.Add((p, ctrl));
                x += ctrl.Width + 16;
            }

            var btnRun = new Button
            {
                Text = "▶ Виконати запит",
                Location = new Point(x, 6),
                Width = 160,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRun.Click += RunQuery;
            paramPanel.Controls.Add(btnRun);

            var btnBack = new Button
            {
                Text = "⬅ Меню",
                Dock = DockStyle.Bottom,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 110),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnBack.Click += (s, e) => Close();

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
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
            Controls.Add(paramPanel);
            Controls.Add(lblDesc);
            Controls.Add(btnBack);

            if (_def.Params.Length == 0) RunQuery(null, EventArgs.Empty);
        }

        private void RunQuery(object? s, EventArgs e)
        {
            try
            {
                var sqlParams = new List<(string, object?)>();
                foreach (var (param, ctrl) in _inputs)
                {
                    object? value = ctrl switch
                    {
                        DateTimePicker dtp => dtp.Value.Date,
                        NumericUpDown num => (int)num.Value,
                        ComboBox cmb => cmb.SelectedValue,
                        TextBox txt => (object?)txt.Text,
                        _ => null
                    };

                    if (ctrl is ComboBox && value == null)
                    {
                        MessageBox.Show($"Будь ласка, оберіть значення для параметра '{param.ParamName}'",
                            "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    sqlParams.Add(("@" + param.ParamName, value));
                }
                var dt = DbHelper.ExecuteQuery(_def.Sql, sqlParams.ToArray());
                _grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка виконання запиту:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
