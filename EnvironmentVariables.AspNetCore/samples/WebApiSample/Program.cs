using EnvironmentVariables.Framework;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// // Add authentication for demo
// builder.Services.AddAuthentication("Test")
//     .AddScheme<TestAuthenticationSchemeOptions, TestAuthenticationHandler>(
//         "Test", options => { });

// builder.Services.AddAuthorization();

// Configure EnvVars middleware
builder.Services.AddEnvVars(options =>
{
    options.Path = "/api/environment";
    options.RequireAuthorization = false; // Disable for demo
    options.ShowSensitiveVariables = builder.Environment.IsDevelopment();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Use EnvVars middleware
app.UseEnvVars();

app.MapControllers();

app.Run();