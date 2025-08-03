namespace Final_Coursework
{
    partial class QuestionForm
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
            lbQuestion = new ListBox();
            btnEdit = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            btnCreateQuestion = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbQuestion
            // 
            lbQuestion.BackColor = SystemColors.ButtonHighlight;
            lbQuestion.Location = new Point(24, 61);
            lbQuestion.Name = "lbQuestion";
            lbQuestion.Size = new Size(375, 244);
            lbQuestion.TabIndex = 5;
            lbQuestion.SelectedIndexChanged += lstQuestions_SelectedIndexChanged;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Orange;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(464, 151);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(277, 45);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit question";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Orange;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(464, 247);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(277, 45);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete question";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Orange;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Location = new Point(142, 334);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(84, 29);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Load file";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnCreateQuestion
            // 
            btnCreateQuestion.BackColor = Color.Orange;
            btnCreateQuestion.FlatStyle = FlatStyle.Flat;
            btnCreateQuestion.Location = new Point(470, 61);
            btnCreateQuestion.Name = "btnCreateQuestion";
            btnCreateQuestion.Size = new Size(271, 53);
            btnCreateQuestion.TabIndex = 6;
            btnCreateQuestion.Text = "Create question";
            btnCreateQuestion.UseVisualStyleBackColor = false;
            btnCreateQuestion.Click += btnCreateQuestion_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.blue;
            pictureBox1.Location = new Point(0, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(801, 452);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(132, 30);
            label1.Name = "label1";
            label1.Size = new Size(133, 28);
            label1.TabIndex = 8;
            label1.Text = "Question Lists";
            // 
            // QuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnCreateQuestion);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lbQuestion);
            Controls.Add(pictureBox1);
            Name = "QuestionForm";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbQuestion;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnLoad;
        private Button btnCreateQuestion;
        private PictureBox pictureBox1;
        private Label label1;
    }
}