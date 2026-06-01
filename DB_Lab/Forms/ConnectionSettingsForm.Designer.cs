using DB_Lab.Database;

namespace DB_Lab.Forms
{
    partial class ConnectionSettingsForm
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
            Text = "Налаштування підключення до БД";
            Size = new Size(420, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 7,
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(panel);

            void AddRow(int row, string label, Control ctrl)
            {
                panel.Controls.Add(new Label { Text = label, Anchor = AnchorStyles.Left | AnchorStyles.Right, AutoSize = true }, 0, row);
                ctrl.Dock = DockStyle.Fill;
                panel.Controls.Add(ctrl, 1, row);
            }

            var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(DbHelper.ConnectionString);

            txtServer = new TextBox { Text = builder.DataSource };
            txtDatabase = new TextBox { Text = builder.InitialCatalog };
            chkIntegrated = new CheckBox { Text = "Windows Auth", Checked = builder.IntegratedSecurity };
            txtUser = new TextBox { Text = builder.UserID, Enabled = !builder.IntegratedSecurity };
            txtPassword = new TextBox { Enabled = !builder.IntegratedSecurity, PasswordChar = '*' };
            txtUser = new TextBox { Enabled = false };
            txtPassword = new TextBox { Enabled = false, PasswordChar = '*' };

            AddRow(0, "Сервер:", txtServer);
            AddRow(1, "База даних:", txtDatabase);
            AddRow(2, "Автентифікація:", chkIntegrated);
            AddRow(3, "Логін:", txtUser);
            AddRow(4, "Пароль:", txtPassword);

            chkIntegrated.CheckedChanged += (s, e) =>
            {
                txtUser.Enabled = !chkIntegrated.Checked;
                txtPassword.Enabled = !chkIntegrated.Checked;
            };

            btnTest = new Button { Text = "Перевірити" };
            btnOK = new Button { Text = "OK", DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Скасувати", DialogResult = DialogResult.Cancel };

            var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnOK, btnTest });
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(btnPanel, 0, 6);

            btnTest.Click += (s, e) =>
            {
                ApplyConnectionString();
                if (DbHelper.TestConnection(out string err))
                    MessageBox.Show("Підключення успішне!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show($"Помилка:\n{err}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            btnOK.Click += (s, e) => ApplyConnectionString();
        }

        #endregion
    }
}