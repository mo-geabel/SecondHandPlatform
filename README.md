# 📦 Second Hand Marketplace  
### ASP.NET Core MVC — C2C E-Commerce Platform  
**Course:** ISE309 - Web Programming  
**Student:** *Mohammed Ahmed Hussein Geabel, Mohammad Mohammadi*  
**Student ID:** B221200576, B221200577  

---

## 📖 Project Overview

This project is a fully functional **Consumer-to-Consumer (C2C)** marketplace built using **ASP.NET Core MVC 8.0**.  
It allows users to buy and sell second-hand products, manage payments through a secure **Escrow System**, track cargo, report inappropriate items, and maintain a digital wallet.

The solution follows **Clean Architecture**, utilizing **Repository Pattern** and **Dependency Injection** for scalability and separation of concerns.

---

## 🌟 Features

### ✅ Core Requirements
- **Authentication & Authorization** using ASP.NET Core Identity  
- **Role-Based Access Control** (User & Admin)  
- **Product CRUD** operations restricted to the product owner  
- **Category CRUD** (Admin-only)  
- **Advanced Search & Filtering**  
- **Multiple Image Uploads** with carousel display  

---

## 🚀 Bonus Features (Advanced)
### 🔒 Escrow Payment System
- Buyer pays → money held by system (`Processing`)
- Buyer confirms delivery → system releases funds to Seller Wallet

### 📦 Cargo Workflow
- Admin marks product as **Shipped**
- Buyer confirms **Delivered**
- Automatic status updates

### 🚨 Reporting System
- Users report inappropriate items (scam, harassment, etc.)
- Admin panel for viewing, replying, and deleting reported items instantly

### ☁️ AWS S3 Cloud Storage (Optional)
Store images in AWS S3 instead of a local server.

### 📊 User Dashboards
- **My Products** (selling)
- **My Purchases** (buying)
- **My Reports**

---

## 🏗️ Technical Architecture

**Backend:** ASP.NET Core 8.0 MVC  
**Database:** - SQL Server Express  
- SQL Server Developer Edition  
- LocalDB  
**Frontend:** Bootstrap 5, Razor Views, jQuery  

### 🧱 Design Patterns Used
- **Repository Pattern** (IProductRepository, ICategoryRepository, IReportRepository)  
- **Dependency Injection** for all services  
- **Service Layer** with pluggable image storage (`IImageService`)  

---

## 🛠️ Setup & Installation

### 1️⃣ Clone the repository
```bash
git clone https://github.com/SauWebProgramming/web-programming-project-2025-mo-geabel.git
cd website
```

### 2️⃣ Prepare the database

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --context ApplicationDbContext
```
---
### 3️⃣ (Optional) Configure AWS S3
```json

"AWS": {
  "AccessKey": "YOUR_KEY",
  "SecretKey": "YOUR_SECRET",
  "Region": "eu-central-1",
  "BucketName": "your-bucket"
}
```

### 4️⃣ Run the application
```bash
dotnet run
```

### 5️⃣ Admin Login
Email: admin123@gmail.com
Password: Admin123456!

