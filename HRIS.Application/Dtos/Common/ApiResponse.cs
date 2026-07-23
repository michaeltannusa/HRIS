using System.Net;

namespace HRIS.Application.Dtos.Common
{
    public record ApiResponse<T>
    {
        public HttpStatusCode StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
        public List<string>? Errors { get; init; }

        public bool IsSuccess => (int)StatusCode >= 200 && (int)StatusCode < 300;

        public static ApiResponse<T> Success(T data, HttpStatusCode statusCode = HttpStatusCode.OK, string message = "Operation completed successfully.")
            => new()
            {
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = null
            };

        public static ApiResponse<T> Failure(HttpStatusCode statusCode, string message, List<string>? errors = null)
            => new()
            {
                StatusCode = statusCode,
                Message = message,
                Data = default,
                Errors = errors ?? new List<string>()
            };

        // Status-specific helper methods (200-299 Success range)
        public static ApiResponse<T> Ok(T data, string message = "OK")
            => Success(data, HttpStatusCode.OK, message);

        public static ApiResponse<T> Created(T data, string message = "Resource created successfully.")
            => Success(data, HttpStatusCode.Created, message);

        // Error status methods (400-599 Error range)
        public static ApiResponse<T> BadRequest(string message = "Bad request.", List<string>? errors = null)
            => Failure(HttpStatusCode.BadRequest, message, errors);

        public static ApiResponse<T> Unauthorized(string message = "Unauthorized access.")
            => Failure(HttpStatusCode.Unauthorized, message);

        public static ApiResponse<T> Forbidden(string message = "Access forbidden.")
            => Failure(HttpStatusCode.Forbidden, message);

        public static ApiResponse<T> NotFound(string message = "Resource not found.")
            => Failure(HttpStatusCode.NotFound, message);

        public static ApiResponse<T> Conflict(string message = "Resource conflict.", List<string>? errors = null)
            => Failure(HttpStatusCode.Conflict, message, errors);

        public static ApiResponse<T> UnprocessableEntity(string message = "Unprocessable entity.", List<string>? errors = null)
            => Failure(HttpStatusCode.UnprocessableEntity, message, errors);

        public static ApiResponse<T> InternalServerError(string message = "An internal server error occurred.", List<string>? errors = null)
            => Failure(HttpStatusCode.InternalServerError, message, errors);

        public static ApiResponse<T> BadGateway(string message = "Bad gateway error.")
            => Failure(HttpStatusCode.BadGateway, message);

        public static ApiResponse<T> ServiceUnavailable(string message = "Service unavailable.")
            => Failure(HttpStatusCode.ServiceUnavailable, message);
    }

    /// <summary>
    /// Non-generic ApiResponse untuk operasi yang tidak memerlukan data response
    /// </summary>
    public record ApiResponse : ApiResponse<object?>
    {
        public static ApiResponse Success(string message = "Operation completed successfully.")
            => new()
            {
                StatusCode = HttpStatusCode.OK,
                Message = message,
                Data = null,
                Errors = null
            };

        public static ApiResponse Ok(string message = "OK")
            => new()
            {
                StatusCode = HttpStatusCode.OK,
                Message = message,
                Data = null,
                Errors = null
            };

        public static ApiResponse Created(string message = "Resource created successfully.")
            => new()
            {
                StatusCode = HttpStatusCode.Created,
                Message = message,
                Data = null,
                Errors = null
            };

        public new static ApiResponse BadRequest(string message = "Bad request.", List<string>? errors = null)
            => new()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = message,
                Data = null,
                Errors = errors ?? new List<string>()
            };

        public new static ApiResponse Unauthorized(string message = "Unauthorized access.")
            => new()
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Message = message,
                Data = null,
                Errors = null
            };

        public new static ApiResponse Forbidden(string message = "Access forbidden.")
            => new()
            {
                StatusCode = HttpStatusCode.Forbidden,
                Message = message,
                Data = null,
                Errors = null
            };

        public new static ApiResponse NotFound(string message = "Resource not found.")
            => new()
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = message,
                Data = null,
                Errors = null
            };

        public new static ApiResponse Conflict(string message = "Resource conflict.", List<string>? errors = null)
            => new()
            {
                StatusCode = HttpStatusCode.Conflict,
                Message = message,
                Data = null,
                Errors = errors ?? new List<string>()
            };

        public new static ApiResponse UnprocessableEntity(string message = "Unprocessable entity.", List<string>? errors = null)
            => new()
            {
                StatusCode = HttpStatusCode.UnprocessableEntity,
                Message = message,
                Data = null,
                Errors = errors ?? new List<string>()
            };

        public new static ApiResponse InternalServerError(string message = "An internal server error occurred.", List<string>? errors = null)
            => new()
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Message = message,
                Data = null,
                Errors = errors ?? new List<string>()
            };

        public new static ApiResponse BadGateway(string message = "Bad gateway error.")
            => new()
            {
                StatusCode = HttpStatusCode.BadGateway,
                Message = message,
                Data = null,
                Errors = null
            };

        public new static ApiResponse ServiceUnavailable(string message = "Service unavailable.")
            => new()
            {
                StatusCode = HttpStatusCode.ServiceUnavailable,
                Message = message,
                Data = null,
                Errors = null
            };
    }
}
