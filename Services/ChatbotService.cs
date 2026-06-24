using System;

namespace CybersecurityawarenessbotWPF.Services
{
    public class ChatbotService
    {
        private string favouriteTopic = "";
        private string userName = "";

        public string GetBotResponse(string input)
        {
            input = input.ToLower();

            // Name memory
            if (input.StartsWith("my name is"))
            {
                userName = input.Replace("my name is", "").Trim();

                return "Nice to meet you, " + userName + "!";
            }

            if (input.Contains("what is my name"))
            {
                return "Your name is " + userName;
            }

            // Memory feature
            if (input.Contains("interested in privacy"))
            {
                favouriteTopic = "privacy";

                return "Great! I will remember that you are interested in privacy.";
            }

            if (input.Contains("remember"))
            {
                return "Your favourite cybersecurity topic is " + favouriteTopic;
            }

            // Sentiment detection
            if (input.Contains("worried"))
            {
                return "It is understandable to feel worried about online scams. Staying informed helps keep you safe online.";
            }

            if (input.Contains("frustrated"))
            {
                return "Cybersecurity can feel overwhelming at first, but learning step-by-step makes it easier.";
            }

            if (input.Contains("curious"))
            {
                return "Curiosity is important in cybersecurity because it helps users stay informed and alert.";
            }

            // Password responses
            if (input.Contains("password"))
            {
                string[] passwordTips =
                {
                    "Use strong passwords with symbols and numbers.",
                    "Avoid using personal information in passwords.",
                    "Use different passwords for each account.",
                    "Change your passwords regularly for better security."
                };

                Random random = new Random();

                return passwordTips[random.Next(passwordTips.Length)];
            }

            // Phishing responses
            if (input.Contains("phishing"))
            {
                string[] phishingTips =
                {
                    "Do not click suspicious email links.",
                    "Check the sender email carefully before responding.",
                    "Phishing emails often create urgency to scare users.",
                    "Never share passwords through email links."
                };

                Random random = new Random();

                return phishingTips[random.Next(phishingTips.Length)];
            }

            // Scam responses
            if (input.Contains("scam"))
            {
                return "Be careful of online scams that ask for personal or banking information.";
            }

            // Privacy responses
            if (input.Contains("privacy"))
            {
                return "Always review privacy settings on your online accounts.";
            }

            // Conversation flow
            if (input.Contains("tell me more"))
            {
                return "Cybersecurity awareness helps protect your personal information from online threats.";
            }

            // Default response
            return "I did not quite understand that. Could you rephrase?";
        }
    }
}