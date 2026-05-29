# 📌 Cybersecurity Awareness Chatbot (C# WinForms)

## 🔐 Overview

The **Cybersecurity Awareness Chatbot** is a Windows Forms application built in C#.  
It helps users learn basic cybersecurity concepts through an interactive chatbot interface.

It covers topics such as:
- Password security
- Phishing awareness
- Malware protection
- Online scams
- Privacy and safe browsing
- VPNs, firewalls, and antivirus tools

The bot also includes memory, sentiment detection, and audio greeting features.

---

## 🚀 Features

### 💬 Chatbot Engine
- Rule-based cybersecurity Q&A system
- Keyword detection for security topics
- Context-based follow-up responses

### 🧠 Memory System
- Remembers user's name
- Stores user's favorite cybersecurity topic

### 🙂 Sentiment Analysis
- Detects emotions:
  - Worried
  - Frustrated
  - Confused
- Adjusts responses based on mood

### 🔊 Audio Greeting
- Plays a welcome sound (`greeting.wav`) when the app starts

### ✨ UI Features
- Typing animation effect
- Simple chat-style interface

---

## 🛠️ Technologies Used

- C#
- .NET Windows Forms
- System.Windows.Forms
- System.Media

---

## 📁 Project Structure

CybersecurityAwarenessChatbot/
│
├── Program.cs
├── MainForm.cs
├── ChatBotEngine.cs
├── ResponseManager.cs
├── MemoryManager.cs
├── SentimentAnalyzer.cs
├── AudioPlayer.cs
├── MainForm.Designer.cs
└── greeting.wav

---

## ▶️ How to Run

### Requirements:
- Visual Studio 2022+
- .NET 6.0 or later (Windows Forms enabled)

### Steps:
1. Open the project in Visual Studio
2. Ensure WinForms is enabled in `.csproj`:
