//Years.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class Years : Form
    {
        public Years()
        {
            InitializeComponent();
            InitializeTable();
            year_nud.Maximum = year_nud.Value = DateTime.Today.Year;
            year_nud.Minimum = 1900;
        }
        void InitializeTable()
        {
            years_dgv.DataSource = null;
            var sql = "SELECT * FROM academic_years";
            try
            {
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var da = new NpgsqlDataAdapter(sql, Database.GetInstance().connection))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    years_dgv.Columns.Clear();
                    years_dgv.DataSource = ds.Tables[0];
                    years_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    years_dgv.Columns[0].HeaderText = "Идентификатор";
                    years_dgv.Columns[1].HeaderText = "Учебный год";
                    count_l.Text = years_dgv.RowCount.ToString();
                }
                sql = "SELECT * FROM current_year;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                var tmp = cmd.ExecuteScalar();
                if (tmp != null)
                {
                    year_l.Text = tmp.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        void AddYear(int year, bool isCurrent)
        {
            var sql = "INSERT INTO years(academic, is_current) VALUES (@academic, @is_current);";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@academic", year);
            cmd.Parameters.AddWithValue("@is_current", isCurrent);
            cmd.ExecuteNonQuery();
        }
        void DeleteYear(int id)
        {
            var sql = "DELETE FROM years WHERE id = @id;";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        void UpdateCurrent(int id)
        {
            var sql = "UPDATE years SET is_current = true WHERE id = @id;";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                AddYear((int)year_nud.Value, current_cb.Checked);
                MessageBox.Show("Учебный год добавлен! ",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializeTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (years_dgv.SelectedRows.Count == 0) return;
            var result = MessageBox.Show("Будет удалена вся имеющаяся информация за выбранный год" +
                " (классы года набора и соотвутствующие классам ученики," +
                " а также все достижения и оценки!\nПродолжить удаление?", "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            try
            {
                DeleteYear(Convert.ToInt32(years_dgv.SelectedRows[0].Cells[0].Value));
                MessageBox.Show("Учебный год удален! ",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializeTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (years_dgv.SelectedRows.Count == 0) return;
            string tmp = years_dgv.SelectedRows[0].Cells[1].Value.ToString();
            var result = MessageBox.Show($"Задать {tmp} учебный год текущим?", "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            try
            {
                UpdateCurrent(Convert.ToInt32(years_dgv.SelectedRows[0].Cells[0].Value));
                MessageBox.Show("Текущий учебный год задан! ",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                ClearParams();
                InitializeTable();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        void ClearParams()
        {
            count_l.Text = "0";
            years_dgv.Columns.Clear();
            years_dgv.DataSource = null;
        }
    }
}
