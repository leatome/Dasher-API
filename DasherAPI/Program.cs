using DasherAPI.Data;
using DasherAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("corspolicy",
        builder => builder.WithOrigins("http://localhost:7119", "http://localhost:3000")
                         .AllowAnyMethod()
                         .AllowAnyHeader()
                         .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                     .WithExposedHeaders("content-disposition")  // Exposez les en-têtes nécessaires
                     .SetIsOriginAllowedToAllowWildcardSubdomains()  // Autorisez les sous-domaines
                     .AllowCredentials()
        );
});

builder.Services.AddScoped<IVideoService, VideoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("corspolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
