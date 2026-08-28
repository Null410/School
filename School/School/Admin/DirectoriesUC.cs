//DirectoriesUC.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class DirectoriesUC : InitUserControl
    {
        string[] directories = { "subjects", "classrooms", "contests", "stages", "lessons", "days" };
        public DirectoriesUC()
        {
            InitializeComponent();
        }
        public override void Initialize()
        {
            loadDirectories();
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadDirectories();
        }
        private void loadDirectories()
        {
            int idx = tabControl1.SelectedIndex;
            string sql = $"SELECT * FROM {directories[idx]}_";

            try
            {
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var da = new NpgsqlDataAdapter(sql, Database.GetInstance().connection))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    directory_dgv.Columns.Clear();
                    directory_dgv.DataSource = ds.Tables[0];
                    directory_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    count_l.Text = directory_dgv.RowCount.ToString();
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
        int GetRecordsCount(int id, string[] tablesFK, string columnFK)
        {
            int count = 0;
            try
            {
                for (int i = 0; i < tablesFK.Length; ++i)
                {
                    var sql = $"SELECT COUNT(*) FROM {tablesFK[i]} WHERE {columnFK} = {id}";
                    var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                    count += Convert.ToInt32(cmd.ExecuteScalar());

                }
                return count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return count;
            }
        }
        void deleteRecord(string table, int id, string tableFK,
            string tableName, string columnFK, int count = -1, string addition = "")
        {
            try
            {
                string sql;
                NpgsqlCommand cmd;
                if (count == -1)
                {
                    sql = $"SELECT COUNT(*) FROM {tableFK} WHERE {columnFK} = {id}";
                    cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                    tableName = $"ы \"{tableName}\"";
                }
                if (count != 0)
                {
                    var answer = MessageBox.Show($"Из таблиц{tableName} будет удалено" +
                        $" следующее число записей: {count}{addition}.\n" +
                        $" Продолжить удаление?", "Внимание",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);
                    if (answer != DialogResult.Yes) return;
                }

                sql = $"DELETE FROM {table} WHERE id = {id}";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            loadDirectories();
            MessageBox.Show("Выбранная запись удалена!",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
        private void insertRecord(string table, string colums, string values)
        {
            try
            {
                var sql = $"INSERT INTO {table} ({colums}) VALUES ({values});";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            loadDirectories();
            MessageBox.Show("Запись добавлена!",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var val = subject_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("subjects", "subject, is_elementary", $"'{val}', {subject_cb.Checked}");
            subject_tb.Text = String.Empty;
            subject_cb.Checked = false;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            int id = (int)directory_dgv.SelectedRows[0].Cells[0].Value;
            int count = GetRecordsCount(id, new string[] { "teachers", "estimates" }, "subject_id");
            deleteRecord("subjects",
                id, null, " \"Учителя\", \"Оценки\"", null, count,
                " (а также все достижения учеников и записи из расписания, ссылающиеся на" +
                " удаляемых учителей)");
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("classrooms",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value, "timetable",
                "Расписание", "classroom_id");
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("contests",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value, "achievements",
                "Достижения учеников", "contest_id");
        }
        private void button7_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("stages",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value, "achievements",
                "Достижения учеников", "stage_id");
        }
        private void button10_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("lessons",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value, "timetable",
                "Расписание", "lesson_id");
        }
        private void button8_Click(object sender, EventArgs e)
        {
            var val = stage_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("stages", "stage", $"'{val}'");
            stage_tb.Text = String.Empty;
        }
        private void button9_Click(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value.TimeOfDay > dateTimePicker2.Value.TimeOfDay)
            {
                var tmp = dateTimePicker1.Value;
                dateTimePicker1.Value = dateTimePicker2.Value;
                dateTimePicker2.Value = tmp;
            }
            var start = dateTimePicker1.Value.ToString("HH:mm:ss");
            var end = dateTimePicker2.Value.ToString("HH:mm:ss");
            insertRecord("lessons", "start_time, end_time", $"'{start}','{end}'");
        }
        private void button4_Click(object sender, EventArgs e)
        {
            var val = classrooms_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("classrooms", "number, seats_count", $"'{val}', {classrooms_nud.Value}");
            classrooms_tb.Text = String.Empty;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var val = contest_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("contests", "contest", $"'{val}'");
            contest_tb.Text = String.Empty;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            var val = day_tb.Text.Trim();
            if (String.IsNullOrEmpty(val)) return;
            insertRecord("days", "day", $"'{val}'");
            day_tb.Text = String.Empty;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (directory_dgv.SelectedRows.Count == 0) return;
            deleteRecord("days",
                (int)directory_dgv.SelectedRows[0].Cells[0].Value, "timetable",
                "Расписание", "day_id");
        }
    }
}
