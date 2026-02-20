using System.Net;

public sealed class ApiResponse<T>
{   public required HttpStatusCode StatusCode { get; init; }
    public required string RawJson { get; init; }
    public required T Data { get; init; }
}
