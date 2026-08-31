using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events.CountryEvents
{
    public class CountryEditedEvent : BaseEvent, IBaseVersionInfo
    {
        public CountryEditedEvent(Country oldCountry, Country newCountry)
        {
            OldCountry = oldCountry;
            NewCountry = newCountry;
        }
        public Country OldCountry { get; }
        public Country NewCountry { get; }
        public Type EntityType { get; set; } = null!;
        public string? RollbackedToVersionId { get; set; }
        public dynamic OldEntity { get; set; } = null!;
        public dynamic NewEntity { get; set; } = null!;
        public int ChangeType { get; set; }
        public string? ExternalVersioningReasonId { get; set; }
        public int? ExternalVersioningReasonType { get; set; }
        public int? VersionOperation { get; set; }
        public bool ToBePublished { get; set; } = true;
        public bool IsVersionedCommand { get; set; } = false;
    }
}
