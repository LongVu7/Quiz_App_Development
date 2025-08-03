namespace Final_Coursework
{
    partial class PlayQuestionForm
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
            lbPlayQuestionText = new Label();
            gbOpen = new GroupBox();
            tbPlayAnswer = new TextBox();
            label2 = new Label();
            gbMC = new GroupBox();
            rbPlayOption4 = new RadioButton();
            rbPlayOption3 = new RadioButton();
            rbPlayOption2 = new RadioButton();
            rbPlayOption1 = new RadioButton();
            gbTF = new GroupBox();
            rbPlayFalse = new RadioButton();
            rbPlayTrue = new RadioButton();
            btnNext = new Button();
            pictureBox2 = new PictureBox();
            gbOpen.SuspendLayout();
            gbMC.SuspendLayout();
            gbTF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lbPlayQuestionText
            // 
            lbPlayQuestionText.AutoSize = true;
            lbPlayQuestionText.BackColor = SystemColors.ActiveCaption;
            lbPlayQuestionText.Font = new Font("Segoe UI", 13F);
            lbPlayQuestionText.Location = new Point(288, 60);
            lbPlayQuestionText.Name = "lbPlayQuestionText";
            lbPlayQuestionText.Size = new Size(204, 30);
            lbPlayQuestionText.TabIndex = 0;
            lbPlayQuestionText.Text = "Question Statement";
            lbPlayQuestionText.Click += lbPlayQuestionText_Click;
            // 
            // gbOpen
            // 
            gbOpen.BackColor = SystemColors.GradientActiveCaption;
            gbOpen.Controls.Add(tbPlayAnswer);
            gbOpen.Controls.Add(label2);
            gbOpen.Location = new Point(143, 136);
            gbOpen.Name = "gbOpen";
            gbOpen.Size = new Size(424, 177);
            gbOpen.TabIndex = 1;
            gbOpen.TabStop = false;
            gbOpen.Text = "Open Ended";
            // 
            // tbPlayAnswer
            // 
            tbPlayAnswer.Location = new Point(147, 55);
            tbPlayAnswer.Name = "tbPlayAnswer";
            tbPlayAnswer.Size = new Size(202, 27);
            tbPlayAnswer.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 58);
            label2.Name = "label2";
            label2.Size = new Size(124, 20);
            label2.TabIndex = 0;
            label2.Text = "Enter you answer:";
            // 
            // gbMC
            // 
            gbMC.BackColor = SystemColors.GradientActiveCaption;
            gbMC.Controls.Add(rbPlayOption4);
            gbMC.Controls.Add(rbPlayOption3);
            gbMC.Controls.Add(rbPlayOption2);
            gbMC.Controls.Add(rbPlayOption1);
            gbMC.Location = new Point(143, 122);
            gbMC.Name = "gbMC";
            gbMC.Size = new Size(436, 178);
            gbMC.TabIndex = 3;
            gbMC.TabStop = false;
            gbMC.Text = "Multiple Choice";
            // 
            // rbPlayOption4
            // 
            rbPlayOption4.AutoSize = true;
            rbPlayOption4.Location = new Point(238, 108);
            rbPlayOption4.Name = "rbPlayOption4";
            rbPlayOption4.Size = new Size(88, 24);
            rbPlayOption4.TabIndex = 3;
            rbPlayOption4.TabStop = true;
            rbPlayOption4.Text = "Option 4";
            rbPlayOption4.UseVisualStyleBackColor = true;
            // 
            // rbPlayOption3
            // 
            rbPlayOption3.AutoSize = true;
            rbPlayOption3.Location = new Point(44, 108);
            rbPlayOption3.Name = "rbPlayOption3";
            rbPlayOption3.Size = new Size(88, 24);
            rbPlayOption3.TabIndex = 2;
            rbPlayOption3.TabStop = true;
            rbPlayOption3.Text = "Option 3";
            rbPlayOption3.UseVisualStyleBackColor = true;
            // 
            // rbPlayOption2
            // 
            rbPlayOption2.AutoSize = true;
            rbPlayOption2.Location = new Point(238, 56);
            rbPlayOption2.Name = "rbPlayOption2";
            rbPlayOption2.Size = new Size(88, 24);
            rbPlayOption2.TabIndex = 1;
            rbPlayOption2.TabStop = true;
            rbPlayOption2.Text = "Option 2";
            rbPlayOption2.UseVisualStyleBackColor = true;
            // 
            // rbPlayOption1
            // 
            rbPlayOption1.AutoSize = true;
            rbPlayOption1.Location = new Point(44, 55);
            rbPlayOption1.Name = "rbPlayOption1";
            rbPlayOption1.Size = new Size(88, 24);
            rbPlayOption1.TabIndex = 0;
            rbPlayOption1.TabStop = true;
            rbPlayOption1.Text = "Option 1";
            rbPlayOption1.UseVisualStyleBackColor = true;
            // 
            // gbTF
            // 
            gbTF.BackColor = SystemColors.GradientActiveCaption;
            gbTF.Controls.Add(rbPlayFalse);
            gbTF.Controls.Add(rbPlayTrue);
            gbTF.Location = new Point(137, 122);
            gbTF.Name = "gbTF";
            gbTF.Size = new Size(424, 156);
            gbTF.TabIndex = 2;
            gbTF.TabStop = false;
            gbTF.Text = "True False";
            // 
            // rbPlayFalse
            // 
            rbPlayFalse.AutoSize = true;
            rbPlayFalse.Location = new Point(258, 63);
            rbPlayFalse.Name = "rbPlayFalse";
            rbPlayFalse.Size = new Size(62, 24);
            rbPlayFalse.TabIndex = 1;
            rbPlayFalse.TabStop = true;
            rbPlayFalse.Text = "False";
            rbPlayFalse.UseVisualStyleBackColor = true;
            // 
            // rbPlayTrue
            // 
            rbPlayTrue.AutoSize = true;
            rbPlayTrue.Location = new Point(23, 63);
            rbPlayTrue.Name = "rbPlayTrue";
            rbPlayTrue.Size = new Size(58, 24);
            rbPlayTrue.TabIndex = 0;
            rbPlayTrue.TabStop = true;
            rbPlayTrue.Text = "True";
            rbPlayTrue.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Orange;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Location = new Point(662, 383);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(102, 36);
            btnNext.TabIndex = 4;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Screenshot_2025_08_02_215049;
            pictureBox2.Location = new Point(-49, -4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(853, 457);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // PlayQuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNext);
            Controls.Add(gbMC);
            Controls.Add(gbOpen);
            Controls.Add(lbPlayQuestionText);
            Controls.Add(gbTF);
            Controls.Add(pictureBox2);
            Name = "PlayQuestionForm";
            Text = "Form1";
            Load += PlayQuestionForm_Load;
            gbOpen.ResumeLayout(false);
            gbOpen.PerformLayout();
            gbMC.ResumeLayout(false);
            gbMC.PerformLayout();
            gbTF.ResumeLayout(false);
            gbTF.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbPlayQuestionText;
        private GroupBox gbOpen;
        private TextBox tbPlayAnswer;
        private Label label2;
        private GroupBox gbTF;
        private GroupBox gbMC;
        private RadioButton rbPlayFalse;
        private RadioButton rbPlayTrue;
        private Button btnNext;
        private RadioButton rbPlayOption4;
        private RadioButton rbPlayOption3;
        private RadioButton rbPlayOption2;
        private RadioButton rbPlayOption1;
        private PictureBox pictureBox2;
    }
}