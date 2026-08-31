using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.Services;
using Application.Common.Models;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

//Add Using Here

namespace Infrastructure.Services
{
    public class LocalizationService : ILocalizationService
    {
        private readonly ILogger<LocalizationService> _logger;

        //Add Private Field Here
        public LocalizationService(ILogger<LocalizationService> logger

                                   //Inject Service Here
                                   )
        {
            _logger = logger;

            //Add Field Here
        }

        //Implement Method Here
    }
}
