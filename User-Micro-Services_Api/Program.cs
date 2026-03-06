using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using User_Micro_Services_Domain;
using User_Services_Domin;
using User_Services_Domin.Validator;
using Users_Micro_Services.ExceptionHandler;
using Users_Servives_Infrastracture;

var builder = WebApplication.CreateBuilder(args);

//depndency INjections
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddDomain();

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

//seroloh
app.UseSerilogRequestLogging();

// global exception handler
app.UseExceptionHandler();

// redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// routing + auth
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
