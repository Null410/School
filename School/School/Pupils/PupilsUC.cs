//PupilsUC.cs
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace School
{
    public partial class PupilsUC : InitUserControl
    {
        PupilInfoUC pupilInfo;
        PupilFP pupilFP = null;
        delegate void InitPupils();
        InitPupils InitializeTable;
        public PupilsUC(bool showAllPupils = false, bool showHeadButtons = false)
        {
            InitializeComponent();
            if (showAllPupils)
            {
                InitializeTable = InitializePupils;
                //директор
                if (!showHeadButtons)
                {
                    InitClassTeacher();
                    button7.Visible = true;
                }
                return;
            }
            //классный руководитель
            InitClassTeacher();
            InitializeTable = InitializeClassPupils;
        }
        public override void Initialize()
        {
            InitializeTable();
            InitializeForm();
        }
        void InitClassTeacher()
        {
            int y = 30;
            tableLayoutPanel1.Location = new Point(tableLayoutPanel1.Location.X, tableLayoutPanel1.Location.Y + y);
            acs_dgv.Height += y;
            pupils_dgv.Height += y;
            button1.Visible = button2.Visible =
                button3.Visible = button4.Visible =
                button5.Visible = button6.Visible =
                button7.Visible = false;
            acs_dgv.SelectionChanged += acs_dgv_SelectionChanged;
        }
        void InitializeForm()
        {
            panel1.Enabled = false;
            pupilInfo = new PupilInfoUC();
            pupilInfo.Dock = DockStyle.Fill;
            panel2.Controls.Add(pupilInfo);
        }
        void InitializeClassPupils()
        {
            int classId = -1;
            //класс
            var sql = "SELECT * FROM teacher_class;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        classId = rd.GetInt32(0);
                        label1.Text = "Ученики " + rd.GetString(1) + " класса";
                    }
                }
            }

            sql = "SELECT id, CONCAT(surname, ' ', name, ' ', patronymic) FROM pupils" +
                " WHERE class_id = @classId" +
                " ORDER BY 2;";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@classId", classId);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    pupils_dgv.Columns.Clear();
                    pupils_dgv.DataSource = ds.Tables[0];
                    pupils_dgv.Columns[0].AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells;

                    pupils_dgv.Columns[0].HeaderText = "№";
                    pupils_dgv.Columns[1].HeaderText = "ФИО";
                    count_l.Text = pupils_dgv.RowCount.ToString();
                }
            }
        }
        void InitializePupils()
        {
            var cmd = new NpgsqlCommand();
            try
            {
                cmd.Connection = Database.GetInstance().connection;
                string sql, join = String.Empty, where = " WHERE TRUE";
                if (pupilFP != null)
                {
                    if (pupilFP.ClassId == 0)
                    {
                        where += " AND class_ IS NULL";
                    }
                    else
                    {
                        if (pupilFP.ClassId > 0)
                        {
                            where += " AND c_.id_ = @classId";
                            cmd.Parameters.AddWithValue("@classId", pupilFP.ClassId);
                        }
                    }

                    if (pupilFP.Gender != null)
                    {
                        where += " AND gender = @gender";
                        cmd.Parameters.AddWithValue("@gender", pupilFP.Gender);
                    }
                    if (pupilFP.GetFromDate() != null)
                    {
                        where += " AND birthday BETWEEN @From AND @To";
                        cmd.Parameters.AddWithValue("@From", pupilFP.GetFromDate());
                        cmd.Parameters.AddWithValue("@To", pupilFP.GetToDate());
                    }
                    if (pupilFP.Benefit != null)
                    {
                        where += " AND benefit = @benefit";
                        cmd.Parameters.AddWithValue("@benefit", pupilFP.Benefit);
                    }
                }
                sql = "SELECT p.id, CONCAT(surname, ' ', name, ' ', patronymic)," +
                    " CASE WHEN class_ IS NULL THEN 'отсутсвует' ELSE " +
                    " CONCAT(class_, ', ', year_) END FROM pupils p" +
                    " LEFT JOIN classes_ c_ ON c_.id_ = p.class_id" +
                      where + " ORDER BY year_ DESC, class_, 2";
                cmd.CommandText = sql;
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    pupils_dgv.Columns.Clear();
                    pupils_dgv.DataSource = ds.Tables[0];
                    pupils_dgv.Columns[0].AutoSizeMode =
                        pupils_dgv.Columns[1].AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells;

                    pupils_dgv.Columns[0].HeaderText = "№";
                    pupils_dgv.Columns[1].HeaderText = "ФИО";
                    pupils_dgv.Columns[2].HeaderText = "Класс";
                    count_l.Text = pupils_dgv.RowCount.ToString();
                }
            }
            finally
            {
                cmd?.Cancel();
            }
        }
        private void pupils_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var id = (int)pupils_dgv.Rows[e.RowIndex].Cells[0].Value;
            try
            {
                pupilInfo.InitializePupil(id);
                //достижения
                LoadAchievements(id);
                panel1.Enabled = true;
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                InitializePupils();
            }
        }
        void LoadAchievements(int id)
        {
            var sql = "SELECT * FROM get_achievements(@pupil_id)";
            using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
            {
                cmd.Parameters.AddWithValue("@pupil_id", id);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    acs_dgv.Columns.Clear();
                    acs_dgv.DataSource = ds.Tables[0];
                    acs_dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
            }
        }
        private void add_sbj_Click(object sender, EventArgs e)
        {
            using (var add = new AcsAddUpdate(pupilInfo.PupilId))
            {
                var result = add.ShowDialog();
                if (result != DialogResult.OK) return;
            }
            MessageBox.Show("Достижение добавлено ученику!",
                        "Успешно",
                         MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            try
            {
                LoadAchievements(pupilInfo.PupilId);
            }
            catch (Exception ex)
            {
                ClearPanel();
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        void ClearPanel()
        {
            panel1.Enabled = false;
            pupilInfo.ClearInfo();
            acs_dgv.DataSource = null;
            acs_dgv.Rows.Clear();
            count_l.Text = "0";
        }
        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new PupilProgress(pupilInfo.GetFIO(), pupilInfo.ClassInfo);
                form.Initialize(pupilInfo.PupilId);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            if (pupilFP != null)
            {
                button7.Text = "Фильтр";
                pupilFP = null;
                InitializePupils();
                return;
            }
            //выбор параметров
            using (var filter = new PupilFilter())
            {
                if (filter.ShowDialog() != DialogResult.OK) return;
                pupilFP = filter.PupilFP;
            }
            button7.Text = "Сбросить";
            InitializePupils();
        }
        private void delete_sbj_Click(object sender, EventArgs e)
        {
            if (acs_dgv.SelectedRows.Count == 0) return;
            var result = MessageBox.Show("Будут удалены выбранные достижения ученика." +
                "\nПродолжить удаление?",
                "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                string sql = "DELETE FROM achievements WHERE id = @id;";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction);
                foreach (DataGridViewRow row in acs_dgv.SelectedRows)
                {
                    string teacherId = row.Cells[0].Value.ToString();
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(teacherId));
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
                var tmp = acs_dgv.SelectedRows.Count > 1
                    ? "Достижения удалены!"
                    : "Достижение удалено!";
                MessageBox.Show(tmp,
                   "Успешно",
                    MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                LoadAchievements(pupilInfo.PupilId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                if (transaction != null) transaction.Rollback();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (pupils_dgv.SelectedRows.Count == 0) return;
            NpgsqlCommand cmd = null;
            try
            {
                var pupilId = pupils_dgv.SelectedRows[0].Cells[0].Value.ToString();
                var sql = $"SELECT COUNT(id) FROM achievements WHERE pupil_id = {pupilId}";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                var count = Convert.ToInt32(cmd.ExecuteScalar());
                var tmp = count > 0 ? $"Будут удалены все достижения ученика: {count} записей.\n"
                    : String.Empty;
                var result = MessageBox.Show(tmp + "Удалить ученика?",
                    "Внимание",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (result != DialogResult.Yes) return;

                sql = "DELETE FROM pupils WHERE id = @id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(pupilId));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Ученик удалён!",
                   "Успешно",
                    MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                InitializePupils();
                if (pupilId == pupilInfo.PupilId.ToString()) ClearPanel();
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
        private void button4_Click(object sender, EventArgs e)
        {
            if (acs_dgv.SelectedRows.Count == 0) return;
            int acsId = Convert.ToInt32(acs_dgv.SelectedRows[0].Cells[0].Value);
            try
            {
                using (var update = new AcsAddUpdate(pupilInfo.PupilId, acsId))
                {
                    var result = update.ShowDialog();
                    if (result != DialogResult.OK) return;
                    MessageBox.Show("Данные достижения изменены!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadAchievements(pupilInfo.PupilId);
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
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (var add = new PupilAddUpdate())
                {
                    var result = add.ShowDialog();
                    if (result != DialogResult.OK) return;
                    MessageBox.Show("Ученик добавлен!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    InitializePupils();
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
            var pupilParams = pupilInfo.GetParams();
            using (var updateEmp = new PupilAddUpdate(pupilParams, pupilInfo.PupilId))
            {
                var result = updateEmp.ShowDialog();
                if (result != DialogResult.OK && !updateEmp.IsPhotoChange) return;
                MessageBox.Show("Данные ученика изменены!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InitializePupils();
                try
                {
                    pupilInfo.InitializePupil(pupilInfo.PupilId);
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
        private void acs_dgv_SelectionChanged(object sender, EventArgs e)
        {
            acs_dgv.ClearSelection();
        }
    }
}
