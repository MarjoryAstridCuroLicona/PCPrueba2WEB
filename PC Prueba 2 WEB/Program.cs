
var builder = WebApplication.CreateBuilder(args);

// --- CONFIGURACIÓN DE CORS ---
var myAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAllowSpecificOrigins,
                      policy  =>
                      {
                          // Permite peticiones desde el origen de Quasar (asegúrate de que el puerto es correcto)
                          policy.WithOrigins("http://localhost:9000", "http://localhost:8080")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

// --- AÑADIR SERVICIOS PARA CONTROLADORES DE API ---
builder.Services.AddControllers();

// Se necesita HttpClient para que los controladores puedan hacer peticiones a la API externa.
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Opcional: añadir Swagger para probar la API fácilmente
    // builder.Services.AddEndpointsApiExplorer();
    // builder.Services.AddSwaggerGen();
    // app.UseSwagger();
    // app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- USAR LA POLÍTICA DE CORS ---
app.UseCors(myAllowSpecificOrigins);

app.UseAuthorization();

// --- MAPEAN LAS RUTAS A LOS CONTROLADORES DE API ---
app.MapControllers();

app.Run();
