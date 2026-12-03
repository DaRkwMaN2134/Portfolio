using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace ShortUrl.Application.UseCases.Shorten
{
    public record ShortenCommand(string deviceid, string longurl) : IRequest<string>;
}
