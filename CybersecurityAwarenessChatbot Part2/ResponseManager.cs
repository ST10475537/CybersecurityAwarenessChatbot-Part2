using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessChatbot
{
    class ResponseManager
    {
        private Dictionary<string, List<string>> responses;
        private Random rand = new Random();

        public ResponseManager()
        {
            responses = new Dictionary<string, List<string>>()
            {
                ["cybersecurity"] = new List<string>
                {
                    "Cybersecurity is the practice of protecting computers, networks, and data from unauthorized access, attacks or damage.",
                    "Cybersecurity helps protect sensitive information, prevent financial loss, and keep systems running safely."
                },

                ["password"] = new List<string>
                {
                    "A strong password includes uppercase and lowercase letters, numbers, symbols and is at least 8 characters long.",
                    "Avoid using personal details and always use unique passwords."
                },

                ["phishing"] = new List<string>
                {
                    "Phishing is a scam where attackers trick people into giving sensitive information through fake emails or websites.",
                    "Look for urgent language, spelling mistakes, and unknown senders."
                },

                ["malware"] = new List<string>
                {
                    "Malware is harmful software designed to damage or gain unauthorized access to a system.",
                    "Examples include viruses, spyware, and ransomware."
                },

                ["scam"] = new List<string>
                {
                    "Online scams trick users into giving money or personal data.",
                    "Always verify sources before sharing sensitive information."
                },

                ["privacy"] = new List<string>
                {
                    "Privacy means protecting your personal information online.",
                    "Adjust your social media settings and limit what you share."
                },

                ["browsing"] = new List<string>
                {
                    "Safe browsing means avoiding suspicious websites and links.",
                    "Always check for HTTPS in the website URL."
                },

                ["vpn"] = new List<string>
                {
                    "A VPN encrypts your internet connection to keep your data private.",
                    "It is especially useful on public Wi-Fi."
                },

                ["firewall"] = new List<string>
                {
                    "A firewall blocks unauthorized access to your network.",
                    "It acts as a protective barrier between your device and threats."
                },

                ["antivirus"] = new List<string>
                {
                    "Antivirus software detects and removes harmful programs.",
                    "Keep it updated for maximum protection."
                },

                ["ransomware"] = new List<string>
                {
                    "Ransomware locks your files and demands payment.",
                    "Avoid downloading files from unknown sources."
                },

                ["2fa"] = new List<string>
                {
                    "Two-factor authentication adds extra security to your accounts.",
                    "It requires a second verification step."
                },

                ["authentication"] = new List<string>
                {
                    "Authentication verifies your identity before access is granted.",
                    "Multi-factor authentication improves security."
                }
            };
        }

        public (string topic, string response) GetResponse(string input)
        {
            foreach (var key in responses.Keys)
            {
                if (input.Contains(key))
                {
                    var list = responses[key];
                    return (key, list[rand.Next(list.Count)]);
                }
            }

            return (null, null);
        }
    }
}
