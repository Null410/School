//OpenEstimates.cs
using Npgsql;
using System;
using System.Windows.Forms;

namespace School
{
    public partial class OpenEstimates : Form
    {
        bool selectYear;
        int yearId;
        string academic;
        public OpenEstimates(bool selectYear = false)
        {
            InitializeComponent();
            this.selectYear = selectYear;
            if (!selectYear)
            {
                Height -= 30;
                RemoveLastRow();
            }
        }
        private void RemoveLastRow()
        {
            int row = tableLayoutPanel1.RowCount - 1;
            for (int i = 0; i < tableLayoutPanel1.ColumnCount; ++i)
            {
                var control = tableLayoutPanel1.GetControlFromPosition(i, row);
                tableLayoutPanel1.Controls.Remove(control);
            }
            tableLayoutPanel1.RowStyles.RemoveAt(row);
            tableLayoutPanel1.RowCount--;
        }
        public bool InitializeTeacher()
        {
            NpgsqlCommand cmd = null;
            try
            {
                var sql = "SELECT * FROM academic_years WHERE id = get_academic()";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        yearId = rdr.GetInt32(0);
                        academic = rdr.GetString(1);
                    }
                    else
                    {
                        MessageBox.Show("Текущий учебный год не задан!" +
                            "\nПовторите попытку позже.",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                        return false;
                    }
                }
                //классы
                sql = "SELECT * FROM grade_book_classes;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var sbj = new ExtraIndexItem(rd.GetInt32(0),
                            rd.GetString(1), rd.GetInt32(2).ToString());
                        class_cb.Items.Add(sbj);
                    }
                }
                //предметы
                sbj_cb.Enabled = false;
                class_cb.SelectedIndexChanged += class_cb_SelectedIndexChanged;
                return true;
            }
            finally
            {
                cmd?.Cancel();
            }
        }
        public bool Initialize()
        {
            var item = new IndexItem(-1, "не выбран");
            class_cb.Items.Add(item);
            sbj_cb.Items.Add(item);
            sbj_cb.SelectedIndex = class_cb.SelectedIndex = 0;
            if (!selectYear)
            {
                return InitializeTeacher();
            }
            year_cb.Items.Add(item);
            year_cb.SelectedIndex = 0;
            string sql;
            NpgsqlCommand cmd = null;
            try
            {
                sql = "SELECT * FROM academic_years ORDER BY 2 DESC;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var year = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        year_cb.Items.Add(year);
                    }
                }
                sql = "SELECT id, subject FROM subjects ORDER BY 2;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var sbj = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        sbj_cb.Items.Add(sbj);
                    }
                }
                sql = "SELECT id_, class_, year_ FROM classes_;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var sbj = new ExtraIndexItem(rd.GetInt32(0),
                            rd.GetString(1), rd.GetInt32(2).ToString());
                        class_cb.Items.Add(sbj);
                    }
                }
                return true;
            }
            finally
            {
                cmd?.Cancel();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (sbj_cb.SelectedIndex == 0 || class_cb.SelectedIndex == 0 ||
                selectYear && year_cb.SelectedIndex == 0)
            {
                MessageBox.Show("Не все параметры выбраны!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            int sbjId = ((IndexItem)sbj_cb.SelectedItem).id;
            var item = (ExtraIndexItem)class_cb.SelectedItem;
            if (selectYear)
            {
                yearId = ((IndexItem)year_cb.SelectedItem).id;
                academic = ((IndexItem)year_cb.SelectedItem).value;
            }
            using (var est = new EstimatesDGV(yearId, item.id, sbjId))
            {
                string subject = ((IndexItem)sbj_cb.SelectedItem).value;
                est.InitializeData(item.value, item.extra, academic, subject);
                est.ShowDialog();
            }
            Close();
        }
        private void class_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            //если не выбран
            if (class_cb.SelectedIndex == 0)
            {
                sbj_cb.SelectedIndex = 0;
                sbj_cb.Enabled = false;
                return;
            }
            LoadSubjects(((IndexItem)class_cb.SelectedItem).id);
        }
        void LoadSubjects(int classId)
        {
            try
            {
                var sql = "SELECT * FROM get_grade_book_subjects(@classId);";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@classId", classId);
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var sbj = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                            sbj_cb.Items.Add(sbj);
                        }
                    }
                    sbj_cb.Enabled = true;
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
    }
}
