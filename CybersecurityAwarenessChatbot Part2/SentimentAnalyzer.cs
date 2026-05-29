namespace CybersecurityAwarenessChatbot
{
    class SentimentAnalyzer
    {
        public string Analyze(string input)
        {
            if (input.Contains("worried"))
                return "worried";

            if (input.Contains("frustrated"))
                return "frustrated";

            if (input.Contains("confused"))
                return "frustrated";

            return "neutral";
        }
    }
}
