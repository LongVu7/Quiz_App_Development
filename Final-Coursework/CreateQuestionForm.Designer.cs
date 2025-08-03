namespace Final_Coursework
{
    partial class CreateQuestionForm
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
            tbQuestionText = new TextBox();
            cbQuestionType = new ComboBox();
            gbMultipleChoice = new GroupBox();
            cbCorrectOptionIndex = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tbOption4 = new TextBox();
            tbOption3 = new TextBox();
            tbOption2 = new TextBox();
            tbOption1 = new TextBox();
            gbOpenEnded = new GroupBox();
            tbAnswer2 = new TextBox();
            tbAnswer1 = new TextBox();
            label10 = new Label();
            label9 = new Label();
            gbTrueFalse = new GroupBox();
            rbFalse = new RadioButton();
            rbTrue = new RadioButton();
            label8 = new Label();
            label7 = new Label();
            btnAddQuestion = new Button();
            pictureBox1 = new PictureBox();
            gbMultipleChoice.SuspendLayout();
            gbOpenEnded.SuspendLayout();
            gbTrueFalse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(302, 36);
            label1.Name = "label1";
            label1.Size = new Size(166, 23);
            label1.TabIndex = 0;
            label1.Text = "Question Statement:";
            // 
            // tbQuestionText
            // 
            tbQuestionText.Location = new Point(281, 74);
            tbQuestionText.Name = "tbQuestionText";
            tbQuestionText.Size = new Size(205, 27);
            tbQuestionText.TabIndex = 1;
            // 
            // cbQuestionType
            // 
            cbQuestionType.AutoCompleteCustomSource.AddRange(new string[] { "Multiple Choice", "Open Ended", "True False" });
            cbQuestionType.FormattingEnabled = true;
            cbQuestionType.Items.AddRange(new object[] { "MultipleChoice", "OpenEnded", "TrueFalse" });
            cbQuestionType.Location = new Point(30, 42);
            cbQuestionType.Name = "cbQuestionType";
            cbQuestionType.Size = new Size(151, 28);
            cbQuestionType.TabIndex = 3;
            cbQuestionType.SelectedIndexChanged += cbQuestionType_SelectedIndexChanged;
            // 
            // gbMultipleChoice
            // 
            gbMultipleChoice.BackColor = Color.LightSkyBlue;
            gbMultipleChoice.Controls.Add(cbCorrectOptionIndex);
            gbMultipleChoice.Controls.Add(label6);
            gbMultipleChoice.Controls.Add(label5);
            gbMultipleChoice.Controls.Add(label4);
            gbMultipleChoice.Controls.Add(label3);
            gbMultipleChoice.Controls.Add(label2);
            gbMultipleChoice.Controls.Add(tbOption4);
            gbMultipleChoice.Controls.Add(tbOption3);
            gbMultipleChoice.Controls.Add(tbOption2);
            gbMultipleChoice.Controls.Add(tbOption1);
            gbMultipleChoice.Location = new Point(115, 119);
            gbMultipleChoice.Name = "gbMultipleChoice";
            gbMultipleChoice.Size = new Size(547, 216);
            gbMultipleChoice.TabIndex = 4;
            gbMultipleChoice.TabStop = false;
            gbMultipleChoice.Text = "Multiple Choice";
            // 
            // cbCorrectOptionIndex
            // 
            cbCorrectOptionIndex.FormattingEnabled = true;
            cbCorrectOptionIndex.Items.AddRange(new object[] { "Option 1", "Option 2", "Option 3", "Option 4" });
            cbCorrectOptionIndex.Location = new Point(311, 72);
            cbCorrectOptionIndex.Name = "cbCorrectOptionIndex";
            cbCorrectOptionIndex.Size = new Size(151, 28);
            cbCorrectOptionIndex.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(324, 37);
            label6.Name = "label6";
            label6.Size = new Size(147, 20);
            label6.TabIndex = 9;
            label6.Text = "Correct Option Index";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.2F);
            label5.Location = new Point(29, 138);
            label5.Name = "label5";
            label5.Size = new Size(74, 21);
            label5.TabIndex = 7;
            label5.Text = "Option 4:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.2F);
            label4.Location = new Point(29, 105);
            label4.Name = "label4";
            label4.Size = new Size(74, 21);
            label4.TabIndex = 6;
            label4.Text = "Option 3:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.2F);
            label3.Location = new Point(29, 72);
            label3.Name = "label3";
            label3.Size = new Size(74, 21);
            label3.TabIndex = 5;
            label3.Text = "Option 2:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.2F);
            label2.Location = new Point(29, 36);
            label2.Name = "label2";
            label2.Size = new Size(74, 21);
            label2.TabIndex = 4;
            label2.Text = "Option 1:";
            // 
            // tbOption4
            // 
            tbOption4.Location = new Point(109, 135);
            tbOption4.Name = "tbOption4";
            tbOption4.Size = new Size(179, 27);
            tbOption4.TabIndex = 3;
            // 
            // tbOption3
            // 
            tbOption3.Location = new Point(109, 102);
            tbOption3.Name = "tbOption3";
            tbOption3.Size = new Size(179, 27);
            tbOption3.TabIndex = 2;
            // 
            // tbOption2
            // 
            tbOption2.Location = new Point(109, 66);
            tbOption2.Name = "tbOption2";
            tbOption2.Size = new Size(179, 27);
            tbOption2.TabIndex = 1;
            // 
            // tbOption1
            // 
            tbOption1.Location = new Point(109, 33);
            tbOption1.Name = "tbOption1";
            tbOption1.Size = new Size(179, 27);
            tbOption1.TabIndex = 0;
            // 
            // gbOpenEnded
            // 
            gbOpenEnded.BackColor = Color.LightSkyBlue;
            gbOpenEnded.Controls.Add(tbAnswer2);
            gbOpenEnded.Controls.Add(tbAnswer1);
            gbOpenEnded.Controls.Add(label10);
            gbOpenEnded.Controls.Add(label9);
            gbOpenEnded.Location = new Point(98, 133);
            gbOpenEnded.Name = "gbOpenEnded";
            gbOpenEnded.Size = new Size(514, 148);
            gbOpenEnded.TabIndex = 7;
            gbOpenEnded.TabStop = false;
            gbOpenEnded.Text = "OpenEnded";
            // 
            // tbAnswer2
            // 
            tbAnswer2.Location = new Point(144, 91);
            tbAnswer2.Name = "tbAnswer2";
            tbAnswer2.Size = new Size(270, 27);
            tbAnswer2.TabIndex = 5;
            // 
            // tbAnswer1
            // 
            tbAnswer1.Location = new Point(144, 34);
            tbAnswer1.Name = "tbAnswer1";
            tbAnswer1.Size = new Size(270, 27);
            tbAnswer1.TabIndex = 4;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(34, 95);
            label10.Name = "label10";
            label10.Size = new Size(69, 20);
            label10.TabIndex = 1;
            label10.Text = "Answer 2";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(34, 37);
            label9.Name = "label9";
            label9.Size = new Size(69, 20);
            label9.TabIndex = 0;
            label9.Text = "Answer 1";
            // 
            // gbTrueFalse
            // 
            gbTrueFalse.BackColor = Color.LightSkyBlue;
            gbTrueFalse.Controls.Add(rbFalse);
            gbTrueFalse.Controls.Add(rbTrue);
            gbTrueFalse.Controls.Add(label8);
            gbTrueFalse.Location = new Point(109, 119);
            gbTrueFalse.Name = "gbTrueFalse";
            gbTrueFalse.Size = new Size(553, 162);
            gbTrueFalse.TabIndex = 7;
            gbTrueFalse.TabStop = false;
            gbTrueFalse.Text = "True-False";
            // 
            // rbFalse
            // 
            rbFalse.AutoSize = true;
            rbFalse.Location = new Point(294, 93);
            rbFalse.Name = "rbFalse";
            rbFalse.Size = new Size(62, 24);
            rbFalse.TabIndex = 2;
            rbFalse.TabStop = true;
            rbFalse.Text = "False";
            rbFalse.UseVisualStyleBackColor = true;
            // 
            // rbTrue
            // 
            rbTrue.AutoSize = true;
            rbTrue.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTrue.Location = new Point(92, 93);
            rbTrue.Name = "rbTrue";
            rbTrue.Size = new Size(56, 21);
            rbTrue.TabIndex = 1;
            rbTrue.TabStop = true;
            rbTrue.Text = "True";
            rbTrue.UseVisualStyleBackColor = true;
            rbTrue.CheckedChanged += rbTrue_CheckedChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11F);
            label8.Location = new Point(191, 36);
            label8.Name = "label8";
            label8.Size = new Size(67, 21);
            label8.TabIndex = 0;
            label8.Text = "Answer";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 10F);
            label7.Location = new Point(30, 19);
            label7.Name = "label7";
            label7.Size = new Size(109, 19);
            label7.TabIndex = 5;
            label7.Text = "Question type:";
            // 
            // btnAddQuestion
            // 
            btnAddQuestion.BackColor = Color.Orange;
            btnAddQuestion.FlatStyle = FlatStyle.Flat;
            btnAddQuestion.ForeColor = Color.Black;
            btnAddQuestion.Location = new Point(311, 372);
            btnAddQuestion.Name = "btnAddQuestion";
            btnAddQuestion.Size = new Size(126, 46);
            btnAddQuestion.TabIndex = 6;
            btnAddQuestion.Text = "Add question";
            btnAddQuestion.UseVisualStyleBackColor = false;
            btnAddQuestion.Click += btnAddQuestion_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.blue;
            pictureBox1.Location = new Point(-2, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(803, 458);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // CreateQuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gbOpenEnded);
            Controls.Add(gbTrueFalse);
            Controls.Add(gbMultipleChoice);
            Controls.Add(btnAddQuestion);
            Controls.Add(label7);
            Controls.Add(cbQuestionType);
            Controls.Add(tbQuestionText);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "CreateQuestionForm";
            Text = "Form1";
            Load += CreateQuestionForm_Load;
            gbMultipleChoice.ResumeLayout(false);
            gbMultipleChoice.PerformLayout();
            gbOpenEnded.ResumeLayout(false);
            gbOpenEnded.PerformLayout();
            gbTrueFalse.ResumeLayout(false);
            gbTrueFalse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbQuestionText;
        private ComboBox cbQuestionType;
        private GroupBox gbMultipleChoice;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox tbOption4;
        private TextBox tbOption3;
        private TextBox tbOption2;
        private TextBox tbOption1;
        private Label label6;
        private Label label7;
        private Button btnAddQuestion;
        private GroupBox gbTrueFalse;
        private Label label8;
        private RadioButton rbFalse;
        private RadioButton rbTrue;
        private GroupBox gbOpenEnded;
        private Label label9;
        private TextBox tbAnswer2;
        private TextBox tbAnswer1;
        private Label label10;
        private ComboBox cbCorrectOptionIndex;
        private PictureBox pictureBox1;
    }
}