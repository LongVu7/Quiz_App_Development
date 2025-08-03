namespace Final_Coursework
{
    public partial class MainMenu : Form
    {
        public List<Question> questionsList = new List<Question>();
        public MainMenu()
        {
            InitializeComponent();
        }


        private void btnCreate_Click(object sender, EventArgs e)
        {
            //Create a new instance of Form1
            QuestionForm form1 = new QuestionForm();
            //Show the form as a dialog
            form1.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Show a message box to thank the user before exiting
            MessageBox.Show("Thank you for your time in Geography Quiz app", "Goodbye", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit(); 
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            //Load questions from the file
            string filePath = @"C:\Users\longvu\source\repos\Coursework-Test\Final-Coursework\questions.txt";
            List<Question> questionsList = QuestionLoader.LoadQuestionsFromFile(filePath);

            //Check if there are any questions loaded
            if (questionsList.Count > 0)
            {
                // Start the game by passing the loaded questions to PlayQuestionForm
                PlayQuestionForm playForm = new PlayQuestionForm(questionsList);
                playForm.ShowDialog(); 
            }
            else
            {
                MessageBox.Show("No questions found. Please ensure the question file is present and correctly formatted.");
            }
        }



        private void MainMenu_Load(object sender, EventArgs e)
        {

        }

        

    }
}
