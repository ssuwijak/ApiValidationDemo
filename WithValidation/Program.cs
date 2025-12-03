using WithValidation;
using Scalar.AspNetCore;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/", () => $"Hello World, I am '{app.Environment.ApplicationName}' !!!");

app.MapPost("/person", (PersonModel p) =>
{
    return $"'{p.FirstName} {p.LastName}' was assigned the ID of {p.Id}.";
});

app.MapPost("/login", (LoginRecord l) =>
{
    return $"The login for '{l.EmailAddress}' was created successfully.";
});

app.Run();

// unable to set the scope as 'internal record', due to the validatetion will not work correckly.
public record LoginRecord(
  [Required, EmailAddress] string EmailAddress,
  [Required, MinLength(10)] string Password,
  [property: Compare(nameof(LoginRecord.Password))] string ConfirmPassword

);
