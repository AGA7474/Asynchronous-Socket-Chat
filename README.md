# Asynchronous Socket Chat — Ahmed Gamal

A multi-client chat system in C# and .NET 8, built from raw TCP sockets instead of a framework, with a WinForms server and a WinForms client. I wrote it to understand what a chat library does for you: accepting connections, reading from several clients at once, and pushing updates back to a UI thread that must never block.

- Portfolio: https://aga7474.github.io/
- LinkedIn: https://www.linkedin.com/in/ahmed-swe

## What it does

- The server listens on `127.0.0.1:8080` and accepts any number of clients.
- The first line a client sends is its name, so the server can show who is online (identity handshake).
- The server can broadcast to everyone or send only to the clients ticked in its list.
- Every connection is wrapped in a `Client` object that raises `MessageReceived` and `Disconnected` events; the forms subscribe and decide what to show.
- Reading happens on background tasks (`await`, `Task.Run`), and UI updates are marshalled back with `Invoke` and `MethodInvoker`.

## Tech

- C# / .NET 8 (`net8.0-windows`, WinForms)
- `System.Net.Sockets` (`TcpListener`, `TcpClient`), `StreamReader` / `StreamWriter`
- Async/await and events for the concurrency model

## Project structure

```
Server/
  Server.sln
  Server/
    Form1.cs        server window: start, client list, broadcast/targeted send
    Client.cs       one connection: reader/writer, handshake, events
Client/
  Client.sln
  Client/
    Form1.cs        client window: connect, send, receive
```

The two solutions are separate on purpose: run the server on one machine and the client on another, or run both on the same machine in two Visual Studio instances.

## How to run

Requirements: Windows and the .NET 8 SDK (or Visual Studio 2022 with the .NET desktop workload).

1. Open `Server/Server.sln`, press F5. The server window opens and starts listening on port 8080.
2. Open `Client/Client.sln` in a second Visual Studio instance (or run the built exe), press F5.
3. Type a name, connect to `127.0.0.1` (or the server's IP if it is on another machine), and send a message.
4. Start a second client to see the online list, the broadcast, and the targeted send.

Port 8080 and the loopback address are set in `Server/Form1.cs`; change them there if the port is taken or you want to listen on all interfaces.

## Notes and limits

- Messages are plain text lines over TCP with no protocol version, encryption or authentication. The name handshake is trust-based, which is fine for a learning project and not fine for anything public.
- The server keeps clients in memory only; there is no history, database or reconnect logic.
