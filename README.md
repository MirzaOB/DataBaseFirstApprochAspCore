# 📊 ASP.NET Core MVC CRUD Application (Database-First)

## 📌 Overview

This project is a **CRUD (Create, Read, Update, Delete) web application** built using:

* ASP.NET Core MVC
* Entity Framework Core (Database-First Approach)
* SQL Server
* Razor Views

The application manages **Students and Employees** with a modern UI design using **glassmorphism and gradient styling**.

---

## 🚀 Features

### 👨‍🎓 Student Management

* Add new students
* View student list
* Edit student details
* Delete students
* View detailed student information

### 👨‍💼 Employee Management

* Add employees
* View employee list
* Update employee records
* Delete employees
* View employee details

---

## 🎨 UI Features

* Modern **Glassmorphism design**
* Gradient background (dark professional theme)
* Responsive layout
* Styled tables with hover effects
* Clean form UI with proper spacing
* Confirmation UI for delete operations

---

## 🏗️ Project Structure

```
Models/
│── Student.cs
│── Employee.cs
│── DbContext

Controllers/
│── StudentsController.cs
│── EmployeesController.cs

Views/
│── Students/
│── Employees/
│── Shared/

wwwroot/
│── css/
│── js/
```

---

## 🛠️ Technologies Used

* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* Bootstrap (customized)
* HTML, CSS

---

## ⚙️ Setup Instructions

### 1️⃣ Clone Repository

```[
git clone https://github.com/MirzaOB/DataBaseFirstApprochAspCore.git
```

### 2️⃣ Open in Visual Studio

* Open solution file (.sln)

### 3️⃣ Configure Database Connection

Update `appsettings.json`:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DB;Trusted_Connection=True;"
}
```

### 4️⃣ Run the Project

* Press **F5** or click **Run**
* Application will start in browser

---

## 🧠 Approach Used

This project uses **Database-First Approach**:

1. Database created in SQL Server
2. Models generated using `Scaffold-DbContext`
3. Controllers and Views created using scaffolding

## 📈 Future Improvements

* Add authentication (Login/Register)
* Add dashboard with analytics
* Implement search and pagination
* Add API integration
* Improve validation

---

## 🤝 Contributing

Feel free to fork this repository and improve it.

---

## 📜 License

This project is open-source and free to use.

---

## 🙌 Acknowledgment

This project is built for learning **ASP.NET Core MVC and Entity Framework Core** with modern UI practices.

---
