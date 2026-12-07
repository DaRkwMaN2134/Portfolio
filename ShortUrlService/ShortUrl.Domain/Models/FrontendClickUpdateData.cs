using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Domain.Models
{
    public record FrontendClickUpdateData(string? Resolution, string? TimeZone, DateTime? DeviceLocalTime,
    string? UtmSource, string? UtmMedium, string? UtmCampaign);
}
