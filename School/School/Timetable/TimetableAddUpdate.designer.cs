namespace School
{
    partial class TimetableAddUpdate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.day_cb = new System.Windows.Forms.ComboBox();
            this.lesson_cb = new System.Windows.Forms.ComboBox();
            this.sbj_cb = new System.Windows.Forms.ComboBox();
            this.teacher_cb = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.classroom_cb = new System.Windows.Forms.ComboBox();
            this.button = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.day_cb, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lesson_cb, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.sbj_cb, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.teacher_cb, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.classroom_cb, 1, 4);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(299, 167);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Урок:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Учитель:";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "День недели:";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Предмет:";
            // 
            // day_cb
            // 
            this.day_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.day_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.day_cb.FormattingEnabled = true;
            this.day_cb.Location = new System.Drawing.Point(93, 6);
            this.day_cb.Name = "day_cb";
            this.day_cb.Size = new System.Drawing.Size(203, 21);
            this.day_cb.TabIndex = 4;
            // 
            // lesson_cb
            // 
            this.lesson_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lesson_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lesson_cb.FormattingEnabled = true;
            this.lesson_cb.Location = new System.Drawing.Point(93, 39);
            this.lesson_cb.Name = "lesson_cb";
            this.lesson_cb.Size = new System.Drawing.Size(203, 21);
            this.lesson_cb.TabIndex = 4;
            // 
            // sbj_cb
            // 
            this.sbj_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.sbj_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sbj_cb.FormattingEnabled = true;
            this.sbj_cb.Location = new System.Drawing.Point(93, 72);
            this.sbj_cb.Name = "sbj_cb";
            this.sbj_cb.Size = new System.Drawing.Size(203, 21);
            this.sbj_cb.TabIndex = 4;
            this.sbj_cb.SelectedIndexChanged += new System.EventHandler(this.sbj_cb_SelectedIndexChanged);
            // 
            // teacher_cb
            // 
            this.teacher_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.teacher_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.teacher_cb.FormattingEnabled = true;
            this.teacher_cb.Location = new System.Drawing.Point(93, 105);
            this.teacher_cb.Name = "teacher_cb";
            this.teacher_cb.Size = new System.Drawing.Size(203, 21);
            this.teacher_cb.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 143);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Кабинет:";
            // 
            // classroom_cb
            // 
            this.classroom_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.classroom_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.classroom_cb.FormattingEnabled = true;
            this.classroom_cb.Location = new System.Drawing.Point(93, 139);
            this.classroom_cb.Name = "classroom_cb";
            this.classroom_cb.Size = new System.Drawing.Size(203, 21);
            this.classroom_cb.TabIndex = 4;
            // 
            // button
            // 
            this.button.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button.Location = new System.Drawing.Point(6, 185);
            this.button.Name = "button";
            this.button.Size = new System.Drawing.Size(299, 23);
            this.button.TabIndex = 11;
            this.button.UseVisualStyleBackColor = true;
            // 
            // TimetableAddUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(312, 216);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.button);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MinimumSize = new System.Drawing.Size(300, 250);
            this.Name = "TimetableAddUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "-";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox day_cb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox classroom_cb;
        private System.Windows.Forms.ComboBox lesson_cb;
        private System.Windows.Forms.ComboBox sbj_cb;
        private System.Windows.Forms.ComboBox teacher_cb;
    }
}