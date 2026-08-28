//ChartFrom.cs
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace School
{
    public partial class ChartForm : Form
    {
        public ChartForm()
        {
            InitializeComponent();
            SetAcsChart();
            chart2.Titles.Add("Статистика полученных классами достижений по уч. годам");
            chart2.Titles[0].Font = new Font("Utopia", 14);
        }
        private void SetAcsChart()
        {
            chart2.Series.Clear();
            NpgsqlCommand cmd = null;
            try
            {
                var sql = "SELECT * FROM last_years;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                var yearsId = new Queue<int>();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        yearsId.Enqueue(rdr.GetInt32(0));
                        var year = rdr.GetInt32(1);
                        chart2.Series.Add($"{year}-{year + 1} уч. год");
                    }
                }
                sql = "SELECT * FROM get_classes_acs_count(@yearId)";
                DataSet ds = new DataSet();
                chart2.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
                foreach (var series in chart2.Series)
                {
                    cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                    var yearId = yearsId.Dequeue();
                    cmd.Parameters.AddWithValue("@yearId", yearId);
                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable(yearId.ToString());
                        da.Fill(dt);
                        series.Points.DataBind(dt.AsEnumerable(), "Класс", "Количество", "");
                        series.Label = "#VAL";
                        series.LabelBackColor = Color.White;
                        series.CustomProperties = "PixelPointWidth=45, LabelStyle=Center," +
                            " PixelPointGapDepth=100";
                        series.LabelBorderColor = Color.Black;
                    }
                }
                chart2.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private Point _mousePos;
        private void chart2_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (!_mousePos.IsEmpty)
            {
                var style = chart2.ChartAreas[0].Area3DStyle;
                style.Rotation = Math.Min(180, Math.Max(-180,
                    style.Rotation - (e.Location.X - _mousePos.X)));
                style.Inclination = Math.Min(90, Math.Max(-90,
                    style.Inclination + (e.Location.Y - _mousePos.Y)));
            }
            _mousePos = e.Location;
        }
    }
}

