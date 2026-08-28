//BestPupils.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class BestPupils : Form
    {
        public BestPupils()
        {
            InitializeComponent();
        }
        public void Initialize()
        {
            LoadYears();
        }
        void LoadYears()
        {
            year_cb.Items.Add(new IndexItem(-1, "не выбран"));
            year_cb.SelectedIndex = 0;
            var sql = "SELECT * FROM academic_years ORDER BY 2 DESC;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var item = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        year_cb.Items.Add(item);
                    }
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            report_b.Enabled = est_b.Enabled = year_cb.SelectedIndex != 0;
        }
        private void InitializeEstimates(int yearId)
        {
            var sql = "SELECT * FROM get_best_pupils(@yearId);";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@yearId", yearId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    est_dgv.Columns.Clear();
                    est_dgv.DataSource = ds.Tables[0];
                    label3.Text = est_dgv.RowCount.ToString();
                }
            }
        }
        private void est_dgv_SelectionChanged(object sender, EventArgs e)
        {
            est_dgv.ClearSelection();
        }
        private void report_b_Click(object sender, EventArgs e)
        {
            string text = Text;
            try
            {
                int yearId = ((IndexItem)year_cb.SelectedItem).id;
                var saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel(*.xlsx)|*.xlsx";
                if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
                    return;
                // получаем выбранный файл
                string filename = saveFileDialog.FileName;
                var sql = "SELECT * FROM get_best_pupils(@yearId);";
                bool result = false;
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@yearId", yearId);
                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        Enabled = false;
                        Text = "Создание отчёта...";
                        result = ExcelHelp.ExportBestPupils(dt, filename, year_cb.SelectedItem.ToString());
                        Enabled = true;
                        Text = text;
                    }
                }
                if (result)
                {
                    MessageBox.Show("Отчет создан!",
                            "Успешно",
                             MessageBoxButtons.OK,
                             MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                        "Ошибка",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                Enabled = true;
                Text = text;
            }
        }
        private void est_b_Click(object sender, EventArgs e)
        {
            try
            {
                int yearId = ((IndexItem)year_cb.SelectedItem).id;
                InitializeEstimates(yearId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
