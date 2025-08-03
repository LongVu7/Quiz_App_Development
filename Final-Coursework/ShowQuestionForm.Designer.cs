namespace Final_Coursework
{
    partial class ShowQuestionForm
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
            lbShowCorrectAnswer = new ListBox();
            btnExit = new Button();
            btnRestart = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbShowCorrectAnswer
            // 
            lbShowCorrectAnswer.BackColor = SystemColors.ControlLight;
            lbShowCorrectAnswer.FormattingEnabled = true;
            lbShowCorrectAnswer.Location = new Point(108, 49);
            lbShowCorrectAnswer.Name = "lbShowCorrectAnswer";
            lbShowCorrectAnswer.Size = new Size(582, 284);
            lbShowCorrectAnswer.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Orange;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(29, 369);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(212, 50);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = Color.Orange;
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.Location = new Point(541, 369);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(229, 50);
            btnRestart.TabIndex = 2;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.blue;
            pictureBox1.Location = new Point(-1, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(805, 451);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // ShowQuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRestart);
            Controls.Add(btnExit);
            Controls.Add(lbShowCorrectAnswer);
            Controls.Add(pictureBox1);
            Name = "ShowQuestionForm";
            Text = "Form1";
            Load += ShowQuestionForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ListBox lbShowCorrectAnswer;
        private Button btnExit;
        private Button btnRestart;
        private PictureBox pictureBox1;
    }
}