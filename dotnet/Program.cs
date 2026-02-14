using System.CodeDom.Compiler;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o =>
{
    o.AddDefaultPolicy(s => s.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(origin => true));
});
builder.Services.AddOpenApi();
builder.Services.AddSwaggerDocument();
builder.Services.AddSwaggerGen(options =>
{
    options.MapStronglyTypedIds(typeof(UserId).Assembly);
});

WebApplication app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/", ([FromBody] Request request) => Results.Ok(request));

app.MapPost("/file", ([FromForm] CreateFileRequest request) => 
         Results.Ok(request.File.FileName))
    .Produces<string>()
    .DisableAntiforgery();

app.MapGet("/", ([FromQuery] UserId userId, [FromQuery] SessionId sessionId) => Results.Ok(new { UserId = userId, SessionId = sessionId }));

app.Run();

record struct CreateFileRequest([FromForm] IFormFile File);

record struct Request(UserId UserId, SessionId SessionId);

[StronglyTypedId(typeof(Guid))]
readonly partial struct UserId;

[StronglyTypedId(typeof(int))]
readonly partial struct SessionId;

public static class StronglyTypedIdSwaggerExtensions
{
    public static void MapStronglyTypedIds(this SwaggerGenOptions options, Assembly assembly)
    {
        assembly
            .GetTypes()
            .Where(t => t.GetProperty(nameof(SessionId.Value))?.GetCustomAttribute(typeof(GeneratedCodeAttribute), inherit: true) != null)
            .ToList()
            .ForEach(t => options.MapType(t, () => CreateSchema(t.GetProperty(nameof(SessionId.Value))!.PropertyType)));
    }

    private static OpenApiSchema CreateSchema(Type type) =>
        type switch
        {
            _ when type == typeof(Guid) => new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Format = "uuid",
                Default = Guid.Empty
            },
            _ when type == typeof(int) => new OpenApiSchema
            {
                Type = JsonSchemaType.Integer,
                Format = "int32",
                Default = 0
            },
            _ when type == typeof(long) => new OpenApiSchema
            {
                Type = JsonSchemaType.Integer,
                Format = "int64",
                Default = 0
            },
            _ => new OpenApiSchema { Type = JsonSchemaType.String }
        };
}
