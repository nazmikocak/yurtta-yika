using System.Text.Json.Serialization;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ApiResponseDto<T>
    {
        public required bool IsSuccess { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiErrorDto? Error { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiPaginationDto? Pagination { get; init; }

        public required ApiMetaDto Meta { get; init; }


        public static ApiResponseDto<T> Success(string traceId, string? message = null)
        {
            return new ApiResponseDto<T>
            {
                IsSuccess = true,
                Meta = ApiMetaDto.Create(traceId, message)
            };
        }


        public static ApiResponseDto<T> Success(T data, string traceId, string? message = null)
        {
            return new ApiResponseDto<T>
            {
                IsSuccess = true,
                Data = data,
                Meta = ApiMetaDto.Create(traceId, message)
            };
        }


        public static ApiResponseDto<T> Success(T data, ApiPaginationDto pagination, string traceId, string? message = null)
        {
            return new ApiResponseDto<T>
            {
                IsSuccess = true,
                Data = data,
                Pagination = pagination,
                Meta = ApiMetaDto.Create(traceId, message)
            };
        }


        public static ApiResponseDto<T> Fail(ApiErrorDto error, string traceId)
        {
            return new ApiResponseDto<T>
            {
                IsSuccess = false,
                Error = error,
                Meta = ApiMetaDto.Create(traceId)
            };
        }
    }
}
