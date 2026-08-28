//PupilProgress.cs
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace School
{
    public partial class PupilProgress : Form
    {
        int pupilId;
        public PupilProgress(string pupilName, string pupilClass)
        {
            InitializeComponent();
            SetAcsDesign();
            SetEstDesign();
            name_tb.Text = pupilName;
            class_tb.Text = pupilClass;
        }
        public void Initialize(int pupilId)
        {
            this.pupilId = pupilId;
            LoadYears();
        }
        void LoadYears()
        {
            year_cb.Items.Add(new IndexItem(-1, "не выбран"));
            year_cb.SelectedIndex = 0;
            var sql = "SELECT * FROM get_pupil_est_years(@pupilId);";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@pupilId", pupilId);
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
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                switch (tabControl1.SelectedIndex)
                {
                    case 0:
                        return;
                    case 1:
                        SetEstimateChart();
                        break;
                    case 2:
                        SetAcsChart();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }
        void SetEstimateChart()
        {
            var sql = "SELECT * FROM get_pupil_years_avg(@pupilId)";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@pupilId", pupilId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    chart2.DataSource = dt;
                    chart2.Series[0].IsVisibleInLegend = false;
                    chart2.Series[0].XValueMember = "year_";
                    chart2.Series[0].YValueMembers = "avg_";
                    chart2.DataBind();
                    if (dt.Rows.Count == 0)
                    {
                        chart2.Titles[0].Text = "Данные об оценках отсутсвуют";
                        return;
                    }
                    chart2.Titles[0].Text = "Прогресс успеваемости на основе среднего балла";
                }
            }
        }
        void SetEstDesign()
        {
            chart2.Series[0].ChartType = SeriesChartType.Line;
            chart2.Series[0].LabelBackColor = Color.White;
            chart2.Series[0].LabelBorderColor = Color.Black;
            chart2.Series[0].Label = "#VAL";
        }
        void SetAcsDesign()
        {
            chart1.ChartAreas[0].Area3DStyle.Enable3D = true;
            chart1.Series[0].ChartType = SeriesChartType.Pie;
            chart1.Series[0].LabelBackColor = Color.White;
            chart1.Series[0].Label = "#PERCENT";
            chart1.Series[0].LegendText = "#VALX = #VAL";
            chart1.Series[0].IsVisibleInLegend = true;
        }
        void SetAcsChart()
        {
            var sql = "SELECT * FROM get_pupil_acs_count(@pupilId)";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@pupilId", pupilId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    chart1.DataSource = dt;
                    chart1.Series[0].XValueMember = "subject_";
                    chart1.Series[0].YValueMembers = "count_";
                    chart1.DataBind();
                    if (dt.Rows.Count == 0)
                    {
                        chart1.Titles[0].Text = "Данные о достижениях отсутсвуют";
                        return;
                    }
                    chart1.Titles[0].Text = "Анализ наклонностей ученика на основе достижений";
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            report_b.Enabled = est_b.Enabled = year_cb.SelectedIndex != 0;
        }
        private void button2_Click(object sender, EventArgs e)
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
        private void InitializeEstimates(int yearId)
        {
            var sql = "SELECT * FROM get_pupil_est_report(@yearId, @pupilId);";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@yearId", yearId);
                cmd.Parameters.AddWithValue("@pupilId", pupilId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    est_dgv.Columns.Clear();
                    est_dgv.DataSource = ds.Tables[0];
                    est_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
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
                var sql = "SELECT * FROM get_pupil_est_report(@yearId, @pupilId);";
                bool result = false;
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@yearId", yearId);
                    cmd.Parameters.AddWithValue("@pupilId", pupilId);
                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        Enabled = false;
                        Text = "Создание отчёта...";
                        result = ExcelHelp.ExportPupilEstimates(dt, filename, name_tb.Text, class_tb.Text, year_cb.SelectedItem.ToString());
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
    }
}
