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
    public partial class ReaderForm : CrudForm
    {
        public ReaderForm() : base("Reader", "Читачі") { }

        protected override void LoadData()
        {
            var dt = DbHelper.ExecuteQuery(@"
            SELECT r.reader_id       AS [ID],
                   r.full_name       AS [ПІБ],
                   r.faculty         AS [Факультет],
                   r.department      AS [Кафедра],
                   CASE WHEN s.reader_id IS NOT NULL THEN 'Студент' ELSE 'Викладач' END AS [Тип],
                   COALESCE(CAST(s.course AS NVARCHAR),'—')        AS [Курс],
                   COALESCE(s.group_name, t.position, '—')         AS [Група / Посада]
            FROM Reader r
            LEFT JOIN Student s ON s.reader_id = r.reader_id
            LEFT JOIN Teacher t ON t.reader_id = r.reader_id
            ORDER BY r.full_name");
            grid.DataSource = dt;
        }

        protected override void OnAdd()
        {
            using var dlg = new ReaderEditDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnEdit()
        {
            var row = GetSelectedRow();
            if (row == null) return;
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            using var dlg = new ReaderEditDialog(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        protected override void OnDelete()
        {
            var row = GetSelectedRow();
            if (row == null) return;
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string name = row.Cells["ПІБ"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Видалити читача «{name}»?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Reader WHERE reader_id=@id", ("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    // ── Діалог редагування Читача ─────────────────────────────────────
    public class ReaderEditDialog : Form
    {
        private int? _id;
        private TextBox txtId = null!, txtName = null!, txtFaculty = null!, txtDept = null!;
        private RadioButton rbStudent = null!, rbTeacher = null!;
        private NumericUpDown numCourse = null!;
        private TextBox txtGroup = null!, txtPosition = null!;
        private Panel studentPanel = null!, teacherPanel = null!;

        public ReaderEditDialog(int? id)
        {
            _id = id;
            Build();
            if (id != null) LoadExisting(id.Value);
        }

        private void Build()
        {
            Text = _id == null ? "Новий читач" : "Редагувати читача";
            Size = new Size(400, 380); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtId = new TextBox { Enabled = _id == null };
            txtName = new TextBox();
            txtFaculty = new TextBox();
            txtDept = new TextBox();
            rbStudent = new RadioButton { Text = "Студент", Checked = true };
            rbTeacher = new RadioButton { Text = "Викладач" };
            numCourse = new NumericUpDown { Minimum = 1, Maximum = 6, Value = 1 };
            txtGroup = new TextBox();
            txtPosition = new TextBox();

            void Row(string lbl, Control c)
            {
                layout.Controls.Add(new Label { Text = lbl, AutoSize = true, Anchor = AnchorStyles.Left });
                c.Dock = DockStyle.Fill; layout.Controls.Add(c);
            }

            Row("ID:", txtId);
            Row("ПІБ:", txtName);
            Row("Факультет:", txtFaculty);
            Row("Кафедра:", txtDept);

            // Перемикач типу
            var typePanel = new FlowLayoutPanel();
            typePanel.Controls.AddRange(new Control[] { rbStudent, rbTeacher });
            Row("Тип:", typePanel);

            // Студентська панель
            studentPanel = new Panel(); studentPanel.Dock = DockStyle.Fill;
            var sl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            sl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            sl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sl.Controls.Add(new Label { Text = "Курс:", AutoSize = true, Anchor = AnchorStyles.Left });
            numCourse.Dock = DockStyle.Fill; sl.Controls.Add(numCourse);
            sl.Controls.Add(new Label { Text = "Група:", AutoSize = true, Anchor = AnchorStyles.Left });
            txtGroup.Dock = DockStyle.Fill; sl.Controls.Add(txtGroup);
            studentPanel.Controls.Add(sl);
            layout.SetColumnSpan(studentPanel, 2);
            layout.Controls.Add(studentPanel);

            // Викладацька панель
            teacherPanel = new Panel { Visible = false }; teacherPanel.Dock = DockStyle.Fill;
            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tl.Controls.Add(new Label { Text = "Посада:", AutoSize = true, Anchor = AnchorStyles.Left });
            txtPosition.Dock = DockStyle.Fill; tl.Controls.Add(txtPosition);
            teacherPanel.Controls.Add(tl);
            layout.SetColumnSpan(teacherPanel, 2);
            layout.Controls.Add(teacherPanel);

            rbStudent.CheckedChanged += (s, e) => { studentPanel.Visible = rbStudent.Checked; teacherPanel.Visible = !rbStudent.Checked; };
            rbTeacher.CheckedChanged += (s, e) => { studentPanel.Visible = !rbTeacher.Checked; teacherPanel.Visible = rbTeacher.Checked; };

            var ok = new Button { Text = "Зберегти", DialogResult = DialogResult.OK };
            ok.Click += Save;
            layout.SetColumnSpan(ok, 2);
            layout.Controls.Add(ok);

            Controls.Add(layout);
            AcceptButton = ok;
        }

        private void LoadExisting(int id)
        {
            var dt = DbHelper.ExecuteQuery(@"
            SELECT r.*, s.course, s.group_name, t.position
            FROM Reader r
            LEFT JOIN Student s ON s.reader_id=r.reader_id
            LEFT JOIN Teacher t ON t.reader_id=r.reader_id
            WHERE r.reader_id=@id", ("@id", id));
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtId.Text = row["reader_id"].ToString();
            txtName.Text = row["full_name"].ToString();
            txtFaculty.Text = row["faculty"]?.ToString() ?? "";
            txtDept.Text = row["department"]?.ToString() ?? "";

            if (row["course"] != DBNull.Value)
            {
                rbStudent.Checked = true;
                numCourse.Value = Convert.ToInt32(row["course"]);
                txtGroup.Text = row["group_name"]?.ToString() ?? "";
            }
            else
            {
                rbTeacher.Checked = true;
                txtPosition.Text = row["position"]?.ToString() ?? "";
            }
        }

        private void Save(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введіть ПІБ."); DialogResult = DialogResult.None; return; }
            try
            {
                int id = _id ?? int.Parse(txtId.Text);
                if (_id == null)
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO Reader(reader_id,full_name,faculty,department) VALUES(@id,@n,@f,@d)",
                        ("@id", id), ("@n", txtName.Text), ("@f", txtFaculty.Text), ("@d", txtDept.Text));
                else
                    DbHelper.ExecuteNonQuery(
                        "UPDATE Reader SET full_name=@n,faculty=@f,department=@d WHERE reader_id=@id",
                        ("@n", txtName.Text), ("@f", txtFaculty.Text), ("@d", txtDept.Text), ("@id", id));

                // Підтип
                if (rbStudent.Checked)
                {
                    DbHelper.ExecuteNonQuery("DELETE FROM Teacher WHERE reader_id=@id", ("@id", id));
                    var exists = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Student WHERE reader_id=@id", ("@id", id));
                    if (Convert.ToInt32(exists) == 0)
                        DbHelper.ExecuteNonQuery("INSERT INTO Student(reader_id,course,group_name) VALUES(@id,@c,@g)",
                            ("@id", id), ("@c", (int)numCourse.Value), ("@g", txtGroup.Text));
                    else
                        DbHelper.ExecuteNonQuery("UPDATE Student SET course=@c,group_name=@g WHERE reader_id=@id",
                            ("@c", (int)numCourse.Value), ("@g", txtGroup.Text), ("@id", id));
                }
                else
                {
                    DbHelper.ExecuteNonQuery("DELETE FROM Student WHERE reader_id=@id", ("@id", id));
                    var exists = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Teacher WHERE reader_id=@id", ("@id", id));
                    if (Convert.ToInt32(exists) == 0)
                        DbHelper.ExecuteNonQuery("INSERT INTO Teacher(reader_id,position) VALUES(@id,@p)",
                            ("@id", id), ("@p", txtPosition.Text));
                    else
                        DbHelper.ExecuteNonQuery("UPDATE Teacher SET position=@p WHERE reader_id=@id",
                            ("@p", txtPosition.Text), ("@id", id));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); DialogResult = DialogResult.None; }
        }
    }
}
