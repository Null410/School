//EmployeeInfoUC
using Npgsql;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace School
{
    public partial class EmployeeInfoUC : UserControl
    {
        public int EmployeeId { get; private set; }
        public bool HasAccount { get; private set; }
        public string Login { get; set; }
        public string Role { get; set; }

        bool isAdmin, hasPhoto;
        public bool HasPhoto { get; private set; }
        public EmployeeInfoUC(bool isAdmin = false)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            hasPhoto = false;
            if (!isAdmin) RemoveLastRow();
        }
        private void RemoveLastRow()
        {
            int row = tableLayoutPanel2.RowCount - 1;
            for (int i = 0; i < tableLayoutPanel2.ColumnCount; ++i)
            {
                var control = tableLayoutPanel2.GetControlFromPosition(i, row);
                tableLayoutPanel2.Controls.Remove(control);
            }
            tableLayoutPanel2.RowStyles.RemoveAt(row);
            tableLayoutPanel2.RowCount--;
        }
        public void InitializeEmployee(int id)
        {
            string login = null;
            var sql = $"SELECT *  FROM get_employee({id})";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            using (var dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    name_tb.Text = dr.GetString(0);
                    surname_tb.Text = dr.GetString(1);
                    patronymic_tb.Text = dr.GetString(2);
                    birthday_tb.Text = dr.GetDateTime(3).ToString("dd.MM.yyyy");
                    address_tb.Text = dr.GetString(4);
                    phone_tb.Text = dr.GetString(5);
                    gender_tb.Text = dr.GetString(6);
                    email_tb.Text = dr.GetString(7);
                    if (dr.IsDBNull(8))
                    {
                        pictureBox1.Image = Properties.Resources.photo;
                    }
                    else
                    {
                        var photo = (byte[])dr.GetValue(8);
                        pictureBox1.Image = Image.FromStream(new MemoryStream(photo));
                        hasPhoto = true;
                    }
                    hiring_tb.Text = dr.GetInt32(9).ToString();
                    exp_tb.Text = dr.GetInt32(10).ToString();
                    if (!dr.IsDBNull(11)) login = dr.GetString(11);
                }
                else
                {
                    throw new Exception("Сотрудник не найден!");
                }
                HasAccount = login != null;
            }
            EmployeeId = id;
            Role = null;
            role_tb.Text = "не задана";
            login_tb.Text = "не задан";
            //поиск роли зарегистрированного пользователя
            if (HasAccount)
            {
                login_tb.Text = login;
                sql = $"SELECT get_employee_role({id})";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                var tmp = cmd.ExecuteScalar();
                if (tmp.GetType() != typeof(DBNull))
                {
                    role_tb.Text = Role = tmp.ToString();
                }
            }
            if (!isAdmin) return;
            Login = login;
        }
        public string GetRole()
        {
            switch (Role)
            {
                case "director":
                    return "Директор";
                case "headteacher":
                    return "Завуч";
                case "worker":
                    return "Сотрудник";
                default:
                    return String.Empty;
            }
        }
        public void SetAccountInfo(string login = null, string role = null)
        {
            Login = login;
            Role = role;
            HasAccount = login != null;
            login_tb.Text = HasAccount ? login : "не задан";
            role_tb.Text = role == null ? "не задана" : role;
        }
        public void ClearInfo()
        {
            name_tb.Clear();
            surname_tb.Clear();
            patronymic_tb.Clear();
            birthday_tb.Clear();
            address_tb.Clear();
            phone_tb.Clear();
            gender_tb.Clear();
            email_tb.Clear();
            pictureBox1.Image = Properties.Resources.photo;
            hiring_tb.Clear();
            exp_tb.Clear();
            EmployeeId = -1;
            HasAccount = false;
            Login = null;
            if (!isAdmin) return;
            login_tb.Clear();
            role_tb.Clear();
        }
        public EmployeeParams GetParams()
        {
            return new EmployeeParams()
            {
                Name = name_tb.Text,
                Surname = surname_tb.Text,
                Patronymic = patronymic_tb.Text,
                Birthday = DateTime.Parse(birthday_tb.Text),
                AddressJob = address_tb.Text,
                Phone = phone_tb.Text,
                Gender = gender_tb.Text == "женский",
                Email = email_tb.Text,
                Hiring = Int32.Parse(hiring_tb.Text),
                Experience = Int32.Parse(exp_tb.Text),
                Photo = hasPhoto ? pictureBox1.Image : null
            };
        }
    }
}
