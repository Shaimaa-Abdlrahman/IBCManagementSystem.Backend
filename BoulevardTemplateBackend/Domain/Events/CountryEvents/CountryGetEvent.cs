using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events.CountryEvents
{
    public class CountryGetEvent : BaseEvent
    {
        public CountryGetEvent(Country country)
        {
            Country = country;
        }
        public Country Country { get; }
    }
}
