//ParentsUC.cs
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace School
{
    public partial class ParentsUC : InitUserControl
    {
        ParentInfoUC parentInfo;
        bool isView;
        public ParentsUC(bool isView = false)
        {
            InitializeComponent();
            this.isView = isView;
        }
        public override void Initialize()
        {
            InitializeTable();
            InitializeForm();
            if (isView) InitView();
        }
        void InitView()
        {
            button3.Visible = button4.Visible = button5.Visible = false;
            int y = 30;
            tableLayoutPanel1.Location = new Point(tableLayoutPanel1.Location.X, tableLayoutPanel1.Location.Y + y);
            parents_dgv.Height += y;
        }
        void InitializeForm()
        {
            panel1.Enabled = false;
            parentInfo = new ParentInfoUC();
            parentInfo.Dock = DockStyle.Fill;
            panel2.Controls.Add(parentInfo);
        }
        void InitializeTable()
        {
            var cmd = new NpgsqlCommand();
            try
            {
                var sql = "SELECT id, CONCAT(surname, ' ', name, ' ', patronymic)" +
                    " FROM parents" +
                    " ORDER BY 2";
                cmd.Connection = Database.GetInstance().connection;
                cmd.CommandText = sql;
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    parents_dgv.Columns.Clear();
                    parents_dgv.DataSource = ds.Tables[0];
                    parents_dgv.Columns[0].AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells;
                    parents_dgv.Columns[0].HeaderText = "№";
                    parents_dgv.Columns[1].HeaderText = "ФИО";
                    count_l.Text = parents_dgv.RowCount.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cmd?.Cancel();
            }
        }
        private void pupils_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var id = (int)parents_dgv.Rows[e.RowIndex].Cells[0].Value;
            try
            {
                parentInfo.InitializeParent(id);
                //достижения
                LoadPupils(id);
                panel1.Enabled = true;
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                InitializeTable();
            }
        }
        void LoadPupils(int id)
        {
            var sql = "get_parent_pupils";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(id);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    pupils_dgv.Columns.Clear();
                    pupils_dgv.DataSource = ds.Tables[0];
                    pupils_dgv.Columns[0].HeaderText = "№";
                    pupils_dgv.Columns[1].HeaderText = "ФИО";
                    pupils_dgv.Columns[2].HeaderText = "Класс";
                    pupils_dgv.Columns[3].HeaderText = "Дата рождения";
                    pupils_dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    pup_count_l.Text = pupils_dgv.RowCount.ToString();
                }
            }
        }
        void ClearPanel()
        {
            panel1.Enabled = false;
            parentInfo.ClearInfo();
            pupils_dgv.DataSource = null;
            pupils_dgv.Rows.Clear();
            count_l.Text = "0";
            pup_count_l.Text = "0";
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (parents_dgv.SelectedRows.Count == 0) return;
            NpgsqlCommand cmd = null;
            var result = MessageBox.Show("Удалить выбранных родителей?",
                    "Внимание",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                bool isCurrent = false;
                string sql = "DELETE FROM parents WHERE id = @id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                foreach (DataGridViewRow row in parents_dgv.SelectedRows)
                {
                    int id = Convert.ToInt32(row.Cells[0].Value.ToString());
                    if (id == parentInfo.ParentId) isCurrent = true;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
                var tmp = pupils_dgv.SelectedRows.Count > 1
                    ? "Родители удалены!"
                    : "Родитель удален!";
                MessageBox.Show(tmp,
                   "Успешно",
                    MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                if (isCurrent) ClearPanel();
                InitializeTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                transaction?.Rollback();
                cmd?.Cancel();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (var add = new ParentAddUpdate())
                {
                    var result = add.ShowDialog();
                    if (result != DialogResult.OK) return;
                    MessageBox.Show("Родитель добавлен!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    InitializeTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error);
            }
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            var parentParams = parentInfo.GetParams();
            using (var updateEmp = new ParentAddUpdate(parentParams, parentInfo.ParentId))
            {
                var result = updateEmp.ShowDialog();
                if (result != DialogResult.OK && !updateEmp.IsPhotoChange) return;
                MessageBox.Show("Данные родителя изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializeTable();
                try
                {
                    parentInfo.InitializeParent(parentInfo.ParentId);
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
        private void pupils_dgv_SelectionChanged(object sender, EventArgs e)
        {
            pupils_dgv.ClearSelection();
        }
    }
}
