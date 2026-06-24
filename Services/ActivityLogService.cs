using System.Collections.Generic;

namespace CybersecurityawarenessbotWPF.Services
{
    public static class ActivityLogService
    {
        private static List<string> logs = new List<string>();

        public static string[] Logs { get; internal set; }

        public static void AddLog(string action)
        {
            logs.Add(System.DateTime.Now + ": " + action);
        }

        public static List<string> GetLogs()
        {
            return logs;
        }
    }
}