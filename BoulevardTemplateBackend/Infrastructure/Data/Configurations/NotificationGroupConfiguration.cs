using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class NotificationGroupConfiguration : IEntityTypeConfiguration<NotificationGroup>
    {
        public void Configure(EntityTypeBuilder<NotificationGroup> builder)
        {
            builder.HasKey(c => c.Id);

            builder
                .HasMany(l => l.Notifications)
                .WithMany(p => p.NotificationGroups)
                .UsingEntity<NotificationGroupDetail>();
        }
    }
}
