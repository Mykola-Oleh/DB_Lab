namespace DB_Lab.Forms
{
    partial class MainMenuForm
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
            Text = "Кафедральна Бібліотека — Головне Меню";
            Size = new Size(700, 560);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(700, 560);
            BackColor = Color.FromArgb(245, 248, 252);

            // ── Заголовок ──────────────────────────────────────────────
            var lblTitle = new Label
            {
                Text = "📚 Кафедральна Бібліотека",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ── Головна панель із трьома колонками ────────────────────
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 3,
                RowCount = 1,
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));

            mainPanel.Controls.Add(BuildFormsPanel(), 0, 0);
            mainPanel.Controls.Add(BuildQueriesPanel(), 1, 0);
            mainPanel.Controls.Add(BuildReportsPanel(), 2, 0);

            // ── Нижня панель ──────────────────────────────────────────
            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = Color.FromArgb(220, 230, 245) };
            var btnSettings = new Button
            {
                Text = "⚙ Підключення до БД",
                FlatStyle = FlatStyle.Flat,
                Location = new Point(8, 8),
                Size = new Size(180, 26)
            };
            btnSettings.Click += (s, e) => new ConnectionSettingsForm().ShowDialog();
            bottomPanel.Controls.Add(btnSettings);

            Controls.Add(mainPanel);
            Controls.Add(lblTitle);
            Controls.Add(bottomPanel);
        }

        #endregion
    }
}