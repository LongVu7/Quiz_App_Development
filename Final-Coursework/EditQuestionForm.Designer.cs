namespace Final_Coursework
{
    partial class EditQuestionForm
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
            label1 = new Label();
            tbQuestionTextEdit = new TextBox();
            label7 = new Label();
            label8 = new Label();
            tbOpenEditAnswer1 = new TextBox();
            tbOpenEditAnswer2 = new TextBox();
            label9 = new Label();
            label10 = new Label();
            btnEdit = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tbMCEditOption4 = new TextBox();
            cbEditCorrectIndex = new ComboBox();
            tbMCEditOption3 = new TextBox();
            tbMCEditOption2 = new TextBox();
            tbMCEditOption1 = new TextBox();
            label2 = new Label();
            label11 = new Label();
            label12 = new Label();
            rbFalseEdit = new RadioButton();
            rbTrueEdit = new RadioButton();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F);
            label1.Location = new Point(305, 32);
            label1.Name = "label1";
            label1.Size = new Size(123, 17);
            label1.TabIndex = 0;
            label1.Text = "Question Statement";
            // 
            // tbQuestionTextEdit
            // 
            tbQuestionTextEdit.Location = new Point(265, 66);
            tbQuestionTextEdit.Name = "tbQuestionTextEdit";
            tbQuestionTextEdit.Size = new Size(223, 27);
            tbQuestionTextEdit.TabIndex = 1;
            tbQuestionTextEdit.TextChanged += tbQuestionTextEdit_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 11F);
            label7.Location = new Point(400, 133);
            label7.Name = "label7";
            label7.Size = new Size(88, 21);
            label7.TabIndex = 11;
            label7.Text = "True False";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 9F);
            label8.Location = new Point(641, 133);
            label8.Name = "label8";
            label8.Size = new Size(79, 17);
            label8.TabIndex = 14;
            label8.Text = "Open ended";
            // 
            // tbOpenEditAnswer1
            // 
            tbOpenEditAnswer1.Location = new Point(613, 198);
            tbOpenEditAnswer1.Name = "tbOpenEditAnswer1";
            tbOpenEditAnswer1.Size = new Size(165, 27);
            tbOpenEditAnswer1.TabIndex = 15;
            // 
            // tbOpenEditAnswer2
            // 
            tbOpenEditAnswer2.Location = new Point(613, 268);
            tbOpenEditAnswer2.Name = "tbOpenEditAnswer2";
            tbOpenEditAnswer2.Size = new Size(165, 27);
            tbOpenEditAnswer2.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(533, 202);
            label9.Name = "label9";
            label9.Size = new Size(69, 20);
            label9.TabIndex = 18;
            label9.Text = "Answer 1";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(533, 275);
            label10.Name = "label10";
            label10.Size = new Size(69, 20);
            label10.TabIndex = 19;
            label10.Text = "Answer 2";
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Orange;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(628, 363);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(128, 46);
            btnEdit.TabIndex = 20;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 9F);
            label6.Location = new Point(15, 370);
            label6.Name = "label6";
            label6.Size = new Size(58, 17);
            label6.TabIndex = 10;
            label6.Text = "Option 4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9F);
            label5.Location = new Point(15, 316);
            label5.Name = "label5";
            label5.Size = new Size(58, 17);
            label5.TabIndex = 9;
            label5.Text = "Option 3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Times New Roman", 9F);
            label4.Location = new Point(15, 259);
            label4.Name = "label4";
            label4.Size = new Size(58, 17);
            label4.TabIndex = 8;
            label4.Text = "Option 2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F);
            label3.Location = new Point(15, 203);
            label3.Name = "label3";
            label3.Size = new Size(58, 17);
            label3.TabIndex = 7;
            label3.Text = "Option 1";
            label3.Click += label3_Click;
            // 
            // tbMCEditOption4
            // 
            tbMCEditOption4.Location = new Point(79, 364);
            tbMCEditOption4.Name = "tbMCEditOption4";
            tbMCEditOption4.Size = new Size(151, 27);
            tbMCEditOption4.TabIndex = 5;
            // 
            // cbEditCorrectIndex
            // 
            cbEditCorrectIndex.FormattingEnabled = true;
            cbEditCorrectIndex.Items.AddRange(new object[] { "Option 1", "Option 2", "Option 3", "Option 4" });
            cbEditCorrectIndex.Location = new Point(243, 197);
            cbEditCorrectIndex.Name = "cbEditCorrectIndex";
            cbEditCorrectIndex.Size = new Size(117, 28);
            cbEditCorrectIndex.TabIndex = 17;
            // 
            // tbMCEditOption3
            // 
            tbMCEditOption3.Location = new Point(79, 310);
            tbMCEditOption3.Name = "tbMCEditOption3";
            tbMCEditOption3.Size = new Size(151, 27);
            tbMCEditOption3.TabIndex = 4;
            // 
            // tbMCEditOption2
            // 
            tbMCEditOption2.Location = new Point(79, 253);
            tbMCEditOption2.Name = "tbMCEditOption2";
            tbMCEditOption2.Size = new Size(151, 27);
            tbMCEditOption2.TabIndex = 3;
            // 
            // tbMCEditOption1
            // 
            tbMCEditOption1.Location = new Point(79, 197);
            tbMCEditOption1.Name = "tbMCEditOption1";
            tbMCEditOption1.Size = new Size(151, 27);
            tbMCEditOption1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 166);
            label2.Name = "label2";
            label2.Size = new Size(107, 17);
            label2.TabIndex = 6;
            label2.Text = "Answer Options:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 9F);
            label11.Location = new Point(243, 166);
            label11.Name = "label11";
            label11.Size = new Size(139, 17);
            label11.TabIndex = 18;
            label11.Text = "Correct Index Options";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 11F);
            label12.Location = new Point(65, 129);
            label12.Name = "label12";
            label12.Size = new Size(128, 21);
            label12.TabIndex = 21;
            label12.Text = "Multiple Choice";
            // 
            // rbFalseEdit
            // 
            rbFalseEdit.AutoSize = true;
            rbFalseEdit.Location = new Point(400, 267);
            rbFalseEdit.Name = "rbFalseEdit";
            rbFalseEdit.Size = new Size(62, 24);
            rbFalseEdit.TabIndex = 13;
            rbFalseEdit.TabStop = true;
            rbFalseEdit.Text = "False";
            rbFalseEdit.UseVisualStyleBackColor = true;
            rbFalseEdit.CheckedChanged += rbFalseEdit_CheckedChanged;
            // 
            // rbTrueEdit
            // 
            rbTrueEdit.AutoSize = true;
            rbTrueEdit.Location = new Point(400, 203);
            rbTrueEdit.Name = "rbTrueEdit";
            rbTrueEdit.Size = new Size(58, 24);
            rbTrueEdit.TabIndex = 12;
            rbTrueEdit.TabStop = true;
            rbTrueEdit.Text = "True";
            rbTrueEdit.UseVisualStyleBackColor = true;
            rbTrueEdit.CheckedChanged += rbTrueEdit_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.blue;
            pictureBox1.Location = new Point(-3, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(805, 450);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // EditQuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label12);
            Controls.Add(label2);
            Controls.Add(label11);
            Controls.Add(btnEdit);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbEditCorrectIndex);
            Controls.Add(tbMCEditOption3);
            Controls.Add(tbMCEditOption4);
            Controls.Add(tbMCEditOption2);
            Controls.Add(tbMCEditOption1);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(tbOpenEditAnswer2);
            Controls.Add(tbOpenEditAnswer1);
            Controls.Add(label8);
            Controls.Add(rbFalseEdit);
            Controls.Add(rbTrueEdit);
            Controls.Add(label7);
            Controls.Add(tbQuestionTextEdit);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "EditQuestionForm";
            Text = "Form1";
            Load += EditQuestionForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbQuestionTextEdit;
        private Label label7;
        private Label label8;
        private TextBox tbOpenEditAnswer1;
        private TextBox tbOpenEditAnswer2;
        private Label label9;
        private Label label10;
        private Button btnEdit;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox tbMCEditOption4;
        private ComboBox cbEditCorrectIndex;
        private TextBox tbMCEditOption3;
        private TextBox tbMCEditOption2;
        private TextBox tbMCEditOption1;
        private Label label2;
        private Label label11;
        private Label label12;
        private RadioButton rbFalseEdit;
        private RadioButton rbTrueEdit;
        private PictureBox pictureBox1;
    }
}