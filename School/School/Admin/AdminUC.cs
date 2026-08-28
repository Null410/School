//AdminUC.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class AdminUC : InitUserControl
    {
        EmployeeInfoUC employeeInfo;
        AccountFP accountFP = null;
        public AdminUC()
        {
            InitializeComponent();
        }
        public override void Initialize()
        {
            InitializeTable();
            InitializeForm();
            SetButton();
        }
        void InitializeForm()
        {
            panel1.Enabled = false;
            employeeInfo = new EmployeeInfoUC(true);
            employeeInfo.Dock = DockStyle.Fill;
            panel2.Controls.Add(employeeInfo);
        }
        void InitializeTable()
        {
            var cmd = new NpgsqlCommand();
            try
            {
                string join, where;
                join = String.Empty;
                where = " WHERE TRUE";
                string sql = "SELECT e.id, CONCAT(surname, ' ', name, ' ', patronymic)" +
                    " FROM employees e";
                cmd.Connection = Database.GetInstance().connection;
                if (accountFP != null)
                {
                    // Пользователь зарегистрирован
                    if (accountFP.IsReg)
                    {
                        where += " AND e.login is not null";
                        if (accountFP.Login != null)
                        {
                            where += " AND e.login = @login";
                            cmd.Parameters.AddWithValue("@login", accountFP.Login);
                        }
                        if (accountFP.Role != null)
                        {
                            join = " JOIN users_roles u ON u.id = e.id";
                            where += " AND rolname = @rolname";
                            cmd.Parameters.AddWithValue("@rolname", accountFP.Role);
                        }
                    }
                    else
                    {
                        where += " AND e.login is null";
                    }
                }
                sql += join + where + " ORDER BY 2;";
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
                }
                count_l.Text = emp_dgv.RowCount.ToString();
            }
            catch (Exception ex)
            {
                cmd.Cancel();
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
                SetInfo();
                SetButton(!employeeInfo.HasAccount);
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
        void SetInfo()
        {
            info_l.Text = "Информация (пользователь " +
                    $"{(employeeInfo.HasAccount ? "" : "не ")}зарегистрирован) ";
            role_l.Text = employeeInfo.GetRole();
        }
        private void disable_Click(object sender, EventArgs e)
        {
            try
            {
                var sql = $"SELECT EXISTS(SELECT FROM pg_user WHERE usename = '{employeeInfo.Login}')";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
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
                SetButton(true);
                employeeInfo.SetAccountInfo();
                SetInfo();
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
        void SetButton(bool isReg = true)
        {
            if (isReg)
            {
                button5.Text = "Зарегистрировать";
                button3.Enabled = false;
                return;
            }
            button5.Text = "Настроить";
            button3.Enabled = true;
        }
        delegate bool AddUpdate(string login, string role, string password);
        private void add_update_Click(object sender, EventArgs e)
        {
            AddUpdate func;
            UserAddUpdate dialog;
            string tmp;
            if (employeeInfo.HasAccount)
            {
                func = UpdateUser;
                dialog = new UserAddUpdate(employeeInfo.Login, employeeInfo.Role);
                tmp = "настроен";
            }
            else
            {
                func = AddUser;
                dialog = new UserAddUpdate();
                tmp = "зарегестрирован";
            }
            do
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
            } while (!func(dialog.Login, dialog.Role, dialog.Password));

            MessageBox.Show($"Аккаунт пользователя {tmp}!",
                    "Успешно",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            employeeInfo.SetAccountInfo(dialog.Login, dialog.Role);
            SetInfo();
        }
        private bool AddUser(string login, string role, string password)
        {
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                using (var cmd = new NpgsqlCommand("reg_user", Database.GetInstance().connection, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("id_", employeeInfo.EmployeeId);
                    cmd.Parameters.AddWithValue("login_", login);
                    cmd.Parameters.AddWithValue("role_", role);
                    cmd.ExecuteNonQuery();
                }
                var sql = $"ALTER USER {login} WITH PASSWORD '{password}';";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction))
                {
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
                SetButton(false);
                InitializeTable();
                return true;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
        private bool UpdateUser(string login, string role, string password)
        {
            NpgsqlTransaction transaction = null;
            NpgsqlCommand cmd = null;
            bool tmp = false;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                if (employeeInfo.Login != login)
                {
                    // Изменение логина
                    cmd = new NpgsqlCommand("update_user_login",
                        Database.GetInstance().connection, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("id_", employeeInfo.EmployeeId);
                    cmd.Parameters.AddWithValue("new_login_", login);
                    cmd.ExecuteNonQuery();
                    tmp = true;
                }
                if (employeeInfo.Role != role)
                {
                    // Изменение роли
                    cmd = new NpgsqlCommand("update_user_role",
                        Database.GetInstance().connection, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("login_", login);
                    cmd.Parameters.AddWithValue("new_role_", role);
                    cmd.ExecuteNonQuery();
                    tmp = true;
                }
                if (password != null)
                {
                    var sql = $"ALTER USER {login} WITH PASSWORD '{password}'";
                    cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                    cmd.ExecuteNonQuery();
                    tmp = true;
                }
                transaction.Commit();
                if (!tmp)
                {
                    MessageBox.Show("Изменения не заданы!",
                    "Внимание",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                }
                InitializeTable();
                return tmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                if (transaction != null) transaction.Rollback();
                cmd?.Cancel();
                return false;
            }
        }
        void ClearPanel()
        {
            panel1.Enabled = false;
            employeeInfo.ClearInfo();
            info_l.Text = "Информация";
            role_l.Text = String.Empty;
            count_l.Text = "0";
        }
        private void button7_Click(object sender, EventArgs e)
        {
            if (accountFP != null)
            {
                button7.Text = "Фильтр";
                accountFP = null;
                InitializeTable();
                return;
            }
            //выбор параметров
            using (var filter = new AccountsFilter())
            {
                if (filter.ShowDialog() != DialogResult.OK)
                    return;
                accountFP = filter.AccountFP;
            }
            button7.Text = "Сбросить";
            InitializeTable();
        }
    }
}
