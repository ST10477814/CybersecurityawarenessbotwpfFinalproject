namespace CybersecurityawarenessbotWPF
{
    public class CyberTask
    {
        public string Title { get; set; }

        public bool Completed { get; set; }

        public CyberTask(string title)
        {
            Title = title;
            Completed = false;
        }
    }
}