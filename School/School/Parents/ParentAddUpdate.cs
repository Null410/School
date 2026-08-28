//ParentAddUpdate.cs
using Npgsql;
using System;
using System.Windows.Forms;

namespace School
{
    public partial class ParentAddUpdate : Form
    {
        ParentParams parentParams;
        int parentId;
        public bool IsPhotoChange { get; private set; }
        public ParentAddUpdate()
        {
            InitializeComponent();
            SetDefault();
            employee_b.Click += add_Click;
            employee_b.Text = "Добавить родителя";
            Text = "Добавление родителя";
            parentParams = null;
        }
        public ParentAddUpdate(ParentParams parentParams, int id)
        {
            InitializeComponent();
            IsPhotoChange = false;
            this.parentParams = parentParams;
            this.parentId = id;
            InitializeParams(parentParams);
            employee_b.Click += update_Click;
            employee_b.Text = "Изменить данные родителя";
            Text = "Изменение данных родителя";
        }
        void InitializeParams(ParentParams parentParams)
        {
            surname_tb.Text = parentParams.Surname;
            name_tb.Text = parentParams.Name;
            patronymic_tb.Text = parentParams.Patronymic;
            birthday_dtp.Value = parentParams.GetBirthdayDate();
            gender_cb.SelectedIndex = parentParams.Gender.Value ? 1 : 0;
            address_tb.Text = parentParams.AddressJob;
            phone_tb.Text = parentParams.Phone;
        }
        private void SetDefault()
        {
            birthday_dtp.Value = DateTime.Today.AddYears(-30);
            gender_cb.SelectedIndex = 0;
        }
        private void add_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "INSERT INTO parents(name, surname, patronymic," +
                " birthday, gender, phone, job) VALUES (@name, @surname," +
                " @patronymic, @birthday::correct_date, @gender, @phone, @job);";
            try
            {
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@name", parentParams.Name);
                    cmd.Parameters.AddWithValue("@surname", parentParams.Surname);
                    cmd.Parameters.AddWithValue("@patronymic", parentParams.Patronymic);
                    cmd.Parameters.AddWithValue("@birthday", parentParams.GetBirthday());
                    cmd.Parameters.AddWithValue("@gender", parentParams.Gender);
                    cmd.Parameters.AddWithValue("@job", parentParams.AddressJob);
                    cmd.Parameters.AddWithValue("@phone", parentParams.Phone);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            DialogResult = DialogResult.OK;
        }
        bool IsEmptyParams()
        {
            parentParams = new ParentParams()
            {
                Surname = surname_tb.Text.Trim(),
                Name = name_tb.Text.Trim(),
                Patronymic = patronymic_tb.Text.Trim(),
                Birthday = birthday_dtp.Value,
                Gender = gender_cb.SelectedItem.ToString() == "женский",
                AddressJob = address_tb.Text.Trim(),
                Phone = phone_tb.Text.Trim()
            };
            if (parentParams.IsEmptyParams())
            {
                MessageBox.Show("Не все параметры заполнены!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        private void update_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "UPDATE parents SET name = @name," +
                " surname = @surname, patronymic = @patronymic," +
                " birthday = @birthday::correct_date, gender = @gender," +
                " job = @job, phone = @phone" +
                " WHERE id = @id;";
            try
            {
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@name", parentParams.Name);
                cmd.Parameters.AddWithValue("@surname", parentParams.Surname);
                cmd.Parameters.AddWithValue("@patronymic", parentParams.Patronymic);
                cmd.Parameters.AddWithValue("@birthday", parentParams.GetBirthday());
                cmd.Parameters.AddWithValue("@gender", parentParams.Gender);
                cmd.Parameters.AddWithValue("@job", parentParams.AddressJob);
                cmd.Parameters.AddWithValue("@phone", parentParams.Phone);
                cmd.Parameters.AddWithValue("@id", parentId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            DialogResult = DialogResult.OK;
        }
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(Char.IsDigit(e.KeyChar) || Char.IsControl(e.KeyChar));
        }
    }
}
