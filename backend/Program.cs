using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskMaster API",
        Version = "v1",
        Description = "A simple task management API for workshop demonstrations. Use this interactive Swagger UI to test all API endpoints.",
        Contact = new OpenApiContact
        {
            Name = "TaskMaster Workshop Team",
            Email = "workshop@taskmaster.demo"
        }
    });
    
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

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger UI in all environments since it's our primary frontend
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskMaster API v1");
    options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    options.DocumentTitle = "TaskMaster - Task Management API";
    options.EnableTryItOutByDefault();
});

app.UseCors("AllowAll");

// API root redirect to Swagger UI
app.MapGet("/", () => Results.Redirect("/index.html"))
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
    .WithSummary("Get all tasks")
    .WithDescription("Retrieves all tasks from the database, ordered by creation date")
    .WithTags("Tasks")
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
.WithSummary("Create a new task")
.WithDescription("Creates a new task with the provided title and optional description")
.WithTags("Tasks")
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
.WithSummary("Update a task")
.WithDescription("Updates an existing task's title, description, and/or completion status")
.WithTags("Tasks")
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
.WithSummary("Delete a task")
.WithDescription("Permanently removes a task from the database")
.WithTags("Tasks")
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
/// Request model for creating a new task
/// </summary>
public class CreateTaskRequest
{
    /// <summary>
    /// The title of the task (required)
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional description for the task
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }
}

/// <summary>
/// Request model for updating an existing task
/// </summary>
public class UpdateTaskRequest
{
    /// <summary>
    /// New title for the task (optional)
    /// </summary>
    [MaxLength(200)]
    public string? Title { get; set; }
    
    /// <summary>
    /// New description for the task (optional)
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    /// <summary>
    /// New completion status (optional)
    /// </summary>
    public bool? IsCompleted { get; set; }
}

// Database Context
public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }
    
    public DbSet<TaskItem> Tasks { get; set; } = null!;
}
