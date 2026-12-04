
using Microsoft.AspNetCore.Diagnostics;
using SistemaControleLeitura.Application.DTOs;

namespace SistemaControleLeitura.Api.Handlers {
    public class GlobalExceptionHandler : IExceptionHandler {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken) {
            _logger.LogError(
                exception,
                "Ocorreu um erro ao processar a requisição.");

            var (statusCode, mensagem) = exception switch {
                ArgumentException ex when ex.Message == "Email já cadastrado." =>
                    (StatusCodes.Status409Conflict, ex.Message),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest, exception.Message),

                KeyNotFoundException =>
                    (StatusCodes.Status404NotFound, exception.Message),

                UnauthorizedAccessException =>
                    (StatusCodes.Status401Unauthorized, exception.Message),

                InvalidOperationException =>
                    (StatusCodes.Status409Conflict, exception.Message),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Ocorreu um erro interno no servidor.")
            };

            httpContext.Response.StatusCode = statusCode;

            var resposta = new RespostaDto<object> {
                Sucesso = false,
                Mensagem = mensagem,
                Dados = null
            };

            await httpContext.Response.WriteAsJsonAsync(
                resposta,
                cancellationToken);

            return true;
        }
    }
}
