namespace School
{
    partial class EmployeeFilter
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
            this.sbj_cb = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.year_cb = new System.Windows.Forms.CheckBox();
            this.exp_cb = new System.Windows.Forms.CheckBox();
            this.year_to_nud = new System.Windows.Forms.NumericUpDown();
            this.exp_to_nud = new System.Windows.Forms.NumericUpDown();
            this.exp_from_nud = new System.Windows.Forms.NumericUpDown();
            this.year_from_nud = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.year_to_nud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exp_to_nud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exp_from_nud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.year_from_nud)).BeginInit();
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
            this.gender_cb.Location = new System.Drawing.Point(72, 59);
            this.gender_cb.Name = "gender_cb";
            this.gender_cb.Size = new System.Drawing.Size(312, 21);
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
            this.tableLayoutPanel2.Controls.Add(this.label14, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.gender_cb, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.sbj_cb, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label12, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.year_cb, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.exp_cb, 5, 1);
            this.tableLayoutPanel2.Controls.Add(this.year_to_nud, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.exp_to_nud, 4, 1);
            this.tableLayoutPanel2.Controls.Add(this.exp_from_nud, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.year_from_nud, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.label3, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label4, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.label5, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label6, 3, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 12);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(387, 112);
            this.tableLayoutPanel2.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(3, 35);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(59, 13);
            this.label14.TabIndex = 1;
            this.label14.Text = "Стаж, лет:";
            // 
            // sbj_cb
            // 
            this.sbj_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.SetColumnSpan(this.sbj_cb, 5);
            this.sbj_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sbj_cb.FormattingEnabled = true;
            this.sbj_cb.Location = new System.Drawing.Point(72, 87);
            this.sbj_cb.Name = "sbj_cb";
            this.sbj_cb.Size = new System.Drawing.Size(312, 21);
            this.sbj_cb.TabIndex = 4;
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
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Предмет:";
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 7);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(63, 13);
            this.label12.TabIndex = 1;
            this.label12.Text = "Год найма:";
            // 
            // year_cb
            // 
            this.year_cb.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.year_cb.AutoSize = true;
            this.year_cb.Location = new System.Drawing.Point(369, 7);
            this.year_cb.Name = "year_cb";
            this.year_cb.Size = new System.Drawing.Size(15, 14);
            this.year_cb.TabIndex = 14;
            this.year_cb.UseVisualStyleBackColor = true;
            this.year_cb.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // exp_cb
            // 
            this.exp_cb.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.exp_cb.AutoSize = true;
            this.exp_cb.Location = new System.Drawing.Point(369, 35);
            this.exp_cb.Name = "exp_cb";
            this.exp_cb.Size = new System.Drawing.Size(15, 14);
            this.exp_cb.TabIndex = 14;
            this.exp_cb.UseVisualStyleBackColor = true;
            this.exp_cb.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // year_to_nud
            // 
            this.year_to_nud.Enabled = false;
            this.year_to_nud.Location = new System.Drawing.Point(245, 3);
            this.year_to_nud.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.year_to_nud.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.year_to_nud.Name = "year_to_nud";
            this.year_to_nud.Size = new System.Drawing.Size(118, 20);
            this.year_to_nud.TabIndex = 4;
            this.year_to_nud.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.year_to_nud.ValueChanged += new System.EventHandler(this.year_to_nud_ValueChanged);
            // 
            // exp_to_nud
            // 
            this.exp_to_nud.Enabled = false;
            this.exp_to_nud.Location = new System.Drawing.Point(245, 31);
            this.exp_to_nud.Name = "exp_to_nud";
            this.exp_to_nud.Size = new System.Drawing.Size(118, 20);
            this.exp_to_nud.TabIndex = 5;
            this.exp_to_nud.ValueChanged += new System.EventHandler(this.exp_to_nud_ValueChanged);
            // 
            // exp_from_nud
            // 
            this.exp_from_nud.Enabled = false;
            this.exp_from_nud.Location = new System.Drawing.Point(96, 31);
            this.exp_from_nud.Name = "exp_from_nud";
            this.exp_from_nud.Size = new System.Drawing.Size(118, 20);
            this.exp_from_nud.TabIndex = 5;
            this.exp_from_nud.ValueChanged += new System.EventHandler(this.exp_from_nud_ValueChanged);
            // 
            // year_from_nud
            // 
            this.year_from_nud.Enabled = false;
            this.year_from_nud.Location = new System.Drawing.Point(96, 3);
            this.year_from_nud.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.year_from_nud.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.year_from_nud.Name = "year_from_nud";
            this.year_from_nud.Size = new System.Drawing.Size(118, 20);
            this.year_from_nud.TabIndex = 4;
            this.year_from_nud.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.year_from_nud.ValueChanged += new System.EventHandler(this.year_from_nud_ValueChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(72, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "от";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(220, 7);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "до";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(72, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "от";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(220, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "до";
            // 
            // button5
            // 
            this.button5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button5.Location = new System.Drawing.Point(6, 132);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(384, 23);
            this.button5.TabIndex = 10;
            this.button5.Text = "Задать фильтр";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // EmployeeFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 163);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.button5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "EmployeeFilter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Фильтр";
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.year_to_nud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exp_to_nud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exp_from_nud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.year_from_nud)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.NumericUpDown exp_from_nud;
        private System.Windows.Forms.NumericUpDown year_from_nud;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.CheckBox year_cb;
        private System.Windows.Forms.CheckBox exp_cb;
        private System.Windows.Forms.ComboBox gender_cb;
        private System.Windows.Forms.ComboBox sbj_cb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown year_to_nud;
        private System.Windows.Forms.NumericUpDown exp_to_nud;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}