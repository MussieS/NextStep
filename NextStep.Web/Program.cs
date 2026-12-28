using NextStep.Web.Components;
using Microsoft.EntityFrameworkCore;
using NextStep.Web.Data;
using NextStep.Web.EligibilityRules;
using NextStep.Web.Interfaces;
using NextStep.Web.Repositories;
using NextStep.Web.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the database context factory
builder.Services.AddDbContextFactory<NextStepDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repository and service.
builder.Services.AddScoped<IOpportunityRepository, OpportunityRepository>();

builder.Services.AddScoped<OpportunityService>();

builder.Services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();

builder.Services.AddScoped<StudentProfileService>();

builder.Services.AddScoped<IEligibilityRule, GpaEligibilityRule>();
builder.Services.AddScoped<IEligibilityRule, MajorEligibilityRule>();
builder.Services.AddScoped<IEligibilityRule, GraduationEligibilityRule>();
builder.Services.AddScoped<IEligibilityRule, ResidencyEligibilityRule>();
builder.Services.AddScoped<IEligibilityRule, WorkAuthorizationEligibilityRule>();
builder.Services.AddScoped<IEligibilityRule, ActuarialExamEligibilityRule>();

builder.Services.AddScoped<EligibilityService>();

builder.Services.AddScoped<DashboardService>();

builder.Services.AddScoped<DeadlineService>();

builder.Services.AddScoped<
    IOpportunityDocumentRepository,
    OpportunityDocumentRepository>();

builder.Services.AddScoped<OpportunityDocumentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
