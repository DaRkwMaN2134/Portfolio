namespace ShortUrl.Application.DTO
{
    public record HeadersDTO(string UserAgent, Dictionary<string, string?> Headers, ClientContext ClientContext);
}
