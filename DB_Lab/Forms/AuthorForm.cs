using DB_Lab.Database;

namespace DB_Lab.Forms
{
    public partial class AuthorForm : CrudForm
    {
        public AuthorForm() : base("Author", "Автори") { }
        protected override void LoadData()
        {
            try
            {
                grid.DataSource = DbHelper.ExecuteQuery(
                    "SELECT author_id AS [ID], full_name AS [ПІБ автора] FROM Author ORDER BY full_name");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnAdd()
        {
            using var dlg = new AuthorEditDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnEdit()
        {
            var row = GetSelectedRow();
            if (row == null) return;

            var id = GetCell<int>(row, "ID");
            using var dlg = new AuthorEditDialog(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnDelete()
        {
            var row = GetSelectedRow();
            if (row == null) return;

            var id = GetCell<int>(row, "ID");
            var name = GetCell<string>(row, "ПІБ автора");

            if (MessageBox.Show($"Видалити автора \"{name}\"?\nЗверніть увагу: якщо цей автор прив'язаний до книг, операцію буде заблоковано.",
                "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Author WHERE author_id = @id", ("@id", id));
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося видалити автора. Можливо, він зв'язаний з існуючими виданнями.\nДеталі: {ex.Message}",
                    "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class AuthorEditDialog : Form
    {
        private int? _id;
        private TextBox txtId = null!;
        private TextBox txtFullName = null!;

        public AuthorEditDialog(int? id)
        {
            _id = id;
            BuildComponent();
            if (_id != null) LoadAuthorData(_id.Value);
        }

        private void BuildComponent()
        {
            Text = _id == null ? "Додати автора" : "Редагувати автора";
            Size = new Size(400, 180);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtId = new TextBox { Enabled = _id == null };
            txtFullName = new TextBox();

            layout.Controls.Add(new Label { Text = "ID автора:", Anchor = AnchorStyles.Left }, 0, 0);
            txtId.Dock = DockStyle.Fill;
            layout.Controls.Add(txtId, 1, 0);

            layout.Controls.Add(new Label { Text = "ПІБ автора:", Anchor = AnchorStyles.Left }, 0, 1);
            txtFullName.Dock = DockStyle.Fill;
            layout.Controls.Add(txtFullName, 1, 1);

            var btnSave = new Button { Text = "Зберегти", DialogResult = DialogResult.OK, Height = 30, Width = 100, Dock = DockStyle.Right };
            btnSave.Click += Save;
            layout.Controls.Add(btnSave, 1, 2);

            Controls.Add(layout);
            AcceptButton = btnSave;
        }

        private void LoadAuthorData(int id)
        {
            var dt = DbHelper.ExecuteQuery("SELECT * FROM Author WHERE author_id = @id", ("@id", id));
            if (dt.Rows.Count > 0)
            {
                txtId.Text = dt.Rows[0]["author_id"].ToString();
                txtFullName.Text = dt.Rows[0]["full_name"].ToString();
            }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            if (!int.TryParse(txtId.Text, out int idValue))
            {
                MessageBox.Show("ID автора має бути числовим значенням!", "Помилка тику даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
                return;
            }

            try
            {
                if (_id == null)
                {
                    DbHelper.ExecuteNonQuery("INSERT INTO Author (author_id, full_name) VALUES (@id, @name)",
                        ("@id", idValue), ("@name", txtFullName.Text.Trim()));
                }
                else
                {
                    DbHelper.ExecuteNonQuery("UPDATE Author SET full_name = @name WHERE author_id = @id",
                        ("@name", txtFullName.Text.Trim()), ("@id", _id.Value));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження даних:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
            }
        }
    }
}