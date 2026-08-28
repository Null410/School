//EmployeeAddUpdate.cs
using Npgsql;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace School
{
    public partial class EmployeeAddUpdate : Form
    {
        EmployeeParams employeeParams;
        string PhotoPath;
        int employeeId;
        public bool IsPhotoChange { get; private set; }
        public EmployeeAddUpdate()
        {
            InitializeComponent();
            year_nud.Maximum = DateTime.Now.Year;
            SetDefault();
            employee_b.Click += add_Click;
            employee_b.Text = "Добавить сотрудника";
            Text = "Добавление сотрудника";
            delete_photo_b.Enabled = false;
            delete_photo_b.Click += clear_photo_Click;
            photo_b.Click += add_photo_Click;
            PhotoPath = null;
            pictureBox1.Image = Properties.Resources.photo;
            employeeParams = null;
        }
        public EmployeeAddUpdate(EmployeeParams employeeParams, int employeeId)
        {
            InitializeComponent();
            year_nud.Maximum = DateTime.Now.Year;
            IsPhotoChange = false;
            this.employeeParams = employeeParams;
            this.employeeId = employeeId;
            PhotoPath = null;
            InitializeParams(employeeParams);
            employee_b.Click += update_Click;
            employee_b.Text = "Изменить данные сотрудника";
            Text = "Изменение данных сотрудника";
            delete_photo_b.Click += delete_photo_Click;
            photo_b.Click += update_photo_Click;
        }
        void InitializeParams(EmployeeParams employeeParams)
        {
            surname_tb.Text = employeeParams.Surname;
            name_tb.Text = employeeParams.Name;
            patronymic_tb.Text = employeeParams.Patronymic;
            birthday_dtp.Value = employeeParams.GetBirthdayDate();
            gender_cb.SelectedIndex = employeeParams.Gender.Value ? 1 : 0;
            email_tb.Text = employeeParams.Email;
            address_tb.Text = employeeParams.AddressJob;
            phone_tb.Text = employeeParams.Phone;
            year_nud.Value = employeeParams.Hiring;
            exp_nud.Value = employeeParams.Experience;
            var hasPhoto = employeeParams.Photo != null;
            delete_photo_b.Enabled = hasPhoto;
            pictureBox1.Image = hasPhoto
                ? employeeParams.Photo
                : Properties.Resources.photo;
        }
        private void SetDefault()
        {
            year_nud.Value = DateTime.Today.Year;
            exp_nud.Value = 0;
            birthday_dtp.Value = DateTime.Today.AddYears(-21);
            gender_cb.SelectedIndex = 0;
            birthday_dtp.MaxDate = DateTime.Today.AddYears(-1);
        }
        private void add_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "INSERT INTO employees(name, surname, patronymic," +
                " birthday, gender, address, phone, email, hiring, experience";
            int photoId = 0;
            NpgsqlCommand cmd;
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                bool hasPhoto = PhotoPath != null;
                if (hasPhoto)
                {
                    //добавить фото
                    photoId = AddPhoto(transaction);
                    sql += $", photo_id";
                }
                sql += ") VALUES(@name, @surname, @patronymic," +
                    " @birthday::correct_date, @gender, @address, @phone, @email, @hiring, @experience";
                sql += hasPhoto ? ", @photo_id);" : ");";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                cmd.Parameters.AddWithValue("@name", employeeParams.Name);
                cmd.Parameters.AddWithValue("@surname", employeeParams.Surname);
                cmd.Parameters.AddWithValue("@patronymic", employeeParams.Patronymic);
                cmd.Parameters.AddWithValue("@birthday", employeeParams.GetBirthday());
                cmd.Parameters.AddWithValue("@gender", employeeParams.Gender);
                cmd.Parameters.AddWithValue("@address", employeeParams.AddressJob);
                cmd.Parameters.AddWithValue("@phone", employeeParams.Phone);
                cmd.Parameters.AddWithValue("@email", employeeParams.Email);
                cmd.Parameters.AddWithValue("@hiring", employeeParams.Hiring);
                cmd.Parameters.AddWithValue("@experience", employeeParams.Experience);
                if (hasPhoto)
                {
                    cmd.Parameters.AddWithValue("@photo_id", photoId);
                }
                cmd.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                if (transaction != null) transaction.Rollback();
                return;
            }
            DialogResult = DialogResult.OK;
        }
        int AddPhoto(NpgsqlTransaction transaction)
        {
            var sqlPhoto = "SELECT nextval('photos_id_seq');";
            var cmd = new NpgsqlCommand(sqlPhoto, Database.GetInstance().connection, transaction);
            try
            {
                int photoId = Convert.ToInt32(cmd.ExecuteScalar());
                sqlPhoto = $"INSERT INTO photos(id, photo) VALUES ({photoId}, @Image);";
                using (FileStream pgFileStream = new FileStream(PhotoPath, FileMode.Open, FileAccess.Read))
                {
                    using (BinaryReader pgReader = new BinaryReader(new BufferedStream(pgFileStream)))
                    {
                        cmd = new NpgsqlCommand();
                        byte[] ImgByteA = pgReader.ReadBytes(Convert.ToInt32(pgFileStream.Length));
                        cmd.CommandText = sqlPhoto;
                        cmd.Connection = Database.GetInstance().connection;
                        NpgsqlParameter param = cmd.CreateParameter();
                        param.ParameterName = "@Image";
                        param.NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Bytea;
                        param.Value = ImgByteA;
                        cmd.Parameters.Add(param);
                        cmd.Transaction = transaction;
                        cmd.ExecuteNonQuery();
                    }
                }
                return photoId;
            }
            finally
            {
                cmd?.Cancel();
            }
        }
        bool IsEmptyParams()
        {
            employeeParams = new EmployeeParams()
            {
                Surname = surname_tb.Text.Trim(),
                Name = name_tb.Text.Trim(),
                Patronymic = patronymic_tb.Text.Trim(),
                Birthday = birthday_dtp.Value,
                Gender = gender_cb.SelectedItem.ToString() == "женский",
                AddressJob = address_tb.Text.Trim(),
                Phone = phone_tb.Text.Trim(),
                Email = email_tb.Text.Trim(),
                Hiring = ((int)year_nud.Value),
                Experience = ((int)exp_nud.Value)
            };
            if (employeeParams.IsEmptyParams())
            {
                MessageBox.Show("Не все параметры заполнены!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        private void add_photo_Click(object sender, EventArgs e)
        {
            var openFD = new OpenFileDialog();
            //выбрать и установить
            openFD.Filter = "Images (*.BMP;*.JPG;*.PNG)|*.BMP;*.JPG;*.PNG;|" +
                "All files (*.*)|*.*";
            openFD.Multiselect = false;
            openFD.Title = "Выбор фото сотрудника";
            var result = openFD.ShowDialog();
            if (result == DialogResult.OK)
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(openFD.FileName);
                    PhotoPath = openFD.FileName;
                    delete_photo_b.Enabled = true;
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
        private void clear_photo_Click(object sender, EventArgs e)
        {
            PhotoPath = null;
            pictureBox1.Image = Properties.Resources.photo;
            delete_photo_b.Enabled = false;
        }
        private void delete_photo_Click(object sender, EventArgs e)
        {
            NpgsqlCommand cmd = null;
            try
            {
                var sql = "UPDATE employees SET photo_id = null WHERE id = @id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", employeeId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                cmd?.Cancel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Фото удалено!",
                   "Успешно",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
            pictureBox1.Image = Properties.Resources.photo;
        }
        private void update_photo_Click(object sender, EventArgs e)
        {
            //выбрать и обновить в бд
            var photo = pictureBox1.Image;
            NpgsqlTransaction transaction = null;
            NpgsqlCommand cmd = null;
            try
            {
                var openFD = new OpenFileDialog();
                //выбрать и установить
                openFD.Filter = "Images (*.BMP;*.JPG;*.PNG)|*.BMP;*.JPG;*.PNG;|" +
                    "All files (*.*)|*.*";
                openFD.Multiselect = false;
                openFD.Title = "Выбор фото сотрудника";
                var result = openFD.ShowDialog();
                if (result != DialogResult.OK) return;

                pictureBox1.Image = Image.FromFile(openFD.FileName);
                PhotoPath = openFD.FileName;
                delete_photo_b.Enabled = true;
                transaction = Database.GetInstance().connection.BeginTransaction();
                //добавить новое фото
                int photoId = AddPhoto(transaction);
                var sql = "UPDATE employees SET photo_id = @photo_id WHERE id = @id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                cmd.Parameters.AddWithValue("@photo_id", photoId);
                cmd.Parameters.AddWithValue("@id", employeeId);
                cmd.ExecuteNonQuery();
                transaction.Commit();
                IsPhotoChange = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                if (transaction != null) transaction.Rollback();
                cmd?.Cancel();
                pictureBox1.Image = photo;
                return;
            }
            MessageBox.Show("Фото изменено!",
                   "Успешно",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
        }
        private void update_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "UPDATE employees SET name = @name," +
                " surname = @surname, patronymic = @patronymic," +
                " birthday = @birthday::correct_date, gender = @gender," +
                " address = @address, phone = @phone," +
                " email = @email, hiring = @hiring, experience = @experience" +
                " WHERE id = @id;";
            try
            {
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@name", employeeParams.Name);
                    cmd.Parameters.AddWithValue("@surname", employeeParams.Surname);
                    cmd.Parameters.AddWithValue("@patronymic", employeeParams.Patronymic);
                    cmd.Parameters.AddWithValue("@birthday", employeeParams.GetBirthday());
                    cmd.Parameters.AddWithValue("@gender", employeeParams.Gender);
                    cmd.Parameters.AddWithValue("@address", employeeParams.AddressJob);
                    cmd.Parameters.AddWithValue("@phone", employeeParams.Phone);
                    cmd.Parameters.AddWithValue("@email", employeeParams.Email);
                    cmd.Parameters.AddWithValue("@hiring", employeeParams.Hiring);
                    cmd.Parameters.AddWithValue("@experience", employeeParams.Experience);
                    cmd.Parameters.AddWithValue("@id", employeeId);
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
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(Char.IsDigit(e.KeyChar) || Char.IsControl(e.KeyChar));
        }
        private void birthday_dtp_ValueChanged(object sender, EventArgs e)
        {
            year_nud.Minimum = birthday_dtp.Value.Year;
            exp_nud.Maximum = DateTime.Today.Year - birthday_dtp.Value.Year - 1;
        }
    }
}
