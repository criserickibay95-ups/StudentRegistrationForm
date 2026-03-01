namespace frmStudentRegistration
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textFirstName = new TextBox();
            textLastName = new TextBox();
            textMiddleName = new TextBox();
            label5 = new Label();
            label6 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 12F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 31);
            label1.Name = "label1";
            label1.Size = new Size(302, 24);
            label1.TabIndex = 0;
            label1.Text = "Student Registration Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(25, 105);
            label2.Name = "label2";
            label2.Size = new Size(120, 28);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(25, 184);
            label3.Name = "label3";
            label3.Size = new Size(117, 28);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(25, 257);
            label4.Name = "label4";
            label4.Size = new Size(145, 28);
            label4.TabIndex = 3;
            label4.Text = "Middle Name:";
            // 
            // textFirstName
            // 
            textFirstName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textFirstName.Location = new Point(25, 136);
            textFirstName.Name = "textFirstName";
            textFirstName.Size = new Size(327, 34);
            textFirstName.TabIndex = 4;
            // 
            // textLastName
            // 
            textLastName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textLastName.Location = new Point(25, 215);
            textLastName.Name = "textLastName";
            textLastName.Size = new Size(327, 34);
            textLastName.TabIndex = 5;
            // 
            // textMiddleName
            // 
            textMiddleName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textMiddleName.Location = new Point(25, 301);
            textMiddleName.Name = "textMiddleName";
            textMiddleName.Size = new Size(327, 34);
            textMiddleName.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(415, 105);
            label5.Name = "label5";
            label5.Size = new Size(86, 28);
            label5.TabIndex = 7;
            label5.Text = "Gender:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(420, 215);
            label6.Name = "label6";
            label6.Size = new Size(141, 28);
            label6.TabIndex = 10;
            label6.Text = "Date of birth:";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = Color.Transparent;
            radioButton1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            radioButton1.Location = new Point(430, 155);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(80, 32);
            radioButton1.TabIndex = 11;
            radioButton1.TabStop = true;
            radioButton1.Text = "Male";
            radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            radioButton2.Location = new Point(567, 155);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(100, 32);
            radioButton2.TabIndex = 12;
            radioButton2.TabStop = true;
            radioButton2.Text = "Female";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(420, 261);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(90, 28);
            comboBox1.TabIndex = 13;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(516, 261);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(95, 28);
            comboBox2.TabIndex = 14;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(617, 261);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(96, 28);
            comboBox3.TabIndex = 15;
            // 
            // button1
            // 
            button1.BackColor = Color.Crimson;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(469, 327);
            button1.Name = "button1";
            button1.Size = new Size(184, 81);
            button1.TabIndex = 16;
            button1.Text = "Register Student";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnRegister_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textMiddleName);
            Controls.Add(textLastName);
            Controls.Add(textFirstName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion


        private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox textFirstName;
		private System.Windows.Forms.TextBox textLastName;
		private System.Windows.Forms.TextBox textMiddleName;
		private System.Windows.Forms.Label label5; 
		private System.Windows.Forms.Label label6;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private Button button1;
    }
}
