
using ConnectApp.Domains.Accounts;
using ConnectApp.Domains.Auths;
using ConnectApp.Domains.Auths.Tokens;
using ConnectApp.Domains.Users;
using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using ConnectApp.Repositories.Accounts;
using ConnectApp.Repositories.Auths;
using ConnectApp.Repositories.Auths.Token;
using ConnectApp.Repositories.Users;
using ConnectApp.Services.Accounts;
using ConnectApp.Services.Auths;
using ConnectApp.Services.Storage;
using ConnectApp.Services.Users;
using Data.Sql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

public class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

        builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
        //builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

        builder.Services.Configure<SystemDefaultsSettings>(builder.Configuration.GetSection("SystemDefaults"));

        builder.Services.AddScoped<IStorageService, LocalStorageService>();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IGetCredential, CurrentUser>();
        builder.Services.AddMemoryCache();

        builder.Services.AddScoped<IConnectionProvider, SqlConnectionProvider>();

        builder.Services.AddScoped<IAuthRepository, AuthRepository>();

        builder.Services.AddScoped<IAuthService, AuthService>();


        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IUserService, UserService>();

        builder.Services.AddScoped<IAccountRepository, AccountRepository>();
        builder.Services.AddScoped<IAccountService, AccountService>();


        builder.Services.AddScoped<IPhoneRepository, PhoneRepository>();
        builder.Services.AddScoped<IEmailRepository, EmailRepository>();
        builder.Services.AddScoped<IAddressRepository, AddressRepository>();
        
        

        builder.Services.AddControllers(options =>
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
            options.Filters.Add(new AuthorizeFilter(policy));
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ConnectApp API",
                Version = "v1"
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Name = "Authorization"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
            });
        });

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("Angular", policy =>
            {
                policy.SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });


        // Autenticação JWT
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var jwtSection = builder.Configuration.GetSection("JwtSettings");

                var secret = jwtSection.GetValue<string>("Secret")
                    ?? throw new InvalidOperationException("JwtSettings.Secret não configurado");

                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(secret)
                    ),

                    ValidateIssuer = true,
                    ValidIssuer = jwtSection.GetValue<string>("Issuer"),

                    ValidateAudience = true,
                    ValidAudience = jwtSection.GetValue<string>("Audience"),

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    RoleClaimType = ClaimTypes.Role,
                    NameClaimType = ClaimTypes.NameIdentifier
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsJsonAsync(new
                        {
                            Code = 401,
                            Message = "Unauthorized: Token inválido."
                        });
                    }
                };
            });


        // Autorização
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy => policy.RequireRole("manager"))
            .AddPolicy("Employee", policy => policy.RequireRole("employee"));

        // Build da aplicação
        var app = builder.Build();

        // Pipeline HTTP
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseCors("Angular");
        app.UseHttpsRedirection();
        app.UseCors("AllowLocalhost");
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseStaticFiles();
        app.MapControllers();

        app.Run();
    }
}
