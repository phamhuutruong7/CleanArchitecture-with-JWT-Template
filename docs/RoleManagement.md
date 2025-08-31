# Role Management System

This document describes the comprehensive role-based authorization system implemented in the Clean Architecture project.

## ?? Overview

The role management system provides hierarchical user roles with specific permissions and API endpoints for managing user roles. The implementation follows Clean Architecture principles and integrates seamlessly with ASP.NET Core Identity.

## ?? Available User Roles

The system includes 5 hierarchical roles defined in `UserRole` enum:

### 1. **User** (Level 0)
- **Description**: Regular user with basic permissions
- **Permissions**: Access to basic user functionality
- **Default Role**: Automatically assigned to new registrations

### 2. **Moderator** (Level 1)
- **Description**: Moderator with enhanced content management permissions
- **Permissions**: User permissions + content moderation capabilities

### 3. **Manager** (Level 2)
- **Description**: Manager with team and resource management permissions
- **Permissions**: Moderator permissions + team management + role viewing

### 4. **Administrator** (Level 3)
- **Description**: Administrator with full system access
- **Permissions**: Manager permissions + role management + system administration

### 5. **Owner** (Level 4)
- **Description**: Owner with highest level permissions and system control
- **Permissions**: All permissions including owner-only operations

## ??? Architecture Components

### Domain Layer
- `Domain/Enums/UserRole.cs` - User role enumeration
- `Domain/Constants/Roles.cs` - Role name constants and utilities

### Application Layer
- `Application/Common/Models/RoleDto.cs` - Role-related DTOs
- `Application/Common/Interfaces/IRoleService.cs` - Role service interface
- `Application/Roles/` - CQRS commands and queries for role management

### Infrastructure Layer
- `Infrastructure/Services/RoleService.cs` - Role service implementation
- `Infrastructure/Identity/IdentityService.cs` - Enhanced with role assignment
- `Infrastructure/Data/ApplicationDbContextInitialiser.cs` - Role and user seeding

### Web Layer
- `Web/Endpoints/Roles.cs` - Role management API endpoints

## ?? Key Features

### Automatic Role Assignment
- New users automatically receive the "User" role upon registration
- Default users (Admin, Owner, Manager) are seeded during database initialization

### JWT Token Integration
- User roles are included in JWT claims for authorization
- Tokens automatically contain role information for API access

### Comprehensive API Endpoints
All endpoints require authentication and appropriate role-based authorization:

#### Role Queries (GET)
- `GET /api/Roles` - Get all available roles (Admin/Owner only)
- `GET /api/Roles/user/{userId}` - Get user roles (Manager+ roles)
- `GET /api/Roles/users` - Get all users with roles (Manager+ roles)

#### Role Commands (POST)
- `POST /api/Roles/assign` - Assign roles to user (Admin/Owner only)
- `POST /api/Roles/remove` - Remove roles from user (Admin/Owner only)

### Role Hierarchy Utilities
```csharp
// Check highest role
var highestRole = await _roleService.GetUserHighestRoleAsync(userId);

// Check management privileges
bool canManage = await _roleService.HasManagementPrivilegesAsync(userId);

// Check administrative privileges
bool isAdmin = await _roleService.HasAdministrativePrivilegesAsync(userId);
```

## ?? Default Users

The system automatically creates default users during database initialization:

| Username | Password | Role | Purpose |
|----------|----------|------|---------|
| `owner@localhost` | `Owner1!` | Owner | Super admin account |
| `administrator@localhost` | `Administrator1!` | Administrator | Admin account |
| `manager@localhost` | `Manager1!` | Manager | Manager account |

## ?? Security Implementation

### Authorization Attributes
- Method-level authorization using `[Authorize(Roles = "...")]`
- Role-based endpoint protection
- JWT token validation with role claims

### Permission Matrix

| Role | View Roles | View Users | Assign Roles | Remove Roles | Manage System |
|------|------------|------------|--------------|--------------|---------------|
| User | ? | ? | ? | ? | ? |
| Moderator | ? | ? | ? | ? | ? |
| Manager | ? | ? | ? | ? | ? |
| Administrator | ? | ? | ? | ? | ? |
| Owner | ? | ? | ? | ? | ? |

## ?? Testing with Web.http

The `Web.http` file includes comprehensive examples for testing all role management endpoints:

```http
# Get all roles (Admin/Owner only)
GET {{Web_HostAddress}}/api/Roles
Authorization: Bearer {{BearerToken}}

# Assign roles to user (Admin/Owner only)
POST {{Web_HostAddress}}/api/Roles/assign
Authorization: Bearer {{BearerToken}}
Content-Type: application/json

{
  "userId": "{{UserId}}",
  "roles": ["Manager", "Moderator"]
}
```

## ?? Usage Examples

### Registering a New User (Gets User role automatically)
```http
POST /api/Users/jwt/register
{
  "email": "newuser@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

### Promoting User to Manager
```http
POST /api/Roles/assign
{
  "userId": "user-id-here",
  "roles": ["Manager"]
}
```

### Checking User Roles
```http
GET /api/Roles/user/{userId}
```

## ?? Benefits

1. **Scalable**: Hierarchical role system that can be easily extended
2. **Secure**: Role-based authorization at API level
3. **Flexible**: Support for multiple roles per user
4. **Clean**: Follows Clean Architecture principles
5. **Testable**: Comprehensive API endpoints for testing
6. **Maintainable**: Clear separation of concerns

## ?? Migration and Database

The system automatically:
- Creates all role entries in `AspNetRoles` table
- Seeds default users with appropriate roles
- Handles database migrations for new role-related columns
- Maintains referential integrity between users and roles

## ? Quick Start

1. **Run the application** - All roles and default users are seeded automatically
2. **Login as admin** - Use `administrator@localhost` / `Administrator1!`
3. **Get JWT token** - Copy from login response
4. **Test role endpoints** - Use the provided Web.http examples
5. **Assign roles** - Use the assign endpoint to grant roles to users

The role management system is now fully integrated and ready for production use! ??