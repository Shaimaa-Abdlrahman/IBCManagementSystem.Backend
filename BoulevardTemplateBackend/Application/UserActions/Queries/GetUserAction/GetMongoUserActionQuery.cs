using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Application.UserActions.Queries.GetUserAction
{
    public class GetMongoUserActionQuery : IRequest<GetMongoUserActionQueryDto>
    {
        public string UserActionId { get; set; } = null!;
    }

    public class GetMongoUserActionQueryHandler : IRequestHandler<GetMongoUserActionQuery, GetMongoUserActionQueryDto>
    {
        private readonly ILogger<GetMongoUserActionQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IUserActionService _userActionService;

        public GetMongoUserActionQueryHandler(ILogger<GetMongoUserActionQueryHandler> logger,
                                              IMapper mapper,
                                              IUserActionService userActionService)
        {
            _logger = logger;
            _mapper = mapper;
            _userActionService = userActionService;
        }
        public async Task<GetMongoUserActionQueryDto> Handle(GetMongoUserActionQuery request, CancellationToken cancellationToken)
        {
            var userAction = await _userActionService.GetById(request.UserActionId);
            var result = _mapper.Map<GetMongoUserActionQueryDto>(userAction);
            return result;
        }
    }
}
