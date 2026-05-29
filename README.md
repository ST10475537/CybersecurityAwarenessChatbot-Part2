# 📌 Cybersecurity Awareness Chatbot (C# WinForms)

## 🔐 Overview

The Cybersecurity Awareness Chatbot is a Windows Forms application built in C#.  
It teaches users basic cybersecurity concepts through an interactive chatbot.

It includes topics like:
- Password security
- Phishing awareness
- Malware protection
- Online scams
- Privacy and safe browsing
- VPNs, firewalls, and antivirus tools

It also has memory, sentiment analysis, and audio greeting features.

---

## 🚀 Features

### 💬 Chatbot Engine
- Rule-based cybersecurity Q&A system
- Keyword detection for security topics
- Context-based follow-up responses

### 🧠 Memory System
- Stores user's name
- Stores user's favorite topic

### 🙂 Sentiment Analysis
- Detects:
  - Worried
  - Frustrated
  - Confused
- Adjusts responses based on mood

### 🔊 Audio Greeting
- Plays welcome sound on startup (`greeting.wav`)

### ✨ UI Features
- Typing animation effect
- Chat-style interface

---

## 🛠️ Technologies Used

- C#
- .NET Windows Forms
- System.Windows.Forms
- System.Media

---

## 📁 Project Structure

CybersecurityAwarenessChatbot/
├── Program.cs
├── MainForm.cs
├── ChatBotEngine.cs
├── ResponseManager.cs
├── MemoryManager.cs
├── SentimentAnalyzer.cs
├── AudioPlayer.cs
└── greeting.wav

---

## ▶️ How to Run

### Requirements:
- Visual Studio 2022+
- .NET 6.0+ (Windows Forms enabled)

### Steps:
1. Open project in Visual Studio
2. Ensure this is in `.csproj`:
   <UseWindowsForms>true</UseWindowsForms>
3. Build project
4. Run (F5)

---

## 🔊 Audio Setup

Place `greeting.wav` in:

bin/Debug/net6.0-windows/

If missing, app still runs safely.

---

## 💡 Example Usage

User:
my name is Alex

Bot:
Nice to meet you, Alex!

---

User:
What is phishing?

Bot:
Phishing is a scam where attackers trick people into giving sensitive information...

---

## ⚠️ Limitations

- Rule-based system (not AI)
- Keyword matching only
- Limited natural language understanding
- Basic sentiment detection

---

## 🚀 Future Improvements

- Add AI/NLP (ML.NET or OpenAI API)
- Smarter intent detection
- Phishing URL detection
- Chat history saving
- Modern UI (chat bubbles, dark mode)
- Risk scoring system

---

## 👨‍💻 Author

Cybersecurity Awareness Chatbot (C# Project)

---

## 📜 License

Educational use only
