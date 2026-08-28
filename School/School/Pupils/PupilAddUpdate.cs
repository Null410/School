//PupilAddUpdate.cs
using Npgsql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace School
{
    public partial class PupilAddUpdate : Form
    {
        PupilParams pupilParams;
        string PhotoPath;
        int pupilId;
        List<int> parents;
        public bool IsPhotoChange { get; private set; }
        public PupilAddUpdate()
        {
            InitializeComponent();
            SetDefault();
            employee_b.Click += add_Click;
            employee_b.Text = "Добавить ученика";
            Text = "Добавление Ученика";
            delete_photo_b.Enabled = false;
            delete_photo_b.Click += clear_photo_Click;
            photo_b.Click += add_photo_Click;
            PhotoPath = null;
            pictureBox1.Image = Properties.Resources.photo;
            pupilParams = null;
            birthday_dtp.MaxDate = DateTime.Today.AddYears(-1);
            parents = new List<int>();
            LoadParams();
        }
        public PupilAddUpdate(PupilParams pupilParams, int pupilId)
        {
            InitializeComponent();
            IsPhotoChange = false;
            this.pupilParams = pupilParams;
            this.pupilId = pupilId;
            parents = new List<int>(pupilParams.Parents);
            PhotoPath = null;
            InitializeParams(pupilParams);
            employee_b.Click += update_Click;
            employee_b.Text = "Изменить данные ученика";
            Text = "Изменение данных ученика";
            delete_photo_b.Click += delete_photo_Click;
            photo_b.Click += update_photo_Click;
            LoadParams();
            LoadInfo();
        }
        void InitializeParams(PupilParams pupilParams)
        {
            surname_tb.Text = pupilParams.Surname;
            name_tb.Text = pupilParams.Name;
            patronymic_tb.Text = pupilParams.Patronymic;
            birthday_dtp.Value = pupilParams.GetBirthdayDate();
            gender_cb.SelectedIndex = pupilParams.Gender.Value ? 1 : 0;
            address_tb.Text = pupilParams.AddressJob;
            phone_tb.Text = pupilParams.Phone;

            var hasPhoto = pupilParams.Photo != null;
            delete_photo_b.Enabled = hasPhoto;
            pictureBox1.Image = hasPhoto
                ? pupilParams.Photo
                : Properties.Resources.photo;
        }
        void LoadParams()
        {
            class_cb.Items.Add(new IndexItem(0, "отсутствует"));
            parents_cb.Items.Add(new FormatIndexItem(-1, "выбор родителя"));
            class_cb.SelectedIndex = parents_cb.SelectedIndex = 0;
            var sql = "SELECT id_, CONCAT(class_ ,', ',year_) FROM classes_;";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            using (NpgsqlDataReader rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    IndexItem item = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                    class_cb.Items.Add(item);
                }
            }

            sql = "SELECT id, CONCAT(surname, ' ', name, ' ', patronymic) FROM parents" +
                    " ORDER BY 2";
            cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            using (NpgsqlDataReader rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    IndexItem item = new FormatIndexItem(rdr.GetInt32(0), rdr.GetString(1));
                    parents_cb.Items.Add(item);
                }
            }
        }
        void LoadInfo()
        {
            //класс
            if (pupilParams.ClassId > 0)
            {
                foreach (var item in class_cb.Items)
                {
                    if (((IndexItem)item).id == pupilParams.ClassId)
                    {
                        class_cb.SelectedItem = item;
                        break;
                    }
                }
            }
            //родители
            var sql = "SELECT id \"№\", CONCAT(surname, ' ', name, ' ', patronymic) \"ФИО\"," +
                " birthday \"Дата рождения\", " +
                " CASE WHEN gender THEN 'женский' ELSE 'мужской' END \"Пол\"," +
                " phone \"Номер телефона\"" +
                " FROM parents " +
                " WHERE id = ANY(@parents); ";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@parents", pupilParams.Parents);
            using (NpgsqlDataReader rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    parents_dgv.Rows.Add(rdr.GetInt32(0),
                        rdr.GetString(1),
                        rdr.GetDateTime(2).ToString("dd.MM.yyyy"),
                        rdr.GetString(3),
                        rdr.GetString(4));
                }
            }
            parents_dgv.Columns[0].AutoSizeMode =
                    parents_dgv.Columns[1].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells;
        }
        private void SetDefault()
        {
            birthday_dtp.Value = DateTime.Today.AddYears(-7);
            gender_cb.SelectedIndex = 0;
        }
        private void add_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "INSERT INTO pupils(name, surname, patronymic," +
                " birthday, gender, address, phone, parents, class_id";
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
                var classId = pupilParams.ClassId > 0 ? pupilParams.ClassId.ToString() : "null";
                sql += ") VALUES(@name, @surname, @patronymic," +
                    " @birthday::correct_date, @gender, @address, @phone, @parents," +
                    $" {classId}";
                sql += hasPhoto ? ", @photo_id);" : ");";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                cmd.Parameters.AddWithValue("@name", pupilParams.Name);
                cmd.Parameters.AddWithValue("@surname", pupilParams.Surname);
                cmd.Parameters.AddWithValue("@patronymic", pupilParams.Patronymic);
                cmd.Parameters.AddWithValue("@birthday", pupilParams.GetBirthday());
                cmd.Parameters.AddWithValue("@gender", pupilParams.Gender);
                cmd.Parameters.AddWithValue("@address", pupilParams.AddressJob);
                cmd.Parameters.AddWithValue("@phone", pupilParams.Phone);
                cmd.Parameters.AddWithValue("@parents", pupilParams.Parents);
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
            var sqlPhoto = "SELECT nextval('pupils_photos_id_seq');";
            var cmd = new NpgsqlCommand(sqlPhoto, Database.GetInstance().connection, transaction);
            int photoId = Convert.ToInt32(cmd.ExecuteScalar());
            sqlPhoto = $"INSERT INTO pupils_photos(id, photo) VALUES ({photoId}, @Image);";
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
        bool IsEmptyParams()
        {
            if (parents.Count == 0)
            {
                MessageBox.Show("Необходимо выбрать хотя бы одного родителя!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return true;
            }
            pupilParams = new PupilParams()
            {
                Surname = surname_tb.Text.Trim(),
                Name = name_tb.Text.Trim(),
                Patronymic = patronymic_tb.Text.Trim(),
                Birthday = birthday_dtp.Value,
                Benefit = checkBox1.Checked,
                Gender = gender_cb.SelectedItem.ToString() == "женский",
                AddressJob = address_tb.Text.Trim(),
                Phone = phone_tb.Text.Trim(),
                ClassId = ((IndexItem)class_cb.SelectedItem).id,
                Parents = parents.ToArray()
            };
            if (pupilParams.IsEmptyParams())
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
            openFD.Title = "Выбор фото ученика";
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
            //удалить из бд
            try
            {
                var sql = "UPDATE pupils SET photo_id = null WHERE id = @id;";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", pupilId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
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
                var sql = "UPDATE pupils SET photo_id = @photo_id WHERE id = @id;";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                cmd.Parameters.AddWithValue("@photo_id", photoId);
                cmd.Parameters.AddWithValue("@id", pupilId);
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
            var classId = pupilParams.ClassId > 0 ? pupilParams.ClassId.ToString() : "null";
            string sql = "UPDATE pupils SET name = @name," +
                " surname = @surname, patronymic = @patronymic," +
                " birthday = @birthday::correct_date, gender = @gender," +
                " address = @address, phone = @phone," +
                $" parents = @parents, class_id = {classId}" +
                " WHERE id = @id;";
            try
            {
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@name", pupilParams.Name);
                cmd.Parameters.AddWithValue("@surname", pupilParams.Surname);
                cmd.Parameters.AddWithValue("@patronymic", pupilParams.Patronymic);
                cmd.Parameters.AddWithValue("@birthday", pupilParams.GetBirthday());
                cmd.Parameters.AddWithValue("@gender", pupilParams.Gender);
                cmd.Parameters.AddWithValue("@address", pupilParams.AddressJob);
                cmd.Parameters.AddWithValue("@phone", pupilParams.Phone);
                cmd.Parameters.AddWithValue("@parents", pupilParams.Parents);
                cmd.Parameters.AddWithValue("@id", pupilId);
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
        private void button1_Click(object sender, EventArgs e)
        {
            if (parents_cb.SelectedIndex == 0) return;
            int id = ((IndexItem)parents_cb.SelectedItem).id;
            if (parents.Contains(id)) return;
            try
            {
                var sql = "SELECT id \"№\", CONCAT(surname, ' ', name, ' ', patronymic) \"ФИО\"," +
                " birthday \"Дата рождения\", " +
                " CASE WHEN gender THEN 'женский' ELSE 'мужской' END \"Пол\"," +
                " phone \"Номер телефона\"" +
                " FROM parents " +
                " WHERE id = @id ";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", id);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        parents_dgv.Rows.Add(rdr.GetInt32(0),
                            rdr.GetString(1),
                            rdr.GetDateTime(2), rdr.GetString(3));
                        parents.Add(id);
                    }
                    else
                    {
                        MessageBox.Show("Родитель не найден!", "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (parents_dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(parents_dgv.SelectedRows[0].Cells[0].Value);
            parents.Remove(id);
            parents_dgv.Rows.Remove(parents_dgv.SelectedRows[0]);
        }
    }
}
