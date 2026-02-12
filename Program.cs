using System.CodeDom.Compiler;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.MapStronglyTypedIds(typeof(UserId).Assembly);
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapPost("/", ([FromBody] Request request) => Results.Ok(request));

app.MapGet("/", ([FromQuery]UserId UserId,[FromQuery] SessionId SessionId) => Results.Ok(new {UserId, SessionId}));

app.Run();

record struct Request(UserId UserId, SessionId SessionId);

[StronglyTypedId(typeof(Guid))]
partial struct UserId
{
}

[StronglyTypedId(typeof(int))]
partial struct SessionId
{
}


public static class StronglyTypedIdSwaggerExtensions
{
    public static void MapStronglyTypedIds(this SwaggerGenOptions options, Assembly assembly)
    {
        var types = assembly.GetTypes();
        var enumerable = types.Where(t =>
            t.GetProperty(nameof(SessionId.Value))?.GetCustomAttribute(typeof(GeneratedCodeAttribute), inherit: true) !=
            null);
        var idTypes = enumerable
            .Select(t => new
            {
                Type = t,
                Attribute = t.GetProperty(nameof(SessionId.Value))!.PropertyType
            });

        foreach (var item in idTypes)
        {
            options.MapType(item.Type, () => CreateSchema(item.Attribute));
        }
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
                Format = "int32"
            },
            _ when type == typeof(long) => new OpenApiSchema
            {
                Type = JsonSchemaType.Integer,
                Format = "int64"
            },
            _ => new OpenApiSchema { Type = JsonSchemaType.String }
        };
}
