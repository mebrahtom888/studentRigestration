 run.sh (Linux / macOS)
./run.sh
1. Checks that the .NET SDK is installed
2. Starts MongoDB automatically if port 27017 isn't listening (data: backend/data/db)
3. Builds & starts the app → http://localhost:5280
4. If the app is already running, it just reports it and exits cleanly
📜 run.bat (Windows)
run.bat
Same logic — checks dotnet and mongod, opens MongoDB in its own window if needed, then runs the app (with pause so the console stays open on errors).
✅ Tested live
Fresh start:
[ok]    MongoDB already running on port 27017
[info] Building and starting the Student Registration System...
       Now listening on: http://localhost:5280
→ http://localhost:5280 returned 200 with the Student Directory page
Second run (already up):
[ok]    MongoDB already running on port 27017
[ok]    Application already running -> http://localhost:5280
Also updated README.md — the Quick Start section now recommends ./run.sh / run.bat, with the manual steps kept as an alternative.
Notes:
The app is currently running in the background from the test — you can open http://localhost:5280 right now.
You may see warn: Failed to determine the https port for redirect — that's harmless; it just means you're on the plain-HTTP profile.
Both scripts are executable and ready to commit along with the earlier fixes (git add -A && git commit).
