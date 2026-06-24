using CyberSecurityAwarenessBot.Services;
using CybersecurityawarenessbotWPF.Services;
using System;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
namespace CybersecurityawarenessbotWPF
{
    public partial class MainWindow : Window
    {
        private bool quizMode = false;
        private int currentQuestion = 0;
        private int score = 0;
        private List<string> activityLog = new List<string>();
        private ChatbotService chatbot = new ChatbotService();
        private DatabaseService db = new DatabaseService();
        private string favouriteTopic = "";
        private bool askedName = false;
        private string userName = "";
       
        public MainWindow()
        {
            InitializeComponent();
            AudioPlayer.PlayGreeting(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "greetings.wav"));
            ChatDisplay.AppendText("Bot: Welcome to the Cybersecurity Awareness Bot!\n");
            ChatDisplay.AppendText("Bot: What is your name?\n\n");
            ChatDisplay.AppendText("Bot: Ask me about passwords, phishing, scams, or privacy.\n\n");
        }
        private void QuizButton_Click(
object sender,
RoutedEventArgs e)
        {
            MessageBox.Show(
            "Quiz Started");
        }
        private List<(string Question, string Answer)> quizQuestions =
 new List<(string, string)>
 {
    ("What type of attack uses fake emails?\nA) Antivirus\nB) Phishing\nC) VPN\nD) Firewall", "B"),

    ("True or False: You should share your password with friends.", "FALSE"),

    ("What does 2FA stand for?\nA) Two Factor Authentication\nB) Two File Access\nC) Fast Authentication\nD) Secure Login", "A"),

    ("Which password is strongest?\nA) 123456\nB) password\nC) P@ssw0rd!2026\nD) qwerty", "C"),

    ("True or False: You should use the same password for every account.", "FALSE"),

    ("What should you do before clicking a link in an email?\nA) Click immediately\nB) Check who sent it\nC) Ignore every email\nD) Reply first", "B"),

    ("Which of these is a scam warning sign?\nA) Urgent request for money\nB) Secure website\nC) Company logo\nD) Password manager", "A"),

    ("True or False: Antivirus software helps protect your computer.", "TRUE"),

    ("Which one protects your online accounts better?\nA) Two-Factor Authentication\nB) Sharing passwords\nC) Using 123456\nD) Turning antivirus off", "A"),

    ("What should you do if you receive a suspicious email?\nA) Open all attachments\nB) Report it as phishing\nC) Reply with your password\nD) Ignore your antivirus", "B")
 };
        private List<CyberTask> tasks = new List<CyberTask>();
        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            string task = UserInput.Text.Trim();

            db.CompleteTask(task);

            ChatDisplay.AppendText("Bot: Task marked as completed.\n\n");

            ActivityLogService.AddLog("Completed task: " + task);

