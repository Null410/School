//EmployeeFilter.cs
using Npgsql;
using System;
using System.Windows.Forms;

namespace School
{
    public partial class EmployeeFilter : Form
    {
        EmployeeFP employeeFP { get; set; }
        public EmployeeFilter()
        {
            InitializeComponent();
            SetDefault();
            LoadParams();
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            exp_from_nud.Enabled = exp_to_nud.Enabled = exp_cb.Checked;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            year_from_nud.Enabled = year_to_nud.Enabled = year_cb.Checked;
        }
        private void SetDefault()
        {
            var now = DateTime.Now.Year;
            year_to_nud.Value = now;
            year_from_nud.Value = 2000;
            year_from_nud.Minimum = 1899;
            year_to_nud.Minimum = 1900;
            year_from_nud.Maximum = now - 1;
            year_to_nud.Maximum = now;
            exp_from_nud.Minimum = 0;
            exp_to_nud.Minimum = 1;
            exp_from_nud.Maximum = 99;
            exp_to_nud.Maximum = 100;
            exp_from_nud.Value = 0;
            exp_to_nud.Value = 10;
            gender_cb.SelectedIndex = 0;
        }
        private void LoadParams()
        {
            sbj_cb.Items.Add(new IndexItem(-1, "не учитывать"));
            sbj_cb.SelectedIndex = 0;
            try
            {
                var sql = "SELECT * FROM subjects_ ORDER BY 2; ";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (NpgsqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        IndexItem item = new IndexItem(rdr.GetInt32(0), rdr.GetString(1));
                        sbj_cb.Items.Add(item);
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
            employeeFP = new EmployeeFP()
            {
                SubjectId = ((IndexItem)sbj_cb.SelectedItem).id
            };
            if (gender_cb.SelectedIndex != 0)
            {
                employeeFP.Gender = gender_cb.SelectedItem.ToString() == "женский";
            }
            if (year_cb.Checked)
            {
                employeeFP.HiringFrom = (int)year_from_nud.Value;
                employeeFP.HiringTo = (int)year_to_nud.Value;
            }
            if (exp_cb.Checked)
            {
                employeeFP.ExperienceFrom = (int)exp_from_nud.Value;
                employeeFP.ExperienceTo = (int)exp_to_nud.Value;
            }
            if (employeeFP.IsEmpty())
            {
                DialogResult = DialogResult.Cancel;
                return;
            }
            DialogResult = DialogResult.OK;
        }
        public EmployeeFP GetFilter()
        {
            return employeeFP;
        }
        private void year_to_nud_ValueChanged(object sender, EventArgs e)
        {
            year_from_nud.Maximum = year_to_nud.Value - 1;
        }
        private void year_from_nud_ValueChanged(object sender, EventArgs e)
        {
            year_to_nud.Minimum = year_from_nud.Value + 1;
        }
        private void exp_from_nud_ValueChanged(object sender, EventArgs e)
        {
            exp_to_nud.Minimum = exp_from_nud.Value + 1;
        }
        private void exp_to_nud_ValueChanged(object sender, EventArgs e)
        {
            exp_from_nud.Maximum = exp_to_nud.Value - 1;
        }
    }
    public class EmployeeFP
    {
        public int HiringFrom { get; set; }
        public int HiringTo { get; set; }
        public int ExperienceFrom { get; set; }
        public int ExperienceTo { get; set; }
        public bool? Gender { get; set; }
        public int SubjectId { get; set; }
        public EmployeeFP()
        {
            HiringFrom = HiringTo = ExperienceFrom = ExperienceTo = -1;
            Gender = null;
            SubjectId = -1;
        }
        public bool IsEmpty()
        {
            return HiringFrom == -1 && ExperienceFrom == -1 &&
                Gender == null && SubjectId == -1;
        }
    }
}
