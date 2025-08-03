namespace Final_Coursework
{
    partial class MainMenu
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
            btnPlay = new Button();
            btnCreate = new Button();
            btnExit = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonFace;
            label1.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(343, 56);
            label1.Name = "label1";
            label1.Size = new Size(87, 24);
            label1.TabIndex = 0;
            label1.Text = "QUIZCOR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Arial Narrow", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(306, 106);
            label2.Name = "label2";
            label2.Size = new Size(164, 24);
            label2.TabIndex = 1;
            label2.Text = "Geography Quiz Game ";
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.Orange;
            btnPlay.BackgroundImageLayout = ImageLayout.None;
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.Location = new Point(249, 175);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(274, 44);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "Start Game";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.Orange;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Location = new Point(249, 258);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(274, 44);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "Create a quiz";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Orange;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(249, 344);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(274, 44);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Blue_removed;
            pictureBox2.Location = new Point(-2, 1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(803, 450);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnCreate);
            Controls.Add(btnPlay);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Name = "MainMenu";
            Text = "Form1";
            Load += MainMenu_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnPlay;
        private Button btnCreate;
        private Button btnExit;
        private PictureBox pictureBox2;
    }
}
