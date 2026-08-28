//PupilFilter.cs
using Npgsql;
using System;
using System.Windows.Forms;

namespace School
{
    public partial class PupilFilter : Form
    {
        public PupilFP PupilFP { get; private set; }
        public PupilFilter()
        {
            InitializeComponent();
            SetDefault();
            LoadParams();
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            yes_rb.Enabled = no_rb.Enabled = benefit_cb.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            from_dtp.Enabled = to_dtp.Enabled = birthday_cb.Checked;
        }
        private void SetDefault()
        {
            to_dtp.Value = DateTime.Now;
            from_dtp.Value = DateTime.Now.AddYears(-10);
            gender_cb.SelectedIndex = 0;
            to_dtp.Enabled = from_dtp.Enabled =
                yes_rb.Enabled = no_rb.Enabled = false;
        }
        private void LoadParams()
        {
            class_cb.Items.Add(new IndexItem(-1, "не учитывать"));
            class_cb.Items.Add(new IndexItem(0, "отсутсвует"));
            class_cb.SelectedIndex = 0;
            try
            {
                var sql = "SELECT id_, CONCAT(class_, ', ', year_) FROM classes_; ";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            IndexItem item = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                            class_cb.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            PupilFP = new PupilFP()
            {
                ClassId = ((IndexItem)class_cb.SelectedItem).id
            };
            if (gender_cb.SelectedIndex != 0)
            {
                PupilFP.Gender = gender_cb.SelectedItem.ToString() == "женский";
            }
            if (birthday_cb.Checked)
            {
                DateTime from, to;
                if (from_dtp.Value > to_dtp.Value)
                {
                    from = to_dtp.Value;
                    to = from_dtp.Value;
                }
                else
                {
                    from = from_dtp.Value;
                    to = to_dtp.Value;
                }
                PupilFP.From = from;
                PupilFP.To = to;
            }
            if (benefit_cb.Checked)
            {
                PupilFP.Benefit = yes_rb.Checked;
            }
            if (PupilFP.IsEmpty())
            {
                DialogResult = DialogResult.Cancel;
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
    public class PupilFP
    {
        public DateTime? From { private get; set; }
        public DateTime? To { private get; set; }
        public bool? Gender { get; set; }
        public bool? Benefit { get; set; }
        public int ClassId { get; set; }
        public PupilFP()
        {
            From = To = null;
            Gender = Benefit = null;
            ClassId = -1;
        }
        public bool IsEmpty()
        {
            return (From == null || To == null) && Gender == null
                && ClassId == -1 && Benefit == null;
        }
        public string GetFrom()
        {
            return From?.Date.ToString("yyyy-MM-dd");
        }
        public DateTime? GetFromDate()
        {
            return From?.Date;
        }
        public string GetTo()
        {
            return To?.Date.ToString("yyyy-MM-dd");
        }
        public DateTime? GetToDate()
        {
            return To?.Date;
        }
    }
}
