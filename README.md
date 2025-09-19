# Socket Programming Assignment (Multi-client + AES Encryption)

Did in VS 2022 .Net5.0

### Steps To Run
- Run **SocketServer** first → It will listen on port 5000.
- Run **SocketClient** → Connects to server.
- Enter input like: `SetA-One` or `SetB-Five`.
- Server responds with current system time `n` times (based on mapping).
- Wrong input returns `EMPTY`.
- Type `exit` in client to quit.

## Features
- Multiple client connections (threaded server).
- AES encryption/decryption for all communication.
- Dictionary lookup and dynamic time response.
