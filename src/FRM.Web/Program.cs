using FRM.Data;
using FRM.Data.Repositories;
using FRM.Business.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure DbContext - Using In-Memory Database for now
builder.Services.AddDbContext<FRMDbContext>(options =>
    options.UseInMemoryDatabase("FRMDatabase"));

// Register Repositories
builder.Services.AddScoped<IFraudCaseRepository, FraudCaseRepository>();
builder.Services.AddScoped<IInvestigationRepository, InvestigationRepository>();
builder.Services.AddScoped<IRiskAssessmentRepository, RiskAssessmentRepository>();
builder.Services.AddScoped<IInvestigatorRepository, InvestigatorRepository>();
builder.Services.AddScoped<IEvidenceRepository, EvidenceRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();

// Register Services
builder.Services.AddScoped<IFraudCaseService, FraudCaseService>();
builder.Services.AddScoped<IRiskAssessmentService, RiskAssessmentService>();
builder.Services.AddScoped<IInvestigationService, InvestigationService>();
builder.Services.AddScoped<IInvestigatorService, InvestigatorService>();
builder.Services.AddScoped<IEvidenceService, EvidenceService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
