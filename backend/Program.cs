using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.OpenApi.Any;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskMaster Workshop Demo",
        Version = "v1",
        Description = @"
# TaskMaster API - Interactive Task Management

## Overview
A comprehensive task management API built with .NET 8 Minimal APIs. This Swagger UI serves as both documentation and a fully functional frontend interface for managing tasks.

## Key Features
- ✅ **Full CRUD Operations**: Create, read, update, and delete tasks
- ✅ **Real-time API Testing**: Use the interactive forms below to test all endpoints
- ✅ **Data Persistence**: SQLite database with Entity Framework Core
- ✅ **Health Monitoring**: Built-in health check endpoint
- ✅ **CORS Enabled**: Ready for cross-origin requests

## Getting Started
1. Use the **POST /api/tasks** endpoint to create your first task
2. View all tasks with **GET /api/tasks**
3. Update task completion status with **PATCH /api/tasks/{id}**
4. Remove tasks with **DELETE /api/tasks/{id}**

## Task Workflow
Tasks follow a simple lifecycle:
- **Create**: Add new tasks with title and optional description
- **Update**: Modify title, description, or completion status
- **Complete**: Mark tasks as completed (checkbox functionality)
- **Delete**: Remove tasks permanently

Try creating a task below using the POST endpoint!
",
        Contact = new OpenApiContact
        {
            Name = "TaskMaster Workshop Team",
            Email = "workshop@taskmaster.demo",
            Url = new Uri("https://github.com/yourusername/taskmaster-workshop-demo")
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
    
    // Add example schemas
    options.SchemaFilter<TaskExampleSchemaFilter>();
    
    // Add XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Entity Framework with SQLite
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=tasks.db"));

// Configure Kestrel based on environment
if (builder.Environment.IsProduction())
{
    // In production (Fly.io), listen on all interfaces on port 8080
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.ListenAnyIP(8080);
    });
}
else
{
    // In development, use the default port 5123
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.ListenAnyIP(5123);
    });
}

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger UI in all environments since it's our primary frontend
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskMaster Workshop Demo v1");
    options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    options.DocumentTitle = "TaskMaster Workshop Demo - Interactive API";
    options.EnableTryItOutByDefault();
    options.DefaultModelExpandDepth(2);
    options.DefaultModelsExpandDepth(1);
    options.EnableDeepLinking();
    options.ShowExtensions();
    options.EnableValidator();
    // Custom CSS for enhanced task management UI
    options.InjectStylesheet("/swagger-custom.css");
    // Inject JavaScript for task management functionality
    options.HeadContent = "<script src='/swagger-custom.js'></script>";
});

app.UseCors("AllowAll");

// Serve static files for custom CSS/JS
app.UseStaticFiles();

// Add Razor Pages routing
app.MapRazorPages();

// API root redirect to main task management page
app.MapGet("/", () => Results.Redirect("/tasks"))
   .ExcludeFromDescription();

// Keep swagger available at /swagger
app.MapGet("/swagger", () => Results.Redirect("/index.html"))
   .ExcludeFromDescription();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
   .WithName("HealthCheck")
   .WithSummary("Health Check")
   .WithDescription("Returns the health status of the API")
   .WithTags("System")
   .Produces(200);

