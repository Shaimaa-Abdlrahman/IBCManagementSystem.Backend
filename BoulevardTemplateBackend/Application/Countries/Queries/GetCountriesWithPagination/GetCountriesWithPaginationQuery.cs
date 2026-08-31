using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Utilities;
using Microsoft.Extensions.Logging;

namespace Application.Countries.Queries.GetCountriesWithPagination
{
    public class GetCountriesWithPaginationQuery : IRequest<PaginatedList<GetCountriesWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
        public string? Sort { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();

    }

    public class GetCountriesWithPaginationHandler : IRequestHandler<GetCountriesWithPaginationQuery, PaginatedList<GetCountriesWithPaginationDto>>
    {
        private readonly ICountryRepository _countryRepository;
        private readonly ILogger<GetCountriesWithPaginationHandler> _logger;
        private readonly IMapper _mapper;

        public GetCountriesWithPaginationHandler(ICountryRepository countryRepository,
                                                 ILogger<GetCountriesWithPaginationHandler> logger,
                                                 IMapper mapper)
        {
            _countryRepository = countryRepository;
            _logger = logger;
            _mapper = mapper;
        }
        public async Task<PaginatedList<GetCountriesWithPaginationDto>> Handle(GetCountriesWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var countries = _countryRepository.GetAll();
            if (request.SearchText != null)
                countries = countries.Where(x => x.Name.ToLower().Contains(request.SearchText.ToLower()) /*|| x.Code.ToLower().Contains(request.SearchText.ToLower())*/);

            var result = await countries.ApplyFilters(request.Filters)
                .Order(request.Sort)
                .ProjectTo<GetCountriesWithPaginationDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
