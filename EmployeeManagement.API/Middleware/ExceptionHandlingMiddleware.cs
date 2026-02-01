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

        switch (exception)
        {
            case BusinessException businessEx:
                code = HttpStatusCode.BadRequest;
                message = businessEx.Message;
                Log.Warning("Regra de Negócio: {Message}", message);
                break;

            case KeyNotFoundException:
                code = HttpStatusCode.NotFound;
                message = "O registro solicitado não foi encontrado.";
                Log.Warning("Não Encontrado: {Message}", exception.Message);
                break;

            case UnauthorizedAccessException:
                code = HttpStatusCode.Forbidden;
                message = "Acesso Negado: Você não tem permissão para realizar esta ação.";
                Log.Warning("Acesso Negado: {Message}", exception.Message);
                break;

            case ArgumentException argEx:
                code = HttpStatusCode.BadRequest;
                message = argEx.Message;
                Log.Warning("Argumento Inválido: {Message}", message);
                break;

            default:
                Log.Error(exception, "ERRO CRÍTICO NÃO TRATADO");
                message = "Erro interno. Contate o suporte.";
                break;
        }


        var result = JsonSerializer.Serialize(new { Message = message });

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}