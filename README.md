# 🚀 Network File Compressor

A complete Client-Server application developed in C# to compress files over the network using multithreading.

## 📝 Overview

This project consists of two main components running over TCP/IP:
- **Server Module**: Listens for incoming connections, receives raw files, compresses them using GZip algorithms, and sends back the compressed version.
- **Client Module**: Allows users to select local files, send them to the server, and download the `.gz` compressed result seamlessly via an intuitive Graphical User Interface.

---

## 💻 Tech Stack
- **Language**: C#
- **Framework**: .NET Framework (Windows Forms)
- **Protocols**: TCP Sockets
- **Algorithm**: `GZipStream` from `System.IO.Compression`

---

## ⚙️ Features
- **Multithreaded Server**: Can handle multiple client connections and compressions simultaneously without freezing the UI.
- **Light & Modern GUI**: Completely built using C# code (no WinForms designers) with a clean white/slate-blue modern theme.
- **Progress Tracking**: Real-time progress bar to track the upload and download of files.
- **Log System**: Live event viewer in both Server and Client to monitor the data transmission process.

---

## 🛠️ How to Setup

1. Open the `.sln` file in Visual Studio (2019+ recommended).
2. Build the solution (`Ctrl + Shift + B`).
3. To test locally, you need to run the application twice:
   - Run the first instance and select **[Yes]** to start the Server.
   - Run the second instance and select **[No]** to start the Client.

---

## 📖 Usage Guide

### Starting the Server
1. Launch the application in Server mode.
2. Ensure the port is set (default is `9000`).
3. Click on **"تشغيل الخادم"** (Start Server).
4. The server will now listen for incoming TCP connections.

### Using the Client
1. Launch the application in Client mode.
2. Enter the Server's IP address (use `127.0.0.1` if running on the same machine).
3. Specify the same Port used by the server.
4. Click **"تحديد ملف..."** to pick a file from your computer.
5. Click **"بدء عملية الإرسال والضغط"** to begin.
6. The compressed file will be saved in the same directory as the original file, appended with `_compressed.gz`.

---

## 🗜️ Network Protocol Workflow
1. Client sends exactly 8 bytes representing the **Total File Size**.
2. Client sends 4 bytes representing the **File Name Length**.
3. Client sends the actual **File Name**.
4. Client streams the **Raw File Data** in chunks.
5. Server reads, compresses, and replies with 8 bytes for **Compressed Size**.
6. Server streams back the **Compressed Data**.

---
*Created as a Network Programming Project.*
