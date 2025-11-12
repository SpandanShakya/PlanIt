# 🗂️ PlanIt — Project & Task Management System

[![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat&logo=asp.net&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=flat&logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![License](https://img.shields.io/badge/License-MIT-blue)](LICENSE)

**PlanIt** is a web-based project and task management system built with **ASP.NET Core MVC** and **SQL Server**, designed to help teams organize projects, assign tasks, upload attachments, and collaborate efficiently.

---

🚀 Features
✅ Project Management

Create, edit, and delete projects

Assign a project creator (user)

Track project timelines and statuses

✅ Task Management

Add, edit, and view tasks under specific projects

Assign tasks to users

Set task priority, due date, and status

Filter and search tasks easily

✅ Comment System

Add comments for each task

View all discussions related to a specific task

✅ Attachments

Upload and manage files related to tasks

View uploaded files directly in the browser

Automatically remove physical files when deleted from the database

✅ User Management

Manage project creators and task assignees

Display assigned users with full names

✅ Modern UI

Clean, responsive Bootstrap-based design

Dynamic search and project filters

Icons and badges for better task visualization

🛠️ Tech Stack
Category Technology
Frontend HTML5, CSS3, Bootstrap 5, JavaScript
Backend ASP.NET Core MVC
Database Microsoft SQL Server / LocalDB
ORM Entity Framework Core
Language C#
IDE Visual Studio 2022 / VS Code
File Storage Local directory (wwwroot/attachments/)
📁 Folder Structure

PlanIt/
│
├── Controllers/ # MVC Controllers (Projects, Tasks, Comments, Attachments, Users)
├── Models/ # Entity Models (Project, Task, Comment, Attachment, User)
├── Views/ # Razor Views (.cshtml files)
│ ├── Projects/
│ ├── Tasks/
│ ├── Comments/
│ ├── Attachments/
│ └── Shared/
│
├── Data/
│ └── AppDbContext.cs # EF Core database context
│
├── wwwroot/
│ ├── css/
│ ├── js/
│ └── attachments/ # Uploaded task files
│
├── appsettings.json # Database configuration
├── Program.cs # Application entry point
└── README.md # Project documentation

⚙️ Installation & Setup
1️⃣ Clone the Repository
git clone https://github.com/yourusername/PlanIt.git
cd PlanIt

2️⃣ Configure Database Connection

Edit your appsettings.json file and update the connection string.

For LocalDB:
"ConnectionStrings": {
"DefaultConnection": "Your_Connection_String"
}

For a SQL Server instance:
"ConnectionStrings": {
"DefaultConnection": "Server=YOUR_SERVER;Database=PlanItDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
}

3️⃣ Create Attachments Folder

Create the folder manually if it doesn’t exist:

mkdir wwwroot/attachments

Ensure the app has read/write permissions for this folder.

4️⃣ Apply Database Migrations

Run the following commands from the project root:

dotnet ef database update

If you modify models:

dotnet ef migrations add YourMigrationName
dotnet ef database update

5️⃣ Run the Application
dotnet run

Open the app in your browser:

https://localhost:5001

or

http://localhost:5000

💡 Usage Guide
👤 Users

Create users (FullName, Email, PasswordHash placeholder) to act as project creators or task assignees.

🧩 Projects

Create new projects and assign a creator. Start date is automatically assigned if configured.

✅ Tasks

Add tasks under projects, set priority, due date, and assign users.

📎 Attachments

Upload related files for tasks — saved under wwwroot/attachments/.
Clickable links open files directly in your browser.

💬 Comments

Add comments on tasks to facilitate collaboration and discussion.

🔍 Search & Filter

Use the task index page to filter by project or search by title, project name, or assigned user.

🧠 System Workflow
User → Creates Project → Adds Tasks → Assigns Users → Uploads Attachments → Adds Comments

Entity Relationships:

Project (1) → (M) Task

Task (1) → (M) Attachment

Task (1) → (M) Comment

User (1) → (M) Project (CreatedBy)

User (1) → (M) Task (AssignedTo)

🔐 Validation & Error Handling

Validation handled via Data Annotations ([Required], [StringLength], [EmailAddress], etc.)

Controllers check ModelState.IsValid for POST actions.

Database operations are wrapped in try-catch blocks for safety.

File I/O operations safely handle missing or inaccessible files.

Cascade delete prevention handled via OnDelete(DeleteBehavior.Restrict) or DeleteBehavior.NoAction.

📂 File Uploads & Serving

Uploaded files are stored under wwwroot/attachments/ for direct access.

Example:

/attachments/your-file.pdf

When uploading:

Use <input type="file" />

Upload with IFormFile

Save relative path in the database

When deleting:

Remove both the DB record and the physical file (if it exists)

⚠️ Troubleshooting & Notes
❗ Multiple Cascade Paths (SQL Error 1785)

Use:

.OnDelete(DeleteBehavior.Restrict)

or

.OnDelete(DeleteBehavior.NoAction)

❗ EF Tools Missing

Install Entity Framework CLI tools:

dotnet tool install --global dotnet-ef

Add scaffolding support:

dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design

❗ 404 When Opening Attachments

Ensure:

File exists under wwwroot/attachments/

File path uses relative path (attachments/filename.ext)

app.UseStaticFiles() is added in Program.cs

🧩 Development Notes

Use ViewBag or ViewData for dropdowns (projects, users)

Use eager loading (.Include(...)) for related entities in list/detail views

Keep foreign key properties for binding on POST requests

Preserve foreign key values on edit to avoid overwriting relationships

🚧 Future Enhancements

🔔 Real-time notifications with SignalR

👥 Role-based access control using ASP.NET Identity

📊 Analytics dashboard (task completion, overdue rates)

☁️ Cloud storage integration (Azure Blob / AWS S3)

📨 Email notifications for task updates and deadlines

👨‍💻 Developer Info

Author: Spandan Shakya
Framework: ASP.NET Core MVC
Database: SQL Server
License: MIT (optional)

🖼️ Screenshots (Coming Soon)

Add screenshots of your app once ready:

![Dashboard](screenshots/dashboard.png)
![Task List](screenshots/tasks.png)
![Project Details](screenshots/project-details.png)

✨ PlanIt — Work together seamlessly. Assign team members, share updates, and keep everyone in sync.
