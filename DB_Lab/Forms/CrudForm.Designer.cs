namespace DB_Lab.Forms
{
    partial class CrudForm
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
        protected virtual void InitializeComponent()
        {
            Text = FormTitle;
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(700, 400);

            // ── Верхня панель з кнопками ──────────────────────────────
            topPanel = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(240, 244, 250) };

            btnAdd = MakeButton("➕ Додати", Color.FromArgb(46, 139, 87));
            btnEdit = MakeButton("✏️ Редагувати", Color.FromArgb(70, 130, 180));
            btnDelete = MakeButton("🗑 Видалити", Color.FromArgb(178, 34, 34));
            btnRefresh = MakeButton("🔄 Оновити", Color.FromArgb(100, 100, 100));
            btnBack = MakeButton("⬅ Меню", Color.FromArgb(80, 80, 110));

            int x = 8;
            foreach (var b in new[] { btnAdd, btnEdit, btnDelete, btnRefresh })
            {
                b.Location = new Point(x, 8);
                topPanel.Controls.Add(b);
                x += b.Width + 6;
            }
            btnBack.Location = new Point(topPanel.Width - btnBack.Width - 8, 8);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            topPanel.Controls.Add(btnBack);

            btnAdd.Click += (s, e) => OnAdd();
            btnEdit.Click += (s, e) => OnEdit();
            btnDelete.Click += (s, e) => OnDelete();
            btnRefresh.Click += (s, e) => LoadData();
            btnBack.Click += (s, e) => this.Close();

            // ── DataGridView ──────────────────────────────────────────
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5f),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 100, 160),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                },
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 246, 255)
                }
            };

            Controls.Add(grid);
            Controls.Add(topPanel);
        }

        #endregion
    }
}