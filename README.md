# ARMatic – Augmented Reality Industrial Maintenance Assistant

<p align="center">
  <strong>AR-Powered Electrical Cabinet Diagnosis & Maintenance</strong>
</p>

ARMatic is an Augmented Reality (AR) application developed during the **Maintenance Industrielle 2025 Challenge**, organized by **Technology Development Systems (TDS)** at ENET'Com, Tunisia.

The project aims to simplify industrial electrical maintenance by combining computer vision, augmented reality, QR-code identification, and interactive maintenance guidance.

Using a smartphone or tablet, technicians can recognize electrical cabinets, inspect internal components, identify simulated faults, and visualize step-by-step repair instructions directly over the physical equipment.

## Project Information

| Field | Description |
|---|---|
| Project | ARMatic |
| Team | PheonixAR |
| Event | TDS – Maintenance Industrielle 2025 |
| Institution | ENET'Com – University of Sfax |
| Development period | May 24–27, 2025 |
| Platform | Android |
| Development environment | Unity 3D |
| AR Framework | Vuforia Engine |

## Key Features

### 1. Augmented Reality Recognition

- Recognition of electrical cabinets using Vuforia Image Targets.
- Detection and visualization of internal electrical components.
- 3D virtual overlays aligned with physical equipment.
- Interactive component selection.

### 2. QR Code Identification

- QR-code scanning using ZXing.
- Identification of the targeted electrical cabinet.
- Loading of corresponding cabinet information and maintenance data.

### 3. Intelligent Component Inspection

Technicians can interact with individual electrical components to access:

- Technical datasheets.
- Component lifespan information.
- Maintenance-related alerts.
- ESP32 pin configurations.
- Relay status inspection using visual LED indicators.

### 4. Electrical Fault Detection

The application focuses on simulated electrical failures, particularly:

- Missing cable detection.
- Wiring configuration verification.
- Identification of incorrect or incomplete connections.

### 5. AR-Assisted Repair Guidance

When a fault is detected, the application provides two visualization modes:

- **Initial State:** Displays the current electrical configuration and detected fault.
- **Solution:** Displays the correct wiring configuration through AR overlays and visual guidance.

### 6. Interactive User Interface

- User authentication.
- Maintenance instructions and checklists.
- Safety warnings and confirmation messages.
- Component information panels.

## System Architecture

The application follows this general workflow:

1. **Authentication:** The user logs into the application.
2. **QR Identification:** The QR code attached to the electrical cabinet is scanned.
3. **AR Initialization:** Vuforia initializes the camera and loads the corresponding AR scene.
4. **Cabinet Recognition:** The physical electrical cabinet is recognized using image targets.
5. **Component Inspection:** Virtual overlays identify and display information about electrical components.
6. **Fault Detection:** The system checks simulated failure scenarios, including missing cables.
7. **Maintenance Assistance:** The application displays the initial configuration and the proposed repair solution.
8. **Task Completion:** The technician follows the visual instructions and maintenance checklist.

## Technologies & Tools

| Technology | Purpose |
|---|---|
| Unity 3D | Main application development |
| C# | Application logic and interaction |
| Vuforia Engine | Image-target tracking and AR recognition |
| ZXing.Net | QR-code detection and decoding |
| Unity Canvas | Interactive user interface |
| Android | Deployment platform |

## Hardware Components

The electrical cabinet prototype includes:

- SMPS power supply.
- ESP32 modules.
- DC-DC converters.
- Terminal blocks.
- Electrical relays.
- Simulated electrical failure scenarios.

## Installation & Setup

### Prerequisites

- Unity 2022.3 LTS.
- Vuforia Engine SDK.
- ZXing.Net for Unity.
- Android Build Support.
- Android smartphone or tablet with a rear camera.

### Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/jbeli25/ARMatic.git
   ```

2. Navigate to the project directory:

   ```bash
   cd ARMatic
   ```

3. Open Unity Hub.
4. Select **Add Project from Disk**.
5. Select the cloned project directory.
6. Open the project using a compatible Unity version.
7. Configure Vuforia Engine and the required image targets.
8. Configure the QR-code recognition system.
9. Connect an Android device.
10. Build and run the application.

**Note:** The repository should include the Unity project files and required dependencies. Vuforia configuration, target databases, and Android build settings may need to be configured before running the application.




## Future Improvements

- Voice-controlled maintenance assistance.
- Compatibility with Microsoft HoloLens and Magic Leap.
- Web-based dashboard for real-time fault visualization.
- Remote monitoring and maintenance logging.
- Support for additional electrical cabinet configurations.
- Integration with backend services such as Firebase or Node.js APIs.

## Team – PheonixAR

Developed by:

- Nedra Jbeli
- Ons Zaweli
- Malek Ouaer
- Sabrine Mouelhi
- Afrah Salem

## Acknowledgments

Developed as part of the **Maintenance Industrielle 2025 Challenge**, organized by Technology Development Systems (TDS), at ENET'Com – University of Sfax.

---

**ARMatic – Making Industrial Maintenance Smarter Through Augmented Reality.**
