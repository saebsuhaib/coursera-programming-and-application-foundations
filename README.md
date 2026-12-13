# MyNotesApp

## Project Overview

MyNotesApp is a full-stack, cloud-hosted web application that allows users to register accounts and create, view, edit, and delete personal notes.

## Live Application

https://mynotesapp-web-b9dycnf8e0c5eqfj.swedencentral-01.azurewebsites.net

## Source Code

https://github.com/saebsuhaib/coursera-programming-and-application-foundations

## Technologies Used

- React
- JavaScript
- Bootstrap
- Vite
- C#
- ASP.NET Core
- Entity Framework Core
- MySQL
- Microsoft Azure
- GitHub Actions
- Figma

## Application Features

- User registration
- User login and logout
- Create, read, update, and delete notes
- Persistent database storage
- Private notes associated with individual user accounts
- Protected dashboard navigation

## Security

- Secure password hashing
- Cookie-based authentication
- User-specific note authorization
- CSRF protection
- Authentication rate limiting
- Encrypted cloud database connections

## Cloud Architecture

The React frontend and ASP.NET Core backend are hosted together using Azure App Service. The backend communicates with Azure Database for MySQL to store user accounts and notes.

## Continuous Deployment

GitHub Actions automatically builds the React frontend, publishes the ASP.NET Core backend, and deploys the application to Azure whenever changes are pushed to the main branch.

## Development Process

The project followed an Agile development approach using GitHub Issues, a GitHub Projects board, user stories, and development iterations. Figma was used to design the application interface before implementation.

## Documentation

Development, testing, database integration, and deployment screenshots are available in the screenshots folder of this repository.
