using System;
using System.Collections.Generic;

namespace CybersecurityBot
{
    // This class handles all chatbot responses
    class Chatbot
    {
        private Dictionary<string, string> responses;

        public Chatbot()
        {
            // Store questions and answers
            responses = new Dictionary<string, string>()
            {
                {"how are you", "I'm just a bot, but I'm running perfectly!"},
                {"purpose", "My purpose is to help you stay safe online."},
                {"what can i ask", "You can ask about passwords, phishing, malware, and safe browsing."},

                // Passwords
                {"password", "Use a strong password with at least 12 characters, including symbols and numbers."},
                {"strong password", "A strong password should be long, unique, and not easy to guess."},
                {"password tips", "Avoid using names or birthdays. Use a mix of characters."},
                {"password reuse", "Never reuse passwords across multiple sites."},
                {"password manager", "A password manager securely stores all your passwords."},

                // Phishing
                {"phishing", "Phishing is when attackers trick you into giving personal information."},
                {"email scam", "Be careful of emails asking for personal information or urgent action."},
                {"fake email", "Check the sender's address carefully before clicking links."},
                {"suspicious link", "Hover over links before clicking to see where they lead."},
                {"sms scam", "Scammers also use SMS messages (smishing) to trick users."},

                // Malware
                {"malware", "Malware is harmful software that can damage your system."},
                {"virus", "A virus is a type of malware that spreads between devices."},
                {"trojan", "A trojan disguises itself as safe software but is harmful."},
                {"ransomware", "Ransomware locks your files until you pay money."},
                {"spyware", "Spyware secretly monitors your activity."},

                // Safe Browsing
                {"safe browsing", "Always use secure websites with https."},
                {"https", "HTTPS means the website is encrypted and more secure."},
                {"public wifi", "Avoid sensitive transactions on public Wi-Fi."},
                {"vpn", "A VPN helps protect your privacy online."},
                {"downloads", "Only download files from trusted sources."},

                // Authentication
                {"two factor authentication", "2FA adds a second layer of security."},
                {"2fa", "Two-factor authentication improves account protection."},
                {"authentication", "Authentication verifies your identity."},
                {"biometrics", "Biometrics use fingerprints or face recognition."},

                // General Security
                {"cybersecurity", "Cybersecurity is protecting systems from digital attacks."},
                {"data breach", "A data breach is when sensitive data is exposed."},
                {"privacy", "Protect your personal information online."},
                {"encryption", "Encryption protects data by converting it into code."},
                {"firewall", "A firewall blocks unauthorized access to your network."},

                // Social Engineering
                {"social engineering", "Tricking people into giving away information."},
                {"scam", "Scams are designed to steal money or information."},
                {"identity theft", "When someone steals your personal information."},
                {"impersonation", "Pretending to be someone else to gain trust."},

                // Devices
                {"update software", "Keep your software updated to fix security issues."},
                {"antivirus", "Antivirus software helps detect and remove threats."},
                {"backup", "Always backup your important data."},
                {"usb", "Be careful using unknown USB devices."},

                // Internet Safety
                {"social media", "Avoid sharing too much personal info online."},
                {"online shopping", "Only shop on trusted websites."},
                {"banking online", "Use secure connections for online banking."},
                {"cookies", "Cookies store your browsing data."},
                {"tracking", "Websites may track your activity."},

                // Extra Helpful Questions
                {"who made you", "I was created as a cybersecurity learning project."},
                {"help", "Ask me about passwords, phishing, malware, or safety tips."},
                {"hello", "Hello! How can I help you today?"},
                {"hi", "Hi there! Ask me something about cybersecurity."},
                {"thanks", "You're welcome! Stay safe online."},
                {"bye", "Goodbye! Stay secure."}

            };
        }

        // Method to get response
        public string GetResponse(string input)
        {
            foreach (var item in responses)
            {
                if (input.Contains(item.Key))
                {
                    return item.Value;
                }
            }

            return "I didn't quite understand that. Could you rephrase?";
        }
    }
}