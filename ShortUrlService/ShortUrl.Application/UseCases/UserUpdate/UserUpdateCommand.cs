using MediatR;
using ShortUrl.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.UserUpdate
{
    public record UserUpdateCommand(string deviceid, HeadersDTO headersDTO, UserUpdateRequest data, string IpAddress) : IRequest<bool>;
}
