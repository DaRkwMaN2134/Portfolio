using ShortUrl.Domain.Models;

namespace ShortUrl.Application.DTO
{
    public record RedirectDTO(HeadersDTO HeadersDTO, long ClickId);
}
