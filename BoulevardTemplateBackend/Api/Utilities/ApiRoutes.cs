namespace Api.Utilities
{
    public static class ApiRoutes
    {
        public const string Root = "api";
        public const string Version = "v1";
        public const string Base = Root + "/" + Version;


        public static class Identity
        {
            public const string Login = Base + "/users/auth/login";
            public const string Delete = Base + "/users/{userId}";
            public const string Update = Base + "/users/{userId}";
            public const string Get = Base + "/users/{userId}";
            public const string GetAll = Base + "/users/";
            public const string Create = Base + "/users/";
            //public const string SignUp = Base + "/users/auth/signUp";
            public const string ResetMyPassword = Base + "/users/password";
            public const string ForgotPassword = Base + "/users/forgotPassword";

            public const string GetMyProfile = Base + "/users/profile";
            public const string UpdateMyProfile = Base + "/users/profile";
            public const string ResetPassword = Base + "/users/{userId}/password";
            public const string GetJobRoles = Base + "/users/jobRoles";

            public const string RefreshToken = Base + "/users/refreshToken";
            public const string RevokeToken = Base + "/users/revokeToken";
            public const string RevokeAll = Base + "/users/revokeAll";
        }

        public static class UserGroup
        {
            public const string Create = Base + "/groups";
            public const string Update = Base + "/groups/{groupId}";
            public const string GetAll = Base + "/groups";
            public const string Get = Base + "/groups/{groupId}";
            public const string Delete = Base + "/groups/{groupId}";
        }
        public static class Role
        {
            public const string GetAll = Base + "/roles";
        }

        public static class Manage
        {
            public const string EditProfile = Base + "/users/profile";
            public const string GetProfile = Base + "/users/profile";
        }

        public static class Glossary
        {
            public const string Update = Base + "/glossaries/{glossaryId}";
            public const string GetAllForAdmin = Base + "/glossaries";
            public const string Get = Base + "/glossaries/{glossaryId}";
        }

        public static class NotificationGroup
        {
            public const string Create = Base + "/notificationgroups";
            public const string Update = Base + "/notificationgroups/{notificationGroupId}";
            public const string GetAll = Base + "/notificationgroups";
            public const string Get = Base + "/notificationgroups/{notificationGroupId}";
            public const string Delete = Base + "/notificationgroups/{notificationGroupId}";
        }



        public static class Versions
        {
            public const string Restore = Base + "/versions/{versionId}/restore";
            public const string GetAll = Base + "/versions";
            public const string Get = Base + "/versions/{versionId}";
            public const string ViewGet = Base + "/versions/view/{versionId}";
            public const string GetVersionDetails = Base + "/versions/{versionId}/details";
        }

        public static class UserAction
        {
            public const string GetAll = Base + "/userActions";
            public const string Get = Base + "/userActions/{userActionId}";
        }

        public static class UserNotification
        {
            public const string GetAll = Base + "/userNotifications";
            public const string MakeAsRead = Base + "/userNotifications/read/{userNotificationId}";
            public const string MakeAsUnRead = Base + "/userNotifications/unread/{userNotificationId}";
            public const string MakeAllAsRead = Base + "/userNotifications";
        }


        public static class Notification
        {
            public const string GetAll = Base + "/notifications";
            public const string GetNotificationObjectTypes = Base + "/notifications/notificationObjectTypes";
        }


        public static class Country
        {
            public const string GetAll = Base + "/countries";
            public const string Get = Base + "/countries/{countryId}";
            public const string Create = Base + "/countries";
            public const string Update = Base + "/countries/{countryId}";
            public const string Delete = Base + "/countries/{countryId}";
            public const string GetAllTimeZones = Base + "/countries/timezones";
        }

        public static class Language
        {
            public const string GetAll = Base + "/languages";
            public const string GetAllWithGlossaries = Base + "/languages/glossaries";
            public const string GetLanguageWithGlossaries = Base + "/languages/{languageCode}/glossaries";
            public const string Get = Base + "/languages/{languageId}";
            public const string Create = Base + "/languages";
            public const string Update = Base + "/languages/{languageId}";
            public const string Delete = Base + "/languages/{languageId}";
        }

        public static class OnboardingPage
        {
            public const string GetAll = Base + "/onboardingPages";
            public const string GetOnboardingPageLocalizationFieldType = Base + "/onboardingPages/onboardingPageLocalizationFieldType";
            public const string Get = Base + "/onboardingPages/{onboardingPageId}";
            public const string Create = Base + "/onboardingPages";
            public const string Update = Base + "/onboardingPages/{onboardingPageId}";
            public const string Delete = Base + "/onboardingPages/{onboardingPageId}";
        }
        public static class FileRoutes
        {
            public const string Download = Base + "/files/download";
        }
    }
}
