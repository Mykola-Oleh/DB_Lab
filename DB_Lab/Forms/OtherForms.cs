using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DB_Lab.Database;

namespace DB_Lab.Forms
{
    public class LibrarianForm : CrudForm
    {
        public LibrarianForm() : base("Librarian", "Бібліотекарі") { }

        protected override void LoadData()
        {
            grid.DataSource = DbHelper.ExecuteQuery(
                "SELECT passport_number AS [Паспорт], full_name AS [ПІБ] FROM Librarian ORDER BY full_name");
        }

        protected override void OnAdd()
        {
            using var dlg = new LibrarianEditDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnEdit()
        {
            var row = GetSelectedRow();
            if (row == null) return;
            using var dlg = new LibrarianEditDialog(row.Cells["Паспорт"].Value?.ToString());
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnDelete()
        {
            var row = GetSelectedRow();
            if (row == null) return;
            string passport = row.Cells["Паспорт"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Видалити бібліотекаря {row.Cells["ПІБ"].Value}?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Librarian WHERE passport_number=@p", ("@p", passport)); LoadData(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    public class LibrarianEditDialog : Form
    {
        private string? _passport;
        private TextBox txtPassport = null!, txtName = null!;

        public LibrarianEditDialog(string? passport)
        {
            _passport = passport;
            Text = passport == null ? "Новий бібліотекар" : "Редагувати бібліотекаря";
            Size = new Size(360, 180); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;

            var l = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            l.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            l.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtPassport = new TextBox { Enabled = passport == null };
            txtName = new TextBox();

            void Row(string lbl, Control c)
            {
                l.Controls.Add(new Label { Text = lbl, AutoSize = true, Anchor = AnchorStyles.Left });
                c.Dock = DockStyle.Fill; l.Controls.Add(c);
            }
            Row("Паспорт:", txtPassport);
            Row("ПІБ:", txtName);

            if (passport != null)
            {
                var dt = DbHelper.ExecuteQuery("SELECT * FROM Librarian WHERE passport_number=@p", ("@p", passport));
                if (dt.Rows.Count > 0) { txtPassport.Text = dt.Rows[0]["passport_number"].ToString(); txtName.Text = dt.Rows[0]["full_name"].ToString(); }
            }

            var ok = new Button { Text = "Зберегти", DialogResult = DialogResult.OK };
            ok.Click += (s, e) => {
                try
                {
                    if (_passport == null)
                        DbHelper.ExecuteNonQuery("INSERT INTO Librarian(passport_number,full_name) VALUES(@p,@n)", ("@p", txtPassport.Text), ("@n", txtName.Text));
                    else
                        DbHelper.ExecuteNonQuery("UPDATE Librarian SET full_name=@n WHERE passport_number=@p", ("@n", txtName.Text), ("@p", _passport));
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); DialogResult = DialogResult.None; }
            };
            l.SetColumnSpan(ok, 2); l.Controls.Add(ok);
            Controls.Add(l); AcceptButton = ok;
        }
    }

    // ── Форма Облікових записів ───────────────────────────────────────
    public class AccountForm : CrudForm
    {
        public AccountForm() : base("Account", "Облікові записи") { }

        protected override void LoadData()
        {
            grid.DataSource = DbHelper.ExecuteQuery(@"
            SELECT a.account_id AS [ID], a.login AS [Логін],
                   l.full_name AS [Бібліотекар], l.passport_number AS [Паспорт]
            FROM Account a JOIN Librarian l ON l.passport_number=a.librarian_passport
            ORDER BY a.login");
        }

        protected override void OnAdd()
        {
            using var dlg = new AccountEditDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnEdit()
        {
            var row = GetSelectedRow(); if (row == null) return;
            using var dlg = new AccountEditDialog(Convert.ToInt32(row.Cells["ID"].Value));
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnDelete()
        {
            var row = GetSelectedRow(); if (row == null) return;
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            if (MessageBox.Show($"Видалити обліковий запис #{id}?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Account WHERE account_id=@id", ("@id", id)); LoadData(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    public class AccountEditDialog : Form
    {
        private int? _id;
        private TextBox txtId = null!, txtLogin = null!, txtPassword = null!;
        private ComboBox cmbLibrarian = null!;

        public AccountEditDialog(int? id)
        {
            _id = id;
            Text = id == null ? "Новий обліковий запис" : "Редагувати запис";
            Size = new Size(380, 220); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;

            var l = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            l.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            l.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtId = new TextBox { Enabled = id == null };
            txtLogin = new TextBox();
            txtPassword = new TextBox { PasswordChar = '*' };

            // Бібліотекар — вибір зі списку (FK!)
            cmbLibrarian = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            // Показуємо тільки тих бібліотекарів, у кого ще немає облікового запису
            string libSql = id == null
                ? "SELECT passport_number, full_name FROM Librarian WHERE passport_number NOT IN (SELECT librarian_passport FROM Account) ORDER BY full_name"
                : "SELECT passport_number, full_name FROM Librarian ORDER BY full_name";
            var libs = DbHelper.ExecuteQuery(libSql);
            cmbLibrarian.DataSource = libs; cmbLibrarian.DisplayMember = "full_name"; cmbLibrarian.ValueMember = "passport_number";

            void Row(string lbl, Control c)
            {
                l.Controls.Add(new Label { Text = lbl, AutoSize = true, Anchor = AnchorStyles.Left });
                c.Dock = DockStyle.Fill; l.Controls.Add(c);
            }
            Row("ID:", txtId);
            Row("Логін:", txtLogin);
            Row("Пароль:", txtPassword);
            Row("Бібліотекар:", cmbLibrarian);

            if (id != null)
            {
                var dt = DbHelper.ExecuteQuery("SELECT * FROM Account WHERE account_id=@id", ("@id", id));
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtId.Text = row["account_id"].ToString();
                    txtLogin.Text = row["login"].ToString();
                    txtPassword.Text = row["password_hash"].ToString();
                    foreach (System.Data.DataRowView item in (System.Data.DataView)cmbLibrarian.DataSource!)
                        if (item["passport_number"].ToString() == row["librarian_passport"].ToString()) { cmbLibrarian.SelectedItem = item; break; }
                }
            }

            var ok = new Button { Text = "Зберегти", DialogResult = DialogResult.OK };
            ok.Click += (s, e) => {
                try
                {
                    string pass = cmbLibrarian.SelectedValue?.ToString() ?? "";
                    if (_id == null)
                        DbHelper.ExecuteNonQuery("INSERT INTO Account(account_id,login,password_hash,librarian_passport) VALUES(@id,@l,@pw,@lib)",
                            ("@id", int.Parse(txtId.Text)), ("@l", txtLogin.Text), ("@pw", txtPassword.Text), ("@lib", pass));
                    else
                        DbHelper.ExecuteNonQuery("UPDATE Account SET login=@l,password_hash=@pw,librarian_passport=@lib WHERE account_id=@id",
                            ("@l", txtLogin.Text), ("@pw", txtPassword.Text), ("@lib", pass), ("@id", _id));
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); DialogResult = DialogResult.None; }
            };
            l.SetColumnSpan(ok, 2); l.Controls.Add(ok);
            Controls.Add(l); AcceptButton = ok;
        }
    }

    // ── Форма Примірників (самостійна) ───────────────────────────────
    public class CopyForm : CrudForm
    {
        public CopyForm() : base("Copy", "Примірники") { }

        protected override void LoadData()
        {
            grid.DataSource = DbHelper.ExecuteQuery(@"
            SELECT c.publication_id AS [ID Видання], p.title AS [Видання],
                   c.copy_number AS [№ Примірника], c.status AS [Стан]
            FROM Copy c JOIN Publication p ON p.publication_id=c.publication_id
            ORDER BY p.title, c.copy_number");
        }

        protected override void OnAdd()
        {
            // Вибрати видання зі списку
            var pubs = DbHelper.ExecuteQuery("SELECT publication_id, title FROM Publication ORDER BY title");
            if (pubs.Rows.Count == 0) { MessageBox.Show("Спочатку додайте видання."); return; }
            using var f = new Form { Text = "Вибір видання", Size = new Size(400, 160), StartPosition = FormStartPosition.CenterParent };
            var cmb = new ComboBox
            {
                DataSource = pubs,
                DisplayMember = "title",
                ValueMember = "publication_id",
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var ok = new Button { Text = "Далі", DialogResult = DialogResult.OK, Dock = DockStyle.Bottom };
            f.Controls.AddRange(new Control[] { cmb, ok }); f.AcceptButton = ok;
            if (f.ShowDialog() != DialogResult.OK) return;
            int pubId = Convert.ToInt32(cmb.SelectedValue);
            using var dlg = new CopyEditDialog(pubId, null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnDelete()
        {
            var row = GetSelectedRow(); if (row == null) return;
            int pubId = Convert.ToInt32(row.Cells["ID Видання"].Value);
            int copyNum = Convert.ToInt32(row.Cells["№ Примірника"].Value);
            if (MessageBox.Show($"Видалити примірник #{copyNum}?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Copy WHERE publication_id=@p AND copy_number=@c", ("@p", pubId), ("@c", copyNum)); LoadData(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
