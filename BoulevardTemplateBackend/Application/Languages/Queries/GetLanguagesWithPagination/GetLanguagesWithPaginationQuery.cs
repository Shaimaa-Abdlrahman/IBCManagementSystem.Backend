using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Countries.Queries.GetCountriesWithPagination;
using Application.Utilities;
using FluentValidation.Resources;
using Microsoft.Extensions.Logging;

namespace Application.Languages.Queries.GetLanguagesWithPagination
{
    public class GetLanguagesWithPaginationQuery : IRequest<PaginatedList<GetLanguagesWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();

    }

    public class GetLanguagesWithPaginationQueryHandler : IRequestHandler<GetLanguagesWithPaginationQuery, PaginatedList<GetLanguagesWithPaginationDto>>
    {
        private readonly ILogger<GetLanguagesWithPaginationQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly ILanguageRepository _languageRepository;

        public GetLanguagesWithPaginationQueryHandler(ILogger<GetLanguagesWithPaginationQueryHandler> logger,
                                                      IMapper mapper,
                                                      ILanguageRepository languageRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _languageRepository = languageRepository;
        }

        public async Task<PaginatedList<GetLanguagesWithPaginationDto>> Handle(GetLanguagesWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var languages = _languageRepository.GetAll();
            if (!string.IsNullOrWhiteSpace(request.SearchText))
                languages = languages.Where(x => x.Name.ToLower().Contains(request.SearchText.ToLower()) || x.Code.ToLower().Contains(request.SearchText.ToLower()));

            var result = await languages.ApplyFilters(request.Filters)
                .OrderBy(l => l.Name)
                .ProjectTo<GetLanguagesWithPaginationDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
