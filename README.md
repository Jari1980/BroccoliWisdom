# BroccoliWisdom
A small full-stack application serving random broccoli wisdom every minute.

BroccoliWisdom is a hands-on project built to explore modern .NET development, Azure Functions, React, and Docker.

An Azure Functions timer trigger selects a new random broccoli wisdom every minute. An ASP.NET Core API exposes the current wisdom, while a React frontend displays it in a simple interface.

The application can run locally using individual development servers or as a complete containerized application using Docker Compose.

## Features
- 10 original broccoli wisdoms
- Automatic wisdom rotation every minute
- Random selection without immediately repeating the previous wisdom
- REST API built with ASP.NET Core
- Azure Functions timer trigger
- React frontend with TypeScript
- Docker support with Docker Compose
- Azurite for local Azure Storage emulation
- Automated API unit tests
- No database required

## Architecture
```text

                    Browser
                       |
                       v
                +-------------+
                |   React     |
                |   + Nginx   |
                +-------------+
                       |
                       | /api
                       v
                +-------------+
                | ASP.NET Core|
                |     API     |
                +-------------+
                       ^
                       |
                HTTP POST /next
                       |
                +-------------+
                |   Azure     |
                |  Functions  |
                | TimerTrigger|
                +-------------+
                       |
                       v
                +-------------+
                |   Azurite   |
                |   Storage   |
                +-------------+
```

## Technology Stack

Backend
- .NET 10
- ASP.NET Core Web API
- Azure Functions v4
- .NET Isolated Worker
- Dependency Injection
- HttpClientFactory
  
Frontend
- React 19
- TypeScript
- Vite
- ESLint
  
Infrastructure
- Docker
- Docker Compose
- Nginx
- Azurite
  
Testing
- xUnit

## Project Structure
```text
BroccoliWisdom/
|
├── src/
│   ├── Broccoli.Api/
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Properties/
│   │   ├── Dockerfile
│   │   └── Program.cs
│   │
│   └── Broccoli.Functions/
│       ├── Functions/
│       ├── Dockerfile
│       ├── Program.cs
│       └── host.json
│
├── frontend/
│   ├── src/
│   ├── Dockerfile
│   ├── nginx.conf
│   └── package.json
│
├── tests/
│   └── Broccoli.Api.Tests/
│
├── docker-compose.yml
├── .dockerignore
└── BroccoliWisdom.sln
```

# Getting Started
There are two ways to run BroccoliWisdom locally:

- Run each component individually for development.
- Run the entire application using Docker Compose.

## Option 1: Local Development
Prerequisites
- .NET 10 SDK
- Azure Functions Core Tools v4
- Node.js and npm
- Azurite

### 1. Install Azurite
If you don't already have Azurite installed:
```bash
npm install -g azurite
```
Start Azurite using:
```bash
azurite
```
### 2. Start the API
From the repository root:
```bash
dotnet run --project src/Broccoli.Api
```
The API is available at:
http://localhost:5054
### 3. Start Azure Functions
Open another terminal:
```bash
func start --script-root src/Broccoli.Functions
```
The timer trigger executes every minute and wisdom is swapped.

### 4. Start the frontend
Open another terminal:
```bash
cd frontend
npm install
npm run dev
```
The frontend is available at:
http://localhost:5173

The development environment uses .env.development:
```text
VITE_API_URL=http://localhost:5054
```

## Option 2: Docker Compose
Docker Compose starts the complete application, including the API, Azure Functions, frontend, and Azurite.

Prerequisites
- Docker Desktop
- Docker Compose

### 1. Start the application
From the repository root:
```bash
docker compose up --build -d
```

### 2. Access the application
```text
Service	          URL
Frontend	  http://localhost:8080
API	          http://localhost:5054
Current wisdom	  http://localhost:5054/api/wisdom
```

The frontend communicates with the API through an Nginx reverse proxy. This keeps internal Docker networking separate from browser communication.

### 3. Verify containers
```bash
docker compose ps
```

### 4. Stop the application
```bash
docker compose down
```
Azurite data is stored in a named Docker volume and is preserved when containers are stopped.

To remove containers and stored volume data:
```bash
docker compose down -v
```

## API Endpoints
```text
Method	  Endpoint	          Description

GET	    /api/wisdom	          Retrieves the current wisdom
POST	    /api/wisdom/next	  Selects the next random wisdom
```
## Azure Functions
The application uses an Azure Functions timer trigger.
```bash
[Function(nameof(BroccoliWisdomTimer))]
public async Task Run(
    [TimerTrigger("0 * * * * *")] TimerInfo timerInfo)
{
    // Requests the next broccoli wisdom from the API.
}
```
The CRON expression:
```text
0 * * * * *
```
executes the function once every minute.

The function communicates with the API over HTTP and logs the selected wisdom.

## Running Tests
Run all tests from the repository root:
```bash
dotnet test
```

## Purpose
This project was created as a small hands-on exercise to revisit C# and explore how different technologies can work together in a modern full-stack application.

The goal was to keep things intentionally simple:

- No database.
- No unnecessary infrastructure.
- No complicated architecture.
- Just a small application with a few moving parts.
- And, of course, broccoli.

## Image
<img width="610" height="839" alt="BroccoliWisdom" src="https://github.com/user-attachments/assets/281e99b9-0a69-4940-8d49-4a423d1874b4" />
