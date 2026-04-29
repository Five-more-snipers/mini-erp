# Mini ERP System

## Overview
This is a mini ERP (Enterprise Resource Planning) system consisting of:
- Frontend: Vue 3 application (mini-erp folder)
- Backend: ASP.NET Core Web API (MiniERP folder)

## Frontend (mini-erp)
Built with Vue 3, Vite, and Bootstrap/Vue Bootstrap Icons.

Key features:
- Navigation bar with links to Inventory, Create Order, Order History, Transaction History
- Responsive layout
- Vue Router for client-side routing
- Vue 3 Composition API with `<script setup>`

### Project Structure
- `src/App.vue` - Main layout with navigation and router-view
- `src/views/` - Contains page components (InventoryView.vue, CreateOrderView.vue, etc.)
- `src/router/` - Vue Router configuration
- `src/main.js` - Entry point

### Setup
```sh
cd mini-erp
npm install
npm run dev
```

## Backend (MiniERP)
Built with ASP.NET Core 6/7 Web API.

Key features:
- RESTful API endpoints
- Entity Framework Core for data access
- SQL Server database (likely)
- Controllers for handling business logic

### Project Structure
- `Controllers/` - API controllers
- `Models/` - Data models
- `Migrations/` - EF Core migrations
- `appsettings.json` - Configuration
- `Program.cs` - Application startup

### Setup
```sh
cd MiniERP
dotnet restore
dotnet run
```

## API Endpoints
(To be filled based on actual controllers)

## Database
(To be filled based on models and context)

## Development
Both frontend and backend can run concurrently for full-stack development.

## License
MIT