using Npgsql;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace School
{
    public partial class UpdatePassword : Form
    {
        public UpdatePassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string old = old_tb.Text.Trim();
            string password = new_tb.Text.Trim();
            password = password.Replace("'", String.Empty);
            if (old.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Не все параметры заполнены!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }

            if (!Database.GetInstance().CheckPassword(old) || old == password)
            {
                MessageBox.Show("Проверьте данные и повторите попытку!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }

            //проверка сложности пароля
            if (!PasswordStrength(password) || Database.GetInstance().CheckLogin(password))
            {
                MessageBox.Show("Новый пароль должен состоять по крайней мере из 5 символов" +
                    " и отличатся от Вашего логина!" +
                    "\nНадежный пароль содержит символы нижнего и верхнего регистра," +
                    " а также цифры.",
                            "Ошибка: слабый пароль",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }
            var sql = $"ALTER USER CURRENT_USER WITH PASSWORD '{password}';";
            try
            {
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.ExecuteNonQuery();
                }
                Database.GetInstance().SetPassword(password);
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
        public static bool PasswordStrength(string password)
        {
            if (password.Length >= 5)
            {
                var patterns = new List<string>() { @"\d", @"[ёа-яa-z]", @"[А-ЯA-Z]" };
                foreach (var pattern in patterns)
                {
                    if (Regex.Matches(password, pattern).Count == 0)
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            new_tb.UseSystemPasswordChar = !checkBox1.Checked;
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            old_tb.UseSystemPasswordChar = !checkBox2.Checked;
        }
        private void new_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = e.KeyChar.ToString() == "'";
        }
    }
}
