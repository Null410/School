namespace School
{
    partial class PupilFilter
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
            this.gender_cb = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label14 = new System.Windows.Forms.Label();
            this.class_cb = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.birthday_cb = new System.Windows.Forms.CheckBox();
            this.benefit_cb = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.yes_rb = new System.Windows.Forms.RadioButton();
            this.no_rb = new System.Windows.Forms.RadioButton();
            this.button5 = new System.Windows.Forms.Button();
            this.from_dtp = new System.Windows.Forms.DateTimePicker();
            this.to_dtp = new System.Windows.Forms.DateTimePicker();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gender_cb
            // 
            this.gender_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.SetColumnSpan(this.gender_cb, 5);
            this.gender_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.gender_cb.FormattingEnabled = true;
            this.gender_cb.Items.AddRange(new object[] {
            "не учитывать",
            "мужской",
            "женский"});
            this.gender_cb.Location = new System.Drawing.Point(98, 59);
            this.gender_cb.Name = "gender_cb";
            this.gender_cb.Size = new System.Drawing.Size(328, 21);
            this.gender_cb.TabIndex = 4;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 6;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.from_dtp, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.label14, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.gender_cb, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.class_cb, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label12, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.birthday_cb, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.benefit_cb, 5, 1);
            this.tableLayoutPanel2.Controls.Add(this.label3, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label4, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.yes_rb, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.no_rb, 3, 1);
            this.tableLayoutPanel2.Controls.Add(this.to_dtp, 4, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 12);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(429, 112);
            this.tableLayoutPanel2.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(3, 35);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 13);
            this.label14.TabIndex = 1;
            this.label14.Text = "Наличие льгот:";
            // 
            // class_cb
            // 
            this.class_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.SetColumnSpan(this.class_cb, 5);
            this.class_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.class_cb.FormattingEnabled = true;
            this.class_cb.Location = new System.Drawing.Point(98, 87);
            this.class_cb.Name = "class_cb";
            this.class_cb.Size = new System.Drawing.Size(328, 21);
            this.class_cb.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Пол:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Класс:";
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 7);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 13);
            this.label12.TabIndex = 1;
            this.label12.Text = "Дата рождения:";
            // 
            // birthday_cb
            // 
            this.birthday_cb.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.birthday_cb.AutoSize = true;
            this.birthday_cb.Location = new System.Drawing.Point(411, 7);
            this.birthday_cb.Name = "birthday_cb";
            this.birthday_cb.Size = new System.Drawing.Size(15, 14);
            this.birthday_cb.TabIndex = 14;
            this.birthday_cb.UseVisualStyleBackColor = true;
            this.birthday_cb.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // benefit_cb
            // 
            this.benefit_cb.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.benefit_cb.AutoSize = true;
            this.benefit_cb.Location = new System.Drawing.Point(411, 35);
            this.benefit_cb.Name = "benefit_cb";
            this.benefit_cb.Size = new System.Drawing.Size(15, 14);
            this.benefit_cb.TabIndex = 14;
            this.benefit_cb.UseVisualStyleBackColor = true;
            this.benefit_cb.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(98, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "от";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(254, 7);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "до";
            // 
            // yes_rb
            // 
            this.yes_rb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.yes_rb.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.yes_rb, 2);
            this.yes_rb.Location = new System.Drawing.Point(98, 33);
            this.yes_rb.Name = "yes_rb";
            this.yes_rb.Size = new System.Drawing.Size(150, 17);
            this.yes_rb.TabIndex = 15;
            this.yes_rb.TabStop = true;
            this.yes_rb.Text = "льготы присутствуют";
            this.yes_rb.UseVisualStyleBackColor = true;
            // 
            // no_rb
            // 
            this.no_rb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.no_rb.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.no_rb, 2);
            this.no_rb.Location = new System.Drawing.Point(254, 33);
            this.no_rb.Name = "no_rb";
            this.no_rb.Size = new System.Drawing.Size(151, 17);
            this.no_rb.TabIndex = 16;
            this.no_rb.TabStop = true;
            this.no_rb.Text = "льготы отсутствуют";
            this.no_rb.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button5.Location = new System.Drawing.Point(6, 132);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(426, 23);
            this.button5.TabIndex = 10;
            this.button5.Text = "Задать фильтр";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // from_dtp
            // 
            this.from_dtp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.from_dtp.Location = new System.Drawing.Point(122, 4);
            this.from_dtp.MinDate = new System.DateTime(1901, 1, 1, 0, 0, 0, 0);
            this.from_dtp.Name = "from_dtp";
            this.from_dtp.Size = new System.Drawing.Size(126, 20);
            this.from_dtp.TabIndex = 11;
            // 
            // to_dtp
            // 
            this.to_dtp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.to_dtp.Location = new System.Drawing.Point(279, 4);
            this.to_dtp.MinDate = new System.DateTime(1901, 1, 1, 0, 0, 0, 0);
            this.to_dtp.Name = "to_dtp";
            this.to_dtp.Size = new System.Drawing.Size(126, 20);
            this.to_dtp.TabIndex = 11;
            // 
            // PupilFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(439, 163);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.button5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MinimumSize = new System.Drawing.Size(455, 197);
            this.Name = "PupilFilter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Фильтр";
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.CheckBox birthday_cb;
        private System.Windows.Forms.CheckBox benefit_cb;
        private System.Windows.Forms.ComboBox gender_cb;
        private System.Windows.Forms.ComboBox class_cb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton yes_rb;
        private System.Windows.Forms.RadioButton no_rb;
        private System.Windows.Forms.DateTimePicker from_dtp;
        private System.Windows.Forms.DateTimePicker to_dtp;
    }
}