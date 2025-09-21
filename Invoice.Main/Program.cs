using Invoice.Infrastructure;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure (EF Core + Repositories + UoW)
builder.Services.AddInfrastructure(builder.Configuration);

// MediatR + AutoMapper (scan current assembly and Application assembly)
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(Invoice.Application.Invoices.Commands.CreateInvoiceCommand).Assembly));
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(
    typeof(Invoice.Application.Mapping.InvoiceProfile).Assembly));

// CORS for local Razor Pages app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalDev", policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowLocalDev");

app.UseAuthorization();

app.MapControllers();

app.Run();
