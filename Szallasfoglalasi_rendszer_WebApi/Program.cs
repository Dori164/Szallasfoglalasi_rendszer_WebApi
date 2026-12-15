using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.Services;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<SzallasfoglalasDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SzallasfoglalasDbConnection")));
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBookingRules, BookingRules>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SzallasfoglalasDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception is BookingRuleException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = exception.Message }));
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = "Váratlan szerverhiba történt." }));
        }
    });
});


app.UseAuthorization();

app.MapControllers();

app.Run();
