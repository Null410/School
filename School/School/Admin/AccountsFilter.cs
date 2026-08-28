//AccountsFilter.cs
using System;
using System.Windows.Forms;

namespace School
{
    public partial class AccountsFilter : Form
    {
        public AccountFP AccountFP { get; private set; }
        public AccountsFilter()
        {
            InitializeComponent();
            AccountFP = null;
            role_cb.SelectedIndex = 0;
            yes_rb.Checked = true;
        }
        void SetReg(bool isReg = true)
        {
            login_tb.Enabled = role_cb.Enabled = isReg;
            if (!isReg)
            {
                role_cb.SelectedIndex = 0;
            }
        }
        private void no_rb_CheckedChanged(object sender, EventArgs e)
        {
            SetReg(!no_rb.Checked);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            AccountFP = new AccountFP();
            if (yes_rb.Checked)
            {
                AccountFP.SetRegFP(login_tb.Text.Trim(),
                    role_cb.SelectedIndex != 0
                    ? role_cb.SelectedItem.ToString()
                    : null);
            }
            DialogResult = DialogResult.OK;
        }
    }
    public class AccountFP
    {
        public string Login { get; private set; }
        public string Role { get; private set; }
        public bool IsReg { get; private set; }
        public AccountFP()
        {
            Login = null;
            Role = null;
            IsReg = false;
        }
        public void SetRegFP(string login, string role)
        {
            IsReg = true;
            if (login.Length != 0) Login = login;
            Role = role;
        }
    }
}
