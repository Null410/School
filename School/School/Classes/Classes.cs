//Classes.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class Classes : Form
    {
        int employeeId;
        int classId;
        public Classes()
        {
            InitializeComponent();
            ClearParams();
            InitializeTable();
        }
        void InitializeTable()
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
                    count_l.Text = classes_dgv.RowCount.ToString();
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
            NpgsqlCommand cmd = null;
            try
            {
                var sql = "get_class";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(classId);
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        year_tb.Text = dr.GetInt32(0).ToString();
                        class_tb.Text = dr.GetString(1);
                        employeeId = dr.IsDBNull(2) ? 0 : dr.GetInt32(2);
                        class_teacher_tb.Text = dr.GetString(3);
                    }
                    else
                    {
                        throw new Exception("Класс не найден!");
                    }
                }
                sql = "SELECT id \"№\", CONCAT(surname, ' ', name, ' ', patronymic) \"ФИО\"," +
                    " birthday \"Дата рождения\"" +
                    " FROM pupils WHERE class_id = @class_id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@class_id", classId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    pupils_dgv.DataSource = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    pupils_dgv.Columns.Clear();
                    pupils_dgv.DataSource = ds.Tables[0];
                    pupils_dgv.Columns[0].AutoSizeMode =
                        pupils_dgv.Columns[1].AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells;
                    pup_count_l.Text = pupils_dgv.RowCount.ToString();
                }
                button1.Visible = employeeId != 0;
                panel1.Enabled = true;
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cmd.Cancel();
                InitializeTable();
            }
        }
        void ClearParams()
        {
            employeeId = classId = 0;
            button1.Visible = false;
            panel1.Enabled = false;
            pupils_dgv.DataSource = null;
            count_l.Text = "0";
            pup_count_l.Text = "0";
        }
        void ClearPanel()
        {
            ClearParams();
            year_tb.Clear();
            class_tb.Clear();
            class_teacher_tb.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var employee = new EmployeeInfoUC())
                {
                    employee.Margin = new Padding(10);
                    employee.Dock = DockStyle.Fill;
                    using (var form = new Form()
                    {
                        Text = "Данные классного руководителя",
                        StartPosition = FormStartPosition.CenterScreen,
                        FormBorderStyle = FormBorderStyle.SizableToolWindow,
                        MinimumSize = employee.Size
                    })
                    {

                        employee.InitializeEmployee(employeeId);
                        form.Controls.Add(employee);
                        form.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void classes_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            classId = (int)classes_dgv.Rows[e.RowIndex].Cells[0].Value;
            InitializeClass(classId);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addClass = new ClassAddUpdate())
                {
                    var result = addClass.ShowDialog();
                    if (result != DialogResult.OK) return;
                    MessageBox.Show("Класс добавлен!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    InitializeTable();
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
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                using (var updateClass = new ClassAddUpdate(classId,
                    employeeId, class_teacher_tb.Text))
                {
                    var result = updateClass.ShowDialog();
                    if (result != DialogResult.OK) return;
                    MessageBox.Show("Класс изменён!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    InitializeTable();
                    InitializeClass(classId);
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
        private void button3_Click(object sender, EventArgs e)
        {
            if (classes_dgv.SelectedRows.Count == 0) return;
            var result = MessageBox.Show("Будет удалена вся имеющаяся информация о" +
                " учениках класса," +
                " а также всех их достижениях и оценках!\nПродолжить удалени?", "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            try
            {
                int id = Convert.ToInt32(classes_dgv.SelectedRows[0].Cells[0].Value);
                DeleteClass(id);
                MessageBox.Show("Класс удален! ",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializeTable();
                if (id == classId)
                {
                    ClearPanel();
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
        void DeleteClass(int id)
        {
            var sql = "DELETE FROM classes WHERE id = @id;";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        private void pupils_dgv_SelectionChanged(object sender, EventArgs e)
        {
            pupils_dgv.ClearSelection();
        }
    }
}
