using DB_Lab.Database;

namespace DB_Lab.Forms
{
    public partial class PublicationForm : Form
    {
        private DataGridView gridPub = null!;
        private DataGridView gridCopy = null!;
        private DataGridView gridAuthors = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!, btnBack = null!;
        private Button btnAddCopy = null!, btnDelCopy = null!;
        private Button btnAddAuthor = null!, btnDelAuthor = null!;

        public PublicationForm()
        {
            InitializeComponent();
            LoadPublications();
        }

        private DataGridView MakeGrid() => new DataGridView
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

        private void LoadPublications()
        {
            gridPub.DataSource = DbHelper.ExecuteQuery(
                "SELECT publication_id AS [ID], title AS [Назва], type AS [Тип], annotation AS [Анотація] FROM Publication ORDER BY title");
            LoadSubForms();
        }

        private void LoadSubForms()
        {
            int? pubId = GetSelectedPublicationId();
            if (pubId == null) { gridCopy.DataSource = null; gridAuthors.DataSource = null; return; }

            gridCopy.DataSource = DbHelper.ExecuteQuery(
                "SELECT copy_number AS [№ Примірника], status AS [Стан] FROM Copy WHERE publication_id=@p ORDER BY copy_number",
                ("@p", pubId));

            gridAuthors.DataSource = DbHelper.ExecuteQuery(
                "SELECT a.author_id AS [ID], a.full_name AS [ПІБ автора] " +
                "FROM Author a JOIN AuthorPublication ap ON ap.author_id=a.author_id " +
                "WHERE ap.publication_id=@p ORDER BY a.full_name",
                ("@p", pubId));
        }

        private int? GetSelectedPublicationId()
        {
            if (gridPub.SelectedRows.Count == 0) return null;
            var val = gridPub.SelectedRows[0].Cells["ID"].Value;
            return val == null || val == DBNull.Value ? null : Convert.ToInt32(val);
        }

        private void AddPublication()
        {
            using var dlg = new PublicationEditDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadPublications();
        }

