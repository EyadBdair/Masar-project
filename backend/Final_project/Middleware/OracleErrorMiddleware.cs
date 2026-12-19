using Oracle.ManagedDataAccess.Client;

namespace Final_project.API.Middleware
{
    /// <summary>Turns database rule violations into clear answers instead of a 500 error.</summary>
    public class OracleErrorMiddleware
    {
        private readonly RequestDelegate next;

        public OracleErrorMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (OracleException ex) when (!context.Response.HasStarted && Describe(ex.Number) != null)
            {
                var (status, message) = Describe(ex.Number)!.Value;
                context.Response.StatusCode = status;
                await context.Response.WriteAsync(message);
            }
        }

        private static (int, string)? Describe(int oracleError) => oracleError switch
        {
            1 => (409, "This record already exists."),
            2291 => (400, "A related record was not found."),
            2292 => (409, "This record is used by other records and cannot be deleted."),
            12899 => (400, "One of the values is too long."),
            _ => null
        };
    }
}
