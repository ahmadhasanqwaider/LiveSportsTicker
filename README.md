# LiveSportsTicker


# ⚽ Live Sports Ticker

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10.0-blueviolet)
![SSE](https://img.shields.io/badge/Streaming-SSE-brightgreen)
![License](https://img.shields.io/badge/License-MIT-yellow)

## 📋 Course Information

- **Course:** Advanced Web Development - Streaming
- **Student:** Ahmad Qwaider


---

## 🎥 Demo Video

[[![Demo Video](https://img.youtube.com/vi/XXXXXXXXXXX/0.jpg)](https://youtu.be/XXXXXXXXXXX)

**رابط الفيديو:** [https://youtu.be/XXXXXXXXXXX](https://youtu.be/XXXXXXXXXXX)

---](https://youtu.be/FGgmCjGZkvY)

## 📖 Project Overview

**Live Sports Ticker** is a real-time sports streaming application that displays live match scores, events, and win-probability calculations. The application simulates a football match between Real Madrid and Barcelona, pushing data continuously to connected clients using **Server-Sent Events (SSE)**.

### Key Features

- ✅ **Real-time Score Updates** - Goals are reflected instantly
- ✅ **Live Event Feed** - Goals, yellow cards, red cards, and substitutions
- ✅ **Smart Win-Probability** - Dynamic calculation after every event
- ✅ **Auto-Reconnect** - Automatically reconnects if connection drops
- ✅ **Multi-Browser Support** - Same data across all connected clients
- ✅ **Match Reset** - Automatically resets after 90 minutes
- ✅ **No Page Reload** - Pure real-time streaming

---

## 🚀 Streaming Technique

### Server-Sent Events (SSE)

| Property | Value |
|----------|-------|
| **Protocol** | HTTP/1.1 + SSE |
| **Data Format** | JSON |
| **Connection** | Persistent, single open connection |
| **Reconnection** | Automatic with exponential backoff |
| **Fallback** | EventSource API with built-in reconnection |

### What is Streamed

- **Match Score** - Home/Away goals and current minute
- **Match Events** - Goals, yellow cards, red cards, substitutions
- **Win Probability** - Real-time percentage for each team

### Smart Idea: Live Win-Probability

The win-probability is recomputed after every event using:

1. **Current Score** - Goal difference
2. **Time Remaining** - More decisive as the match progresses
3. **Team Performance** - Scoring rate based on historical events

