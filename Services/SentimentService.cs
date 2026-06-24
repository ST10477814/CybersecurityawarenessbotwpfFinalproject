namespace CybersecurityawarenessbotWPF.Services
{
    public class SentimentService
    {
        public string DetectSentiment(string input)
        {
            if (input.Contains("worried"))
                return "worried";

            if (input.Contains("frustrated"))
                return "frustrated";

            if (input.Contains("curious"))
                return "curious";

            return "neutral";
        }
    }
}