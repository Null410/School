//AddSubjects.cs
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace School
{
    public partial class AddSubjects : Form
    {
        int employeeId;
        public bool Elementary { get; private set; }
        public AddSubjects(int employeeId)
        {
            InitializeComponent();
            this.employeeId = employeeId;
            LoadSubjects();
        }
        void LoadSubjects()
        {
            sbj_cb.Items.Add(new IndexItem(-1, "не выбран"));
            sbj_cb.SelectedIndex = 0;
            try
            {
                string sql = "SELECT id, subject FROM subjects" +
                    " WHERE id NOT IN(SELECT t.subject_id FROM teachers t" +
                                  " WHERE employee_id = @id)";
                var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@id", employeeId);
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
                Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Elementary = elementary_cb.Checked;
            if (sbj_cb.SelectedIndex == 0 && !Elementary)
            {
                MessageBox.Show("Предмет не выбран!",
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            int subjectId = ((IndexItem)sbj_cb.SelectedItem).id;
            NpgsqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction();
                //Добавить предмет, если выбран
                if (subjectId > 0)
                {
                    string sql = "INSERT INTO teachers(employee_id, subject_id) " +
                    " VALUES(@employee_id, @subject_id);";
                    using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@employee_id", employeeId);
                        cmd.Parameters.AddWithValue("@subject_id", subjectId);
                        cmd.ExecuteNonQuery();
                    }
                }
                //Добавить предметы начальной школы
                if (Elementary)
                {
                    string sql = "add_elementary";
                    using (var cmd = new NpgsqlCommand(sql, Database.GetInstance().connection, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue(employeeId);
                        cmd.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message,
                    "Ошибка",
                     MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                transaction.Rollback();
            }
        }
    }
}
