using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Utilities
{
    public static class GlossaryConsistent
    {
        public static class Main
        {

            public static KeyValuePair<string, string> Home = new KeyValuePair<string, string>(key: "home", value: "Home");
            public static KeyValuePair<string, string> Favourite = new KeyValuePair<string, string>(key: "favourite", value: "Favourite");
            public static KeyValuePair<string, string> Profile = new KeyValuePair<string, string>(key: "profile", value: "Profile");
            public static KeyValuePair<string, string> Search = new KeyValuePair<string, string>(key: "search", value: "Search");
            public static KeyValuePair<string, string> SeeAll = new KeyValuePair<string, string>(key: "seeAll", value: "See All");
            public static KeyValuePair<string, string> Notification = new KeyValuePair<string, string>(key: "notification", value: "Notification");
            public static KeyValuePair<string, string> AllPosts = new KeyValuePair<string, string>(key: "allPosts", value: "All Posts");
            public static KeyValuePair<string, string> RecentlyAdded = new KeyValuePair<string, string>(key: "recentlyAdded", value: "Recently Added");
            public static KeyValuePair<string, string> SelectCountry = new KeyValuePair<string, string>(key: "selectCountry", value: "Select Country");
            public static KeyValuePair<string, string> SelectLanguage = new KeyValuePair<string, string>(key: "selectLanguage", value: "Select Language");

            public static KeyValuePair<string, string> Reminder = new KeyValuePair<string, string>(key: "reminder", value: "Reminder");// new
            public static KeyValuePair<string, string> Settings = new KeyValuePair<string, string>(key: "settings", value: "Settings");// new
            public static KeyValuePair<string, string> Cancel = new KeyValuePair<string, string>(key: "cancel", value: "Cancel");// new
            public static KeyValuePair<string, string> AppName = new KeyValuePair<string, string>(key: "appName", value: "Offer");// new
            public static KeyValuePair<string, string> Ok = new KeyValuePair<string, string>(key: "ok", value: "Ok");// new
            public static KeyValuePair<string, string> System = new KeyValuePair<string, string>(key: "system", value: "System");// new
            public static KeyValuePair<string, string> Refresh = new KeyValuePair<string, string>(key: "refresh", value: "Refresh");// new
            public static KeyValuePair<string, string> AppTitle = new KeyValuePair<string, string>(key: "appTitle", value: "Offer");// new
            public static KeyValuePair<string, string> Skip = new KeyValuePair<string, string>(key: "skip", value: "Skip");// new
            public static KeyValuePair<string, string> Start = new KeyValuePair<string, string>(key: "start", value: "Start");// new
            public static KeyValuePair<string, string> AllStores = new KeyValuePair<string, string>(key: "allStores", value: "All Stores");// new
            public static KeyValuePair<string, string> Stores = new KeyValuePair<string, string>(key: "stores", value: "Stores");// new
            public static KeyValuePair<string, string> Notifications = new KeyValuePair<string, string>(key: "notifications", value: "Notifications");// new


            public static KeyValuePair<string, string> AboutUs = new KeyValuePair<string, string>(key: "aboutUs", value: "About us");
            public static KeyValuePair<string, string> SearchStore = new KeyValuePair<string, string>(key: "searchStore", value: "Search Store");
            public static KeyValuePair<string, string> New = new KeyValuePair<string, string>(key: "new", value: "New");
            public static KeyValuePair<string, string> Today = new KeyValuePair<string, string>(key: "today", value: "TODAY");
            public static KeyValuePair<string, string> Yesterday = new KeyValuePair<string, string>(key: "yesterday", value: "YESTERDAY");
            public static KeyValuePair<string, string> Groceries = new KeyValuePair<string, string>(key: "groceries", value: "Groceries");
            public static KeyValuePair<string, string> AllGroceries = new KeyValuePair<string, string>(key: "allGroceries", value: "All Groceries");
            public static KeyValuePair<string, string> PopularGroceries = new KeyValuePair<string, string>(key: "popularGroceries", value: "Popular Groceries");
            public static KeyValuePair<string, string> GroceriesStore = new KeyValuePair<string, string>(key: "groceriesStore", value: "Groceries store");
            public static KeyValuePair<string, string> All = new KeyValuePair<string, string>(key: "all", value: "All");
            public static KeyValuePair<string, string> Active = new KeyValuePair<string, string>(key: "active", value: "Active");
            public static KeyValuePair<string, string> InActive = new KeyValuePair<string, string>(key: "inActive", value: "InActive");
            public static KeyValuePair<string, string> Back = new KeyValuePair<string, string>(key: "back", value: "Back");
            public static KeyValuePair<string, string> MarkAllAsRead = new KeyValuePair<string, string>(key: "markAllAsRead", value: "Mark all as read");

        }

        public static class Identity
        {
            public static KeyValuePair<string, string> SignIn = new KeyValuePair<string, string>(key: "signIn", value: "Sign In");
            public static KeyValuePair<string, string> SignUp = new KeyValuePair<string, string>(key: "signUp", value: "Sign Up");
            public static KeyValuePair<string, string> WelcomeBackNote = new KeyValuePair<string, string>(key: "welcomeBackNote", value: "Hi!, Welcome Back, you've been missed!");
            public static KeyValuePair<string, string> Email = new KeyValuePair<string, string>(key: "email", value: "Email");
            public static KeyValuePair<string, string> Password = new KeyValuePair<string, string>(key: "password", value: "Password");
            public static KeyValuePair<string, string> ForgotPassword = new KeyValuePair<string, string>(key: "forgetPassword", value: "Forgot Password?");
            public static KeyValuePair<string, string> BasicInfo = new KeyValuePair<string, string>(key: "basicInfo", value: "Basic Info");
            public static KeyValuePair<string, string> FullName = new KeyValuePair<string, string>(key: "fullName", value: "Full Name");
            public static KeyValuePair<string, string> PhoneNumber = new KeyValuePair<string, string>(key: "phoneNumber", value: "Phone Number");
            public static KeyValuePair<string, string> Language = new KeyValuePair<string, string>(key: "language", value: "Language");
            public static KeyValuePair<string, string> ResetPassword = new KeyValuePair<string, string>(key: "resetPassword", value: "Reset password");
            public static KeyValuePair<string, string> ConfirmPassword = new KeyValuePair<string, string>(key: "confirmPassword", value: "Confirm Password");
            public static KeyValuePair<string, string> NewPassword = new KeyValuePair<string, string>(key: "newPassword", value: "New Password");
            public static KeyValuePair<string, string> CreateNewPassword = new KeyValuePair<string, string>(key: "createNewPassword", value: "Create New Password");
            public static KeyValuePair<string, string> NewPasswordNote = new KeyValuePair<string, string>(key: "newPasswordNote", value: "Your new password must be different from previously used password.");
            public static KeyValuePair<string, string> CreateAccount = new KeyValuePair<string, string>(key: "createAccount", value: "Create Account");
            public static KeyValuePair<string, string> CreateAccountNote = new KeyValuePair<string, string>(key: "createAccountNote", value: "Fill your information below or register with your social account.");
            public static KeyValuePair<string, string> AgreeWith = new KeyValuePair<string, string>(key: "agreeWith", value: "Agree With");
            public static KeyValuePair<string, string> TermsCondition = new KeyValuePair<string, string>(key: "termsConditions", value: "Terms & Condition");

            public static KeyValuePair<string, string> DarkTheme = new KeyValuePair<string, string>(key: "darkTheme", value: "Dark Theme");// new
            public static KeyValuePair<string, string> LightTheme = new KeyValuePair<string, string>(key: "lightTheme", value: "Light Theme");// new
            public static KeyValuePair<string, string> CheckUsernamePass = new KeyValuePair<string, string>(key: "checkUsernamePass", value: "Check Username or Password!");// new
            public static KeyValuePair<string, string> ProfileUpdateSuccess = new KeyValuePair<string, string>(key: "profileUpdateSuccess", value: "Profile Update Success");// new
            public static KeyValuePair<string, string> NoConnection = new KeyValuePair<string, string>(key: "noConnection", value: "There is no connection!");// new
            public static KeyValuePair<string, string> Retry = new KeyValuePair<string, string>(key: "retry", value: "Retry");// new


            public static KeyValuePair<string, string> Introduction = new KeyValuePair<string, string>(key: "introduction", value: "To make favorite and receive new posts notifications you need to have an account");
            public static KeyValuePair<string, string> ContinueWithoutAccount = new KeyValuePair<string, string>(key: "continueWithoutAccount", value: "Continue Without Account");
            public static KeyValuePair<string, string> EmailExample = new KeyValuePair<string, string>(key: "emailExample", value: "example@gmail.com");
            public static KeyValuePair<string, string> OrSignInWith = new KeyValuePair<string, string>(key: "orSignInWith", value: "Or sign in with");
            public static KeyValuePair<string, string> DoNotHaveAnAccount = new KeyValuePair<string, string>(key: "doNotHaveAnAccount", value: "Don’t have an account?");
            public static KeyValuePair<string, string> DateOfBirth = new KeyValuePair<string, string>(key: "dateOfBirth", value: "Date of Birth");
            public static KeyValuePair<string, string> EmailAddress = new KeyValuePair<string, string>(key: "emailAddress", value: "Email Address");
            public static KeyValuePair<string, string> Country = new KeyValuePair<string, string>(key: "country", value: "Country");
            public static KeyValuePair<string, string> SaveChanges = new KeyValuePair<string, string>(key: "saveChanges", value: "Save changes");
            public static KeyValuePair<string, string> VerifyCode = new KeyValuePair<string, string>(key: "verifyCode", value: "Verify Code");
            public static KeyValuePair<string, string> VerifyCodeNote = new KeyValuePair<string, string>(key: "verifyCodeNote", value: "please enter the code we just sent to email");
            public static KeyValuePair<string, string> Verify = new KeyValuePair<string, string>(key: "verify", value: "Verify");
            public static KeyValuePair<string, string> DidNotReceiveOTP = new KeyValuePair<string, string>(key: "didNotReceiveOTP", value: "Didn’t receive OTP?");
            public static KeyValuePair<string, string> ResendCode = new KeyValuePair<string, string>(key: "resendCode", value: "Resend code");
        }
    }

}
