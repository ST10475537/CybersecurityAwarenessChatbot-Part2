using System.Buffers;

namespace CybersecurityAwarenessChatbot
{
    class ChatBotEngine
    {
        private ResponseManager responseManager = new ResponseManager();
        private SentimentAnalyzer sentiment = new SentimentAnalyzer();
        private MemoryManager memory = new MemoryManager();

        private string lastTopic = "";

        public string GetResponse(string input)
        {
            input = input.ToLower();

            string mood = sentiment.Analyze(input);

            // NAME MEMORY
            if (input.Contains("my name is"))
            {
                memory.UserName = input.Replace("my name is", "").Trim();
                return $"Nice to meet you, {memory.UserName}!";
            }

            if (input.Contains("what is my name"))
            {
                return memory.UserName != null
                    ? $"Your name is {memory.UserName}."
                    : "I don't know your name yet.";
            }

            // INTEREST MEMORY
            if (input.Contains("i am interested in"))
            {
                memory.FavoriteTopic = input.Replace("i am interested in", "").Trim();
                return $"Great! I'll remember that you're interested in {memory.FavoriteTopic}.";
            }

            // FOLLOW-UP
            if (input.Contains("more") || input.Contains("explain") || input.Contains("another"))
            {
                if (!string.IsNullOrEmpty(lastTopic))
                {
                    var follow = responseManager.GetResponse(lastTopic);
                    return follow.response;
                }
            }

            // KEYWORD RESPONSE
            var result = responseManager.GetResponse(input);

            if (result.response != null)
            {
                lastTopic = result.topic;

                if (mood == "worried")
                    return "It's okay to feel concerned. " + result.response;

                if (mood == "frustrated")
                    return "Don't worry, I’ll help you. " + result.response;

                return result.response;
            }

            return "I didn't quite understand that. Try asking about cybersecurity topics.";
        }
    }
}