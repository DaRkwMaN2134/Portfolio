using MediatR;
using ShortUrl.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.ClickUpdate
{
    public record class ClickUpdateCommand(ClickUpdateRequest data) : IRequest<bool>;
}
