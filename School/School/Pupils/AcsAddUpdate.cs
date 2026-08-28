//AcsAddUpdate.sc
using Npgsql;
using System;
using System.Windows.Forms;

namespace School
{
    public partial class AcsAddUpdate : Form
    {
        readonly int id;
        readonly int pupilId;
        public AcsAddUpdate(int pupilId, int acsId = 0)
        {
            InitializeComponent();
            LoadParams(pupilId);
            this.pupilId = pupilId;
            this.id = acsId;
            if (acsId == 0)
            {
                button.Click += add_Click;
                button.Text = "Добавить достижение";
                Text = "Добавление достижения";
                return;
            }
            button.Click += update_Click;
            button.Text = "Изменить достижение";
            Text = "Изменение достижения ученика";
            InitializeParams(acsId);
        }
        void InitializeParams(int id)
        {
            int subjectId, teacherId, stageId, contestId, yearId;
            try
            {
                var sql = "SELECT teacher_id, stage_id, contest_id, year_id, place," +
                " (SELECT subject_id FROM teachers t WHERE t.id = a.teacher_id)" +
                " FROM achievements a" +
                " WHERE a.id = @id;";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            teacherId = rd.GetInt32(0);
                            stageId = rd.GetInt32(1);
                            contestId = rd.GetInt32(2);
                            yearId = rd.GetInt32(3);
                            place_nud.Value = rd.GetInt32(4);
                            subjectId = rd.GetInt32(5);
                        }
                        else
                        {
                            throw new Exception("Достижение не найдено!");
                        }
                    }
                }
                //предмет
                SelectIndex(sbj_cb, subjectId);
                //учитель
                SelectIndex(teacher_cb, teacherId);
                SelectIndex(year_cb, yearId);
                SelectIndex(contest_cb, contestId);
                SelectIndex(stage_cb, stageId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        void SelectIndex(ComboBox cb, int id)
        {
            foreach (var item in cb.Items)
            {
                if (((IndexItem)item).id == id)
                {
                    cb.SelectedItem = item;
                    break;
                }
            }
        }
        void LoadTeachers(int sbjId)
        {
            teacher_cb.Items.Clear();
            teacher_cb.Items.Add(new FormatIndexItem(-1, "не выбран"));
            teacher_cb.SelectedIndex = 0;
            try
            {
                string sql;
                //teachers
                sql = "SELECT id_, CONCAT(surname_, ' ', name_, ' ', patronymic_)" +
                    " FROM teachers_" +
                    " WHERE subject_id_ = @sbjId;";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@sbjId", sbjId);
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var teacher = new FormatIndexItem(rd.GetInt32(0), rd.GetString(1));
                            teacher_cb.Items.Add(teacher);
                        }
                    }
                }
                teacher_cb.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        void LoadParams(int pupilId)
        {
            var item = new IndexItem(-1, "не выбран");
            teacher_cb.Items.Add(new FormatIndexItem(item.id, item.value));
            sbj_cb.Items.Add(item);
            contest_cb.Items.Add(item);
            year_cb.Items.Add(item);
            stage_cb.Items.Add(item);

            sbj_cb.SelectedIndex = year_cb.SelectedIndex =
                contest_cb.SelectedIndex = teacher_cb.SelectedIndex =
                stage_cb.SelectedIndex = 0;
            NpgsqlCommand cmd = null;
            try
            {
                string sql;
                //years > года рождения ученика
                sql = "SELECT id, academic FROM years" +
                    " WHERE academic > (SELECT date_part('year', birthday)" +
                    " FROM pupils" +
                    " WHERE id = @pupilId LIMIT 1);";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@pupilId", pupilId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        int academic = rd.GetInt32(1);
                        var year = new IndexItem(rd.GetInt32(0), $"{academic}-{academic + 1}");
                        year_cb.Items.Add(year);
                    }
                }
                //конкурсы
                sql = "SELECT id, contest FROM contests;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var contest = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        contest_cb.Items.Add(contest);
                    }
                }
                //Этапы
                sql = "SELECT id, stage FROM stages;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var stage = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        stage_cb.Items.Add(stage);
                    }
                }
                //Предметы
                sql = "SELECT DISTINCT(s.id), subject FROM subjects s JOIN teachers t ON subject_id = s.id;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var sbj = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        sbj_cb.Items.Add(sbj);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cmd?.Cancel();
                Close();
            }
        }
        private void add_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "INSERT INTO achievements(year_id," +
                " pupil_id, teacher_id, contest_id, stage_id, place)" +
                " VALUES(@year_id, @pupil_id, @teacher_id, @contest_id, @stage_id, @place);";
            try
            {

                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@year_id", ((IndexItem)year_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@pupil_id", pupilId);
                    cmd.Parameters.AddWithValue("@teacher_id", ((IndexItem)teacher_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@contest_id", ((IndexItem)contest_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@stage_id", ((IndexItem)stage_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@place", (int)place_nud.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            DialogResult = DialogResult.OK;
        }
        bool IsEmptyParams()
        {
            if (year_cb.SelectedIndex == 0 || contest_cb.SelectedIndex == 0
                || stage_cb.SelectedIndex == 0 || sbj_cb.SelectedIndex == 0
                || teacher_cb.SelectedIndex == 0)
            {
                MessageBox.Show("Не все параметры заполнены!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        private void update_Click(object sender, EventArgs e)
        {
            if (IsEmptyParams()) return;
            string sql = "UPDATE achievements SET year_id = @year_id," +
                " teacher_id = @teacher_id," +
                " contest_id = @contest_id, stage_id = @stage_id," +
                " place = @place" +
                " WHERE id = @id;";
            try
            {
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@year_id", ((IndexItem)year_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@teacher_id", ((IndexItem)teacher_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@contest_id", ((IndexItem)contest_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@stage_id", ((IndexItem)stage_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@place", (int)place_nud.Value);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так:" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            DialogResult = DialogResult.OK;
        }
        private void sbj_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sbj_cb.SelectedIndex == 0)
            {
                teacher_cb.SelectedIndex = 0;
                teacher_cb.Enabled = false;
                return;
            }
            LoadTeachers(((IndexItem)sbj_cb.SelectedItem).id);
        }
    }
}