            UserInput.Clear();
        }
        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            string task = UserInput.Text.Trim();

            db.DeleteTask(task);

            ChatDisplay.AppendText("Bot: Task deleted.\n\n");

            ActivityLogService.AddLog("Deleted task: " + task);

            UserInput.Clear();
        }

        public DatabaseService DatabaseService { get; private set; }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string input = UserInput.Text.ToLower();
            if (!askedName)
            {
                if (!askedName)
                {
                    userName = input;

                    ChatDisplay.AppendText("Bot: Nice to meet you, " + userName + "!\n\n");

                    askedName = true;

                    UserInput.Clear();

                    return;
                }
                userName = input;

                ChatDisplay.AppendText("Bot: Nice to meet you, " + userName + "!\n\n");

                askedName = true;

                UserInput.Clear();

                return;
            }
            DatabaseService db = new DatabaseService();

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MessageBox.Show("Connected Successfully!");
            }
            DatabaseService  = new DatabaseService();

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MessageBox.Show("Connected Successfully!");
            }
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            ChatDisplay.AppendText("You: " + UserInput.Text + "\n");
            string response = "";
            if (quizMode)
            {
                MessageBox.Show("Quiz Mode is ON");
                if (input.ToUpper() == quizQuestions[currentQuestion].Answer)
                {
                    score++;
                    response = "Correct!";
                }
                else
                {
                    response = "Incorrect!";
                }

                currentQuestion++;

                if (currentQuestion < quizQuestions.Count)
                {
                    response += "\n\n" + quizQuestions[currentQuestion].Question;
                }
                else
                {
                    response += "\n\nQuiz Finished!\n";
                    response += "Your Score: " + score + "/" + quizQuestions.Count + "\n\n";

                    if (score >= 8)
                    {
                        response += "Excellent! You're a cybersecurity pro!";
                    }
                    else if (score >= 5)
                    {
                        response += "Good job! Keep learning to stay safe online.";
                    }
                    else
                    {
                        response += "Keep practising your cybersecurity knowledge.";
                    }
                    quizMode = false;

                    ActivityLogService.AddLog(
                        "Quiz completed. Score: "
                        + score + "/" + quizQuestions.Count);
                }

                ChatDisplay.AppendText("Bot: " + response + "\n\n");
                ChatDisplay.ScrollToEnd();
                UserInput.Clear();

                return;   // <<<<<< ADD THIS
            }

            if (input.StartsWith("add task") ||
    input.StartsWith("create task") ||
    input.StartsWith("new task") ||
    input.Contains("remind me to"))
            {
                string task = input
     .Replace("add task", "")
     .Replace("create task", "")
     .Replace("new task", "")
     .Trim();
                db.AddTask(task);

                response = "Task added successfully!";

                ActivityLogService.AddLog("Task added: " + task);
            }
            else if (input.StartsWith("complete task"))
            {
                string taskName = input.Replace("complete task", "").Trim();

                CyberTask task = tasks.Find(t => t.Title.ToLower() == taskName);

                if (task != null)
                {
                    task.Completed = true;

                    response = "Task marked as completed.";

                    ActivityLogService.AddLog("Completed task: " + task.Title);
                }
                else
                {
                    response = "Task not found.";
                }
            }
            else if (input.StartsWith("delete task"))
            {
                string taskName = input.Replace("delete task", "").Trim();

                CyberTask task = tasks.Find(t => t.Title.ToLower() == taskName);

                if (task != null)
                {
                    tasks.Remove(task);

                    response = "Task deleted.";

                    ActivityLogService.AddLog("Deleted task: " + task.Title);
                }
                else
                {
                    response = "Task not found.";
                }
            }
            else if (input == "view tasks" || input == "view task")
            {
                List<string> allTasks = db.GetTasks();

                if (allTasks.Count == 0)
                {
                    response = "No tasks available.";
                }
                else
                {
                    response = "Tasks:\n";

                    foreach (string task in allTasks)
                    {
                        response += "- " + task + "\n";
                    }
                }
            }

            else if (input.Contains("password") ||
input.Contains("passwords") ||
input.Contains("login"))

            {
                response = "Use different passwords for each account.";
                ActivityLogService.AddLog("User asked about password safety");
            }
            else if (input.Contains("phishing") ||
input.Contains("fake email") ||
input.Contains("email scam"))
            {
                response = "Do not click suspicious email links.";
                ActivityLogService.AddLog("User asked about phishing");
            }
            else if (input.Contains("scam"))
            {
                response = "Be careful of offers that seem too good to be true.";
                ActivityLogService.AddLog("User asked about scams");
            }
            else if (input.Contains("privacy") ||
         input.Contains("private") ||
         input.Contains("personal information"))
            {
                response = "Review your privacy settings regularly and avoid sharing personal information online.";

                ActivityLogService.AddLog("User asked about privacy");
            }
            else if (input == "start quiz" ||
          input == "quiz" ||
          input == "play quiz" ||
          input == "test me")
            {
                quizMode = true;
                currentQuestion = 0;
                score = 0;

                response = quizQuestions[currentQuestion].Question;

                ActivityLogService.AddLog("Quiz started");
            }
            else if (input == "show activity log" ||
          input == "activity log" ||
          input == "what have you done for me")
            {
                response = "";

                foreach (string log in ActivityLogService.GetLogs())
                {
                    response += log + "\n";
                }
            }
            else
            {
                response = GetBotResponse(input);
            }
        
            ChatDisplay.AppendText("Bot: " + response + "\n\n");
            ChatDisplay.ScrollToEnd();
            UserInput.Clear();
            return;
        }

        private void ActivityButton_Click(
object sender,
RoutedEventArgs e)
        {
            ChatDisplay.AppendText(
  string.Join(
  "\n",
  ActivityLogService.GetLogs()));
            ActivityLogService.AddLog("User asked about password safety");
        }
        private void ActivityLogButton_Click(object sender, RoutedEventArgs e)
        {
            ChatDisplay.AppendText("\n=== ACTIVITY LOG ===\n");

            foreach (string log in ActivityLogService.GetLogs())
            {
                ChatDisplay.AppendText(log + "\n");
            }

            ChatDisplay.AppendText("====================\n");
        }
        private string GetBotResponse(string input)
        {

            if (input.StartsWith("my name is"))
            {
                userName = input.Replace("my name is", "").Trim();

                return "Nice to meet you, " + userName + "!";
            }
            if (input.Contains("what is my name"))
            {
                return "Your name is " + userName;
            }
            if (input.Contains("password"))
            {
                string[] passwordTips =
                {
        "Use strong passwords with symbols and numbers.",
        "Avoid using personal information in passwords.",
        "Use different passwords for each account."
    };

                Random random = new Random();

                return passwordTips[random.Next(passwordTips.Length)];
            }
            if (input.Contains("interested in privacy"))
            {
                favouriteTopic = "privacy";

                return "Great! I will remember that you are interested in privacy.";
            }
            if (input.Contains("remember"))
            {
                return "You told me that your favourite topic is " + favouriteTopic;
            }
            if (input.Contains("worried"))
            {
                return "It is understandable to feel worried about online scams. Staying informed helps keep you safe.";
            }
            if (input.Contains("frustrated"))
            {
                return "Cybersecurity can feel overwhelming at first, but learning small safety habits helps a lot.";
            }
            if (input.Contains("tell me more") || input.Contains("another tip"))
            {
                return "Always keep your software updated to protect against security vulnerabilities.";
            }
            if (input.Contains("phishing"))
            {
                return "Do not click suspicious email links or share personal information.";
            }

            if (input.Contains("privacy"))
            {
                return "Review your privacy settings regularly and avoid oversharing online.";
            }

            if (input.Contains("scam"))
            {
                return "Scammers often create urgency. Never share OTPs or banking details.";
            }

            if (input.Contains("how are you"))
            {
                return "I am functioning well and ready to help you stay safe online.";
            }

            if (input.Contains("purpose"))
            {
                return "My purpose is to educate users about cybersecurity awareness.";
            }

            if (input.Contains("more") || input.Contains("another tip"))
            {
                return "Always keep your software and antivirus updated to protect against threats.";
            }

            if (input.Contains("worried"))
            {
                return "It is understandable to feel worried about online threats. Staying informed helps keep you safe.";
            }

            if (input.Contains("exit"))
            {
                Application.Current.Shutdown();
            }

            return "I am not sure I understand. Please try rephrasing your question.";
        }
    }
}
