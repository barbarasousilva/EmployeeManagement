using Serilog;
using EmployeeManagement.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace EmployeeManagement.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var message = "Ocorreu um erro interno no servidor.";

        if (exception is BusinessException)
        {
            code = HttpStatusCode.BadRequest;
            message = exception.Message;
            Log.Warning("Regra de negócio violada: {Message}", message);
        }
        else
        {
            Log.Error(exception, "ERRO NÃO TRATADO detectado pelo Middleware.");
        }

        var result = JsonSerializer.Serialize(new { message });
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}