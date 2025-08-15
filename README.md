
# Celebrity App

This project is split into two parts:

- **Backend:** `CelebrityApp` (.NET 8 Web API)
- **Frontend:** `CELEBRITY-APP-UI` (Angular 20.1 + TypeScript)

Project Structure:

## Backend
- ** CelebrityApp
-  *** Controles
-  *** Data - storage in a json file
-  *** Models
-  *** Scraper
-  *** Services
	
## Frontend
- ** celebrity-app-UI
-  *** Models
-  *** Services
-  *** Components

Technologies Used

## Backend
- ** .NET Core8: Web API framework
- ** C#: Primary programming language
- ** JSON: Data storage and configuration
- ** Dependency Injection: Built-in DI container

## Frontend
- ** Angular: Frontend framework
- ** TypeScript: Programming language
- ** HTML/CSS: Markup and styling


API Endpoints

- ** GET /api/celebrities - Get all celebrities
- ** GET /api/celebrities/{id} - Get celebrity by ID
- ** PUT /api/celebrities/{id} - Update celebrity
- ** DELETE /api/celebrities/{id} - Delete celebrity
- ** POST /api/celebrities/reset - Reset celebrity data
- ** POST /api/celebrities/scrape - Scrape celebrity data

Star the Application using bash

## Frontend
- ** cd celebrity-app-ui
- ** npm instal
- ** ng serve

## Backend
- ** cd CelebrityApp
- ** dotnet restore
- ** dotnet build
- ** dotnet run

## Access the Application
- ** Frontend: http://localhost:4200
- ** Backend: http://localhost:5171
- -** Swagger: https://localhost:7275/swagger/

## Run with Docker

- ** Backend
docker build -t celebrity-backend ./CelebrityApp/CelebrityApp
docker run -p 5000:8080 celebrity-backend

- ** Fromtrnd
docker build -t celebrity-frontend ./celebrity-app-ui
docker run -p 4200:80 celebrity-frontend

- ** Docker compose
docker-compose up --build
docker-compose down
