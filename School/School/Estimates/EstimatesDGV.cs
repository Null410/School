//EstimatesDGV.cs
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace School
{
    public partial class EstimatesDGV : Form
    {
        object oldVal;
        int yearId;
        int classId;
        int subjectId;
        bool init = true;
        public EstimatesDGV(int yearId, int classId, int subjectId)
        {
            InitializeComponent();
            this.yearId = yearId;
            this.subjectId = subjectId;
            this.classId = classId;
        }
        public void InitializeData(string class_, string year, string academic, string subject)
        {
            class_tb.Text = class_;
            year_tb.Text = year;
            academic_tb.Text = academic;
            sbj_tb.Text = subject;
            InitializeEstimates();
            init = false;
        }
        void InitializeEstimates(Point? selectedCell = null)
        {
            var sql = "get_class_estimates";
            try
            {
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@class_id_", classId);
                    cmd.Parameters.AddWithValue("@year_id_", yearId);
                    cmd.Parameters.AddWithValue("@subject_id_", subjectId);

                    dataGridView.Rows.Clear();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            dataGridView.Rows.Add(rdr.GetInt32(0), rdr.GetString(1), rdr.GetValue(2),
                                rdr.GetValue(3), rdr.GetValue(4), rdr.GetValue(5), rdr.GetValue(6),
                                rdr.GetValue(7), rdr.GetValue(8), rdr.GetValue(9));
                        }
                        count_l.Text = dataGridView.RowCount.ToString();
                    }
                }
                if (selectedCell != null)
                {
                    dataGridView.CurrentCell = dataGridView.Rows[selectedCell.Value.X].Cells[selectedCell.Value.Y];
                    dataGridView.Select();
                }
            }
            catch (Exception ex)
            {
                if (!init)
                {
                    MessageBox.Show($"Что-то пошло не так: " + ex.Message, "Ошибка",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error);
                }
                Close();
            }
        }
        void AddEstimate(int pupilId, int quarter, int estimate)
        {
            var sql = "INSERT INTO estimates(subject_id, year_id, estimate, quarter, pupil_id)" +
                " VALUES(@subject_id, @year_id, @estimate, @quarter, @pupil_id);";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@subject_id", subjectId);
                cmd.Parameters.AddWithValue("@year_id", yearId);
                cmd.Parameters.AddWithValue("@pupil_id", pupilId);
                cmd.Parameters.AddWithValue("@quarter", quarter);
                cmd.Parameters.AddWithValue("@estimate", estimate);
                cmd.ExecuteNonQuery();
            }
        }
        void UpdateEstimate(int id, int newVal)
        {
            var sql = "UPDATE estimates SET estimate = @estimate" +
                " WHERE id = @id;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@estimate", newVal);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        void DeleteEstimate(int id)
        {
            var sql = "DELETE FROM estimates WHERE id = @id;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        private void dataGridView_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(Char.IsDigit(e.KeyChar) || Char.IsControl(e.KeyChar));
        }
        private void dataGridView_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            oldVal = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
        }
        private void dataGridView_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            var tb = (DataGridViewTextBoxEditingControl)e.Control;
            tb.KeyPress += new KeyPressEventHandler(dataGridViewTextBox_KeyPress);
            e.Control.KeyPress += new KeyPressEventHandler(dataGridViewTextBox_KeyPress);
        }
        private void dataGridViewTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(Char.IsDigit(e.KeyChar) || Char.IsControl(e.KeyChar));
        }
        private void dataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (init) return;
            object newVal = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (oldVal == newVal)
            {
                return;
            }
            object oldId = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex - 1].Value;
            try
            {
                //удаление
                if (newVal == null)
                {
                    DeleteEstimate(Convert.ToInt32(oldId));
                    InitializeEstimates(new Point(e.RowIndex, e.ColumnIndex));
                    return;
                }
                //проверка корректности
                int estimate;
                if (!Int32.TryParse(newVal.ToString(), out estimate) || estimate < 1 || estimate > 5)
                {
                    dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = oldVal;
                    return;
                }
                //определение четверти
                int quarter = (e.ColumnIndex - 1) / 2;
                if (quarter < 1 || quarter > 4)
                {
                    return;
                }
                //добавление или изменение
                if (oldId.ToString().Length == 0)
                {
                    int pupilId = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells[0].Value);
                    AddEstimate(pupilId, quarter, estimate);
                }
                else
                {
                    UpdateEstimate(Convert.ToInt32(oldId), estimate);
                }
                InitializeEstimates(new Point(e.RowIndex, e.ColumnIndex));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Что-то пошло не так: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }
    }
}
