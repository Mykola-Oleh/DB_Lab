using DB_Lab.Database;
using DB_Lab.Forms;

namespace DB_Lab
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!DbHelper.TestConnection(out string err))
            {
                var result = MessageBox.Show(
                    $"Не вдалося підключитися до бази даних:\n{err}\n\n" +
                    "Хочете змінити рядок підключення?",
                    "Помилка підключення", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    using var connForm = new ConnectionSettingsForm();
                    if (connForm.ShowDialog() != DialogResult.OK)
                        return;
                }
                else return;
            }

            Application.Run(new MainMenuForm());
        }
    }
}