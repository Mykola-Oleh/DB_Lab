using DB_Lab.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DB_Lab.Forms
{
    public partial class UsageForm : CrudForm
    {
        public UsageForm() : base("Usage", "Користування виданнями") { }

        protected override void LoadData()
        {
            var dt = DbHelper.ExecuteQuery(@"
            SELECT u.usage_id           AS [ID],
                   p.title              AS [Видання],
                   u.copy_number        AS [№ Прим.],
                   r.full_name          AS [Читач],
                   l.full_name          AS [Бібліотекар],
                   u.issue_date         AS [Дата видачі],
                   u.return_date        AS [Дата повернення],
                   u.status             AS [Статус]
            FROM Usage u
            JOIN Publication p ON p.publication_id = u.publication_id
            JOIN Reader r      ON r.reader_id       = u.reader_id
            JOIN Librarian l   ON l.passport_number = u.librarian_passport
            ORDER BY u.issue_date DESC");
            grid.DataSource = dt;
        }

        protected override void OnAdd()
        {
            using var dlg = new UsageEditDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnEdit()
        {
            var row = GetSelectedRow();
            if (row == null) return;
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            using var dlg = new UsageEditDialog(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnDelete()
        {
            var row = GetSelectedRow();
            if (row == null) return;
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            if (MessageBox.Show($"Видалити запис #{id}?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Usage WHERE usage_id=@id", ("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    // ── Діалог редагування Користування ──────────────────────────────
    public class UsageEditDialog : Form
    {
        private int? _id;
        private TextBox txtId = null!;
        private ComboBox cmbCopy = null!, cmbReader = null!, cmbLibrarian = null!, cmbStatus = null!;
        private DateTimePicker dtpIssue = null!, dtpReturn = null!;
        private CheckBox chkReturned = null!;

        public UsageEditDialog(int? id)
        {
            _id = id;
            Build();
            if (id != null) LoadExisting(id.Value);
        }

        private void Build()
        {
            Text = _id == null ? "Нова видача" : "Редагувати запис";
            Size = new Size(480, 360); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            void Row(string lbl, Control c)
            {
                layout.Controls.Add(new Label { Text = lbl, AutoSize = true, Anchor = AnchorStyles.Left });
                c.Dock = DockStyle.Fill; layout.Controls.Add(c);
            }

            txtId = new TextBox { Enabled = _id == null };

            // Примірник — ComboBox з назвою видання + номером
            cmbCopy = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 400 };
            var copies = DbHelper.ExecuteQuery(
                "SELECT CAST(c.publication_id AS VARCHAR) + '_' + CAST(c.copy_number AS VARCHAR) AS id_key, " +
                "p.title + ' [' + CAST(c.copy_number AS VARCHAR) + '] (' + c.status + ')' AS display " +
                "FROM Copy c JOIN Publication p ON p.publication_id=c.publication_id ORDER BY p.title");
            cmbCopy.DataSource = copies;
            cmbCopy.DisplayMember = "display";
            cmbCopy.ValueMember = "id_key";

            // Читач
            cmbReader = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var readers = DbHelper.ExecuteQuery("SELECT reader_id, full_name FROM Reader ORDER BY full_name");
            cmbReader.DataSource = readers; cmbReader.DisplayMember = "full_name"; cmbReader.ValueMember = "reader_id";

            // Бібліотекар
            cmbLibrarian = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var libs = DbHelper.ExecuteQuery("SELECT passport_number, full_name FROM Librarian ORDER BY full_name");
            cmbLibrarian.DataSource = libs; cmbLibrarian.DisplayMember = "full_name"; cmbLibrarian.ValueMember = "passport_number";

            dtpIssue = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            dtpReturn = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Enabled = false };
            chkReturned = new CheckBox { Text = "Встановити дату повернення" };
            chkReturned.CheckedChanged += (s, e) => dtpReturn.Enabled = chkReturned.Checked;

            cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Видана", "Повернена", "Прострочена" });
            cmbStatus.SelectedIndex = 0;

            Row("ID:", txtId);
            Row("Примірник:", cmbCopy);
            Row("Читач:", cmbReader);
            Row("Бібліотекар:", cmbLibrarian);
            Row("Дата видачі:", dtpIssue);
            Row("Повернення:", chkReturned);
            Row("Дата повернення:", dtpReturn);
            Row("Статус:", cmbStatus);

            var ok = new Button { Text = "Зберегти", DialogResult = DialogResult.OK };
            ok.Click += Save;
            layout.SetColumnSpan(ok, 2);
            layout.Controls.Add(ok);

            Controls.Add(layout);
            AcceptButton = ok;
        }

        private void LoadExisting(int id)
        {
            var dt = DbHelper.ExecuteQuery("SELECT * FROM Usage WHERE usage_id=@id", ("@id", id));
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtId.Text = row["usage_id"].ToString();

            string key = $"{row["publication_id"]}_{row["copy_number"]}";
            foreach (DataRowView item in (DataView)cmbCopy.DataSource!)
                if (item["id_key"]?.ToString() == key) { cmbCopy.SelectedItem = item; break; }

            foreach (DataRowView item in (DataView)cmbReader.DataSource!)
                if (item["reader_id"]?.ToString() == row["reader_id"].ToString()) { cmbReader.SelectedItem = item; break; }

            foreach (DataRowView item in (DataView)cmbLibrarian.DataSource!)
                if (item["passport_number"]?.ToString() == row["librarian_passport"].ToString()) { cmbLibrarian.SelectedItem = item; break; }

            dtpIssue.Value = Convert.ToDateTime(row["issue_date"]);
            if (row["return_date"] != DBNull.Value)
            {
                chkReturned.Checked = true;
                dtpReturn.Value = Convert.ToDateTime(row["return_date"]);
            }
            cmbStatus.Text = row["status"].ToString();
        }

        private void Save(object? s, EventArgs e)
        {
            try
            {
                if (cmbCopy.SelectedValue == null) { MessageBox.Show("Виберіть примірник."); DialogResult = DialogResult.None; return; }

                string[] parts = cmbCopy.SelectedValue!.ToString()!.Split('_');
                int pubId = int.Parse(parts[0]);
                int copyNum = int.Parse(parts[1]);
                int readerId = Convert.ToInt32(cmbReader.SelectedValue);
                string libPassport = cmbLibrarian.SelectedValue!.ToString()!;
                DateTime? returnDate = chkReturned.Checked ? dtpReturn.Value : (DateTime?)null;

                if (_id == null)
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO Usage(usage_id,publication_id,copy_number,reader_id,librarian_passport,issue_date,return_date,status) " +
                        "VALUES(@uid,@pub,@copy,@rdr,@lib,@iss,@ret,@st)",
                        ("@uid", int.Parse(txtId.Text)), ("@pub", pubId), ("@copy", copyNum),
                        ("@rdr", readerId), ("@lib", libPassport),
                        ("@iss", dtpIssue.Value.Date), ("@ret", (object?)returnDate ?? DBNull.Value), ("@st", cmbStatus.Text));
                else
                    DbHelper.ExecuteNonQuery(
                        "UPDATE Usage SET publication_id=@pub,copy_number=@copy,reader_id=@rdr,librarian_passport=@lib," +
                        "issue_date=@iss,return_date=@ret,status=@st WHERE usage_id=@uid",
                        ("@pub", pubId), ("@copy", copyNum), ("@rdr", readerId), ("@lib", libPassport),
                        ("@iss", dtpIssue.Value.Date), ("@ret", (object?)returnDate ?? DBNull.Value),
                        ("@st", cmbStatus.Text), ("@uid", _id));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); DialogResult = DialogResult.None; }
        }
    }
}
