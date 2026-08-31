using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Services;
using Application.Languages.EventHandlers;
using Domain.Events.CountryEvents;
using Domain.Events.LanguageEvents;
using Microsoft.Extensions.Logging;

namespace Application.Countries.EventHandlers
{
    public class CountryCreatedEventHandler : INotificationHandler<CountryCreatedEvent>
    {
        private readonly ILogger<CountryCreatedEventHandler> _logger;
        private readonly INotificationService _notificationService;

        public CountryCreatedEventHandler(ILogger<CountryCreatedEventHandler> logger,
                                           INotificationService notificationService)
        {
            _logger = logger;
            _notificationService = notificationService;
        }
        public Task Handle(CountryCreatedEvent notification, CancellationToken cancellationToken)
        {
            //TODO:AfterGenerateCode: if Country needs versioning or notifications or user actions, implement what you need
            _logger.LogInformation("CleanArchitecture Domain Event: {DomainEvent} For Country :{CountryName}", notification.GetType().Name, notification.Country.Name);
            _notificationService.SendNotification(message: $"Country {notification.Country.Name} has been added 🎉🎉");
            return Task.CompletedTask;
        }
    }
}
