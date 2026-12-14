# No One Left Behind (NEXUS)

**Evacuation plans count people. Ours asks who can't leave on their own.**

A flood evacuation planner for PICO, built for the PICO Space Program "Build with AI".

## What works today
- Simulates a rising water level
- Calculates the risk of each zone (Low, Medium, High)
- Orders zones by risk, people who need help, and population
- Calls the PICO SDK to vibrate the controllers when a zone reaches high risk (not yet tested on a device or emulator)

All zones and numbers are fictional demo data.

## Planned
- 3D spatial scene with rising water
- Rescue plan: who helps whom
- "What if the bridge falls?" scenarios
- AI that explains each decision

## How to run
1. Install Unity 6000.3.25f1 with Android Build Support, Android SDK & NDK Tools and OpenJDK
2. Clone this repository and open the folder in Unity
3. Open Assets/Scenes/SampleScene.unity
4. Press Play and watch the Console; the first alert appears after about 25 seconds

No APK is available yet.

## Built with
- Unity 6.3 LTS and C#
- PICO Unity SDK 6.3.2
- AI assistance: Claude (guidance and code)

## Team
Viviana Plata Ovalle (Colombia). Looking for teammates!

## License
MIT
