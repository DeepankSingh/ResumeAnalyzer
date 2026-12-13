using ResumeAnalyzer.Models;
using ResumeAnalyzerBL.Behaviours;
using ResumeAnalyzerDAL.Behaviours;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<ResumeAnalysisModel>();

// Business Logic
builder.Services.AddScoped<ResumeAnalysisBehaviourBL>();

// Data Access
builder.Services.AddScoped<IResumeAnalysisInterface, ResumeAnalysisBehaviourDAL>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
	options.AddPolicy("AngularClient", policy =>
	{
		policy.WithOrigins(
			"http://localhost:4200"
			)
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("AngularClient");

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();
