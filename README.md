# InvoiceTracker

InvoiceTracker is a simple WPF desktop application built with .NET 8 (C#) that demonstrates the MVVM (Model–View–ViewModel) pattern.  
It allows users to add, delete, filter, and update invoices stored in memory, providing a clear example of modern desktop application architecture.

---

## Features

- Add, delete, and mark invoices as paid  
- Filter invoices by customer name or status  
- Full MVVM architecture (Model–View–ViewModel)  
- Written in C# with WPF (XAML views, ViewModels, and Models)  
- In-memory repository (no external database required)

---

## Architecture Overview

The application follows the MVVM pattern, separating responsibilities for better structure and testability:

| Layer | Description | Example Files |
|-------|--------------|----------------|
| **Model** | Defines data entities (e.g., Invoice, InvoiceStatus). | `Invoice.cs` |
| **ViewModel** | Contains logic, exposes properties and commands for the UI. | `MainViewModel.cs` |
| **View (XAML)** | Defines the user interface and binds to the ViewModel. | `MainWindow.xaml` |
| **Command** | Implements button logic (Add, Delete, etc.) via ICommand. | `RelayCommand.cs` |
| **Repository** | Simulates data storage (CRUD operations in memory). | `IInvoiceRepository.cs`, `InMemoryInvoiceRepository.cs` |

---

##  File Structure

```text
InvoiceTracker/
│
├── Commands/
│   └── RelayCommand.cs              # Implements ICommand for button bindings
│
├── Models/
│   └── Invoice.cs                   # Invoice data class and status enumeration
│
├── Repositories/
│   ├── IInvoiceRepository.cs        # Interface defining CRUD operations
│   └── InMemoryInvoiceRepository.cs # Stores invoices in memory
│
├── ViewModels/
│   └── MainViewModel.cs             # Core logic for filtering, adding, and deleting
│
├── MainWindow.xaml                  # UI layout and bindings
├── MainWindow.xaml.cs               # Sets DataContext to MainViewModel
├── App.xaml                         # Application entry point

---

## .NET Project Format

The `.csproj` file defines how the project is built and run.  
It specifies metadata, target frameworks, dependencies, and build options.

This project targets **.NET 8.0 (Windows)** using **WPF**.

### Commands to run the app

```bash
dotnet build
dotnet run
```

---

## MVVM Pattern Explained

**Model:** Represents application data (for example, Invoice objects with properties like Customer, Amount, and Date).

**ViewModel:** Contains the app logic, exposing properties and commands (such as AddInvoiceCommand, DeleteInvoiceCommand) that the view can bind to.

**View:** XAML layout that binds directly to the ViewModel without containing any logic.

This design improves separation of concerns, making the app easier to maintain and extend.

---

## Technologies Used

- C#  
- .NET 8.0 (WPF)  
- MVVM Pattern  
- XAML for UI  
- Visual Studio Code or Visual Studio

---

## Example Commands

- **Add:** Creates a new invoice with placeholder data  
- **Delete:** Removes the selected invoice  
- **Mark Paid:** Updates invoice status to "Paid"  
- **Clear Filter:** Resets customer name and status filters

---

## Recommended Screenshots

- **Main Window** – Show the app running with sample invoices  
  `screenshots/main-window.png`

- **Adding an Invoice** – After clicking "Add"  
  `screenshots/add-invoice.png`

- **Filtering by Status** – Demonstrating filtering behavior  
  `screenshots/filter-view.png`

- **Project Structure** – Folder organization inside VS Code  
  `screenshots/project-structure.png`

---

## How to Run

1. Install **.NET SDK 8.0** or later.
2. Clone the repository:

```bash
git clone https://github.com/yourusername/InvoiceTracker.git
cd InvoiceTracker
```

3. Run the application:

```bash
dotnet run
```

A WPF window will open showing editable invoices.

---

## Example Output

When executed, the window displays a table with invoices and action buttons.

| ID | Customer | Amount | Date | Status |
|----|-----------|--------|------|--------|
| 1 | Acme Ltd | $230.50 | 2025-11-16 | Pending |
| 2 | Blue Retail | $99.99 | 2025-11-20 | Paid |
| 3 | Coffee Corner | $45.20 | 2025-11-22 | Overdue |


##  Screenshots

- **Main Window – Add and Delete Features**  
  ![Add and Delete Screenshot 1](screenshots/image.png)  
