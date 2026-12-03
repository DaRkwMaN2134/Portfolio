using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.UseCases.Redirect;
using ShortUrl.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Buffer
{
    public class BufferQueryHandler : IRequestHandler<BufferQuery, List<BufferDTO>>
    {
        private readonly ILinkRepository _linkRepository;
        private readonly ILogger<BufferQueryHandler> _logger;
        public BufferQueryHandler(ILinkRepository linkRepository, ILogger<BufferQueryHandler> logger)
        {
            _linkRepository = linkRepository;
            _logger = logger;
        }

        public async Task<List<BufferDTO>> Handle(BufferQuery query, CancellationToken cancellationToken)
        {
            var links = await _linkRepository.GetUserBufferAsync(query.deviceid);


            var buffer = links.Select(l => new BufferDTO
            {
                Id = l.Id,
                CreatedAt = l.CreatedAt,
                LongUrl = l.LongUrl,
                ShortCode = l.ShortCode,
                CreatorId = l.CreatorId
            }).ToList();

            _logger.LogInformation("[BufferQueryHandler] БУФФЕР УСПЕШНО СОЗДАН ДЛЯ ПОЛЬЗОВАТЕЛЯ {DeviceId}", query.deviceid);
            return buffer;

        }
    }
}
