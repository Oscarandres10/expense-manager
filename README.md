# 💳 Expense Manager

A full-stack web application for managing company team payments, built with ASP.NET MVC and C#.

## 📋 Description

**Payment Management System** is a web app that allows company employees to register and track their payments. Each user belongs to a team, and the system provides detailed reporting by month, payment type, and team.

> "Seamless. Secure. Smart"

## ✨ Features

- 🔐 **Login / Logout** with session management
- 👤 **User profile** with auto-generated company email
- 💰 **Payment management** — register, list, and filter payments
- 🔄 **Two payment types:** Recurring (subscriptions/installments) and One-time
- 📊 **Monthly reports** — filter payments by month and year
- 🏷️ **Expense categories** — full CRUD (create, edit, delete)
- 👥 **Team view** — see all users in your team
- 💳 **Payment methods:** CREDIT, DEBIT, CASH
- 📧 **Auto-generated emails** combining name + last name + @laEmpresa.com

## 🛠️ Technologies

- C# / .NET 8
- ASP.NET MVC
- Visual Studio 2022
- Object-Oriented Programming (inheritance, polymorphism, interfaces)

## 🏗️ Architecture

The solution is structured in two projects:

| Project | Type | Responsibility |
|---------|------|---------------|
| `Dominio` | Class Library | Domain classes, business logic, validations |
| `Obligatorio2` | ASP.NET MVC Web App | Controllers, Views, UI |

### Main domain classes:

| Class | Description |
|-------|-------------|
| `Sistema` | Manages all lists (users, teams, payments, expenses) |
| `Usuario` | User data with auto-generated email |
| `Equipo` | Work team with auto-incremental ID |
| `TipoGasto` | Expense category (reusable across payments) |
| `Pago` | Abstract base class for payments |
| `PagoUnico` | One-time payment with receipt number |
| `PagoRecurrente` | Recurring payment with date range |

## 💡 Business Rules

- **One-time payments** get a **10% discount** (20% if paid in cash)
- **Recurring payments without end date** have a **3% surcharge**
- **Recurring with end date** surcharge varies by installments:
  - 5 or less → 3%
  - 6 to 9 → 5%
  - 10 or more → 10%
- **Auto-generated email:** first 3 letters of name + first 3 letters of last name + `@laEmpresa.com`
- If email already exists, a number is appended to avoid duplicates

## 🚀 How to Run

1. Clone the repository:
```bash
git clone https://github.com/Oscarandres10/expense-manager
```
2. Open `Obligatorio2.sln` in **Visual Studio 2022**
3. Right-click on `Obligatorio2` project → **Set as Startup Project**
4. Press **F5** to run

## 📚 Academic Context

Built as a mandatory project for **Programación 2** at Universidad ORT Uruguay.

- **Career:** Analista Programador
- **Academic average:** 96%
