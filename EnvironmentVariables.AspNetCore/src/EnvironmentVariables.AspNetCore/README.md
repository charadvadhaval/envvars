# README.md

# EnvironmentVariables.AspNetCore

A lightweight middleware framework for ASP.NET Core that provides a secure HTTP endpoint to expose environment variables with comprehensive filtering, authorization, and customization options.

## Features

- 🔒 **Security First**: Automatically hides sensitive variables and supports authorization
- 🎯 **Flexible Filtering**: Include/exclude patterns with regex support
- 🛠️ **Highly Configurable**: Custom paths, filters, and output options
- 📊 **Structured Output**: Clean JSON response with metadata
- 🔐 **Authorization Integration**: Works seamlessly with ASP.NET Core's authorization system
- 🎯 **Multi-targeting**: Supports .NET 6, 7, and 8

## Installation

```bash
dotnet add package EnvironmentVariables.AspNetCore
```

## Quick Start

### Basic Usage

```csharp
using EnvironmentVariables.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEnvVars();

var app = builder.Build();

// Use middleware
app.UseEnvVars();

app.Run();
```

Access your environment variables at: `https://yourapp/env-vars`

### Advanced Configuration

```csharp
builder.Services.AddEnvVars(options =>
{
    options.Path = "/api/environment";
    options.RequireAuthorization = true;
    options.AuthorizationPolicy = "AdminOnly";
    options.ShowSensitiveVariables = false;
    options.ExcludePatterns.AddRange(new[] { "TEMP.*", "TMP.*" });
    options.IncludePatterns.AddRange(new[] { "ASPNETCORE.*", "MYAPP_.*" });
    options.CustomFilter = key => !key.Contains("INTERNAL");
});
```

## Configuration Options

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Path` | `string` | `/env-vars` | The endpoint path |
| `RequireAuthorization` | `bool` | `true` | Whether to require authorization |
| `AuthorizationPolicy` | `string` | `EnvVarsPolicy` | The authorization policy name |
| `ShowSensitiveVariables` | `bool` | `false` | Show or hide sensitive variables |
| `ExcludePatterns` | `List<string>` | `[]` | Regex patterns to exclude |
| `IncludePatterns` | `List<string>` | `[]` | Regex patterns to include (if specified, only these are included) |
| `CustomFilter` | `Func<string, bool>` | `null` | Custom filter function |

## Security

The middleware automatically identifies and hides sensitive environment variables by default. Variables containing these keywords are considered sensitive:
- password
- secret  
- key
- token
- connectionstring
- connection_string

## Authorization

By default, the middleware requires authentication. You can customize this:

```csharp
// Disable authorization (not recommended for production)
builder.Services.AddEnvVars(options => 
{
    options.RequireAuthorization = false;
});

// Custom authorization policy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EnvVarsPolicy", policy => 
        policy.RequireRole("Admin"));
});
```

## Response Format

```json
{
  "timestamp": "2024-01-01T12:00:00.000Z",
  "environmentVariables": {
    "ASPNETCORE_ENVIRONMENT": "Development",
    "DOTNET_ROOT": "/usr/share/dotnet",
    "SECRET_KEY": "***HIDDEN***"
  },
  "count": 3
}
```

## Examples

### Development Environment
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseEnvVars(options =>
    {
        options.RequireAuthorization = false;
        options.ShowSensitiveVariables = true;
    });
}
```

### Production with Strict Security
```csharp
builder.Services.AddEnvVars(options =>
{
    options.RequireAuthorization = true;
    options.AuthorizationPolicy = "AdminOnly";
    options.IncludePatterns.Add("ASPNETCORE.*");
    options.ExcludePatterns.AddRange(new[] { ".*SECRET.*", ".*KEY.*" });
});
```