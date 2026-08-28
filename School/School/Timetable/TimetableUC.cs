//TimetableUC.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class TimetableUC : InitUserControl
    {
        int classId;
        public TimetableUC()
        {
            InitializeComponent();
            panel1.Enabled = false;
        }
        public override void Initialize()
        {
            classes_dgv.DataSource = null;
            var sql = "SELECT id_ \"№\", class_ \"Класс\", year_ \"Год набора\"" +
                " FROM classes_;";
            try
            {
                using (var da = new NpgsqlDataAdapter(sql, Database.GetInstance().connection))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    classes_dgv.Columns.Clear();
                    classes_dgv.DataSource = ds.Tables[0];
                    classes_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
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
        void InitializeClass(int classId)
        {
            var sql = "SELECT class_, year_," +
                " (SELECT COUNT(id) FROM pupils WHERE class_id = @id)" +
                " FROM classes_ WHERE id_ = @id" +
                " LIMIT 1; ";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@id", classId);

            try
            {
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    year_tb.Text = dr.GetInt32(1).ToString();
                    class_tb.Text = dr.GetString(0);
                    count_tb.Text = dr.GetInt32(2).ToString();
                }
                else
                {
                    throw new Exception("Класс не найден!");
                }
                dr.Close();
                LoadTimetable(classId);
                panel1.Enabled = true;
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cmd?.Cancel();
                Initialize();
                return;
            }
        }
        void LoadTimetable(int classId)
        {
            var sql = "SELECT * FROM get_class_timetable(@class_id);";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@class_id", classId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    timetable_dgv.DataSource = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    timetable_dgv.Columns.Clear();
                    timetable_dgv.DataSource = ds.Tables[0];
                    timetable_dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    count_l.Text = classes_dgv.RowCount.ToString();
                }
            }
        }
        void ClearPanel()
        {
            class_tb.Clear();
            year_tb.Clear();
            count_tb.Clear();
            timetable_dgv.Columns.Clear();
            timetable_dgv.DataSource = null;
            count_l.Text = "0";
        }
        private void classes_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //panel1.Enabled = true;
            if (e.RowIndex < 0) return;
            classId = (int)classes_dgv.Rows[e.RowIndex].Cells[0].Value;
            InitializeClass(classId);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            using (var add = new TimetableAddUpdate(classId))
            {
                var result = add.ShowDialog();
                if (result != DialogResult.OK) return;
            }
            MessageBox.Show("Данные расписания добавлены!",
                        "Успешно",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            try
            {
                LoadTimetable(classId);
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Initialize();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (timetable_dgv.SelectedRows.Count == 0) return;
            int ttId = Convert.ToInt32(timetable_dgv.SelectedRows[0].Cells[0].Value);
            try
            {
                using (var update = new TimetableAddUpdate(classId, ttId))
                {
                    var result = update.ShowDialog();
                    if (result != DialogResult.OK) return;
                    MessageBox.Show("Данные расписания изменены!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadTimetable(classId);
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
        private void button1_Click(object sender, EventArgs e)
        {
            if (timetable_dgv.SelectedRows.Count == 0) return;
            var result = MessageBox.Show("Будут удалены выбранные записи расписания." +
                "\nПродолжить удаление?",
                "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                string sql = "DELETE FROM timetable WHERE id = @id;";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction))
                {
                    foreach (DataGridViewRow row in timetable_dgv.SelectedRows)
                    {
                        string ttId = row.Cells[0].Value.ToString();
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(ttId));
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    var tmp = timetable_dgv.SelectedRows.Count > 1
                     ? "Записи удалены!"
                     : "Запись удалена!";
                    MessageBox.Show(tmp,
                       "Успешно",
                        MessageBoxButtons.OK,
                       MessageBoxIcon.Information);
                    LoadTimetable(classId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                transaction?.Rollback();
            }
        }
    }
}
