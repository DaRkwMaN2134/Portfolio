namespace ShortUrl.Application.DTO
{
    public record class HeadersDTO(string UserAgent, Dictionary<string, string?> Headers, ClientContext ClientContext);
}
