//Authorization.cs
using Npgsql;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace School
{
    public partial class Authorization : Form
    {
        Main mainForm;
        public Authorization()
        {
            InitializeComponent();
            progressBar.Hide();
            mainForm = new Main();
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            string login = login_tb.Text.Trim();
            string password = password_tb.Text.Trim();
            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }

            string server, database;
            int port;
            try
            {
                GetParams(out server, out port, out database);
            }
            catch (Exception)
            {
                MessageBox.Show("Файл параметров не найден или повреждён!",
                           "Ошибка",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Error);
                return;
            }

            Database.SetParameters(login, password, database, server, port);
            progressBar.Show();
            bool isLogin = await Task.Run(() => TryLogin(login));
            progressBar.Hide();
            if (!isLogin)
            {
                return;
            }
            Hide();
            login_tb.Clear();
            password_tb.Clear();
            checkBox1.Checked = false;
            mainForm.ShowDialog();
            Database.GetInstance().Clear();
            Show();
        }

        void GetParams(out string server, out int port, out string database)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources\\conn.xml");
            using (var rdr = XmlReader.Create(filePath))
            {
                rdr.ReadToFollowing("connection");
                rdr.ReadToFollowing("server");
                server = rdr.ReadElementContentAsString();
                rdr.ReadToFollowing("port");
                port = rdr.ReadElementContentAsInt();
                rdr.ReadToFollowing("database");
                database = rdr.ReadElementContentAsString();
            }
        }
        bool TryLogin(string login)
        {
            NpgsqlCommand cmd = null;
            try
            {
                RoleInfo roleInfo;
                var sql = "SELECT rolsuper FROM pg_roles WHERE rolname = CURRENT_USER;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                if (!Convert.ToBoolean(cmd.ExecuteScalar()))
                {
                    sql = "SELECT * FROM current_user_role;";
                    cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                    var role = cmd.ExecuteScalar();
                    if (role == null)
                    {
                        Database.GetInstance().Clear();
                        throw new Exception("Пользователь не найден!");
                    }
                    roleInfo = new RoleInfo(login, (string)role);
                }
                else
                {
                    roleInfo = new RoleInfo(login);
                }
                mainForm = new Main();
                mainForm.Initialize(roleInfo);
            }
            catch (NpgsqlException)
            {
                MessageBox.Show($"Проверьте данные и повторите попытку!\n",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Что-то пошло не так!\n" + ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                return false;
            }
            finally
            {
                cmd?.Cancel();
            }
            return true;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            password_tb.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
    public class RoleInfo
    {
        public string Role { get; private set; }
        public string Login { get; private set; }
        public RoleInfo(string login, string role = null)
        {
            Role = role;
            Login = login;
        }
    }
}
