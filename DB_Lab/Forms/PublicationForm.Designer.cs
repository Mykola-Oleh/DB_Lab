namespace DB_Lab.Forms
{
    partial class PublicationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Text = "Видання";
            Size = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;

            // ── Кнопки ───────────────────────────────────────────────
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(240, 244, 250) };

            Button Btn(string t, Color c) => new Button
            {
                Text = t,
                Width = 120,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = c,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAdd = Btn("➕ Додати", Color.FromArgb(46, 139, 87));
            btnEdit = Btn("✏ Редагувати", Color.FromArgb(70, 130, 180));
            btnDelete = Btn("🗑 Видалити", Color.FromArgb(178, 34, 34));
            btnBack = Btn("⬅ Меню", Color.FromArgb(80, 80, 110));

            int x = 8;
            foreach (var b in new[] { btnAdd, btnEdit, btnDelete })
            { b.Location = new Point(x, 8); topPanel.Controls.Add(b); x += 126; }

            btnBack.Location = new Point(10, 8);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            var btnRefresh = Btn("🔄 Оновити", Color.FromArgb(100, 100, 100));
            btnRefresh.Location = new Point(x, 8); topPanel.Controls.Add(btnRefresh);
            btnBack.Location = new Point(topPanel.Width - 128, 8);
            topPanel.Controls.Add(btnBack);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // ── Ліва частина: список видань ──────────────────────────
            gridPub = MakeGrid();

            // ── Права частина: дві вкладені підформи ────────────────
            var rightPanel = new Panel { Dock = DockStyle.Right, Width = 400 };

            var lblCopy = new Label
            {
                Text = "Примірники обраного видання:",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140)
            };
            gridCopy = MakeGrid(); gridCopy.Height = 180;

            btnAddCopy = Btn("➕", Color.FromArgb(46, 139, 87)); btnAddCopy.Width = 60;
            btnDelCopy = Btn("🗑", Color.FromArgb(178, 34, 34)); btnDelCopy.Width = 60;
            var copyBtnPanel = new FlowLayoutPanel { Height = 36, Dock = DockStyle.None };
            copyBtnPanel.Controls.AddRange(new Control[] { btnAddCopy, btnDelCopy });

            var lblAuth = new Label
            {
                Text = "Автори обраного видання:",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140)
            };
            gridAuthors = MakeGrid(); gridAuthors.Dock = DockStyle.Fill;

            btnAddAuthor = Btn("➕ Автора", Color.FromArgb(46, 139, 87)); btnAddAuthor.Width = 90;
            btnDelAuthor = Btn("🗑 Автора", Color.FromArgb(178, 34, 34)); btnDelAuthor.Width = 90;
            var authBtnPanel = new FlowLayoutPanel { Height = 36, Dock = DockStyle.None };
            authBtnPanel.Controls.AddRange(new Control[] { btnAddAuthor, btnDelAuthor });

            // Layout right panel
            var rightLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 6, ColumnCount = 1 };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            rightLayout.Controls.Add(lblCopy, 0, 0);
            rightLayout.Controls.Add(gridCopy, 0, 1);
            rightLayout.Controls.Add(copyBtnPanel, 0, 2);
            rightLayout.Controls.Add(lblAuth, 0, 3);
            rightLayout.Controls.Add(gridAuthors, 0, 4);
            rightLayout.Controls.Add(authBtnPanel, 0, 5);
            rightPanel.Controls.Add(rightLayout);

            Controls.Add(gridPub);
            Controls.Add(rightPanel);
            Controls.Add(topPanel);

            // ── Події ─────────────────────────────────────────────────
            btnAdd.Click += (s, e) => AddPublication();
            btnEdit.Click += (s, e) => EditPublication();
            btnDelete.Click += (s, e) => DeletePublication();
            btnRefresh.Click += (s, e) => LoadPublications();
            btnBack.Click += (s, e) => Close();

            gridPub.SelectionChanged += (s, e) => LoadSubForms();

            btnAddCopy.Click += (s, e) => AddCopy();
            btnDelCopy.Click += (s, e) => DeleteCopy();
            btnAddAuthor.Click += (s, e) => AddAuthorToPublication();
            btnDelAuthor.Click += (s, e) => DeleteAuthorFromPublication();
        }

        #endregion
    }
}