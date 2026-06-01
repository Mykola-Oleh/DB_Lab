namespace DB_Lab.Forms
{
    partial class AuthorManagementForm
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
            Text = "Наукове керівництво авторів";
            Size = new Size(820, 520);
            StartPosition = FormStartPosition.CenterScreen;

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(240, 244, 250) };
            var btnBack = new Button
            {
                Text = "⬅ Меню",
                Location = new Point(8, 8),
                Width = 100,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 110),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnBack.Click += (s, e) => Close();
            topPanel.Controls.Add(btnBack);

            var splitPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            splitPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            splitPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));

            // ── Ліва частина: список авторів ──────────────────────────
            var leftPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            var lblAuthors = new Label { Text = "Всі автори:", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

            gridAuthors = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 100, 160),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                },
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(240, 246, 255) }
            };
            gridAuthors.SelectionChanged += (s, e) => LoadAuthorDetails();

            leftPanel.Controls.Add(gridAuthors);
            leftPanel.Controls.Add(lblAuthors);

            // ── Права частина: керівник та підлеглі ───────────────────
            var rightLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(8, 8, 8, 0) };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Панель керівника
            var managerPanel = new GroupBox { Text = "Науковий керівник обраного автора", Dock = DockStyle.Fill };
            var ml = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(6), ColumnCount = 2, RowCount = 3 };
            ml.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            ml.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            lblCurrentManager = new Label { Text = "— (не призначено)", AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Italic), ForeColor = Color.Gray };
            cmbManager = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            btnSetManager = new Button { Text = "Призначити", Width = 110, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(46, 139, 87), ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            btnRemoveManager = new Button { Text = "Зняти", Width = 80, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(178, 34, 34), ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };

            ml.Controls.Add(new Label { Text = "Поточний:", AutoSize = true, Anchor = AnchorStyles.Left });
            ml.Controls.Add(lblCurrentManager);
            ml.Controls.Add(new Label { Text = "Новий:", AutoSize = true, Anchor = AnchorStyles.Left });
            ml.Controls.Add(cmbManager);
            var mbp = new FlowLayoutPanel { Dock = DockStyle.Fill };
            mbp.Controls.AddRange(new Control[] { btnSetManager, btnRemoveManager });
            ml.SetColumnSpan(mbp, 2);
            ml.Controls.Add(mbp);
            managerPanel.Controls.Add(ml);

            // Панель підлеглих
            var subPanel = new GroupBox { Text = "Підлеглі (де обраний є керівником)", Dock = DockStyle.Fill };
            var subLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(6) };
            subLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            subLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

            gridSubordinates = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 100, 160),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                },
                EnableHeadersVisualStyles = false
            };

            btnAddSubordinate = new Button { Text = "➕ Додати підлеглого", Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(46, 139, 87), ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            btnRemoveSubordinate = new Button { Text = "🗑 Видалити", Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(178, 34, 34), ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            var subBtns = new FlowLayoutPanel { Dock = DockStyle.Fill };
            subBtns.Controls.AddRange(new Control[] { btnAddSubordinate, btnRemoveSubordinate });

            subLayout.Controls.Add(gridSubordinates, 0, 0);
            subLayout.Controls.Add(subBtns, 0, 1);
            subPanel.Controls.Add(subLayout);

            rightLayout.Controls.Add(managerPanel, 0, 0);
            rightLayout.Controls.Add(subPanel, 0, 1);

            splitPanel.Controls.Add(leftPanel, 0, 0);
            splitPanel.Controls.Add(rightLayout, 1, 0);

            Controls.Add(splitPanel);
            Controls.Add(topPanel);

            // Події
            btnSetManager.Click += SetManager;
            btnRemoveManager.Click += RemoveManager;
            btnAddSubordinate.Click += AddSubordinate;
            btnRemoveSubordinate.Click += RemoveSubordinate;
        }

        #endregion
    }
}