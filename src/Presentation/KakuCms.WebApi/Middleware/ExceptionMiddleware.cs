using System.Net;
using System.Text.Json;
using FluentValidation;
using KakuCms.Application.Exceptions;
using KakuCms.WebApi.Models;
using Serilog;

namespace KakuCms.WebApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException vex)
            {
                Log.Warning(vex, "Validation error");
                await HandleValidationExceptionAsync(context, vex);
            }
            catch (NotFoundException nfEx)
            {
                Log.Warning(nfEx, "Resource not found");
                await HandleNotFoundExceptionAsync(context, nfEx);
            }
            catch (UnauthorizedException unauthEx)
            {
                Log.Warning(unauthEx, "Unauthorized access attempt");
                await HandleUnauthorizedExceptionAsync(context, unauthEx);
            }
            catch (ForbiddenException forbiddenEx)
            {
                Log.Warning(forbiddenEx, "Forbidden access attempt");
                await HandleForbiddenExceptionAsync(context, forbiddenEx);
            }
            catch (BadRequestException badReqEx)
            {
                Log.Warning(badReqEx, "Bad request");
                await HandleBadRequestExceptionAsync(context, badReqEx);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleValidationExceptionAsync(HttpContext context, ValidationException exception)
        {
            var response = new ErrorResponse
            {
                Message = "Validation failed",
                Errors = exception.Errors.Select(e => e.ErrorMessage).ToList(),
                TraceId = context.TraceIdentifier
            };

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private Task HandleNotFoundExceptionAsync(HttpContext context, NotFoundException exception)
        {
            var response = new ErrorResponse
            {
                Message = exception.Message,
                Errors = new List<string>(),
                TraceId = context.TraceIdentifier
            };

            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private Task HandleUnauthorizedExceptionAsync(HttpContext context, UnauthorizedException exception)
        {
            var response = new ErrorResponse
            {
                Message = exception.Message,
                Errors = new List<string>(),
                TraceId = context.TraceIdentifier
            };

            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private Task HandleForbiddenExceptionAsync(HttpContext context, ForbiddenException exception)
        {
            var response = new ErrorResponse
            {
                Message = exception.Message,
                Errors = new List<string>(),
                TraceId = context.TraceIdentifier
            };

            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private Task HandleBadRequestExceptionAsync(HttpContext context, BadRequestException exception)
        {
            var response = new ErrorResponse
            {
                Message = exception.Message,
                Errors = new List<string>(),
                TraceId = context.TraceIdentifier
            };

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;


            var response = new ErrorResponse
            {
                Message = _env.IsDevelopment() 
                    ? exception.Message 
                    : "An internal server error occurred. Please try again later.",
                Errors = _env.IsDevelopment() 
                    ? new List<string> { exception.StackTrace ?? string.Empty }
                    : new List<string>(),
                TraceId = context.TraceIdentifier
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
