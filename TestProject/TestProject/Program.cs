using TestProject;
using TestProject.Repositories;
using TestProject.Services;

var builder = WebApplication.CreateBuilder(args);

// רישום ה-Context כשירות יחיד (Singleton)
builder.Services.AddSingleton<JsonDataContext>();
// Add services to the container.
// רישום השכבות - הוסף את השורות הבאות:
builder.Services.AddScoped<ICandidateRepository, CandidateRepository>();
builder.Services.AddScoped<ICandidateService, CandidateService>();

// הגדרת CORS (חשוב מאוד כדי ש-Angular יוכל לגשת לשרת)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // הכתובת של אנגולר
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("AllowAngular");
app.Run();
