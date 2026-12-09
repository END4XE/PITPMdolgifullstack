using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;
using TestApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;
        var key = Encoding.ASCII.GetBytes(jwtSettings.Key);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
        };
    });

builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "TestApi — каталог аниме",
            Version = "v1",
            Description = "Учебный API"
        };
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Получите token через POST /token?username=имя"
        };
        return Task.CompletedTask;
    });
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any())
        {
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                }
            ];
        }
        return Task.CompletedTask;
    });
});

builder.Services.AddSingleton<AnimeService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options
        .WithTitle("TestApi")
        .AddPreferredSecuritySchemes("Bearer"));
}

app.MapPost("/token", (string username, HttpContext context) =>
{
    var jwtSettings = context.RequestServices.GetRequiredService<IConfiguration>()
        .GetSection("JwtSettings").Get<JwtSettings>()!;

    var tokenHandler = new JsonWebTokenHandler();
    var key = Encoding.ASCII.GetBytes(jwtSettings.Key);
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, username)
        ]),
        Expires = DateTime.UtcNow.AddMinutes(jwtSettings.AccessTokenExpirationMinutes),
        Issuer = jwtSettings.Issuer,
        Audience = jwtSettings.Audience,
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };
    var token = tokenHandler.CreateToken(tokenDescriptor);

    return TypedResults.Ok(new TokenResponse(token));

})
.WithName("Login")
.WithTags("Авторизация")
.WithSummary("Получить JWT-токен")
.WithDescription("Передайте обязательный username в query string, например /token?username=user. Срок действия - 15 минут.")
.Produces(StatusCodes.Status400BadRequest);


app.MapGet("/hello", [Authorize] (HttpContext context) =>
{
    return TypedResults.Ok($"Привет, {context.User.Identity?.Name}");
})
.WithName("Hello")
.WithTags("Приветствие")
.WithSummary("Получить персональное приветствие")
.WithDescription("Требуется Authorization: Bearer <token>. Возвращает JSON-строку с именем из JWT.")
.Produces(StatusCodes.Status401Unauthorized);

app.MapGet("/anime", (AnimeService service) =>
{
    return TypedResults.Ok(service.GetAnimes());
})
.WithName("GetAnimes")
.WithTags("Аниме")
.WithSummary("Получить каталог аниме")
.WithDescription("Возвращает JSON-массив всех записей.");

app.MapGet("/anime/{id:int}", Results<Ok<Anime>, NotFound<ApiError>> (int id, AnimeService service) =>
{
    try
    {
        var anime = service.GetAnime(id);
        return TypedResults.Ok(anime);
    }
    catch (KeyNotFoundException)
    {
        return TypedResults.NotFound(new ApiError($"Аниме с id={id} не найдено"));
    }
})
.WithName("GetAnime")
.WithTags("Аниме")
.WithSummary("Получить аниме по идентификатору")
.WithDescription("id — целое число в пути. Если запись отсутствует, возвращает 404 с полем message.");

app.MapPost("/anime", [Authorize] (Anime anime, AnimeService service) =>
{
    anime.Id = service.GetAnimes().Max(a => a.Id) + 1;
    service.AddAnime(anime);
    return TypedResults.Created($"/anime/{anime.Id}", anime);
})
.WithName("AddAnime")
.WithTags("Аниме")
.WithSummary("Добавить аниме")
.WithDescription("Требуется Bearer-токен и JSON с title, genre, year, rating. " +
    "id назначается сервером. Возвращает созданный объект. ")
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status415UnsupportedMediaType);

app.MapDelete("/anime/{id:int}", [Authorize] Results<NoContent, NotFound<ApiError>> (int id, AnimeService service) =>
{
    try
    {
        service.RemoveAnime(id);
        return TypedResults.NoContent();
    }
    catch (KeyNotFoundException)
    {
        return TypedResults.NotFound(new ApiError($"Аниме с id={id} не найдено"));
    }
})
.WithName("RemoveAnime")
.WithTags("Аниме")
.WithSummary("Удалить аниме")
.WithDescription("Требуется Bearer-токен. id — целое число в пути. Успех: 204 без тела; запись не найдена: 404 с полем message.")
.Produces(StatusCodes.Status401Unauthorized);

app.Run();
