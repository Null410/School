namespace School
{
    partial class AcsAddUpdate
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
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.year_cb = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button = new System.Windows.Forms.Button();
            this.sbj_cb = new System.Windows.Forms.ComboBox();
            this.stage_cb = new System.Windows.Forms.ComboBox();
            this.contest_cb = new System.Windows.Forms.ComboBox();
            this.place_nud = new System.Windows.Forms.NumericUpDown();
            this.teacher_cb = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.place_nud)).BeginInit();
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
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.year_cb, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.stage_cb, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.contest_cb, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.sbj_cb, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.teacher_cb, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.place_nud, 1, 5);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(299, 192);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Конкурс:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Учитель:";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Место:";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Этап:";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Учебный год:";
            // 
            // year_cb
            // 
            this.year_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.year_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.year_cb.FormattingEnabled = true;
            this.year_cb.Location = new System.Drawing.Point(93, 5);
            this.year_cb.Name = "year_cb";
            this.year_cb.Size = new System.Drawing.Size(203, 21);
            this.year_cb.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Предмет:";
            // 
            // button
            // 
            this.button.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button.Location = new System.Drawing.Point(6, 210);
            this.button.Name = "button";
            this.button.Size = new System.Drawing.Size(299, 23);
            this.button.TabIndex = 11;
            this.button.UseVisualStyleBackColor = true;
            // 
            // sbj_cb
            // 
            this.sbj_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.sbj_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sbj_cb.FormattingEnabled = true;
            this.sbj_cb.Location = new System.Drawing.Point(93, 98);
            this.sbj_cb.Name = "sbj_cb";
            this.sbj_cb.Size = new System.Drawing.Size(203, 21);
            this.sbj_cb.TabIndex = 4;
            this.sbj_cb.SelectedIndexChanged += new System.EventHandler(this.sbj_cb_SelectedIndexChanged);
            // 
            // stage_cb
            // 
            this.stage_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.stage_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.stage_cb.FormattingEnabled = true;
            this.stage_cb.Location = new System.Drawing.Point(93, 67);
            this.stage_cb.Name = "stage_cb";
            this.stage_cb.Size = new System.Drawing.Size(203, 21);
            this.stage_cb.TabIndex = 4;
            // 
            // contest_cb
            // 
            this.contest_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.contest_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.contest_cb.FormattingEnabled = true;
            this.contest_cb.Location = new System.Drawing.Point(93, 36);
            this.contest_cb.Name = "contest_cb";
            this.contest_cb.Size = new System.Drawing.Size(203, 21);
            this.contest_cb.TabIndex = 4;
            // 
            // place_nud
            // 
            this.place_nud.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.place_nud.Location = new System.Drawing.Point(93, 163);
            this.place_nud.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.place_nud.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.place_nud.Name = "place_nud";
            this.place_nud.Size = new System.Drawing.Size(203, 20);
            this.place_nud.TabIndex = 10;
            this.place_nud.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // teacher_cb
            // 
            this.teacher_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.teacher_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.teacher_cb.FormattingEnabled = true;
            this.teacher_cb.Location = new System.Drawing.Point(93, 129);
            this.teacher_cb.Name = "teacher_cb";
            this.teacher_cb.Size = new System.Drawing.Size(203, 21);
            this.teacher_cb.TabIndex = 4;
            // 
            // AcsAddUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(312, 241);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.button);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MinimumSize = new System.Drawing.Size(300, 275);
            this.Name = "AcsAddUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.place_nud)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox year_cb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox stage_cb;
        private System.Windows.Forms.ComboBox contest_cb;
        private System.Windows.Forms.ComboBox sbj_cb;
        private System.Windows.Forms.ComboBox teacher_cb;
        private System.Windows.Forms.NumericUpDown place_nud;
    }
}