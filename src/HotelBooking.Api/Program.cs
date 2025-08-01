using HotelBooking.Api.Helpers;
using HotelBooking.Application.Services;
using HotelBooking.Infrastructure.Persistence;
using HotelBooking.Infrastructure.Repositories;
using HotelBooking.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure SQLite database connection
var cs = builder.Configuration.GetConnectionString("Default") ?? "Data Source=hotel.db";
builder.Services.AddDbContext<HotelBookingContext>(o => o.UseSqlite(cs));

// Register application services and dependencies
builder.Services.AddScoped<IDataSeeder, DataSeeder>();
builder.Services.AddScoped<IRoomQueryService, RoomQueryService>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();

// Add controllers to the app
builder.Services.AddControllers();

// Configure JSON options to support DateOnly serialization
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new DateOnlyJsonConverter());
});

// Enable Swagger/OpenAPI documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hotel Booking API",
        Version = "v1"
    });

    // Handle DateOnly for Swagger schema
    c.MapType<DateOnly>(() => new OpenApiSchema
    {
        Type = "string",
        Format = "date",
        Example = new Microsoft.OpenApi.Any.OpenApiString("2025-08-01")
    });
});

var app = builder.Build();

// Enable Swagger middleware for API documentation
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hotel Booking API v1");
});

// Map controller routes
app.MapControllers();

// Automatically create the database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<HotelBookingContext>();
    await ctx.Database.EnsureCreatedAsync();
}

// Run the application
app.Run();
