using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using User_Micro_Services_Application;
using User_Micro_Services_Domain;
using User_Services_Domin;
using User_Services_Domin.Validator;
using Users_Micro_Services.ExceptionHandler;
using Users_Servives_Infrastracture;
using Users_Servives_Infrastracture.DBContext;

var builder = WebApplication.CreateBuilder(args);

//depndency INjections
builder.Services.AddInfrastructure();
builder.Services.AddDomain();
builder.Services.AddApplication();

///Serilog cinfiguration
//Log.Logger = new LoggerConfiguration()
//    .ReadFrom.Configuration(builder.Configuration)
//    .Enrich.FromLogContext()
//    .WriteTo.Console()
//    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
//    .CreateLogger();

//serilog
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext();
});



//builder.Host.UseSerilog();

//add global exceptions handler services
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();

//Jwt Authentication
var JwtKey = builder.Configuration["Jwt:Key"];
var JwtIssuer = builder.Configuration["Jwt:Issuer"];
var JwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {

        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,

        ValidIssuer = JwtIssuer,
        ValidAudience = JwtAudience,
        RequireExpirationTime = true,

        ClockSkew = TimeSpan.Zero, // Optional: Set clock skew to zero for immediate expiration

        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(JwtKey))

    };
});


builder.Services.AddAuthorization();

//fluent validation 
builder.Services.AddControllers().AddFluentValidation(op =>
{
    op.RegisterValidatorsFromAssemblyContaining<UserDTOValidator>();
});

//Add In-Memory caching
builder.Services.AddMemoryCache();

//Add redis caching
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "UserMicroServices:";
});

var app = builder.Build();
//app.MapGet("/", () => "Hello World!");

//ensure database is created and migrated at startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<UserDBContext>();
        context.Database.Migrate();

        // SP: Get All Users
        context.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_allUsers')
        EXEC('
        CREATE PROCEDURE dbo.SP_allUsers
        AS
        BEGIN
            SELECT * FROM Users;
        END
        ')
    ");

        // SP: Get User By ID
        context.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_UserByID')
        EXEC('
        CREATE PROCEDURE dbo.SP_UserByID
            @id uniqueidentifier
        AS
        BEGIN
            SELECT * FROM Users WHERE ID = @id;
        END
        ')
    ");

        // SP: Insert User
        context.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_Insert_User')
        EXEC('
        CREATE PROCEDURE dbo.SP_Insert_User
            @name NVARCHAR(100),
            @email NVARCHAR(100),
            @phone NVARCHAR(20),
            @passowrd NVARCHAR(255),
            @roleId uniqueidentifier
         AS
        BEGIN
            INSERT INTO Users (name, email,phone,passowrd,roleId)
            VALUES (@name, @email,@phone,@passowrd,@roleId);
        END
        ')
    ");

        // SP: Update User
        context.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_Update_User')
        EXEC('
        CREATE PROCEDURE dbo.SP_Update_User
            @id uniqueidentifier,
            @name NVARCHAR(100),
            @email NVARCHAR(100),
            @phone NVARCHAR(20),
            @passowrd NVARCHAR(255),
            @roleId uniqueidentifier
        AS
        BEGIN
            UPDATE Users
            SET name=@name,
             email=@email,
             phone=@phone,
             passowrd=@passowrd,
             roleId=@roleId
            WHERE ID = @id;
        END
        ')
    ");

        // SP: Delete User
        context.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_Delete_User')
        EXEC('
        CREATE PROCEDURE dbo.SP_Delete_User
            @id uniqueidentifier
        AS
        BEGIN
            DELETE FROM Users WHERE ID = @id;
        END
        ')
    ");

    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<Serilog.ILogger>();
        logger.Error(ex, "An error occurred while seeding the database.");
    }
}

//seroloh
app.UseSerilogRequestLogging();

// global exception handler
app.UseExceptionHandler();

// redirect HTTP requests to HTTPS
//app.UseHttpsRedirection();

// routing + auth
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
