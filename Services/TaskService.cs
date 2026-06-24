using System.Collections.Generic;

namespace CybersecurityawarenessbotWPF.Services
{
    public class TaskItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class TaskService
    {
        public List<TaskItem> Tasks { get; set; }

        public TaskService()
        {
            Tasks = new List<TaskItem>();
        }

        public void AddTask(string title, string description)
        {
            Tasks.Add(new TaskItem
            {
                Title = title,
                Description = description,
                IsCompleted = false
            });
        }
    }
}