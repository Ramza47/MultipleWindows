using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace multipleWindows
{
    /// <summary>
    /// Interaction logic for theGame.xaml
    /// </summary>
    public partial class theGame : UserControl
    {
        private List<Questions> qtts = new List<Questions>();
        private int scoreCount = 0;

        public theGame()
        {
            InitializeComponent();
            LoadQuestions();
            ShowQuestions();
        }

        public void LoadQuestions()
        {
            qtts = new List<Questions>()
            {
                new Questions
                (
                    "Who won league title epl 2025",
                    new List<Answers>()
                    {
                        new Answers("Man City", false),
                        new Answers("Germany", false),
                        new Answers("Ghana", true),
                        new Answers("Morocco", false)
                    }

                 ),

                new Questions
                (
                    "Who is winning 2026 World Cup",
                    new List<Answers>()
                    {
                        new Answers("Bafana Bafana", false),
                        new Answers("Germany", false),
                        new Answers("Ghana", true),
                        new Answers("Morocco", false)
                    }

                 ),
                new Questions
                (
                    "Who won the FA Cup 2026",
                    new List<Answers>()
                    {
                        new Answers("Khaizer Chiefs", false),
                        new Answers("Arsnel", false),
                        new Answers("Chelsea", false),
                        new Answers("Man City", true)
                    }

                )

            };
        }
        private void ShowQuestions()
        {
            // Implementation for showing questions
            questionBarPanel.Children.Clear();

            Questions queen = qtts[scoreCount];

            txtQuestion.Text = queen.questiontxt;

            foreach (Answers kari in queen.Karabo)
            {
                Button btn = new Button();
                btn.Content = kari.Text;
                btn.Tag = kari;
                btn.Height = 45;
                btn.FontSize = 16;
                btn.Background = Brushes.White;
                btn.Margin = new Thickness(0, 5, 0, 5);

                btn.Click += AnswersButton_Click;

                questionBarPanel.Children.Add(btn);
            }
        }

        public void AnswersButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            Answers selectedAnswer = clickedButton.Tag as Answers;

            if (selectedAnswer.IsCorrect) ///
            {
                clickedButton.Background = Brushes.Green;

                MessageBox.Show("You are right!");
            }
            else
            {
                clickedButton.Background = Brushes.Red;

                MessageBox.Show("Iyoh wena");
            }

            scoreCount++;

            if (scoreCount < qtts.Count)
            {
                ShowQuestions();
            }
            else
            {
                MessageBox.Show("End of Questions");
            }
        }
    }
}