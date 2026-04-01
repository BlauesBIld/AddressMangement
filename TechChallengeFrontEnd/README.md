# TechChallengeFrontEnd

Angular 21 frontend for the address management challenge.

## Overview

This frontend provides:

- address directory with filtering, pagination, and sorting
- selectable columns for list responses
- create and edit form for address entries
- searchable city dropdown backed by the backend API
- login flow with simple role-based access
- admin pages for cities and countries

## Tech Stack

- Angular 21
- TypeScript
- RxJS
- Angular Router
- Angular Reactive Forms

## Prerequisites

Install the following locally:

- Node.js
- npm
- the backend running locally

## Backend Dependency

The frontend currently targets the backend at:

- `https://localhost:44357`

This is configured in:

- [address.ts]
- [auth.ts]

Before starting the frontend, make sure the backend is running on that port.

## Install Dependencies

From the frontend folder:

```powershell
npm install
```

## Start The Frontend

From the frontend folder:

```powershell
npm start
```

Then open:

- `http://localhost:4200`

## Build

To create a production build:

```powershell
npm run build
```

## Run Frontend Tests

```powershell
npm test -- --watch=false
```

## Features

### Address Directory

The directory supports:

- filtering by first name, last name, street, city, and country
- pagination
- sorting
- choosing how many entries are shown per page
- choosing which columns should be requested and displayed

The visible columns feature is backend-driven, meaning the selected columns are sent to the API and influence the projected response payload.

### Address Form

The form supports:

- creating addresses
- editing addresses
- backend-aligned validation
- searchable city selection using a dropdown

The city field itself is not free text. The user selects a city from the backend-driven dropdown.

### Authentication

The frontend includes a simple login page and role-aware navigation.

Demo users:

- `admin / admin123`
- `user / user123`
- `guest / guest123`

Role behavior:

- `admin`: full access including city and country maintenance
- `user`: can edit addresses
- `guest`: can only view data

## Local Run Order

Recommended local startup order:

1. Start PostgreSQL.
2. Change into `TechChallengeBackEnd`.
3. Run `dotnet ef database update`.
4. Start the backend on `https://localhost:44357`.
5. Start the frontend with `npm start`.
6. Open `http://localhost:4200`.

## Notes

- the frontend expects CORS to be enabled on the backend for `http://localhost:4200`
- authentication is intentionally simplified for the challenge
- API URLs are currently hardcoded for local development
