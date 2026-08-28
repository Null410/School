//EmployeesUC.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class EmployeesUC : InitUserControl
    {
        EmployeeInfoUC employeeInfo;
        EmployeeFP employeeFP = null;
        public EmployeesUC()
        {
            InitializeComponent();
        }
        public override void Initialize()
        {
            InitializeTable();
            InitializeForm();
        }
        void InitializeForm()
        {
            panel1.Enabled = false;
            employeeInfo = new EmployeeInfoUC();
            employeeInfo.Dock = DockStyle.Fill;
            panel2.Controls.Add(employeeInfo);
        }
        void InitializeTable()
        {
            try
            {
                var cmd = new NpgsqlCommand();
                cmd.Connection = Database.GetInstance().connection;
                string sql, join, where;
                join = sql = String.Empty;
                where = " WHERE TRUE";
                sql = "SELECT DISTINCT (e.id), CONCAT(surname, ' ', name, ' ', patronymic) FROM employees e";
                if (employeeFP != null)
                {
                    if (employeeFP.SubjectId > 0)
                    {
                        sql = "SELECT e.id, CONCAT(surname, ' ', name, ' ', patronymic)" +
                            " FROM employees e" +
                            " JOIN teachers t ON e.id = employee_id";
                        where += " AND subject_id = @subject_id";
                        cmd.Parameters.AddWithValue("@subject_id", employeeFP.SubjectId);
                    }
                    if (employeeFP.Gender != null)
                    {
                        where += " AND gender = @gender";
                        cmd.Parameters.AddWithValue("@gender", employeeFP.Gender);
                    }
                    if (employeeFP.HiringFrom != -1)
                    {
                        where += " AND hiring BETWEEN @hiringFrom AND @hiringTo";
                        cmd.Parameters.AddWithValue("@hiringFrom", employeeFP.HiringFrom);
                        cmd.Parameters.AddWithValue("@hiringTo", employeeFP.HiringTo);
                    }
                    if (employeeFP.ExperienceFrom != -1)
                    {
                        where += " AND experience BETWEEN @experienceFrom AND @experienceTo";
                        cmd.Parameters.AddWithValue("@experienceFrom", employeeFP.ExperienceFrom);
                        cmd.Parameters.AddWithValue("@experienceTo", employeeFP.ExperienceTo);
                    }
                }
                sql += where + " ORDER BY 2;";
                cmd.CommandText = sql;
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    emp_dgv.Columns.Clear();
                    emp_dgv.DataSource = ds.Tables[0];
                    emp_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    emp_dgv.Columns[0].HeaderText = "№";
                    emp_dgv.Columns[1].HeaderText = "ФИО";
                    count_l.Text = emp_dgv.RowCount.ToString();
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
        private void employees_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var id = (int)emp_dgv.Rows[e.RowIndex].Cells[0].Value;
            try
            {
                employeeInfo.InitializeEmployee(id);
                panel1.Enabled = true;
                info_l.Text = "Информация (пользователь " +
                    $"{(employeeInfo.HasAccount ? "" : "не ")}зарегистрирован) ";
                role_l.Text = employeeInfo.GetRole();
                LoadSubjects(employeeInfo.EmployeeId);
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                InitializeTable();
            }
        }
        void LoadSubjects(int id)
        {
            var sql = "SELECT t.id \"№\", s.subject \"Предмет\" FROM teachers t" +
                " JOIN subjects s ON s.id = subject_id" +
                " WHERE employee_id = @id;";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@id", id);
            using (var da = new NpgsqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                sbj_dgv.Columns.Clear();
                sbj_dgv.DataSource = ds.Tables[0];
                sbj_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }
        private void disable_Click(object sender, EventArgs e)
        {
            try
            {
                var sql = $"SELECT EXISTS(SELECT FROM pg_user WHERE usename = '{employeeInfo.Login}')";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                //если пользователь существует
                if (Convert.ToBoolean(cmd.ExecuteScalar()))
                {
                    sql = $"disable_user";
                    cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue(employeeInfo.Login);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var result = MessageBox.Show("Пользователь с заданным логином не найден." +
                        "\n Удалить аккаунт?", "Внимание",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (result != DialogResult.Yes) return;
                    //удалить
                    sql = $"UPDATE employees SET login = null WHERE login = '{employeeInfo.Login}';";
                    cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Аккаунт пользователя удален!",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                employeeInfo.InitializeEmployee(employeeInfo.EmployeeId);
                employeeInfo.SetAccountInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void add_sbj_Click(object sender, EventArgs e)
        {
            string tmp = String.Empty;
            using (var addSbj = new AddSubjects(employeeInfo.EmployeeId))
            {
                var result = addSbj.ShowDialog();
                if (result != DialogResult.OK) return;
                tmp = addSbj.Elementary
                    ? "Предметы добавлены учителю!"
                    : "Предмет добавлен учителю!";
            }
            MessageBox.Show(tmp,
                        "Успешно",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            LoadSubjects(employeeInfo.EmployeeId);
        }
        void ClearPanel()
        {
            panel1.Enabled = false;
            employeeInfo.ClearInfo();
            info_l.Text = "Информация";
            role_l.Text = String.Empty;
            sbj_dgv.DataSource = null;
            sbj_dgv.Rows.Clear();
            count_l.Text = "0";
        }
        private void button7_Click(object sender, EventArgs e)
        {
            if (employeeFP != null)
            {
                button7.Text = "Фильтр";
                employeeFP = null;
                InitializeTable();
                return;
            }
            //выбор параметров
            using (var filter = new EmployeeFilter())
            {
                if (filter.ShowDialog() != DialogResult.OK) return;
                employeeFP = filter.GetFilter();
            }
            button7.Text = "Сбросить";
            InitializeTable();
        }
        private void delete_sbj_Click(object sender, EventArgs e)
        {
            if (sbj_dgv.SelectedRows.Count == 0) return;
            var result = MessageBox.Show("Будут удалены все достижения учеников (при наличии)," +
                " полученные под руководством сотрудника, по удаляемым предметам. \nПродолжить удаление?",
                "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                string sql = "DELETE FROM teachers WHERE id = @id;";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                foreach (DataGridViewRow row in sbj_dgv.SelectedRows)
                {
                    string teacherId = row.Cells[0].Value.ToString();
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(teacherId));
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
                var tmp = sbj_dgv.SelectedRows.Count > 1
                    ? "Предметы удалены у учителя!"
                    : "Предмет удален у учителя!";
                MessageBox.Show(tmp,
                   "Успешно",
                    MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                LoadSubjects(employeeInfo.EmployeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                if (transaction != null) transaction.Rollback();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (emp_dgv.SelectedRows.Count == 0) return;
            var result = MessageBox.Show("Будут удалены все достижения учеников (при наличии)," +
                " полученные под руководством удаляемых сотрудников. \nПродолжить удаление?",
                "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            NpgsqlTransaction transaction = null;

            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                string sql = "DELETE FROM employees WHERE id = @id;";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                var isCurrent = false;
                foreach (DataGridViewRow row in emp_dgv.SelectedRows)
                {
                    int empId = Convert.ToInt32(row.Cells[0].Value.ToString());
                    isCurrent = empId == employeeInfo.EmployeeId;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", empId);
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
                var tmp = emp_dgv.SelectedRows.Count > 1
                    ? "Сотрудники удалены!"
                    : "Сотрудник удален!";
                MessageBox.Show(tmp,
                   "Успешно",
                    MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                InitializeTable();
                if (isCurrent) ClearPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                if (transaction != null) transaction.Rollback();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            using (var addEmp = new EmployeeAddUpdate())
            {
                var result = addEmp.ShowDialog();
                if (result != DialogResult.OK) return;
                MessageBox.Show("Сотрудник добавлен!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializeTable();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            var empParams = employeeInfo.GetParams();
            using (var updateEmp = new EmployeeAddUpdate(empParams, employeeInfo.EmployeeId))
            {
                var result = updateEmp.ShowDialog();
                if (result != DialogResult.OK && !updateEmp.IsPhotoChange) return;
                MessageBox.Show("Данные сотрудника изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializeTable();
                try
                {
                    employeeInfo.InitializeEmployee(employeeInfo.EmployeeId);
                    employeeInfo.SetAccountInfo();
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
}
