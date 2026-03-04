using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Entities;
using NexusCore.Infrastructure;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.Services;
using NexusCore.WebApi.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// Register all Services with Interface DI
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskItemService, TaskItemService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<ITaskTagService, TaskTagService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<ILabelService, LabelService>();
builder.Services.AddScoped<IProjectLabelService, ProjectLabelService>();
builder.Services.AddScoped<ITaskLabelService, TaskLabelService>();
builder.Services.AddScoped<IOrganizationSettingService, OrganizationSettingService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IMilestoneService, MilestoneService>();
builder.Services.AddScoped<ICommentAttachmentService, CommentAttachmentService>();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var swaggerSettings = builder.Configuration.GetSection("SwaggerSettings");
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = swaggerSettings["Title"] ?? "NexusCore API",
        Version = swaggerSettings["Version"] ?? "v1",
        Description = "NexusCore Project Management API"
    });
});

// Add CORS from appsettings
var corsSettings = builder.Configuration.GetSection("CorsSettings");
var allowedOrigins = corsSettings.GetSection("AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    if (allowedOrigins != null && allowedOrigins.Length > 0)
    {
        options.AddPolicy("AllowConfigured", corsBuilder =>
        {
            corsBuilder.WithOrigins(allowedOrigins)
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        });
    }
    else
    {
        options.AddPolicy("AllowConfigured", corsBuilder =>
        {
            corsBuilder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        });
    }
});

var app = builder.Build();

// Apply automatic migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Apply any pending migrations
        logger.LogInformation("Applying database migrations...");
        dbContext.Database.Migrate();
        logger.LogInformation("Database migrations applied successfully.");
        
        // Seed initial data if needed
        await SeedDataAsync(dbContext, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating the database or seeding data.");
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "NexusCore API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowConfigured");
app.UseAuthorization();
app.MapControllers();

app.Run();

// Seed initial data
async Task SeedDataAsync(AppDbContext dbContext, ILogger<Program> logger)
{
    if (await dbContext.Users.AnyAsync())
    {
        logger.LogInformation("Database already seeded.");
        return;
    }

    logger.LogInformation("Seeding database with initial data...");

    try
    {
        // Seed Users
        var users = new[]
        {
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Role = "User",
                CreatedAt = DateTime.UtcNow
            }
        };

        await dbContext.Users.AddRangeAsync(users);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seeded {UserCount} users.", users.Length);

        // Seed Tags
        var tags = new[]
        {
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Bug"
            },
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Feature"
            },
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Documentation"
            }
        };

        await dbContext.Tags.AddRangeAsync(tags);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seeded {TagCount} tags.", tags.Length);

        // Seed Organizations
        var org = new Organization
        {
            Id = Guid.NewGuid(),
            Name = "NexusCore Inc",
            OwnerId = users[0].Id,
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Organizations.AddAsync(org);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seeded organization: {OrgName}", org.Name);

        // Seed Projects
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = "Main Project",
            OrganizationId = org.Id,
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Projects.AddAsync(project);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seeded project: {ProjectName}", project.Name);

        logger.LogInformation("Database seeding completed successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error seeding database.");
        throw;
    }
}
