//ParentsInfoUC.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class ParentInfoUC : UserControl
    {
        public int ParentId { get; private set; }
        public ParentInfoUC()
        {
            InitializeComponent();
        }
        public void InitializeParent(int id)
        {
            var sql = "get_parent";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(id);
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    name_tb.Text = dr.GetString(0);
                    surname_tb.Text = dr.GetString(1);
                    patronymic_tb.Text = dr.GetString(2);
                    birthday_tb.Text = dr.GetDateTime(3).ToString("dd.MM.yyyy");
                    address_tb.Text = dr.GetString(4);
                    phone_tb.Text = dr.GetString(5);
                    gender_tb.Text = dr.GetString(6);
                }
                else
                {
                    throw new Exception("Родитель не найден!");
                }
                dr.Close();
                ParentId = id;
            }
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
            ParentId = -1;
        }
        public ParentParams GetParams()
        {
            return new ParentParams()
            {
                Name = name_tb.Text,
                Surname = surname_tb.Text,
                Patronymic = patronymic_tb.Text,
                Birthday = DateTime.Parse(birthday_tb.Text),
                AddressJob = address_tb.Text,
                Phone = phone_tb.Text,
                Gender = gender_tb.Text == "женский"
            };
        }
    }
}
