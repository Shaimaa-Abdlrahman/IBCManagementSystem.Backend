using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class LanguageConfiguration
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Name).HasMaxLength(100).IsRequired();
            builder.Property(l => l.Code).HasMaxLength(3).IsRequired();

            //builder.HasMany(l => l.Glossaries)
            //    .WithMany(g => g.Languages)
            //    .UsingEntity<GlossaryLocalization>();

            //builder.HasMany(l => l.OnboardingPages)
            //    .WithMany(g => g.Languages)
            //    .UsingEntity<OnboardingPageLocalization>();



        }
    }

}
