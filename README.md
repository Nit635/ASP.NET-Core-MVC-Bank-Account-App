# ASP.NET Core MVC Bank Account App

A simple Bank Account Management application built using ASP.NET Core MVC, C#, ADO.NET, and SQL Server.

## Technologies Used

- C#
- ASP.NET Core MVC
- ADO.NET
- SQL Server
- Razor Views
- Dependency Injection
- Repository Pattern

## Features

- Create a new bank account
- Enter Account Number, Name, and Balance
- Save account information into SQL Server
- Display a success page after inserting a record
- Parameterized SQL queries using ADO.NET

## Project Structure

- Models - Contains the Account model
- Controllers - Handles user requests
- Repository - Handles database operations
- Views - Contains Razor UI pages
- appsettings.json - Contains application configuration

## Database

Database Name: NewBankDB

Table: Account

Columns:

- AccNo
- Name
- Balance

## How It Works

User enters account details in the Create Account form.

The form sends the data to the AccountController.

The controller passes the account object to AccountRepository.

AccountRepository uses ADO.NET to insert the data into SQL Server.

After successful insertion, the application redirects the user to the Success page.

## Purpose

This project was created to practice ASP.NET Core MVC, C#, ADO.NET, SQL Server, Repository Pattern, Dependency Injection, and Razor Views.
