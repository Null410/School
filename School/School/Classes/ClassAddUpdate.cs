//ClassesAddUpdate.cs
using Npgsql;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace School
{
    public partial class ClassAddUpdate : Form
    {
        int classId;
        int employeeId;
        int yearId;
        char letter;
        string name;
        public ClassAddUpdate(int classId, int employeeId, string name)
        {
            InitializeComponent();
            Text = "Изменение класса";
            button.Text = "Изменить класс";
            this.classId = classId;
            this.employeeId = employeeId;
            this.name = name;
            LoadParams();
            LoadClass();
            button.Click += update_Click;
        }
        public ClassAddUpdate()
        {
            InitializeComponent();
            Text = "Добавление класса";
            button.Text = "Добавить класс";
            LoadParams();
            this.classId = 0;
            button.Click += add_Click;
        }
        void LoadClass()
        {
            try
            {
                var sql = "SELECT year_id, employee_id, letter FROM classes WHERE id = @id;";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", classId);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        if (!rdr.IsDBNull(0))
                        {
                            yearId = rdr.GetInt32(0);
                            foreach (var item in year_cb.Items)
                            {
                                if (((IndexItem)item).id == yearId)
                                {
                                    year_cb.SelectedItem = item;
                                    break;
                                }
                            }
                        }
                        if (employeeId != 0 && !rdr.IsDBNull(1))
                        {
                            employeeId = rdr.GetInt32(1);
                            foreach (var item in teacher_cb.Items)
                            {
                                if (((IndexItem)item).id == employeeId)
                                {
                                    teacher_cb.SelectedItem = item;
                                    break;
                                }
                            }
                        }
                        letter = rdr.GetChar(2);
                        letter_tb.Text = letter.ToString();
                    }
                    else
                    {
                        throw new Exception("Класс не найден!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }
        private void LoadParams()
        {
            year_cb.Items.Add(new IndexItem(-1, "не задан"));
            teacher_cb.Items.Add(new IndexItem(-1, "не задан"));
            teacher_cb.SelectedIndex = year_cb.SelectedIndex = 0;
            if (employeeId != 0 && name != null)
            {
                teacher_cb.Items.Add(new FormatIndexItem(employeeId, name));
                teacher_cb.SelectedIndex = 1;
            }
            try
            {
                var sql = "SELECT * FROM academic_years; ";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem item = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                        year_cb.Items.Add(item);
                    }
                }

                sql = "SELECT * FROM not_class_teachers;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem item = new FormatIndexItem(rdr.GetInt32(0), rdr.GetString(1));
                        teacher_cb.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            letter_tb.Text = String.Empty;
            e.KeyChar = Char.ToUpper(e.KeyChar);
            e.Handled = !Regex.IsMatch(e.KeyChar.ToString(), @"[А-Я]");
        }
        private void add_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            var sql = "INSERT INTO classes(letter, year_id, employee_id)" +
                " VALUES(@letter, @year_id, @employee_id);";
            ExecuteQuery(sql);
        }
        void ExecuteQuery(string sql)
        {
            try
            {
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@letter", letter);
                cmd.Parameters.AddWithValue("@year_id", yearId);
                if (employeeId != 0)
                {
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@employee_id", DBNull.Value);
                }
                if (classId != 0)
                {
                    cmd.Parameters.AddWithValue("@id", classId);
                }
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
            }
        }
        private void update_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            var sql = "UPDATE classes" +
                " SET letter = @letter," +
                " year_id = @year_id," +
                " employee_id = @employee_id" +
                " WHERE id = @id;";
            ExecuteQuery(sql);
        }
        bool IsEmptyParams()
        {
            if (year_cb.SelectedIndex < 1
                || letter_tb.Text.Length == 0)
            {
                MessageBox.Show("Не все параметры заполнены!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return true;
            }
            yearId = ((IndexItem)year_cb.SelectedItem).id;
            employeeId = teacher_cb.SelectedIndex == 0
                ? 0
                : ((IndexItem)teacher_cb.SelectedItem).id;
            letter = Char.Parse(letter_tb.Text);
            return false;
        }
    }
}