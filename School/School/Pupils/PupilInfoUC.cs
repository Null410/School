//PupilInfoUC.cs
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace School
{
    public partial class PupilInfoUC : UserControl
    {
        public int PupilId { get; private set; }
        public int ClassId { get; private set; }
        bool benefit;
        bool hasPhoto;
        public string Name { get; private set; }
        public string Surname { get; private set; }
        public string Patronymic { get; private set; }
        public string ClassInfo { get; private set; }
        int[] parents;
        public PupilInfoUC()
        {
            InitializeComponent();
        }
        public void InitializePupil(int id)
        {
            var sql = $"get_pupil";
            var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue(id);
            var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                Name = dr.GetString(1);
                Surname = dr.GetString(0);
                Patronymic = dr.GetString(2);
                fio_tb.Text = $"{Surname} {Name} {Patronymic}";
                benefit_cb.Checked = benefit = dr.GetBoolean(3);
                ClassId = dr.IsDBNull(4) ? 0 : dr.GetInt32(4);
                birthday_tb.Text = dr.GetDateTime(5).ToString("dd.MM.yyyy");
                address_tb.Text = dr.GetString(6);
                phone_tb.Text = dr.GetString(7);
                gender_tb.Text = dr.GetString(8);
                parents = (int[])dr.GetValue(9);
                if (dr.IsDBNull(10))
                {
                    //загрузка стандартного фото
                    pictureBox1.Image = Properties.Resources.photo;
                }
                else
                {
                    var photo = (byte[])dr.GetValue(10);
                    pictureBox1.Image = Image.FromStream(new MemoryStream(photo));
                    hasPhoto = true;
                }
            }
            else
            {
                throw new Exception("Ученик не найден!");
            }
            dr.Close();
            ClassInfo = "отсутствует";
            if (ClassId > 0)
            {
                //информация класса
                sql = "SELECT class_, year_ FROM classes_ WHERE id_ = @id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", ClassId);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    class_tb.Text = dr.GetString(0);
                    year_tb.Text = dr.GetInt32(1).ToString();
                    ClassInfo = $"{class_tb.Text}, {year_tb.Text}";
                }
                else
                {
                    throw new Exception("Класс не найден!");
                }
                dr.Close();
            }
            else
            {
                class_tb.Text = year_tb.Text = "-";
            }

            sql = "SELECT id \"№\", CONCAT(surname, ' ', name, ' ', patronymic) \"ФИО\"," +
                $" phone \"Телефон\"," +
                $" CASE WHEN gender THEN 'женский' ELSE 'мужской' END \"Пол\"" +
                $" FROM parents " +
                $" WHERE id = ANY(@parents); ";
            cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
            cmd.Parameters.AddWithValue("@parents", parents);

            using (var da = new NpgsqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                parents_dgv.Columns.Clear();
                parents_dgv.DataSource = ds.Tables[0];
                parents_dgv.Columns[0].AutoSizeMode =
                    parents_dgv.Columns[1].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells;
            }
            PupilId = id;
        }
        public string GetFIO()
        {
            return fio_tb.Text;
        }
        public void ClearInfo()
        {
            fio_tb.Clear();
            birthday_tb.Clear();
            address_tb.Clear();
            phone_tb.Clear();
            gender_tb.Clear();
            benefit_cb.Checked = benefit = hasPhoto = false;
            parents_dgv.DataSource = null;
            ClassInfo = null;
            parents_dgv.Columns.Clear();
            class_tb.Clear();
            year_tb.Clear();
            PupilId = ClassId = -1;
            pictureBox1.Image = Properties.Resources.photo;
        }
        private void parents_dgv_SelectionChanged(object sender, EventArgs e)
        {
            parents_dgv.ClearSelection();
        }
        private void benefit_cb_MouseClick(object sender, MouseEventArgs e)
        {
            benefit_cb.Checked = benefit;
        }
        public PupilParams GetParams()
        {
            return new PupilParams()
            {
                Name = Name,
                Surname = Surname,
                Patronymic = Patronymic,
                Birthday = DateTime.Parse(birthday_tb.Text),
                AddressJob = address_tb.Text,
                Phone = phone_tb.Text,
                Gender = gender_tb.Text == "женский",
                Photo = hasPhoto ? pictureBox1.Image : null,
                Parents = parents,
                ClassId = ClassId,
                Benefit = benefit
            };
        }
    }
}
