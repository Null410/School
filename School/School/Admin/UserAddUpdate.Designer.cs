
namespace School
{
    partial class UserAddUpdate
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.login_tb = new System.Windows.Forms.TextBox();
            this.pass_tb = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.show_pass_cb = new System.Windows.Forms.CheckBox();
            this.role_cb = new System.Windows.Forms.ComboBox();
            this.pass_update_cb = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button = new System.Windows.Forms.Button();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.login_tb, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.pass_tb, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label11, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.show_pass_cb, 2, 2);
            this.tableLayoutPanel2.Controls.Add(this.role_cb, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.pass_update_cb, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label10, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(7, 8);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(283, 108);
            this.tableLayoutPanel2.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Роль:";
            // 
            // login_tb
            // 
            this.login_tb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.login_tb.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tableLayoutPanel2.SetColumnSpan(this.login_tb, 2);
            this.login_tb.Location = new System.Drawing.Point(73, 3);
            this.login_tb.Name = "login_tb";
            this.login_tb.Size = new System.Drawing.Size(207, 20);
            this.login_tb.TabIndex = 2;
            // 
            // pass_tb
            // 
            this.pass_tb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pass_tb.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pass_tb.Location = new System.Drawing.Point(73, 57);
            this.pass_tb.Name = "pass_tb";
            this.pass_tb.Size = new System.Drawing.Size(186, 20);
            this.pass_tb.TabIndex = 2;
            this.pass_tb.UseSystemPasswordChar = true;
            this.pass_tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.pass_tb_KeyPress);
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(3, 61);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 13);
            this.label11.TabIndex = 0;
            this.label11.Text = "Пароль:";
            // 
            // show_pass_cb
            // 
            this.show_pass_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.show_pass_cb.AutoSize = true;
            this.show_pass_cb.Location = new System.Drawing.Point(265, 60);
            this.show_pass_cb.Name = "show_pass_cb";
            this.show_pass_cb.Size = new System.Drawing.Size(15, 14);
            this.show_pass_cb.TabIndex = 2;
            this.show_pass_cb.UseVisualStyleBackColor = true;
            this.show_pass_cb.CheckedChanged += new System.EventHandler(this.show_pass_cb_CheckedChanged);
            // 
            // role_cb
            // 
            this.role_cb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.SetColumnSpan(this.role_cb, 2);
            this.role_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.role_cb.FormattingEnabled = true;
            this.role_cb.Items.AddRange(new object[] {
            "worker",
            "headteacher",
            "director"});
            this.role_cb.Location = new System.Drawing.Point(73, 30);
            this.role_cb.Name = "role_cb";
            this.role_cb.Size = new System.Drawing.Size(207, 21);
            this.role_cb.TabIndex = 3;
            // 
            // pass_update_cb
            // 
            this.pass_update_cb.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.pass_update_cb, 3);
            this.pass_update_cb.Location = new System.Drawing.Point(3, 84);
            this.pass_update_cb.Name = "pass_update_cb";
            this.pass_update_cb.Size = new System.Drawing.Size(116, 17);
            this.pass_update_cb.TabIndex = 4;
            this.pass_update_cb.Text = "Изменить пароль";
            this.pass_update_cb.UseVisualStyleBackColor = true;
            this.pass_update_cb.CheckedChanged += new System.EventHandler(this.pass_update_cb_CheckedChanged);
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(3, 7);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Логин:";
            // 
            // button
            // 
            this.button.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button.Location = new System.Drawing.Point(7, 122);
            this.button.Name = "button";
            this.button.Size = new System.Drawing.Size(283, 23);
            this.button.TabIndex = 14;
            this.button.UseVisualStyleBackColor = true;
            this.button.Click += new System.EventHandler(this.button_Click);
            // 
            // UserAddUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(299, 154);
            this.Controls.Add(this.button);
            this.Controls.Add(this.tableLayoutPanel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "UserAddUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox login_tb;
        private System.Windows.Forms.ComboBox role_cb;
        private System.Windows.Forms.Button button;
        private System.Windows.Forms.TextBox pass_tb;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox show_pass_cb;
        private System.Windows.Forms.CheckBox pass_update_cb;
    }
}