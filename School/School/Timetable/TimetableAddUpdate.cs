//TimetableAddUpdate.cs
using Npgsql;
using System;
using System.Windows.Forms;

namespace School
{
    public partial class TimetableAddUpdate : Form
    {
        readonly int id;
        readonly int classId;
        public TimetableAddUpdate(int classId, int ttId = 0)
        {
            InitializeComponent();
            LoadParams();
            this.classId = classId;
            this.id = ttId;
            if (ttId == 0)
            {
                button.Click += add_Click;
                button.Text = "Добавить данные расписания";
                Text = "Добавление данных расписания";
                return;
            }
            button.Click += update_Click;
            button.Text = "Изменить расписание";
            Text = "Изменение данных расписания";
            InitializeParams(ttId);
        }
        void InitializeParams(int id)
        {
            int subjectId, teacherId, classroomId, lessonId, dayId;
            try
            {
                var sql = "SELECT teacher_id, classroom_id, lesson_id, day_id," +
                " (SELECT subject_id FROM teachers t WHERE t.id = tt.teacher_id)" +
                " FROM timetable tt" +
                " WHERE tt.id = @id;";
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            teacherId = rd.GetInt32(0);
                            classroomId = rd.GetInt32(1);
                            lessonId = rd.GetInt32(2);
                            dayId = rd.GetInt32(3);
                            subjectId = rd.GetInt32(4);
                        }
                        else
                        {
                            throw new Exception("Запись расписания не найдена!");
                        }
                    }
                }
                //предмет
                SelectIndex(sbj_cb, subjectId);
                //учитель
                SelectIndex(teacher_cb, teacherId);
                SelectIndex(day_cb, dayId);
                SelectIndex(lesson_cb, lessonId);
                SelectIndex(classroom_cb, classroomId);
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
        void LoadParams()
        {
            var item = new IndexItem(-1, "не выбран");
            teacher_cb.Items.Add(new FormatIndexItem(item.id, item.value));
            sbj_cb.Items.Add(item);
            lesson_cb.Items.Add(item);
            day_cb.Items.Add(item);
            classroom_cb.Items.Add(item);

            sbj_cb.SelectedIndex = day_cb.SelectedIndex =
                lesson_cb.SelectedIndex = teacher_cb.SelectedIndex =
                classroom_cb.SelectedIndex = 0;
            NpgsqlCommand cmd = null;
            try
            {
                string sql;
                //Дни недели
                sql = "SELECT * FROM days_;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var year = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        day_cb.Items.Add(year);
                    }
                }
                //Уроки
                sql = "SELECT * FROM lessons_view_;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var contest = new IndexItem(rd.GetInt32(0), rd.GetString(1));
                        lesson_cb.Items.Add(contest);
                    }
                }
                //Кабинеты
                sql = "SELECT * FROM classrooms_;";
                cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var stage = new IndexItem(rd.GetInt32(0), rd.GetString(1)
                            + $" ({rd.GetInt32(2)} м.)");
                        classroom_cb.Items.Add(stage);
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
            string sql = "INSERT INTO timetable(day_id," +
                " teacher_id, lesson_id, classroom_id, class_id)" +
                " VALUES(@day_id, @teacher_id, @lesson_id, @classroom_id, @class_id);";
            try
            {
                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@day_id", ((IndexItem)day_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@class_id", classId);
                    cmd.Parameters.AddWithValue("@teacher_id", ((IndexItem)teacher_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@lesson_id", ((IndexItem)lesson_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@classroom_id", ((IndexItem)classroom_cb.SelectedItem).id);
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
            if (day_cb.SelectedIndex == 0 || lesson_cb.SelectedIndex == 0
                || classroom_cb.SelectedIndex == 0 || sbj_cb.SelectedIndex == 0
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
            string sql = "UPDATE timetable SET" +
                " day_id = @day_id," +
                " teacher_id = @teacher_id," +
                " lesson_id = @lesson_id," +
                " classroom_id = @classroom_id" +
                " WHERE id = @id;";
            try
            {

                using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection))
                {
                    cmd.Parameters.AddWithValue("@day_id", ((IndexItem)day_cb.SelectedItem).id);
                    //cmd.Parameters.AddWithValue("@class_id", classId);
                    cmd.Parameters.AddWithValue("@teacher_id", ((IndexItem)teacher_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@lesson_id", ((IndexItem)lesson_cb.SelectedItem).id);
                    cmd.Parameters.AddWithValue("@classroom_id", ((IndexItem)classroom_cb.SelectedItem).id);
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
