namespace ShortUrl.Application.DTO
{
    public record FrontendClickUpdateRequest(string ShortCode, string Resolution, string TimeZone, DateTime? DeviceLocalTime, long ClickId, 
        string UtmSource, string UtmMedium, string UtmCampaign);
}
