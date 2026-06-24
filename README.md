https://youtu.be/KcKOYwYqw94?si=PVljPD4BQpYWG1Hu

 Cybersecurity Awareness Bot

Project Overview

The Cybersecurity Awareness Bot is a Windows Presentation Foundation (WPF) application developed in C#. The application is designed to educate users about cybersecurity by providing advice on passwords, phishing, privacy, and online scams.

The chatbot also allows users to manage cybersecurity reminder tasks, complete an interactive cybersecurity quiz, and stores tasks in a MySQL database.

 Features

- Personalized greeting
- Password security advice
- Phishing awareness tips
- Privacy protection tips
- Scam awareness information
- Create cybersecurity tasks
- View tasks
- Complete tasks
- Delete tasks
- Activity log
- Interactive cybersecurity quiz
- MySQL database integration


Technologies Used

- C#
- Windows Presentation Foundation (WPF)
- .NET Framework
- MySQL
- MySQL Workbench
- Visual Studio 2022


 Project Structure

CybersecurityAwarenessBot
│
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── Services
│   ├── ChatbotService.cs
│   ├── DatabaseService.cs
│   ├── ActivityLogService.cs
│   └── AudioPlayer.cs
├── Assets
│   └── greetings.wav
└── README.md


How to Run the Project

1. Clone the repository.

git clone https://github.com/YourUsername/CybersecurityAwarenessBot.git

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

4. Create a MySQL database named:

CybersecurityBotDB

5. Create the Tasks table.

sql
CREATE TABLE Tasks
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(255),
    Completed BOOLEAN
);

6. Update the connection string inside **DatabaseService.cs**.

csharp
private string connectionString =
"server=localhost;database=CybersecurityBotDB;uid=root;pwd=YOUR_PASSWORD;";

7. Run the application.

Example Commands

 Cybersecurity

tell me about password

tell me about phishing

tell me about privacy

tell me about scams

Task Management

create task change password

create task enable 2FA

view tasks


Complete a task by typing its name in the text box and clicking the **Complete Task** button.

Delete a task by typing its name in the text box and clicking the **Delete Task** button.

Quiz


start quiz

Activity Log

activity log


Screenshots

You can add screenshots of:

- Main chatbot window
- Quiz
- Task management
- Activity log
- MySQL database

 Learning Outcomes

This project demonstrates:

- Object-Oriented Programming
- WPF application development
- Event-driven programming
- Database connectivity using MySQL
- CRUD operations
- Activity logging
- Interactive quiz implementation

 Future Improvements

- User login system
- Password strength checker
- AI-powered chatbot responses
- Email reminders
- More cybersecurity topics
- Additional quiz questions
- Dashboard with statistics

Author

Phumzile

Cybersecurity Awareness Bot Project

 License

This project is for educational purposes.
