# 🚀 Asynchronous Socket Chat System (.NET 8)

## 📌 Project Overview
A robust multi-client chat application developed using C# and .NET 8. The project demonstrates a deep understanding of network programming, asynchronous tasks, and thread safety in Windows Forms.

## 🛠 Tech Stack
* **Language:** C#
* **Framework:** .NET 8.0 (WinForms)[cite: 34]
* **Protocols:** TCP/IP (Sockets)[cite: 29]

## 💡 Key Features
* **Event-Driven Architecture:** Managed client interactions through custom events (`MessageReceived`, `Disconnected`)[cite: 22, 29].
* **Asynchronous Communication:** Used `async/await` and `Task.Run` to maintain a responsive UI while handling network traffic[cite: 23, 30].
* **Selective Messaging:** Ability to broadcast messages to all connected clients or send to specific checked users[cite: 23, 30].
* **Identity Handshake:** Automatic client identification upon connection to manage the online users list[cite: 22, 30].
* **Thread Safety:** Implemented `Invoke` and `MethodInvoker` to ensure safe updates to the UI from background threads[cite: 30].

## 📖 How it Works
1. The **Server** starts listening on port 8080.
2. The **Client** provides a username and connects to the server IP.
3. Upon connection, the server identifies the client and adds them to the **CheckedListBox**.
4. The server can broadcast or target specific clients for messaging.