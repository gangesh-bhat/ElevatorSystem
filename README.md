# Elevator System
## Overview
  This system demonstrates a real‑time, multi‑elevator control simulation with:- **Interactive Angular UI + Web API + SignalR integration**. 
  Backend system implements dynamic assignment + movement algorithm to reduce wait time, improved efficiency & optimized response time. UI application will you give you real simulation feel with SignalR integration

## Project Structure
### 1. Angular UI (localhost:4200)
- Purpose: Provides a real‑time dashboard and control panels for elevators.
- Main Features:
  - Elevator Car Panels (floor buttons + indicator)
  - Floor Panels per floor (Up/Down hall call buttons + indicator).
  - Indicators Real‑time updates of elevator positions and directions in elevator car & in all floor panel's as well
  - SignalR Integration
  - Automatic reset of button states when requests are served.
  - Angular Material UI
  - Polished buttons, icons (arrow_upward, arrow_downward, pause_circle, etc.), and layouts.

### 2. ASP.NET WebAPI (localhost:5101)
- Purpose: Core scheduling and elevator logic, exposed via REST endpoints.
- Main Features:
  - Car Requests (From inside car using floor button)
  - Hall Requests (From elevator lobby for Up/Down direction)
  - HybridScheduler direction driven Logic **combination of Nearest elevator + LowestETA**
  - **Opportunistic/en-route stop** to reduce wait time & improve efficiency.
  - SignalR Hub
  - Elevator/Elevators State returning details like current floor, direction.
  - Can configure different strategies (Round Robin, etc.).
  - Pushes live updates to the Angular UI whenever elevator state changes.

## Running the System
 ### - Start the API (Backend) on (http://localhost:5101)
 
    git clone https://github.com/gangesh-bhat/ElevatorSystem.git
    cd ElevatorSystem.Api
    dotnet restore
    dotnet run --project ElevatorSystem.Api
    
 ### - Start UI Application (Optional) on (http://localhost:4200)
    
    git clone https://github.com/gangesh-bhat/ElevatorControlSystem_UI.git
    cd elevator-ui
    ng serve
    
 ### Usage
  - Open http://localhost:4200 in browser.
  - Interact with elevator car panels and floor panels.
  - Observe real‑time updates from backend via SignalR.
    
## Tech Stack
- Frontend: Angular 21+, Angular Material, Signals, HttpClient, SignalR client.
- Backend: ASP.NET Core WebAPI, Dependency Injection, Scheduler strategies, API Versioning.
- Realtime Updates: Signal Integration 
- Unit Testing: xUnit

## Architecture

![Architecture Diagram](Documentation/ElevatorControlSystem.jpg)

## API Specifications
The backend exposes REST endpoints for elevator control and state management. Below are the main endpoints with example requests and responses.

**1. Car Requests:** To request specific floor from inside a car.

```
POST /api/v1.0/Request/Car
Request
{
  "floor": 5
  "elevatorId": 1
}

Response
{
  "requestId": "a5b7af01-ce08-48d9-8518-ac7932e89549",
  "requestType": "Car",
  "success": true,
  "assignedElevator": 2,
  "message": "Car request for floor 4 to elevator 2 submitted successfully"
}
```

**1. Hall Requests:** To request elevator from the elevator lobby

```
POST /api/v1.0/Request/Hall
Request
{
  "floor": 8,
  "direction": "Up"
}

Response
{
  "requestId": "29c4d36a-5c32-4efd-86c8-9d113b2fed34",
  "requestType": "Hall",
  "success": true,
  "assignedElevator": 0, //Note: elevator will be assigned dynamically based on scheduling logic
  "message": "Hall request from floor 8 for Up direction is submitted successfully"
}
```

**3. Real-Time Updates (SignalR)**
- Hub URL: http://localhost:5101/elevatorHub
- Events pushed to UI:
- ElevatorStateChanged
{
  "elevatorId": 1,
  "currentFloor": 4,
  "direction": "MovingUp"
}
- Used by Angular UI to update indicators and reset pressed buttons.

## Elevator UI Screen

![Elevator UI](Documentation/Elevator_UI_Screen.jpg)