        private void EditPublication()
        {
            var id = GetSelectedPublicationId();
            if (id == null) { MessageBox.Show("Виберіть видання.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var dlg = new PublicationEditDialog(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadPublications();
        }

        private void DeletePublication()
        {
            var id = GetSelectedPublicationId();
            if (id == null) { MessageBox.Show("Виберіть видання.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Видалити це видання та всі його примірники?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Publication WHERE publication_id=@p", ("@p", id));
                LoadPublications();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddCopy()
        {
            var pubId = GetSelectedPublicationId();
            if (pubId == null) { MessageBox.Show("Спочатку виберіть видання у таблиці ліворуч.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var dlg = new CopyEditDialog(pubId.Value, null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadSubForms();
        }

        private void DeleteCopy()
        {
            var pubId = GetSelectedPublicationId();
            if (pubId == null || gridCopy.SelectedRows.Count == 0) return;
            var copyNum = Convert.ToInt32(gridCopy.SelectedRows[0].Cells["№ Примірника"].Value);
            if (MessageBox.Show($"Видалити примірник #{copyNum}?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Copy WHERE publication_id=@p AND copy_number=@c",
                    ("@p", pubId), ("@c", copyNum));
                LoadSubForms();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddAuthorToPublication()
        {
            var pubId = GetSelectedPublicationId();
            if (pubId == null)
            {
                MessageBox.Show("Будь ласка, виберіть видання у таблиці ліворуч перед тим, як додавати автора!",
                    "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var authors = DbHelper.ExecuteQuery(
                "SELECT a.author_id, a.full_name FROM Author a " +
                "WHERE a.author_id NOT IN (SELECT author_id FROM AuthorPublication WHERE publication_id=@p) ORDER BY a.full_name",
                ("@p", pubId));

            if (authors.Rows.Count == 0)
            {
                MessageBox.Show("Усі існуючі в базі автори вже прив'язані до цього видання.", "Повідомлення", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new Form
            {
                Text = "Вибір автора",
                Size = new Size(360, 180),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var cmb = new ComboBox
            {
                DataSource = authors,
                DisplayMember = "full_name",
                ValueMember = "author_id",
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var ok = new Button { Text = "Додати автора", DialogResult = DialogResult.OK, Dock = DockStyle.Bottom, Height = 35 };
            dlg.Controls.AddRange(new Control[] { cmb, ok });
            dlg.AcceptButton = ok;

            if (dlg.ShowDialog() == DialogResult.OK && cmb.SelectedValue != null)
            {
                try
                {
                    int authorId = Convert.ToInt32(cmb.SelectedValue);

                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO AuthorPublication(author_id, publication_id) VALUES(@authorId, @pubId)",
                        ("@authorId", authorId),
                        ("@pubId", pubId.Value)
                    );

                    LoadSubForms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не вдалося зберегти автора в базі даних:\n{ex.Message}", "Помилка бази даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteAuthorFromPublication()
        {
            var pubId = GetSelectedPublicationId();
            if (pubId == null || gridAuthors.SelectedRows.Count == 0) return;
            var authorId = Convert.ToInt32(gridAuthors.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Ви впевнені, що хочете видалити цього автора зі списку творців видання?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM AuthorPublication WHERE author_id=@a AND publication_id=@p",
                    ("@a", authorId), ("@p", pubId));
                LoadSubForms();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    public class PublicationEditDialog : Form
    {
        private int? _id;
        private TextBox txtId = null!, txtTitle = null!, txtAnnotation = null!;
        private ComboBox cmbType = null!;

        public PublicationEditDialog(int? id)
        {
            _id = id;
            Build();
            if (id != null) LoadExisting(id.Value);
        }

        private void Build()
        {
            Text = _id == null ? "Нове видання" : "Редагувати видання";
            Size = new Size(420, 300); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2, RowCount = 5 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            void Row(int r, string lbl, Control c)
            {
                layout.Controls.Add(new Label { Text = lbl, AutoSize = true, Anchor = AnchorStyles.Left }, 0, r);
                c.Dock = DockStyle.Fill; layout.Controls.Add(c, 1, r);
            }

            txtId = new TextBox { Enabled = _id == null };
            txtTitle = new TextBox();
            cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Підручник", "Посібник", "Монографія", "Методичні матеріали", "Інше" });
            txtAnnotation = new TextBox { Multiline = true, Height = 60, ScrollBars = ScrollBars.Vertical };

            Row(0, "ID:", txtId);
            Row(1, "Назва:", txtTitle);
            Row(2, "Тип:", cmbType);
            Row(3, "Анотація:", txtAnnotation);

            var ok = new Button { Text = "Зберегти", DialogResult = DialogResult.OK, Dock = DockStyle.Right };
            ok.Click += Save;
            layout.Controls.Add(ok, 1, 4);
            Controls.Add(layout);
            AcceptButton = ok;
        }

        private void LoadExisting(int id)
        {
            var dt = DbHelper.ExecuteQuery("SELECT * FROM Publication WHERE publication_id=@p", ("@p", id));
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtId.Text = row["publication_id"].ToString();
            txtTitle.Text = row["title"].ToString();
            cmbType.Text = row["type"].ToString();
            txtAnnotation.Text = row["annotation"]?.ToString();
        }

        private void Save(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbType.SelectedIndex < 0 || (_id == null && string.IsNullOrWhiteSpace(txtId.Text)))
            {
                MessageBox.Show("Заповніть усі обов'язкові поля, включаючи унікальний ID.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }
            try
            {
                if (_id == null)
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO Publication(publication_id,title,annotation,type) VALUES(@id,@t,@a,@tp)",
                        ("@id", int.Parse(txtId.Text)), ("@t", txtTitle.Text), ("@a", txtAnnotation.Text), ("@tp", cmbType.Text));
                else
                    DbHelper.ExecuteNonQuery(
                        "UPDATE Publication SET title=@t, annotation=@a, type=@tp WHERE publication_id=@id",
                        ("@t", txtTitle.Text), ("@a", txtAnnotation.Text), ("@tp", cmbType.Text), ("@id", _id));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); DialogResult = DialogResult.None; }
        }
    }

    public class CopyEditDialog : Form
    {
        private int _pubId;
        private int? _copyNum;
        private TextBox txtNum = null!;
        private ComboBox cmbStatus = null!;

        public CopyEditDialog(int pubId, int? copyNum)
        {
            _pubId = pubId; _copyNum = copyNum;
            Text = copyNum == null ? "Новий примірник" : "Редагувати примірник";
            Size = new Size(320, 180); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtNum = new TextBox { Enabled = copyNum == null };
            cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Доступно", "Видано", "Пошкоджено", "Списано" });

            void Row(int r, string lbl, Control c)
            {
                layout.Controls.Add(new Label { Text = lbl, AutoSize = true, Anchor = AnchorStyles.Left }, 0, r);
                c.Dock = DockStyle.Fill; layout.Controls.Add(c, 1, r);
            }
            Row(0, "№ Примірника:", txtNum);
            Row(1, "Стан:", cmbStatus);

            if (copyNum != null)
            {
                txtNum.Text = copyNum.ToString();
                var dt = DbHelper.ExecuteQuery("SELECT status FROM Copy WHERE publication_id=@p AND copy_number=@c",
                    ("@p", pubId), ("@c", copyNum));
                if (dt.Rows.Count > 0) cmbStatus.Text = dt.Rows[0]["status"].ToString();
            }
            else cmbStatus.SelectedIndex = 0;

            var ok = new Button { Text = "Зберегти", DialogResult = DialogResult.OK, Dock = DockStyle.Right };
            ok.Click += Save;
            layout.Controls.Add(ok, 1, 2);
            Controls.Add(layout);
            AcceptButton = ok;
        }

        private void Save(object? s, EventArgs e)
        {
            if (cmbStatus.SelectedIndex < 0 || (string.IsNullOrWhiteSpace(txtNum.Text) && _copyNum == null))
            {
                MessageBox.Show("Виберіть стан та вкажіть номер примірника.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }
            try
            {
                if (_copyNum == null)
                    DbHelper.ExecuteNonQuery("INSERT INTO Copy(publication_id,copy_number,status) VALUES(@p,@c,@s)",
                        ("@p", _pubId), ("@c", int.Parse(txtNum.Text)), ("@s", cmbStatus.Text));
                else
                    DbHelper.ExecuteNonQuery("UPDATE Copy SET status=@s WHERE publication_id=@p AND copy_number=@c",
                        ("@s", cmbStatus.Text), ("@p", _pubId), ("@c", _copyNum));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); DialogResult = DialogResult.None; }
        }
    }
}
