namespace DapperTutorial
{
    public static class Api
    {
        public static void ConfigureApi(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseHttpsRedirection();
        }
    }
}
