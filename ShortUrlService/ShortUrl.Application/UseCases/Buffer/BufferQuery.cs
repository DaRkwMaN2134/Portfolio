using DeviceDetectorNET.Parser.Device;
using MediatR;
using ShortUrl.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Buffer
{
    public record BufferQuery(string deviceid) : IRequest<List<BufferDTO>>;
}
