Online Document Verification System

The Online Document Verification System is a desktop-based application developed using C# Windows Forms and MySQL. This system allows users to upload documents digitally while enabling administrators to verify or reject them efficiently.

It is designed to replace manual document verification processes with a secure, fast, and user-friendly digital solution.

🚀 Features:

🔐 Secure User Registration & Login

📤 Upload multiple types of documents (CNIC, Degree, Certificate, Passport, CV)

📊 View uploaded documents with status updates

🛠️ Admin Dashboard for document verification

✔️ Approve or ❌ Reject documents

📁 Store and manage records using MySQL database

🖥️ Interactive and user-friendly GUI (Windows Forms)

🛠️ Technologies Used:

Frontend: C# Windows Forms

Backend: MySQL Database

Language: C#

Connector: MySql.Data

Concepts:

Object-Oriented Programming (OOP)

Event-Driven Programming

Database Connectivity

CRUD Operations

📂 System Modules:

👤 User Side

Registration & Login

Upload Documents

View Document Status

🛡️ Admin Side:

View all uploaded documents

Verify or Reject documents

Update document status

🔄 Workflow:

User registers and logs into the system

User uploads required documents

Documents are stored in the database with a Pending status

Admin reviews documents

Admin verifies or rejects documents

Status is updated and visible to the user

🗄️ Database Structure:

Users Table

UserId

FullName

Email

Password

Role

Documents Table

DocumentId

UserId

DocumentName

DocumentType

DocumentPath

Status

UploadDate

🎯 Project Objective:

To develop a secure and efficient system that:

Simplifies document submission

Automates verification processes

Ensures safe data handling

Provides a smooth user experience

📌 Outcomes:

Functional desktop application with GUI

Secure authentication system

Efficient document management

Hands-on experience with database integration

✅ Conclusion:

This project demonstrates the practical implementation of GUI-based applications, database integration, and event-driven programming. It provides a reliable solution for digital document verification and management.
