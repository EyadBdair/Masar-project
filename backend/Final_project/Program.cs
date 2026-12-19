using Final_project.Core.Common;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using Final_project.Infra.Common;
using Final_project.Infra.Repository;
using Final_project.Infra.Service;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Final_project.API.Services;
using Final_project.API.Middleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
        )
    };
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDbContext, DbContext>();
builder.Services.AddScoped<IOpportunityRepository, OpportunityRepository>();
builder.Services.AddScoped<IOpportunityService, OpportunityService>();
builder.Services.AddScoped<IOpportunitySkillsRepository, OpportunitySkillsRepository>();
builder.Services.AddScoped<IOpportunitySkillsService, OpportunitySkillsService>();
builder.Services.AddScoped<IApplicationStatusesRepository, ApplicationStatusesRepository>();
builder.Services.AddScoped<IApplicationStatusesService, ApplicationStatusesService>();
builder.Services.AddScoped<ICategoriesRepository, CategoriesRepository>();
builder.Services.AddScoped<ICategoriesService, CategoriesService>();
builder.Services.AddScoped<IApplicationsRepository, ApplicationsRepository>();
builder.Services.AddScoped<IApplicationsService, ApplicationsService>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IOpportunityTypesRepository, OpportunityTypesRepository>();
builder.Services.AddScoped<IOpportunityTypesService, OpportunityTypesService>();
builder.Services.AddScoped<IStudentExperiencesRepository, StudentExperiencesRepository>();
builder.Services.AddScoped<IStudentExperiencesService, StudentExperiencesService>();
builder.Services.AddScoped<IStudentSkillsRepository, StudentSkillsRepository>();
builder.Services.AddScoped<IStudentSkillsService, StudentSkillsService>();
builder.Services.AddScoped<IStudentProfilesRepository, StudentProfilesRepository>();
builder.Services.AddScoped<IStudentProfilesService, StudentProfilesService>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
builder.Services.AddScoped<IUsersService, UsersService>();
builder.Services.AddScoped<IStudentAccountRepository, StudentAccountRepository>();
builder.Services.AddScoped<IStudentAccountService, StudentAccountService>();
builder.Services.AddScoped<TokenService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); ;
    app.UseSwaggerUI();
}

// In development Angular calls http://localhost:5175; a redirect would break the CORS preflight.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAngular");
app.UseMiddleware<OracleErrorMiddleware>();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
