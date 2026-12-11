
using AutomateDatabaseReport.Data;
using AutomateDatabaseReport.Models;
using AutomateDatabaseReport.Services;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// STEP 1: Register services
builder.Services.AddControllers();

// STEP 2: Register Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Configure EmailSettings Model class 
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));


//Register services in program.cs
builder.Services.AddScoped<DatabaseRepository>();
builder.Services.AddScoped<ExcelService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<EmailService>();

//
// STEP 3: Build the application
var app = builder.Build();

// STEP 4: Configure middleware
app.UseHttpsRedirection();

// STEP 5: Configure Swagger
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint(
//            "/swagger/v1/swagger.json",
//            "Automated Database Report API V1");

//        options.RoutePrefix = string.Empty;
//    });
//}

// Enable Swagger in both Development and Production
app.UseSwagger();
app.UseSwaggerUI();

// STEP 6: Map controller routes
app.MapControllers();

// STEP 7: Run the application
app.Run();
