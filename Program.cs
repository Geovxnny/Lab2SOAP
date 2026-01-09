using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de Datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql("Host=localhost;Port=5432;Database=SOA;Username=postgres;Password=P@ssw0rd"));

// 2. Registro de Servicios (Inyección de Dependencias)
builder.Services.AddTransient<ProductoService>();
builder.Services.AddTransient<TipoProductoService>();

// 3. CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IServiceBehavior, ServiceMetadataBehavior>();
builder.Services.AddSingleton<IServiceBehavior, ServiceDebugBehavior>(sp => 
    new ServiceDebugBehavior() { IncludeExceptionDetailInFaults = true });

// 4. CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("AllowAngular");

app.UseServiceModel(serviceBuilder => {
    // Endpoints
    serviceBuilder.AddService<ProductoService>();
    serviceBuilder.AddServiceEndpoint<ProductoService, IProductoService>(new BasicHttpBinding(), "/ProductoService.svc");

    serviceBuilder.AddService<TipoProductoService>();
    serviceBuilder.AddServiceEndpoint<TipoProductoService, ITipoProductoService>(new BasicHttpBinding(), "/TipoProductoService.svc");

    // WSDL
    var behavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    behavior.HttpGetEnabled = true;
});

app.Run();