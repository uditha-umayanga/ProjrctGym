<div align="center">
  <h1>🏋️‍♂️ GymCare — Your Fitness, Our Priority</h1>
  <p>
    <strong>A self-paced desktop fitness & nutrition management system tailored to your BMI, activity level, and local diet.</strong>
  </p>

  <p>
    <img src="https://img.shields.io/badge/.NET%20Framework-C%23%20WinForms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="C# WinForms" />
    <img src="https://img.shields.io/badge/Database-MS%20SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
    <img src="https://img.shields.io/badge/IDE-Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white" alt="Visual Studio" />
    <img src="https://img.shields.io/badge/Status-Completed-2EA44F?style=for-the-badge" alt="Status" />
  </p>
</div>

---

## 📖 Overview

**GymCare** is a C# Windows Forms desktop application backed by Microsoft SQL Server, designed to help individuals maintain their physical health without requiring a full-time personal trainer. Unlike standard workout apps that ignore regional diets or lack coach customization, GymCare calculates a user's **BMI (Body Mass Index)**, evaluates their activity level, and provides customized workout plans alongside a localized **Sri Lankan nutrition database**, progress tracking charts, and exportable daily reports.

---

## ✨ Key Features

* 🔐 **User Authentication:** Secure registration and login system connected to `GymCareDB`.
* 📊 **Automated BMI & Biometrics Tracking:** Calculates real-time BMI and health classification (*Underweight, Normal, Overweight*, etc.) using weight, height, gender, and activity level.
* 📈 **Interactive Weight Progress Graph:** Visualizes weight fluctuations and fitness progress over time directly on the user dashboard.
* 🏋️ **Personalized Workout Routines:** Assigns structured exercises (sets, reps, and duration) matched to the user's BMI range, gender, and fitness level.
* 🍛 **Sri Lankan Nutrition & Calorie Planner:** Includes a dedicated local food database (`SriLankanFoodItem`) with detailed macronutrients (*Calories, Protein, Carbs, Fat, Fiber*) categorized by meal times.
* 📄 **Daily Plan & Report Generation:** Generates downloadable/printable daily workout and meal reports for offline gym use.
* 💬 **Feedback & Task Completion Logs:** Tracks daily workout difficulty, task completion status, and user feedback.

---

## 🛠️ Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Frontend / UI** | C# Windows Forms (.NET Framework) |
| **Backend Logic** | C# (ADO.NET / `System.Data.SqlClient`) |
| **Database** | Microsoft SQL Server (`GymCareDB`) |
| **Development Tools** | Visual Studio, SQL Server Management Studio (SSMS) |

---

## 🗄️ Database Architecture (`GymCareDB`)

The relational database consists of 7 core tables designed to handle user profiles, health metrics, workout logic, and nutrition data:

* `User_Details` — Stores user credentials (`user_id`, `full_name`, `email_address`, `password_hash`).
* `User_Health_Details` — Stores user biometrics (`WeightKg`, `HeightCm`, `ActivityLevel`, `Gender`).
* `BMIClassification` — Maps BMI ranges (`BMI_Min`, `BMI_Max`) to health categories.
* `WorkoutPlans` & `PlanExercises` — Links user profiles to specific exercises, sets, and reps/durations.
* `SriLankanFoodItem` — Contains nutritional breakdowns (Calories, Protein, Carbs, Fat, Fiber) for local meals.
* `ProgressLevel` — Defines calorie adjustments, protein multipliers, and expected weekly weight changes.
* `gym_feedback` — Records daily weight check-ins, workout difficulty, and completion status.

---

## 📸 Application Screenshots

*(Tip: Upload your screenshots to a `screenshots/` folder in your repo to display them here)*

| Login Screen | Registration Form |
| :---: | :---: |
| <img src="screenshots/login.png" alt="Login Screen" width="400"/> | <img src="screenshots/register.png" alt="Register Screen" width="400"/> |

| Biometric User Inputs | Main Fitness Dashboard |
| :---: | :---: |
| <img src="screenshots/details.png" alt="User Inputs" width="400"/> | <img src="screenshots/dashboard.png" alt="Dashboard" width="400"/> |

---

## 🚀 Getting Started

### Prerequisites
* [Visual Studio 2019 / 2022](https://visualstudio.microsoft.com/) (with **.NET desktop development** workload installed)
* [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) & SSMS

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone [https://github.com/YOUR_USERNAME/GymCare-Fitness-Management-System.git](https://github.com/YOUR_USERNAME/GymCare-Fitness-Management-System.git)