namespace ShortUrl.Application.DTO
{
    public record ClientContext(string IpAddress, string Referer, string Language, string UtmSource, string UtmMedium, string UtmCampaign);
}
