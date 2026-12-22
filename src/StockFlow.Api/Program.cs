
using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using StockFlow.Api.Errors;
using StockFlow.Application;
using StockFlow.Application.Interfaces;
using StockFlow.Application.Mapping;
using StockFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    { Title = "StockFlow API", Version = "v1" });
    var xml = Path.Combine(AppContext.BaseDirectory,
    $"{typeof(Program).Assembly.GetName().Name}.xml");
    o.IncludeXmlComments(xml);
});

builder.Services.AddProblemDetails();
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;
    o.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(o =>
{
    o.GroupNameFormat = "'v'VVV";
    o.SubstituteApiVersionInUrl = true;
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
    builder.Configuration.GetConnectionString("Default"));
    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"));

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
    }
});

// UnitOfWork
builder.Services.AddScoped<IUnitOfWork>(
    sp => sp.GetRequiredService<AppDbContext>());

// AutoMapper
builder.Services.AddAutoMapper(cfg =>
    cfg.AddProfile<MappingProfile>());

// Application services
builder.Services.AddApplicationServices(builder.Configuration);

// Infrastructure services
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<DomainExceptionHandler>();




var app = builder.Build();
app.UseExceptionHandler();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

// Controllers
app.MapControllers();

app.Run();
