Chat2SQL – ASP.NET Core Web API with Azure OpenAI

An AI-powered Web API that allows users to interact with SQL Server using natural language.
Built with ASP.NET Core, Azure OpenAI, and SQL Server.

🚀 Overview

This project demonstrates how to:

Convert natural language to SQL using Azure OpenAI

Execute SQL safely via a tool calling

Implement an agent loop (LLM → Tool → LLM → Final Response)

Structure a production-ready Web API architecture

Secure API keys and connection strings properly

🧠 Architecture

User → ASP.NET Core API → Azure OpenAI
↓
Tool Execution Layer
↓
SQL Server Database

✨ Features

Natural language to SQL conversion

Function/tool calling

Multi-step agent loop

Strongly-typed tool parsing

Secure configuration handling

Swagger testing enabled

🏗 Tech Stack

.NET 8

ASP.NET Core Web API


✅ Use .NET User Secrets (Local Development)

Run:

dotnet user-secrets init
dotnet user-secrets set "AzureOpenAI:ApiKey" "your-key"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection"

Azure OpenAI

SQL Server

Swagger
