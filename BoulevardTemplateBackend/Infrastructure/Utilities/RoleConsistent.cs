using Application.Common.Interfaces.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Infrastructure.Utilities
{
    public static class RoleConsistent
    {
        public class Country//done
        {
            public const string Browse = @"Country\Browse Country";
            public const string Delete = @"Country\Delete Country";
            public const string Add = @"Country\Add Country";
            public const string Edit = @"Country\Edit Country";
            public const string BrowseTimeZones = @"Country\Browse TimeZones";
            public const string Export = @"Country\Export Country file";
            public List<string> Roles = [Browse, Delete, Add, Edit, BrowseTimeZones, Export];
        }


        public class Version
        {
            public const string Browse = @"Version\Browse Version";
            public const string View = @"Version\View Version";
            public const string Restore = @"Version\Restore Version";
            public List<string> Roles = [Browse, Restore, View];
        }

        public class UserAction
        {
            public const string Browse = @"User Action\Browse User Actions";
            public const string View = @"User Action\View User Actions";
            public List<string> Roles = [Browse, View];
        }


        public class Identity//done
        {
            public const string BrowseUsers = @"Identity\Browse Users";
            public const string ViewUser = @"Identity\View User";
            public const string Delete = @"Identity\Delete Users";
            public const string Add = @"Identity\Add Users";
            public const string Edit = @"Identity\Edit Users";
            //public const string ResetMyPassword = @"Identity\Reset Password";
            public const string ResetPasswordByAdmin = @"Identity\Reset Password for other users";
            //public const string BrowseProfile = @"Identity\Browse Basic info of the normal user";
            //public const string EditProfile = @"Identity\Edit Basic info of the normal user";
            public List<string> Roles = [BrowseUsers, Delete, Add, Edit, ResetPasswordByAdmin, ViewUser];
        }

        public class Language// done
        {
            public const string Browse = @"Language\Browse Languages";
            public const string View = @"Language\View Languages";
            public const string Delete = @"Language\Delete Languages";
            public const string Add = @"Language\Add Languages";
            public const string Edit = @"Language\Edit Languages";
            public const string Export = @"Language\Export Language file";
            public List<string> Roles = [Delete, Add, Edit, Browse, Export, View];
        }

        public class Glossary//done
        {
            public const string Edit = @"Glossary\Edit Glossaries with Localization";
            public const string BrowseGlossariesForAdmin = @"Glossary\Browse Glossaries with Localization";
            public const string ViewGlossariesForAdmin = @"Glossary\View Glossaries with Localization";
            public List<string> Roles = [Edit, BrowseGlossariesForAdmin, ViewGlossariesForAdmin];
        }

        public class NotificationGroup// done
        {
            public const string Browse = @"Notification Group\Browse Notification Groups";
            public const string View = @"Notification Group\View Notification Groups";
            public const string BrowseNotifications = @"Notification Group\Browse Notifications of application";
            public const string Delete = @"Notification Group\Delete Notification Groups";
            public const string Add = @"Notification Group\Add Notification Groups";
            public const string Edit = @"Notification Group\Edit Notification Groups";
            public List<string> Roles = [Browse, BrowseNotifications, Delete, Add, Edit, View];
        }

        public class OnboardingPage //done
        {
            public const string BrowseOnboardingPageWithLocalization = @"Onboarding Page\Browse Onboarding Pages with Localization";
            public const string ViewOnboardingPageWithLocalization = @"Onboarding Page\View Onboarding Pages with Localization";
            public const string Delete = @"Onboarding Page\Delete Onboarding Pages";
            public const string Add = @"Onboarding Page\Add Onboarding Pages";
            public const string Edit = @"Onboarding Page\Edit Onboarding Pages";
            public List<string> Roles = [BrowseOnboardingPageWithLocalization, Delete, Add, Edit, ViewOnboardingPageWithLocalization];
        }

        public class UserGroup
        {
            public const string BrowseUserGroups = @"User Group\Browse User Groups";
            public const string ViewUserGroups = @"User Group\View User Groups";
            public const string Delete = @"User Group\Delete User Groups";
            public const string Add = @"User Group\Add User Groups";
            public const string Edit = @"User Group\Edit User Groups";
            public const string BrowseRoles = @"User Group\Browse Roles";
            public List<string> Roles = [BrowseUserGroups, Delete, Add, Edit, BrowseRoles, ViewUserGroups];
        }

        public class UserNotification
        {
            public const string Browse = @"User Notification\Browse User Notifications";
            public const string View = @"User Notification\View User Notifications";
            public const string MakeAsRead = @"User Notification\Make User Notifications as Read";
            public const string MakeAsUnRead = @"User Notification\Make User Notifications as Unread";
            public List<string> Roles = [Browse, MakeAsRead, MakeAsUnRead, View];
        }

        public static Dictionary<string, List<string>> Groups = new Dictionary<string, List<string>>();

        static RoleConsistent()
        {
            Groups.Add("Countries", new List<string>() { "Country" });
            Groups.Add("Glossaries", new List<string>() { "Glossary" });
            Groups.Add("Identities", new List<string>() { "Identity" });
            Groups.Add("Languages", new List<string>() { "Language" });
            Groups.Add("Notification Groups", new List<string>() { "Notification Group" });
            Groups.Add("Onboarding Pages", new List<string>() { "Onboarding Page" });
            Groups.Add("User Groups", new List<string>() { "User Group" });
            Groups.Add("User Notifications", new List<string>() { "User Notification" });
            Groups.Add("Versions", new List<string>() { "Version" });
            Groups.Add("User Actions", new List<string>() { "User Action" });
            //Add To Group Here
        }

    }
}
