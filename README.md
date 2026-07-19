# Motion Tracking

This project is a Unity demo for driving a character from motion-tracking data received over OSC. It listens for pose landmarks, then maps them onto the bones of a humanoid rig so the character follows the incoming motion in real time.

## Overview

The main logic lives in Assets/PoseReceiver.cs. The script starts an OSC server on port 8000, listens for messages such as /pose/0 through /pose/32, and applies each incoming position to the corresponding part of the character skeleton.

## Project layout

- Assets/PoseReceiver.cs — receives the OSC data and updates the character rig.
- Assets/Test.unity and Assets/Teapot.unity — example scenes for testing the setup.
- Packages — Unity package dependencies used by the project.

## Requirements

- Unity 2021.3 or newer
- A source that sends pose data over OSC to localhost on port 8000
- An Animator component on the character being driven

## Running the project

1. Open the project in Unity.
2. Load one of the sample scenes.
3. Make sure the PoseReceiver component is attached to an object in the scene and that it references an Animator.
4. Start your pose sender so it sends landmark data in the expected OSC format.
5. Enter Play mode to see the character respond to the incoming motion data.

## Notes

- The script includes a positionScale value that can be adjusted to change the visual size of the motion.
- The receiver expects each landmark to be sent as simple XYZ coordinates.
- This is a demo project, so some scene-specific adjustments may be needed depending on the character rig and the incoming data.
