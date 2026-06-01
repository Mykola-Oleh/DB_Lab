using DB_Lab.Database;

namespace DB_Lab.Forms
{
    public partial class AuthorManagementForm : Form
    {
        private DataGridView gridAuthors = null!;
        private ComboBox cmbManager = null!;
        private DataGridView gridSubordinates = null!;
        private Button btnSetManager = null!, btnRemoveManager = null!;
        private Button btnAddSubordinate = null!, btnRemoveSubordinate = null!;
        private Label lblCurrentManager = null!;

        public AuthorManagementForm()
        {
            InitializeComponent();
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            gridAuthors.DataSource = DbHelper.ExecuteQuery(
                "SELECT author_id AS [ID], full_name AS [ПІБ автора] FROM Author ORDER BY full_name");
        }

        private void LoadAuthorDetails()
        {
            int? id = GetSelectedAuthorId();
            if (id == null) return;
            var dt = DbHelper.ExecuteQuery(
                "SELECT a.full_name FROM Author a JOIN AuthorManagement am ON am.manager_id=a.author_id WHERE am.subordinate_id=@id",
                ("@id", id));
            lblCurrentManager.Text = dt.Rows.Count > 0 ? dt.Rows[0]["full_name"].ToString()! : "— (не призначено)";
            lblCurrentManager.ForeColor = dt.Rows.Count > 0 ? Color.FromArgb(30, 80, 140) : Color.Gray;

            var managers = DbHelper.ExecuteQuery(
                @"SELECT author_id, full_name FROM Author 
                  WHERE author_id <> @id 
                    AND author_id NOT IN (SELECT subordinate_id FROM AuthorManagement WHERE manager_id=@id)
                  ORDER BY full_name",
                ("@id", id));
            cmbManager.DataSource = managers;
            cmbManager.DisplayMember = "full_name";
            cmbManager.ValueMember = "author_id";

            gridSubordinates.DataSource = DbHelper.ExecuteQuery(
                "SELECT a.author_id AS [ID], a.full_name AS [ПІБ підлеглого] FROM Author a JOIN AuthorManagement am ON am.subordinate_id=a.author_id WHERE am.manager_id=@id ORDER BY a.full_name",
                ("@id", id));
        }

        private int? GetSelectedAuthorId()
        {
            if (gridAuthors.SelectedRows.Count == 0) return null;
            var v = gridAuthors.SelectedRows[0].Cells["ID"].Value;
            return v == null || v == DBNull.Value ? null : Convert.ToInt32(v);
        }

        private void SetManager(object? s, EventArgs e)
        {
            int? subId = GetSelectedAuthorId();
            if (subId == null) { MessageBox.Show("Виберіть автора зліва.", "Увага"); return; }
            if (cmbManager.SelectedValue == null) { MessageBox.Show("Виберіть керівника зі списку."); return; }
            int mgrId = Convert.ToInt32(cmbManager.SelectedValue);
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM AuthorManagement WHERE subordinate_id=@s", ("@s", subId));
                DbHelper.ExecuteNonQuery("INSERT INTO AuthorManagement(manager_id,subordinate_id) VALUES(@m,@s)",
                    ("@m", mgrId), ("@s", subId));
                LoadAuthorDetails();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void RemoveManager(object? s, EventArgs e)
        {
            int? subId = GetSelectedAuthorId();
            if (subId == null) return;
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM AuthorManagement WHERE subordinate_id=@s", ("@s", subId));
                LoadAuthorDetails();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddSubordinate(object? s, EventArgs e)
        {
            int? mgrId = GetSelectedAuthorId();
            if (mgrId == null) { MessageBox.Show("Виберіть керівника зліва.", "Увага"); return; }

            var available = DbHelper.ExecuteQuery(
                @"SELECT author_id, full_name FROM Author
                  WHERE author_id <> @m
                    AND author_id NOT IN (SELECT subordinate_id FROM AuthorManagement WHERE manager_id=@m)
                    AND author_id NOT IN (SELECT manager_id FROM AuthorManagement WHERE subordinate_id=@m)
                  ORDER BY full_name",
                ("@m", mgrId));
            if (available.Rows.Count == 0) { MessageBox.Show("Немає доступних авторів для додавання."); return; }

            using var dlg = new Form { Text = "Вибір підлеглого", Size = new Size(360, 130), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            var cmb = new ComboBox { DataSource = available, DisplayMember = "full_name", ValueMember = "author_id", Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            var ok = new Button { Text = "Додати", DialogResult = DialogResult.OK, Dock = DockStyle.Bottom, Height = 32 };
            dlg.Controls.AddRange(new Control[] { cmb, ok });
            dlg.AcceptButton = ok;
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                DbHelper.ExecuteNonQuery("INSERT INTO AuthorManagement(manager_id,subordinate_id) VALUES(@m,@s)",
                    ("@m", mgrId), ("@s", Convert.ToInt32(cmb.SelectedValue)));
                LoadAuthorDetails();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void RemoveSubordinate(object? s, EventArgs e)
        {
            int? mgrId = GetSelectedAuthorId();
            if (mgrId == null || gridSubordinates.SelectedRows.Count == 0) return;
            int subId = Convert.ToInt32(gridSubordinates.SelectedRows[0].Cells["ID"].Value);
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM AuthorManagement WHERE manager_id=@m AND subordinate_id=@s",
                    ("@m", mgrId), ("@s", subId));
                LoadAuthorDetails();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}