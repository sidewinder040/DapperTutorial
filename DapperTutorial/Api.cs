using DataAccess.Data;
using DataAccess.Models;

namespace DapperTutorial
{
    public static class Api
    {
        public static void ConfigureApi(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Dapper Tutorial API v1");
                    options.RoutePrefix = string.Empty; // opens Swagger at https://localhost:<port>/
                });

                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.MapGet("/users", async (IUserData data) =>
            {
                var users = await data.GetUsers();
                return Results.Ok(users);
            });

            app.MapGet("/users/{id:int}", async (int id, IUserData data) =>
            {
                var user = await data.GetUser(id);
                return user is null ? Results.NotFound() : Results.Ok(user);
            });

            app.MapPost("/users", async (UserModel user, IUserData data) =>
            {
                await data.InsertUser(user);
                return Results.NoContent();
            });

            app.MapPut("/users/{id:int}", async (int id, UserModel user, IUserData data) =>
            {
                await data.UpdateUser(id, user);
                return Results.NoContent();
            });

            app.MapDelete("/users/{id:int}", async (int id, IUserData data) =>
            {
                await data.DeleteUser(id);
                return Results.NoContent();
            });
        }
    }
}
