using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Domain.Models
{
    public record BackendClickUpdateData(string? IpAddress, string? Device, string? OS, string? Referer, 
        string? Language, string? Browser, string? UtmSource, string? UtmMedium, string? UtmCampaign);
}
