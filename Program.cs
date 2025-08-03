using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MiddlewareAndFilterDemo.Controller.Filters;
using MiddlewareAndFilterDemo.Middleware;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<StopwatchFilter>();
builder.Services.AddScoped<StopwatchResultFilter>();

#region JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidIssuer = "manharsinh's app",
            ValidAudience = "manharsinh's app",

            ValidateIssuer = true,
            ValidateAudience = true,

            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("this is my custom Secret key for authentication")),
        };
    });

builder.Services.AddAuthorization();
#endregion

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<LoggingMiddleware>();

//app.Use((context, next) =>
//{
//    // Still need to return the next middleware to maintain the pipeline
//    var task = next();

//    context.Response.Headers.Add("after-header", "After: It's added successfully!");

//    return task; // Must return a Task to keep the pipeline intact
//});

//app.Use((context, anext) =>
//{
//        var task = anext();
//        return task;
//});

app.MapGet("/", () => "Hello World!");

app.Run();
