# CLI-Based Inventory Management System
A C# Console Application implementing a full Inventory Management System using Object-Oriented Programming principles.

## 📋 Requirements
- .NET 8.0 SDK or later
- Windows / macOS / Linux

## 🚀 How to Run
```bash
cd InventorySystem
dotnet run
```

## 🔐 Default Login Credentials
| Username | Password   | Role  |
|----------|------------|-------|
| admin    | admin123   | Admin |
| staff1   | staff123   | Staff |

## 📁 Project Structure
```
InventorySystem/
├── Models/
│   ├── Category.cs          # Category model
│   ├── Supplier.cs          # Supplier model
│   ├── Product.cs           # Product model
│   ├── User.cs              # User model with roles
│   └── TransactionRecord.cs # Transaction log model
├── Services/
│   └── InventoryManager.cs  # Core business logic
├── Menus/
│   └── MainMenu.cs          # All menu screens
├── UI/
│   └── ConsoleUI.cs         # Console display helpers
├── Program.cs               # Entry point
└── InventorySystem.csproj
```

## ✅ Features
- **Category Management** – Add and view categories
- **Supplier Management** – Add and view suppliers
- **Product Management** – Add, view, search, update, delete products
- **Stock Management** – Restock and deduct stock with remarks
- **Transaction History** – Full log of all inventory actions
- **Reports** – Low stock alerts, total inventory value, full report
- **User Management** – Admin can add staff/admin users
- **Role-Based Access** – Admin vs Staff permissions

## 🏗️ OOP Concepts Used
- **Classes & Objects** – 5 models + service + UI classes
- **Constructors** – All models use parameterized constructors
- **Properties** – Private backing fields with public getters/setters
- **Encapsulation** – Validation inside property setters
- **Access Modifiers** – `private`, `public`, `readonly`
- **Methods** – Business logic in `InventoryManager`
- **Exception Handling** – `try-catch` throughout all menus
- **Enums** – `UserRole`, `TransactionType`
- **Computed Properties** – `IsLowStock`, `TotalValue`
