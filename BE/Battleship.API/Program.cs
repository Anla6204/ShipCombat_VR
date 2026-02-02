using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Battleship.API.Models;
using Battleship.API.Services;
using Microsoft.OpenApi.Models;
using Npgsql.EntityFrameworkCore.PostgreSQL;

var builder = WebApplication.CreateBuilder(args);

// Fix PostgreSQL DateTime issue - Chấp nhận DateTime.Kind khác UTC
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Add DbContext - Hỗ trợ cả SQL Server (local) và PostgreSQL (production)
builder.Services.AddDbContext<BattleshipDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    
    // Convert postgres:// sang postgresql:// nếu cần
    if (!string.IsNullOrEmpty(connectionString) && connectionString.StartsWith("postgres://"))
    {
        connectionString = connectionString.Replace("postgres://", "postgresql://");
    }
    
    // Kiểm tra loại database từ connection string
    // PostgreSQL có dạng: "Host=..." hoặc "postgresql://..."
    if (!string.IsNullOrEmpty(connectionString) && 
        (connectionString.Contains("Host=") || connectionString.Contains("postgresql://")))
    {
        // PostgreSQL cho production (Render)
        Console.WriteLine("[INFO] Using PostgreSQL database");
        options.UseNpgsql(connectionString);
    }
    else
    {
        // SQL Server cho local development
        Console.WriteLine("[INFO] Using SQL Server database");
        options.UseSqlServer(connectionString);
    }
    
    options.EnableSensitiveDataLogging();
});

// Add Services (Repository Pattern)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IGameDataService, GameDataService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IAdminService, AdminService>();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Key"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});



// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Add JWT Authentication to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT token vào đây. Ví dụ: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });

    // Set the comments path for the Swagger JSON and UI.
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Auto Migration khi startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        var context = services.GetRequiredService<BattleshipDbContext>();
        
        logger.LogInformation("========================================");
        logger.LogInformation("Starting Database Migration Process");
        logger.LogInformation("========================================");
        
        // Kiểm tra connection
        var canConnect = context.Database.CanConnect();
        logger.LogInformation($"Database connection test: {(canConnect ? "SUCCESS" : "FAILED")}");
        
        if (!canConnect)
        {
            logger.LogWarning("Cannot connect to database. Skipping migration.");
        }
        else
        {
            // Kiểm tra pending migrations
            var pendingMigrations = context.Database.GetPendingMigrations().ToList();
            var appliedMigrations = context.Database.GetAppliedMigrations().ToList();
            
            logger.LogInformation($"Applied migrations: {appliedMigrations.Count}");
            foreach (var migration in appliedMigrations)
            {
                logger.LogInformation($"  ✓ {migration}");
            }
            
            logger.LogInformation($"Pending migrations: {pendingMigrations.Count}");
            foreach (var migration in pendingMigrations)
            {
                logger.LogInformation($"  ⧗ {migration}");
            }
            
            if (pendingMigrations.Any())
            {
                logger.LogInformation("Applying pending migrations...");
                context.Database.Migrate();
                logger.LogInformation("✓ All migrations applied successfully!");
            }
            else
            {
                logger.LogInformation("✓ Database is up to date. No migrations needed.");
            }
            
            // Seed Admin User
            var adminUsername = "admin";
            var existingAdmin = context.Users.FirstOrDefault(u => u.Username == adminUsername);
            if (existingAdmin == null)
            {
                logger.LogInformation("Seeding Admin user...");
                var adminUser = new User
                {
                    Username = adminUsername,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Role = "SuperAdmin",
                    CreatedAt = DateTime.UtcNow,
                    Email = "admin@battleship.com"
                };
                context.Users.Add(adminUser);
                context.SaveChanges();
                logger.LogInformation("✓ Admin user seeded successfully!");
            }
            else
            {
               // Update Role if not SuperAdmin
               if (existingAdmin.Role != "SuperAdmin")
               {
                   existingAdmin.Role = "SuperAdmin";
                   context.SaveChanges();
                   logger.LogInformation("✓ Updated Role for existing admin user to SuperAdmin.");
               }
            }
        }
        
        logger.LogInformation("========================================");
        logger.LogInformation("Database Migration Process Completed");
        logger.LogInformation("========================================");
    }
    catch (Exception ex)
    {
        logger.LogError("========================================");
        logger.LogError("✗ Database Migration FAILED");
        logger.LogError("========================================");
        logger.LogError($"Error Type: {ex.GetType().Name}");
        logger.LogError($"Error Message: {ex.Message}");
        logger.LogError($"Stack Trace: {ex.StackTrace}");
        
        if (ex.InnerException != null)
        {
            logger.LogError($"Inner Exception: {ex.InnerException.Message}");
        }
        
        // Không throw để app vẫn chạy được (có thể test Swagger)
        logger.LogWarning("Application will continue running despite migration failure.");
    }
}


// Configure the HTTP request pipeline.
// Luôn bật Swagger (Render yêu cầu để test API)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Redirect root to Swagger UI
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
