//DataGridViewUC.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class DataGridViewUC : UserControl
    {
        public DataGridViewUC()
        {
            InitializeComponent();
        }
        public void InitializeTable(string sql, string headers = null, bool showFirst = true)
        {
            using (var da = new NpgsqlDataAdapter(sql, Database.GetInstance().connection))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                dgv.DataSource = ds.Tables[0];
                if (headers != null)
                {
                    var headersArr = headers.Split(',');
                    int count = Math.Min(headersArr.Length, dgv.ColumnCount);
                    for (int i = 0; i < count; ++i)
                    {
                        dgv.Columns[i].HeaderText = headersArr[i];
                    }
                }
                dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                count_l.Text = dgv.RowCount.ToString();
                dgv.Columns[0].Visible = showFirst;
            }
        }
        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            dgv.ClearSelection();
        }
    }
}
