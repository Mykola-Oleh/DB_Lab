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
    public partial class CrudForm : Form
    {
        protected DataGridView grid = null!;
        protected Panel topPanel = null!;
        protected Panel bottomPanel = null!;
        protected string TableName;
        protected string FormTitle;

        // Кнопки
        protected Button btnAdd = null!;
        protected Button btnEdit = null!;
        protected Button btnDelete = null!;
        protected Button btnRefresh = null!;
        protected Button btnBack = null!;

        public CrudForm(string tableName, string formTitle)
        {
            TableName = tableName;
            FormTitle = formTitle;
            InitializeComponent();
            LoadData();
        }

        

        // ── Завантаження даних ────────────────────────────────────────
        protected virtual void LoadData()
        {
            try
            {
                var dt = DbHelper.ExecuteQuery($"SELECT * FROM {TableName}");
                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Перевизначайте у підкласах ────────────────────────────────
        protected virtual void OnAdd() { }
        protected virtual void OnEdit() { }
        protected virtual void OnDelete() { }

        // ── Допоміжні ─────────────────────────────────────────────────
        protected Button MakeButton(string text, Color backColor, int width = 120)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        protected DataGridViewRow? GetSelectedRow()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Виберіть рядок.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return grid.SelectedRows[0];
        }

        protected T? GetCell<T>(DataGridViewRow row, string column)
        {
            var val = row.Cells[column]?.Value;
            if (val == null || val == DBNull.Value) return default;
            return (T)Convert.ChangeType(val, typeof(T));
        }
    }
}