// Task endpoints
app.MapGet("/api/tasks", async (TaskDbContext db) =>
    await db.Tasks.OrderBy(t => t.CreatedAt).ToListAsync())
    .WithName("GetTasks")
    .WithSummary("📋 View All Tasks")
    .WithDescription(@"
**Retrieve all tasks from the system**

This endpoint returns all tasks in the format shown in the task list design:
- Tasks are ordered by creation date (oldest first)
- Each task includes: ID, title, description, completion status, and creation timestamp
- Completed tasks can be identified by `isCompleted: true`

**Perfect for:**
- Loading the initial task list
- Refreshing the task display
- Checking current system state

**Response Format:**
Returns an array of task objects matching the frontend task list design.
")
    .WithTags("📝 Task Management")
    .Produces<List<TaskItem>>(200);

app.MapGet("/api/tasks/{id}", async (int id, TaskDbContext db) =>
    await db.Tasks.FindAsync(id) is TaskItem task
        ? Results.Ok(task)
        : Results.NotFound(new { message = $"Task with ID {id} not found" }))
    .WithName("GetTaskById")
    .WithSummary("Get task by ID")
    .WithDescription("Retrieves a specific task by its unique identifier")
    .WithTags("Tasks")
    .Produces<TaskItem>(200)
    .Produces(404);

app.MapPost("/api/tasks", async (CreateTaskRequest request, TaskDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { message = "Title is required" });
    }
    
    var task = new TaskItem
    {
        Title = request.Title.Trim(),
        Description = request.Description?.Trim(),
        IsCompleted = false,
        CreatedAt = DateTime.UtcNow
    };
    
    db.Tasks.Add(task);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tasks/{task.Id}", task);
})
.WithName("CreateTask")
.WithSummary("➕ Add New Task")
.WithDescription(@"
**Create a new task in the system**

This endpoint mimics the 'Add New Task' form from the frontend design:
- **Title**: Required field (like 'Enter task title' in the form)
- **Description**: Optional field (like 'Enter task description (optional)' in the form)

**Example Usage:**
1. Fill in the title field below (required)
2. Optionally add a description
3. Click 'Execute' to create the task

**Response:**
Returns the newly created task with auto-generated ID and timestamp.
")
.WithTags("📝 Task Management")
.Produces<TaskItem>(201)
.Produces(400);

app.MapPatch("/api/tasks/{id}", async (int id, UpdateTaskRequest request, TaskDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null)
        return Results.NotFound(new { message = $"Task with ID {id} not found" });
    
    if (!string.IsNullOrWhiteSpace(request.Title))
        task.Title = request.Title.Trim();
    
    if (request.Description != null)
        task.Description = request.Description.Trim();
    
    if (request.IsCompleted.HasValue)
        task.IsCompleted = request.IsCompleted.Value;
    
    await db.SaveChangesAsync();
    return Results.Ok(task);
})
.WithName("UpdateTask")
.WithSummary("✏️ Update Task")
.WithDescription(@"
**Update an existing task**

This endpoint handles task modifications as shown in the frontend design:
- **Checkbox functionality**: Set `isCompleted: true` to mark task as done
- **Edit task details**: Update title and/or description
- **Partial updates**: Only provide fields you want to change

**Common Use Cases:**
- ✅ **Toggle completion**: `{""isCompleted"": true}` to check the task
- ✅ **Mark incomplete**: `{""isCompleted"": false}` to uncheck the task  
- ✅ **Edit title**: `{""title"": ""New task name""}`
- ✅ **Update description**: `{""description"": ""Updated details""}`

**Frontend Integration:**
- Checkbox clicks → PATCH with `isCompleted` toggle
- Edit forms → PATCH with title/description changes
")
.WithTags("📝 Task Management")
.Produces<TaskItem>(200)
.Produces(404);

app.MapDelete("/api/tasks/{id}", async (int id, TaskDbContext db) =>
{
    if (await db.Tasks.FindAsync(id) is TaskItem task)
    {
        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        return Results.Ok(new { message = $"Task {id} deleted successfully" });
    }
    
    return Results.NotFound(new { message = $"Task with ID {id} not found" });
})
.WithName("DeleteTask")
.WithSummary("🗑️ Delete Task")
.WithDescription(@"
**Permanently remove a task**

This endpoint handles the red 'Delete' button functionality from the frontend design:
- Completely removes the task from the database
- Cannot be undone - permanent deletion
- Returns success message on completion

**Usage:**
1. Find the task ID from the task list (GET /api/tasks)
2. Use that ID in the path parameter
3. Task will be immediately removed from the system

**Frontend Integration:**
- Red 'Delete' button → DELETE request to this endpoint
- Refresh task list after successful deletion
")
.WithTags("📝 Task Management")
.Produces(200)
.Produces(404);

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();

// Models
/// <summary>
/// Represents a task in the system
/// </summary>
public class TaskItem
{
    /// <summary>
    /// Unique identifier for the task
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// The title or name of the task
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional description providing more details about the task
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    /// <summary>
    /// Indicates whether the task has been completed
    /// </summary>
    public bool IsCompleted { get; set; }
    
    /// <summary>
    /// The date and time when the task was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Request model for creating a new task - matches the "Add New Task" form design
/// </summary>
/// <example>
/// {
///   "title": "Complete project documentation",
///   "description": "Write comprehensive API documentation and user guide"
/// }
/// </example>
public class CreateTaskRequest
{
    /// <summary>
    /// The title of the task (required) - corresponds to "Enter task title" field
    /// </summary>
    /// <example>Complete project documentation</example>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional description for the task - corresponds to "Enter task description (optional)" field
    /// </summary>
    /// <example>Write comprehensive API documentation and user guide</example>
    [MaxLength(1000)]
    public string? Description { get; set; }
}

/// <summary>
/// Request model for updating an existing task - handles checkbox and edit functionality
/// </summary>
/// <example>
/// {
///   "title": "Complete project documentation (updated)",
///   "description": "Write comprehensive API documentation, user guide, and deployment instructions",
///   "isCompleted": true
/// }
/// </example>
public class UpdateTaskRequest
{
    /// <summary>
    /// New title for the task (optional) - for editing task text
    /// </summary>
    /// <example>Complete project documentation (updated)</example>
    [MaxLength(200)]
    public string? Title { get; set; }
    
    /// <summary>
    /// New description for the task (optional) - for editing task details
    /// </summary>
    /// <example>Write comprehensive API documentation, user guide, and deployment instructions</example>
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    /// <summary>
    /// New completion status (optional) - for checkbox functionality (true = checked, false = unchecked)
    /// </summary>
    /// <example>true</example>
    public bool? IsCompleted { get; set; }
}

// Database Context
public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }
    
    public DbSet<TaskItem> Tasks { get; set; } = null!;
}

// Swagger customization
public class TaskExampleSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(TaskItem))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiInteger(1),
                ["title"] = new OpenApiString("Complete project documentation"),
                ["description"] = new OpenApiString("Write comprehensive API documentation and user guide"),
                ["isCompleted"] = new OpenApiBoolean(false),
                ["createdAt"] = new OpenApiString(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"))
            };
        }
        else if (context.Type == typeof(CreateTaskRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["title"] = new OpenApiString("Complete project documentation"),
                ["description"] = new OpenApiString("Write comprehensive API documentation and user guide")
            };
        }
        else if (context.Type == typeof(UpdateTaskRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["title"] = new OpenApiString("Complete project documentation (updated)"),
                ["description"] = new OpenApiString("Write comprehensive API documentation, user guide, and deployment instructions"),
                ["isCompleted"] = new OpenApiBoolean(true)
            };
        }
    }
}
