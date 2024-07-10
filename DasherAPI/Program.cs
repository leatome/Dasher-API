using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using Microsoft.Extensions.FileProviders;
using System.IO;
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
        builder => builder.AllowAnyOrigin()
                         .AllowAnyMethod()
                         .AllowAnyHeader()
                         .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                         .WithExposedHeaders("content-disposition")
                         .SetIsOriginAllowedToAllowWildcardSubdomains()
        );
});

builder.Services.AddScoped<IVideoService, VideoRepository>();
builder.Services.AddScoped<ICartProductRepository, CartProductRepository>();
builder.Services.AddScoped<IComment, CommentRepository>();
builder.Services.AddScoped<IRegistration, RegistrationRepository>();
builder.Services.AddScoped<IProductService, ProductRepository>();
builder.Services.AddScoped<ICustomerRepository<Customer>, CustomerRepository>();
builder.Services.AddScoped<ICompanyRepository<Company>, CompanyRepository>();
builder.Services.AddScoped<CompanyService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<IConnexionRepository<User>, ConnexionRepository>();
builder.Services.AddScoped<IProdRepository, ProdRepository>();
builder.Services.AddScoped<CartProductRepository>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<ISearchRepository, SearchRepository>();
builder.Services.AddScoped<IProfil, ProfilRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseCors("corspolicy");

app.UseHttpsRedirection();

// Configure static files to serve image files
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Video", "resources", "Images")),
    RequestPath = "/images"
});

// Configure static files to serve video files
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Video", "resources", "Video")),
    RequestPath = "/video",
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.EndsWith(".mp4"))
        {
            ctx.Context.Response.ContentType = "video/mp4";
        }
    }
});

app.UseAuthorization();

app.MapControllers();

app.Run();
