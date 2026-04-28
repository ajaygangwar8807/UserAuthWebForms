# 🧑‍💻 User Authentication Web Forms (C# + MongoDB)

A simple and secure **User Authentication System** built using **ASP.NET Web Forms (C#)** and **MongoDB**.
This project allows users to **register, login, and access a protected dashboard** with secure password handling.

---

## 📌 Features

* 📝 User Registration
* 🔐 Secure Login System
* 🔑 Password Hashing using bcrypt
* 📦 MongoDB Database Integration
* 🚫 Duplicate Email Validation
* 🧠 Session-Based Authentication
* 📊 Simple Dashboard

---

## 🏗️ Project Structure

```
UserAuthWebForms/
│
├── App_Code/
│   └── DBHelper.cs              # MongoDB connection helper
│
├── Styles/
│   └── style.css               # Basic styling
│
├── Register.aspx              # Registration UI
├── Register.aspx.cs           # Registration logic
│
├── Login.aspx                 # Login UI
├── Login.aspx.cs              # Login logic
│
├── Dashboard.aspx             # Protected page
├── Dashboard.aspx.cs          # Session handling
│
├── Web.config                 # App configuration
│
└── README.md                  # Project documentation
```

---

## ⚙️ Tech Stack

* **Frontend:** HTML, CSS, ASP.NET Web Forms
* **Backend:** C# (.NET Framework)
* **Database:** MongoDB
* **Libraries:**

  * MongoDB.Driver
  * BCrypt.Net-Next

---

## 🗄️ Database Details

* Database Name: `UserDB`
* Collection Name: `Users`

### 📄 User Document Structure

```json
{
  "_id": ObjectId,
  "Name": "Ajay",
  "Email": "ajay@email.com",
  "PasswordHash": "hashed_password"
}
```

---

## 🚀 Getting Started

### 1️⃣ Prerequisites

Make sure you have installed:

* Visual Studio (with ASP.NET support)
* MongoDB (running locally)
* .NET Framework

---

### 2️⃣ Clone the Repository

```bash
git clone https://github.com/your-username/UserAuthWebForms.git
cd UserAuthWebForms
```

---

### 3️⃣ Install Required Packages

Open **NuGet Package Manager Console** and run:

```bash
Install-Package MongoDB.Driver
Install-Package BCrypt.Net-Next
```

---

### 4️⃣ Configure MongoDB

Open `Web.config` and update connection string:

```xml
<appSettings>
  <add key="MongoConnection" value="mongodb://localhost:27017" />
</appSettings>
```

---

### 5️⃣ Run MongoDB Server

Make sure MongoDB service is running:

```bash
mongod
```

---

### 6️⃣ Run the Project

* Open solution in Visual Studio
* Press **F5** or click **Start**

---

## 🔄 Application Flow

### 📝 Registration

1. User enters Name, Email, Password
2. System checks for duplicate email
3. Password is hashed using bcrypt
4. User data stored in MongoDB

---

### 🔐 Login

1. User enters Email & Password
2. System fetches user from database
3. Password verified using bcrypt
4. Session created on success

---

### 🏠 Dashboard

* Accessible only after login
* Displays logged-in user email
* Redirects to login if session not found

---

## 🔐 Security Features

* Password hashing using bcrypt
* No plain text password storage
* Session-based authentication
* Basic validation for duplicate users

---

## ⚠️ Important Notes

* MongoDB must be running before starting the app
* Ensure correct connection string
* Do not store passwords in plain text
* Session expires on browser close

---

## 🧪 Future Improvements

* ✅ Email validation with regex
* 🔁 Forgot Password functionality
* 📧 Email verification system
* 🔓 Logout functionality
* 🎨 Improved UI with Bootstrap
* 🔐 JWT Authentication (for API version)

---

## 🐞 Common Issues & Fixes

### ❌ MongoDB Connection Error

✔ Ensure MongoDB is running

### ❌ Login Not Working

✔ Check password hashing & verification

### ❌ Session Not Working

✔ Enable session in Web.config

---

## 📸 Screenshots (Optional)

*Add screenshots of Register, Login, and Dashboard pages here*

---

## 🤝 Contributing

Pull requests are welcome! For major changes, please open an issue first.

---

## 📜 License

This project is for educational purposes.

---

## 👨‍💻 Author

**Ajay**
BCA Student | Aspiring Developer

---

## ⭐ Support

If you like this project, give it a ⭐ on GitHub!
