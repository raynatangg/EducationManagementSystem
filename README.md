# Education Management System

A Mixed Reality (MR) app for HoloLens 2 where admins manage universities and courses, teachers and students register for classes at their chosen universities, and everyone gets an auto-generated timetable.

The system has two parts:

- **Desktop app (admin):** runs on a PC as the server. The admin uses a mouse and keyboard to manage universities, courses and registrations. The server holds all the data.
- **MR app (teachers and students):** runs on HoloLens 2 as a client. Teachers and students use floating panels and hand gestures. The app finds the desktop server on the same local network by itself.

## How it works

1. The admin starts the desktop app as the **server** and adds universities and courses.
2. Teachers and students open the MR app on HoloLens 2. It connects to the server.
3. Teachers and students send a registration request. The admin approves or declines each one on the desktop.
4. After approval, the app generates a timetable for each teacher and student.

## Who generates the timetable

The server generates all timetables. Nobody fills them in by hand.

- **Teacher timetable:** the teacher picks a university and presses the timetable button. The server places each of the teacher's courses in a free slot from Monday to Friday, 10 AM to 6 PM. A course takes as many hours in a row as its period. Two courses never share a slot.
- **Student timetable:** the server makes it automatically when the admin approves the student, and again each time the student logs in. It copies the class times from the teacher timetables, so each class is at the same time the teacher teaches it.

## Desktop app

### Admin

The admin runs the server and manages the whole system.

- **Log in** with the admin ID and password.
- **Add universities** with a name, address and description.
- **Add courses** to a university. Each course has a name, a description and a period (how many hours one class lasts).
- **View university details**, including the list of courses.
- **Approve or decline registrations** for teachers and students. Each new request shows up in a list with the person's details. The admin presses Approve or Decline.

## MR app (HoloLens 2)

### Teacher

- **Register** with a username, IC number and password. Teachers must hold a teaching certificate. The admin checks each request and approves or declines it.
- **Choose universities and courses to teach** after approval. A teacher can teach at more than one university.
- **Get a teacher ID** (for example `T000001`). Use this ID to log in next time.
- **View registered universities.** Each university the teacher joined is marked as "Registered".
- **Register for more** universities or courses at any time.
- **View the timetable** for the courses they teach at each university.

### Student

- **Register** with a username and password. Choose the university and the classes to attend. Then wait for the admin to approve the request.
- **Get a student ID** after approval. Use this ID to log in next time.
- **View the class timetable** for their courses.

### Logging in (teachers and students)

1. Type your ID. The app checks that the ID exists.
2. Type your password.
3. The app opens the teacher screens or the student timetable, based on who you are.

## Built with

- [Unity](https://unity.com/) 2022.3.8f1
- [MRTK3](https://github.com/MixedRealityToolkit/MixedRealityToolkit-Unity) (Mixed Reality Toolkit) for the panels, buttons and hand input
- OpenXR, with the Universal Windows Platform (UWP) build for HoloLens 2
- [FishNet](https://github.com/FirstGearGames/FishNet) for networking between the server and clients
- [ParrelSync](https://github.com/VeriorPies/ParrelSync) to test a server and clients in the editor at the same time

## Getting started

1. Install Unity **2022.3.8f1** with the **Universal Windows Platform** build module.
2. Clone this repository and open the folder in Unity Hub.
3. Open the scene `Assets/Rayna/Scenes/MainScene 3.unity`.
4. Press Play. Start one instance as the server (desktop admin) and another as a client (MR teacher or student).
   - To run both in the editor, open **ParrelSync > Clones Manager**, make a clone, and open it in a second Unity window.
5. To build for HoloLens 2, switch the platform to **Universal Windows Platform** in **File > Build Settings**, then build and deploy from Visual Studio.

The server and all clients must be on the same local network.

## Where the data is saved

The server saves all data as JSON files in `Assets/StreamingAssets/`:

| File | What it holds |
| --- | --- |
| `UniversityData.json` | Universities and their courses |
| `TeacherData.json` | Teacher accounts |
| `StudentData.json` | Student accounts |
| `UniversityUsers.json` | Which teachers and students belong to each university |
| `TimetableData.json` | Saved timetables for each user |

## Project structure

| Folder | What is in it |
| --- | --- |
| `Assets/Rayna/Scene 2/Script/` | Main app logic: login, users, universities, courses, timetables and saving |
| `Assets/Rayna/Prefabs/`, `Assets/Rayna/Scene 2/Prefab/` | UI panels and buttons. `Server` prefabs are for the desktop admin, `Client` prefabs are for the MR app |
| `Assets/Customized Prefabs/Login/` | Server and client start-up and automatic server discovery on the local network |
| `Assets/Rayna/Scenes/` | App scenes. `MainScene 3` is the main scene |
