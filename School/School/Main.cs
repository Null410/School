//Main.css
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace School
{
    public partial class Main : Form
    {
        bool isTeacher, isClassTeacher, isHead;
        public Main()
        {
            InitializeComponent();
            isClassTeacher = isTeacher = isHead = false;
        }
        public void Initialize(RoleInfo roleInfo)
        {
            SetRoleMenu(roleInfo);
            InitializeForm();
        }
        void HideAll()
        {
            admin_tsmi.Visible =
            classes_tsmi.Visible = years_tsmi.Visible =
            редакторРасписанияToolStripMenuItem.Visible =
            dir_head_tsmi.Visible =
            dir_tsmi.Visible =
            estimates_tsmi.Visible =
            toolStripMenuItem2.Visible = false;
        }
        void ShowDirector()
        {
            estimates_tsmi.Visible =
                    classes_tsmi.Visible = years_tsmi.Visible =
                    toolStripMenuItem2.Visible =
                    dir_tsmi.Visible = true;
            ShowHead();
        }
        void ShowHead()
        {
            dir_head_tsmi.Visible = редакторРасписанияToolStripMenuItem.Visible = true;
        }
        void SetRoleMenu(RoleInfo roleInfo)
        {
            class_teacher_tsmi.Visible = teacher_timetable_tsmi.Visible = false;
            user_tb.Text = roleInfo.Login;
            if (roleInfo.Role == null)
            {
                role_tb.Text = "Администратор";
                return;
            }
            HideAll();
            SetWorkerMenu();
            switch (roleInfo.Role)
            {
                case "director":
                    role_tb.Text = "Директор";
                    ShowDirector();
                    break;
                case "headteacher":
                    role_tb.Text = "Завуч";
                    ShowHead();
                    isHead = true;
                    break;
                case "worker":
                    role_tb.Text = "Сотрудник";
                    break;
                default:
                    throw new Exception("Пользователь не найден");
            }
        }
        void SetWorkerMenu()
        {
            if (admin_tsmi.Visible) return;
            NpgsqlCommand cmd = null;
            try
            {
                var sql = "SELECT is_teacher(current_user);";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                teacher_timetable_tsmi.Visible = estimates_tsmi.Visible
                    = teacher_cb.Checked = isTeacher =
                    Convert.ToBoolean(cmd.ExecuteScalar());

                sql = "SELECT is_class_teacher(current_user);";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                class_teacher_tsmi.Visible = class_teacher_cb.Checked
                    = isClassTeacher = Convert.ToBoolean(cmd.ExecuteScalar());
            }
            finally
            {
                cmd?.Cancel();
            }
        }
        void InitializeForm()
        {
            var today = DateTime.Today;
            date_tb.Text = $"{today:dd.MM.yyyy} ({today:dddd})";
            InitializeYear();
            InitializeLeaders();
            InitializeLessons();
            SetStatisticChart();
        }
        private void InitializeYear()
        {
            var sql = "SELECT * FROM current_year;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                year_tb.Text = cmd.ExecuteScalar().ToString();
            }
        }
        private void InitializeLeaders()
        {
            var sql = "SELECT * FROM leaders_info;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    leaders_dgv.Columns.Clear();
                    leaders_dgv.DataSource = ds.Tables[0];
                    leaders_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
        }
        private void InitializeLessons()
        {
            var sql = "SELECT * FROM lessons_time;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    lessons_dgv.Columns.Clear();
                    lessons_dgv.DataSource = ds.Tables[0];
                }
            }
        }
        private void SetStatisticChart()
        {
            chart1.Series.Clear();
            chart1.Series.Add(new Series("Число достижений"));
            chart1.Series[0].IsVisibleInLegend = false;
            SetStaticticDesign();
            var sql = "SELECT * FROM years_achievements_count ORDER BY 1;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    chart1.DataSource = dt;
                    chart1.Series[0].XValueMember = "Учебный год";
                    chart1.Series[0].YValueMembers = "Количество";
                    chart1.DataBind();
                }
            }
        }
        private void SetStaticticDesign()
        {
            chart1.Series[0].Label = "#VAL";
            chart1.Series[0].LabelBackColor = Color.White;
            chart1.Series[0].LabelBorderColor = Color.Black;
            chart1.Series[0].BorderColor = Color.Black;
            chart1.Series[0].CustomProperties = "LabelStyle=Top";
        }
        private void lessons_dgv_SelectionChanged(object sender, EventArgs e)
        {
            lessons_dgv.ClearSelection();
        }
        private void checkBox1_MouseClick(object sender, MouseEventArgs e)
        {
            class_teacher_cb.Checked = isClassTeacher;
        }
        private void checkBox2_MouseClick(object sender, MouseEventArgs e)
        {
            teacher_cb.Checked = isTeacher;
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void сменитьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new UpdatePassword())
                {
                    var resul = form.ShowDialog();
                    if (resul != DialogResult.OK) return;
                    MessageBox.Show("Пароль изменён!",
                        "Успешно",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Что-то пошло не так!",
                        "Ошибка",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
        }

        private void управлениеАккаунтамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new AdminUC(), "Управление аккаунтами пользователей");
            try
            {
                InitializeLeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void справочникиСистемыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new DirectoriesUC(), "Справочники системы");
            try
            {
                InitializeLessons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        bool OpenForm(InitUserControl control, string text = "", bool updateOnClose = true)
        {
            try
            {
                control.Initialize();
                //control.Margin = new Padding(10);
                control.Dock = DockStyle.Fill;
                using (var form = new Form()
                {
                    Padding = new Padding(6),
                    Text = text,
                    StartPosition = FormStartPosition.CenterScreen,
                    FormBorderStyle = FormBorderStyle.Sizable,
                    MinimumSize = control.Size
                })
                {
                    form.Controls.Add(control);
                    form.ShowDialog();
                }
                if (updateOnClose) InitializeForm();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
        private void классыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = new Classes().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void учебныеГодаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = new Years().ShowDialog();
                InitializeYear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки текущего учебного года:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void оценкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = new OpenEstimates(true).ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ролиПользователейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenView("SELECT * FROM users_roles ORDER BY 3", "Роли пользователей системы", "Идентификатор,Пользователь,Роль");
        }
        private void estimatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                bool isAll = admin_tsmi.Visible || dir_tsmi.Visible;
                var form = new OpenEstimates(isAll);
                if (!form.Initialize()) return;
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ученикиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenForm(new PupilsUC(), "Ученики образовательного учреждения");
            try
            {
                SetStatisticChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки графика:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void графикДостиженийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = new ChartForm().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void сотрудникиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenForm(new EmployeesUC(), "Сотрудники образовательного учреждения");
            try
            {
                SetWorkerMenu();
                InitializeLeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки информации уровня доступа:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void родителиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenForm(new ParentsUC(!isHead && !admin_tsmi.Visible), "Родители учеников", false);
        }
        private void ученикиToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            //настроить для зауча и админа на true
            bool isAll = dir_head_tsmi.Visible;
            OpenForm(new PupilsUC(isAll, isHead || admin_tsmi.Visible), "Ученики образовательного учреждения");
            try
            {
                SetStatisticChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки графика:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void рейтингСотрудниковToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenView("SELECT * FROM employees_rating",
                "Рейтинг сотрудников за текущий учебный год");
        }
        void OpenView(string sql, string text, string headers = null, int w = 600, int h = 400, bool showFirst = true)
        {
            try
            {
                var dgv = new DataGridViewUC()
                {
                    Dock = DockStyle.Fill
                };
                using (var form = new Form()
                {
                    Padding = new Padding(6),
                    Text = text,
                    StartPosition = FormStartPosition.CenterScreen,
                    FormBorderStyle = FormBorderStyle.Sizable,
                    MinimumSize = dgv.Size,
                    Size = new Size(w, h)
                })
                {
                    dgv.InitializeTable(sql, headers, showFirst);
                    form.Controls.Add(dgv);
                    form.ShowDialog();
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
        private void личноеРасписаниеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenView("SELECT * FROM get_emp_timetable((SELECT id" +
                " FROM employees WHERE login = CURRENT_USER LIMIT 1));",
                "Личное расписание преподавателя");
        }
        private void расписаниеКлассаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenView("SELECT * FROM get_class_timetable((SELECT id" +
                " FROM classes WHERE employee_id = (SELECT id FROM employees" +
                " WHERE login = CURRENT_USER LIMIT 1) LIMIT 1));",
                "Расписание класса", null, 600, 400, false);
        }
        private void редакторРасписанияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new TimetableUC(), "Расписание занятий текущего учебного года");
        }
        private void classteachers_list_tsmi_Click(object sender, EventArgs e)
        {
            OpenView("SELECT * FROM class_teachers",
                "Данные классных руководителей");
        }
        private void best_pupils_tsmi_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new BestPupils();
                form.Initialize();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void benefit_pupil_tsmi_Click(object sender, EventArgs e)
        {
            OpenView("SELECT * FROM benefit_pupils",
                "Список учеников, включенных в льготную категорию обучающихся");
        }
        private void about_tsmi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Информационная система \"Управление образовательным учреждением\"." +
                "\nСистема предназначена для ведения учёта деятельности образовательного учреждения." +
                "\nАвтор: Афанасьева Анна Александровна, гр. ПИ-18а",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private void leaders_dgv_SelectionChanged(object sender, EventArgs e)
        {
            leaders_dgv.ClearSelection();
        }
    }
}
