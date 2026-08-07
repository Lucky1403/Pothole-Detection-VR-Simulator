# Pothole Detection VR Simulator

A VR driving simulator that demonstrates how a real-world pothole detection system would function, using a severity-based alert system to warn drivers before they encounter potholes.

## Overview

This project is the VR simulation component of a group project focused on machine learning-based pothole detection. While the ML team built the actual detection model, this simulator demonstrates how such a system would work in real life — placing the driver behind the wheel in VR and warning them of upcoming potholes through visual panels and sound alerts, classified by severity.

## Features

- **Full VR Driving Controls** — Accelerate, decelerate/reverse, and steer using motion-based controller input
- **Severity-Based Pothole Warnings** — Color-coded alert panels (blue/orange/red) indicate pothole severity before you reach it
- **Audio Alerts** — Beeping sound alerts scale in intensity based on pothole severity
- **Realistic Steering Interaction** — Grab and rotate a physical in-world steering wheel to steer

## Controls

| Action | Input |
|---|---|
| Accelerate | Right Controller Pinch/Forward Trigger |
| Decelerate / Reverse | Left Controller Pinch/Forward Trigger |
| Steer | Grab Trigger (grab steering wheel) + rotate hand |

## Pothole Severity Alert System

| Severity | Panel Color | Alert Behavior |
|---|---|---|
| Low | Blue | No beep alert |
| Medium | Orange | Moderate beep alert |
| High | Red | Intense/urgent beep alert |

The alert panel and beeping sound trigger before the vehicle reaches the pothole, giving the driver time to react — mirroring how a real-time pothole detection and warning system would function on the road.

## Tech Stack

- **Engine:** Unity 6000.0.34f1
- **Framework:** XR Interaction Toolkit
- **Language:** C#

## Project Context

This simulator was built as part of a group project. The pothole detection itself (image-based ML model) was developed by teammates; this repository/module covers the VR driving simulation and severity-based alert system that shows how the detection output would be used in a real driving scenario.

## Getting Started

1. Clone or download the project
2. Open in Unity 6000.0.34f1
3. Ensure XR Interaction Toolkit package is installed via Package Manager
4. Connect a compatible VR headset
5. Build and deploy, or run in Play mode with XR simulation

