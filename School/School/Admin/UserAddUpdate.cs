//UserAddUpdate.cs
using System;
using System.Windows.Forms;

namespace School
{
    public partial class UserAddUpdate : Form
    {
        public string Login { get; private set; }
        public string Role { get; private set; }
        public string Password { get; private set; }
        public UserAddUpdate()
        {
            InitializeComponent();
            role_cb.SelectedIndex = 0;
            Text = "Регистрация пользователя";
            button.Text = "Зарегистрировать пользователя";
            RemoveLastRow();
            Height -= 20;
        }
        public UserAddUpdate(string login, string role)
        {
            InitializeComponent();
            Text = "Изменение данных пользователя";
            button.Text = "Изменить данные";
            SetPassEnabled();
            login_tb.Text = login;
            role_cb.SelectedItem = role;
            if (role_cb.SelectedIndex == -1)
            {
                role_cb.SelectedIndex = 0;
            }
        }
        private void SetPassEnabled(bool isEnabled = false)
        {
            pass_tb.Enabled = show_pass_cb.Enabled = isEnabled;
            show_pass_cb.Checked = false;
            pass_tb.Clear();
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
        private void show_pass_cb_CheckedChanged(object sender, EventArgs e)
        {
            pass_tb.UseSystemPasswordChar = !show_pass_cb.Checked;
        }
        private void pass_update_cb_CheckedChanged(object sender, EventArgs e)
        {
            SetPassEnabled(pass_update_cb.Checked);
        }
        private void button_Click(object sender, EventArgs e)
        {
            Login = login_tb.Text.Trim();
            Role = role_cb.SelectedItem.ToString();
            Password = null;
            bool tmp = Login.Length == 0;
            if (pass_tb.Enabled)
            {
                Password = pass_tb.Text.Trim();
                Password = Password.Replace("'", String.Empty);
                tmp = tmp || Password.Length == 0;
            }
            if (tmp)
            {
                MessageBox.Show("Не все параметры заполнены!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
        }
        private void pass_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = e.KeyChar.ToString() == "'";
        }
    }
}
