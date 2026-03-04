# NexusCore WebApi - Project Documentation

## Overview
The WebApi project is now fully production-ready with all controllers, DTOs, and supporting infrastructure configured.

## Project Structure

### Controllers (18 Total)
All controllers follow REST conventions with full CRUD operations and search/filter endpoints:

1. **UsersController** - `/api/users`
   - GetAll, GetById, Create, Update, Delete
   - Search by email
   - Search by first/last name
   - Filter by role

2. **OrganizationsController** - `/api/organizations`
   - GetAll, GetById, Create, Update, Delete
   - Search by name
   - Filter by owner

3. **MembershipsController** - `/api/memberships`
   - GetAll, GetById, Create, Update, Delete
   - Filter by user
   - Filter by organization
   - Filter by role

4. **ProjectsController** - `/api/projects`
   - GetAll, GetById, Create, Update, Delete
   - Search by name
   - Filter by organization
   - Filter by completion status

5. **TaskItemsController** - `/api/taskitems`
   - GetAll, GetById, Create, Update, Delete
   - Search by title
   - Filter by project
   - Filter by assigned user
   - Filter by status
   - Filter by completion

6. **CommentsController** - `/api/comments`
   - GetAll, GetById, Create, Update, Delete
   - Filter by task
   - Filter by user

7. **ActivityLogsController** - `/api/activitylogs`
   - GetAll, GetById, Create, Delete
   - Filter by user
   - Filter by entity
   - Filter by action

8. **AttachmentsController** - `/api/attachments`
   - GetAll, GetById, Create, Update, Delete
   - Filter by task

9. **TagsController** - `/api/tags`
   - GetAll, GetById, Create, Update, Delete
   - Search by name

10. **TaskTagsController** - `/api/tasktags`
    - GetAll, Create, Delete
    - Filter by task
    - Filter by tag

11. **NotificationsController** - `/api/notifications`
    - GetAll, GetById, Create, Update, Delete
    - Filter by user
    - Filter by user + unread notifications

12. **LabelsController** - `/api/labels`
    - GetAll, GetById, Create, Update, Delete
    - Search by name

13. **ProjectLabelsController** - `/api/projectlabels`
    - GetAll, Create, Delete
    - Filter by project
    - Filter by label

14. **TaskLabelsController** - `/api/tasklabels`
    - GetAll, Create, Delete
    - Filter by task
    - Filter by label

15. **OrganizationSettingsController** - `/api/organizationsettings`
    - GetAll, GetById, Create, Update, Delete
    - Filter by organization

16. **AuditLogsController** - `/api/auditlogs`
    - GetAll, GetById, Create, Delete
    - Filter by user
    - Filter by entity
    - Filter by action
    - Filter by entity ID

17. **MilestonesController** - `/api/milestones`
    - GetAll, GetById, Create, Update, Delete
    - Search by name
    - Filter by project
    - Filter by completion status
    - Filter by due date

18. **CommentAttachmentsController** - `/api/commentattachments`
    - GetAll, GetById, Create, Update, Delete
    - Filter by comment

### DTOs (18 Total)
Each entity has dedicated DTO classes with Create, Update, and Response variants:
- UserDto, OrganizationDto, ProjectDto, TaskItemDto, CommentDto
- ActivityLogDto, AttachmentDto, TagDto, NotificationDto, LabelDto
- MembershipDto, ProjectLabelDto, TaskLabelDto, TaskTagDto, MilestoneDto
- OrganizationSettingDto, AuditLogDto, CommentAttachmentDto

### Mapping
- **AutoMapperProfile.cs** - Configures all entity-to-DTO mappings using AutoMapper

### Configuration
- **Program.cs** - Configured with:
  - DbContext dependency injection
  - AutoMapper registration
  - Swagger/OpenAPI support
  - CORS policy allowing all origins
  - Controllers registration

- **appsettings.json** - Database connection string configuration
- **Properties/launchSettings.json** - Launch profiles for HTTP/HTTPS
- **appsettings.Development.json** - Development logging configuration

### WebApi.csproj
Dependencies included:
- Microsoft.EntityFrameworkCore
- AutoMapper.Extensions.Microsoft.DependencyInjection
- Swashbuckle.AspNetCore (Swagger)

## API Features

### HTTP Status Codes
- **200 OK** - Successful GET/PUT operations
- **201 Created** - Successful POST operations
- **204 No Content** - Successful DELETE operations
- **400 Bad Request** - Validation failures
- **404 Not Found** - Resource not found
- **500 Internal Server Error** - Server errors

### Async/Await
All database operations use async/await for non-blocking I/O

### Soft Delete Support
User, Organization, Project, and TaskItem entities support soft deletes via query filters

### Composite Keys
TaskTag, ProjectLabel, and TaskLabel use composite keys for proper database integrity

## Running the API

1. Restore dependencies: `dotnet restore`
2. Update database: `dotnet ef database update`
3. Run the API: `dotnet run`
4. Access Swagger UI: `https://localhost:7076/swagger`

## Database Connection
Default connection string targets SQL Server locally:
```
Server=(local);Database=NexusCoreDb;Trusted_Connection=true;TrustServerCertificate=true;
```

Update `appsettings.json` with your actual database connection details.

## Notes
- All controllers are fully async
- DTOs enable clean separation of concerns
- AutoMapper handles entity-DTO conversions
- CORS is configured for development (adjust for production)
- All endpoints follow RESTful conventions
