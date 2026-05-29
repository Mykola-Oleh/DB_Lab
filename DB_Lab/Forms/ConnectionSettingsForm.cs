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
    public partial class ConnectionSettingsForm : Form
    {
        private TextBox txtServer = null!;
        private TextBox txtDatabase = null!;
        private CheckBox chkIntegrated = null!;
        private TextBox txtUser = null!;
        private TextBox txtPassword = null!;
        private Button btnTest = null!;
        private Button btnOK = null!;
        private Button btnCancel = null!;

        public ConnectionSettingsForm()
        {
            InitializeComponent();
        }

        

        private void ApplyConnectionString()
        {
            string auth = chkIntegrated.Checked
                ? "Integrated Security=True"
                : $"User Id={txtUser.Text};Password={txtPassword.Text}";

            DbHelper.ConnectionString =
                $"Server={txtServer.Text};Database={txtDatabase.Text};" +
                $"{auth};TrustServerCertificate=True;";
        }
    }
}
