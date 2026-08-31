using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Utilities
{
    public static class NotificationConsistent
    {

        public class Countries
        {
            public const string Add = @"Country\Add Country";
            public const string Edit = @"Country\Edit Country";
            public const string Delete = @"Country\Delete Country";
            public const string Restore = @"Country\Restore Country";
        }

        public static Dictionary<string, List<string>> Groups = new Dictionary<string, List<string>>();

        static NotificationConsistent()
        {

            Groups.Add("Countries", new List<string>() { "Country" });
            //Add To Group Here
        }
    }
}
