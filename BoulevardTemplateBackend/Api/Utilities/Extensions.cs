using System;
using Api.NeededDto;
using Api.NeededDto.Glossary;
using Api.NeededDto.OnboardingPage;
using Api.NeededDto.Role;
using Application.Common.Models;
using Application.Common.Models.Assets;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Application.Common.Models.Localization;
using Application.NotificationGroups.Queries.GetNotifications;
using Application.Utilities;
using Domain.Enums;
using Infrastructure.Utilities;

//Add Using Here

namespace Api.Utilities
{
    public static class Extensions
    {

        #region FileDto
        public static List<FileDto> ToFileDtoList(this IFormFile[] files)
        {
            return files.Select(file => new FileDto
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Content = file.OpenReadStream()
            }).ToList();
        }

        public static List<FileDto> ToFileDtoList(this List<IFormFile> files)
        {
            return files.Select(file => new FileDto
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Content = file.OpenReadStream()
            }).ToList();
        }

        public static FileDto ToFileDto(this IFormFile file)
        {
            return new FileDto
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Content = file.OpenReadStream()
            };
        }


        #endregion

        #region Guid
        public static Guid ToGuid(this string guidString)
        {
            var isValidGuid = Guid.TryParse(guidString, out var guid);
            if (isValidGuid)
                return guid;
            else
                throw new Exception("Guid passed is invalid");
        }
        #endregion

        #region Localization

        public static List<OnboardingPageLocalizationApp> ToOnboardingPageLocalizationAppList(this OnboardingPageLocalizationDto[] onboardingPageLocalizationDtos)
        {
            var res = new List<OnboardingPageLocalizationApp>();
            foreach (var item in onboardingPageLocalizationDtos)
            {
                var isValidEnum = Enum.TryParse(item.FieldType.ToString(), false, out OnboardingPageLocalizationFieldType enumParsed)
                                  && Enum.IsDefined(typeof(OnboardingPageLocalizationFieldType), enumParsed);
                if (!isValidEnum)
                    throw new Exception("Some field types of OnboardingPage localization are invalid");
                var temp = new OnboardingPageLocalizationApp
                {
                    LanguageId = item.LanguageId,
                    FieldType = enumParsed,
                    Value = item.Value,
                };
                res.Add(temp);
            }
            return res;
        }

        public static List<OnboardingPageLocalizationAssetApp> ToOnboardingPageLocalizationAssetsAppList(this OnboardingPageLocalizationAssetsDto[] onboardingPageLocalizationAssetsDtos)
        {
            var res = new List<OnboardingPageLocalizationAssetApp>();
            foreach (var item in onboardingPageLocalizationAssetsDtos)
            {
                var temp = new OnboardingPageLocalizationAssetApp
                {
                    LanguageId = item.LanguageId,
                    Asset = item.Asset.ToFileDto(),
                };
                res.Add(temp);
            }
            return res;
        }

        public static List<GlossaryLocalizationApp> ToGlossaryLocalizationAppList(this GlossaryLocalizationDto[] glossaryLocalizationDtos)
        {
            var res = new List<GlossaryLocalizationApp>();
            foreach (var item in glossaryLocalizationDtos)
            {
                var temp = new GlossaryLocalizationApp
                {
                    LanguageId = item.LanguageId,
                    Value = item.Value,
                };
                res.Add(temp);
            }

            return res;
        }
        #endregion


        public static T ToEnum<T>(this int value) where T : Enum
        {
            if (!Enum.IsDefined(typeof(T), value))
            {
                throw new ArgumentException($"Invalid {typeof(T).Name} value: {value}");
            }
            var x = (T)Enum.ToObject(typeof(T), value);
            return x;
        }

        public static T ToEnum<T>(this int? value) where T : Enum
        {
            if (!Enum.IsDefined(typeof(T), value))
            {
                throw new ArgumentException($"Invalid {typeof(T).Name} value: {value}");
            }
            var x = (T)Enum.ToObject(typeof(T), value);
            return x;
        }


        #region TreeView

        public static List<TreeViewItemModel> BuildTree(this List<IApplicationRole> roles, List<IApplicationRole> selectedRoles = null, bool isGroomingEnabled = true)
        {
            List<TreeViewItemModel> result = new List<TreeViewItemModel>();

            foreach (var role in roles.OrderBy(c => c.Name))
            {
                var nodes = !string.IsNullOrEmpty(role.Description) ? role.Description.Split('\\') : role.Name.Split('\\');
                var currentLevel = result.SingleOrDefault(c => c.Text == nodes.First());

                if (currentLevel == null)
                {
                    currentLevel = new TreeViewItemModel() { Text = nodes.First()/*, Expanded = false */};
                    result.Add(currentLevel);
                }

                foreach (var node in nodes.Skip(1))
                {
                    var treeItem = getItemByText(currentLevel, node);
                    if (treeItem == null)
                    {
                        treeItem = new TreeViewItemModel() { Text = node, Id = string.Empty };
                        currentLevel.Items.Add(treeItem);
                    }
                    currentLevel = treeItem;
                }

                currentLevel.Id = role.Id;
                if (selectedRoles != null)
                    currentLevel.Checked = selectedRoles.Any(d => d.Id == role.Id);
            }

            if (isGroomingEnabled)
                return groomingRole(result);
            else
                return result;
        }

        public static List<TreeViewItemModel> BuildTree(this List<GetNotificationsDto> notifications, List<GetNotificationsDto> selectedNotification = null, bool isGroomingEnabled = true)
        {
            List<TreeViewItemModel> result = new List<TreeViewItemModel>();

            foreach (var notification in notifications.OrderBy(c => c.Name))
            {
                var nodes = !string.IsNullOrEmpty(notification.Name) ? notification.Name.Split('\\') : notification.Name.Split('\\');
                var currentLevel = result.SingleOrDefault(c => c.Text == nodes.First());

                if (currentLevel == null)
                {
                    currentLevel = new TreeViewItemModel() { Text = nodes.First()/*, Expanded = false */};
                    result.Add(currentLevel);
                }

                foreach (var node in nodes.Skip(1))
                {
                    var treeItem = getItemByText(currentLevel, node);
                    if (treeItem == null)
                    {
                        treeItem = new TreeViewItemModel() { Text = node, Id = string.Empty };
                        currentLevel.Items.Add(treeItem);
                    }
                    currentLevel = treeItem;
                }

                currentLevel.Id = notification.Id.ToString();
                if (selectedNotification != null)
                    currentLevel.Checked = selectedNotification.Any(d => d.Id == notification.Id);
            }

            if (isGroomingEnabled)
                return groomingNotification(result);
            else
                return result;
        }


        public static List<TreeViewItemModel> groomingRole(List<TreeViewItemModel> tree)
        {
            List<TreeViewItemModel> result = new List<TreeViewItemModel>();
            foreach (var group in RoleConsistent.Groups)
            {
                TreeViewItemModel node = new TreeViewItemModel();
                // node.Expanded = true;
                node.Text = group.Key;
                node.Id = null;
                //node.HtmlAttributes.Add("class", "box-title");

                foreach (var groupItem in group.Value)
                {
                    node.Items.Add(tree.Where(c => c.Text == groupItem).FirstOrDefault());
                    node.Items[node.Items.Count - 1].Checked = node.Items[node.Items.Count - 1].Items.All(x => x.Checked);
                    node.Items[node.Items.Count - 1].Simi_Checked = node.Items[node.Items.Count - 1].Items.Any(x => x.Checked);
                }

                result.Add(node);
                result[result.Count - 1].Checked = result[result.Count - 1].Items.All(x => x.Checked);
                result[result.Count - 1].Simi_Checked = result[result.Count - 1].Items.Any(x => x.Simi_Checked);
            }

            return result;
        }

        public static List<TreeViewItemModel> groomingNotification(List<TreeViewItemModel> tree)
        {
            List<TreeViewItemModel> result = new List<TreeViewItemModel>();
            foreach (var group in NotificationConsistent.Groups)
            {
                TreeViewItemModel node = new TreeViewItemModel();
                // node.Expanded = true;
                node.Text = group.Key;
                node.Id = null;
                //node.HtmlAttributes.Add("class", "box-title");

                foreach (var groupItem in group.Value)
                {
                    node.Items.Add(tree.Where(c => c.Text == groupItem).FirstOrDefault());
                    node.Items[node.Items.Count - 1].Checked = node.Items[node.Items.Count - 1].Items.All(x => x.Checked);
                    node.Items[node.Items.Count - 1].Simi_Checked = node.Items[node.Items.Count - 1].Items.Any(x => x.Checked);
                }

                result.Add(node);
                result[result.Count - 1].Checked = result[result.Count - 1].Items.All(x => x.Checked);
                result[result.Count - 1].Simi_Checked = result[result.Count - 1].Items.Any(x => x.Simi_Checked);
            }

            return result;
        }

        private static TreeViewItemModel getItemByText(TreeViewItemModel root, string text)
        {
            foreach (var item in root.Items)
                if (item.Text == text)
                    return item;
                else
                {
                    var subItem = getItemByText(item, text);
                    if (subItem != null)
                        return subItem;
                }

            return null;
        }

        public static List<string> ToStringList(this List<Guid> guids)
        {
            var result = new List<string>();
            foreach (var item in guids)
            {
                result.Add(item.ToString());
            }
            return result;

        }
        #endregion


        #region User Notification
        public static NotificationObjectTypes ToNotificationObjectType(this int? notificationObjectType)
        {
            var isValidEnum = Enum.TryParse(notificationObjectType.ToString(), false, out NotificationObjectTypes enumParsed)
                                  && Enum.IsDefined(typeof(NotificationObjectTypes), enumParsed);
            if (!isValidEnum)
                throw new Exception("Notification Object Type is invalid");
            return enumParsed;
        }

        #endregion

        public static List<FilterCriteria> ToFilterRequest(this List<FilterCriteriaDto> filtersDto)
        {
            List<FilterCriteria> filters = new();
            filtersDto.ForEach(f => filters.Add(f.ToFilterRequest()));

            return filters;
        }
        //Add Extension Here
    }
}
