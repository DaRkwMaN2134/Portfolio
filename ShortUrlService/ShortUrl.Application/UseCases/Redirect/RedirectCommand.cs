using MediatR;
using ShortUrl.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Redirect
{
    public record RedirectCommand(string shortcode, HeadersDTO headersDTO) : IRequest<string>;
}
