using System.Collections.Generic;

namespace CybersecurityawarenessbotWPF.Services
{
    public class QuizQuestion
    {
        public string Question { get; set; }
        public string Answer { get; set; }

        public QuizQuestion(string question, string answer)
        {
            Question = question;
            Answer = answer;
        }
    }

    public class QuizService
    {
        public List<QuizQuestion> Questions { get; set; }

        public QuizService()
        {
            Questions = new List<QuizQuestion>()
            {
                new QuizQuestion(
                    "What does 2FA stand for?",
                    "two factor authentication"
                ),

                new QuizQuestion(
                    "True or False: You should share your password with friends.",
                    "false"
                ),

                new QuizQuestion(
                    "What type of attack uses fake emails?",
                    "phishing"
                )
            };
        }
    }
}