using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Language : BaseAuditableEntity
    {
        public Language() : base()
        {

        }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public bool RTL { get; set; } = false;
        public virtual ICollection<OnboardingPage> OnboardingPages { get; set; } = new List<OnboardingPage>();
        public virtual ICollection<Glossary> Glossaries { get; set; } = new List<Glossary>();
        public virtual ICollection<GlossaryLocalization> GlossariesLocalization { get; set; } = new List<GlossaryLocalization>();
        //Generate Here
    }
}
