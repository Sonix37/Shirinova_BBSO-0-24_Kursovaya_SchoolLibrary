using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Web.Data;
using SchoolLibrary.Web.Services;
using FluentValidation;
using System;
using SchoolLibrary.Web.Models.Validators;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Добавляем EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавляем наш сервис
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();

// Настройка HTTP пайплайна
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<SchoolLibrary.Web.Components.App>()
    .AddInteractiveServerRenderMode();

// Автоматическое применение миграций при старте (удобно для курсовой)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();