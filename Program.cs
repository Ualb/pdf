using doccentric.test.Common.Interfaces;
using doccentric.test.Services;

var builder = WebApplication.CreateBuilder(args);
  
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// services
builder.Services.AddScoped<IPdfService, PdfService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
} 

app.MapControllers();

app.UseHttpsRedirection(); 
app.Run();
 