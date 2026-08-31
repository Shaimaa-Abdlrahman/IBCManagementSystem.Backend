using Application.Common.Interfaces.Services;
using Application.Common.Models.Identity;
using Infrastructure.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class PermissionService : IPermissionService
    {
        // Cache للصلاحيات الممكنة لكل Entity
        private static Dictionary<string, List<string>> _entityPermissionsCache = new();
        private static readonly object _cacheLock = new object(); // ✅ تعريف الـ lock
        private static readonly Dictionary<string, string> _basicRoleMapping = new()
        {
            { "Identity", "User" },  // الاسم في RoleConsistent -> الاسم المعروض
            // يمكن إضافة mappings أخرى إذا لزم الأمر
        };

        public List<EntityBasePermissions> ConvertRolesToPermissions(List<string> roles)
        {
            string[] basicRolesGroups = ["User Action", "Identity", "User Notification", "User Group", "Notification Group", "Version", "Language", "Glossary", "Onboarding Page"];

            //Get all classes in RoleConsistent
            var roleClassTypes = typeof(RoleConsistent).GetNestedTypes(BindingFlags.Public | BindingFlags.Static);

            // join class name and ParentEntityName
            var classParentMapping = new Dictionary<string, string>();

            foreach (var classType in roleClassTypes)
            {
                // Get ParentEntityName if found
                var parentEntityField = classType.GetField("ParentEntityName", BindingFlags.Public | BindingFlags.Static);

                if (parentEntityField != null)
                {
                    var parentEntityName = parentEntityField.GetValue(null) as string;
                    if (!string.IsNullOrEmpty(parentEntityName))
                    {
                        // Remove spaces from the class name for comparison with EntityName
                        var classNameWithoutSpaces = Regex.Replace(classType.Name, @"\s+", "");
                        classParentMapping[classNameWithoutSpaces] = parentEntityName;
                    }
                }
            }

            return roles
                .Where(role => !string.IsNullOrEmpty(role))
                .GroupBy(role => role.Split('\\').First())
                .Select(group =>
                {
                    var isBasicRole = basicRolesGroups.Contains(group.Key);
                    var isBasicRoleUserAction = isBasicRole ? group.Key == "User Action" : false;
                    var isBasicRoleIdentity = isBasicRole ? group.Key == "Identity" : false;
                    var isBasicRoleUserNotification = isBasicRole ? group.Key == "User Notification" : false;
                    var isBasicRoleUserGroup = isBasicRole ? group.Key == "User Group" : false;
                    var isBasicRoleNotificationGroup = isBasicRole ? group.Key == "Notification Group" : false;
                    var isBasicRoleVersion = isBasicRole ? group.Key == "Version" : false;
                    var isBasicRoleLanguage = isBasicRole ? group.Key == "Language" : false;
                    var isBasicRoleUserGlossary = isBasicRole ? group.Key == "Glossary" : false;
                    var isBasicRoleOnboardingPage = isBasicRole ? group.Key == "Onboarding Page" : false;

                    var entityName = !isBasicRole
                        ? Regex.Replace(group.Key, @"\s+", "")
                        : isBasicRoleIdentity
                            ? "User"
                            : Regex.Replace(group.Key, @"\s+", "");

                    // Check if the class has ParentEntityName
                    var parentEntityName = classParentMapping.ContainsKey(entityName)
                        ? classParentMapping[entityName]
                        : null;

                    // بناء الـ EntityBasePermissions
                    var permissions = new EntityBasePermissions
                    {
                        EntityName = entityName,
                        ParentEntityName = parentEntityName != null ? parentEntityName : string.Empty,

                        Browse = !isBasicRole
                            ? group.Any(role => role.Contains($"{group.Key}\\Browse {group.Key}", StringComparison.OrdinalIgnoreCase))
                            : group.Any(role => role.Contains($"{group.Key}\\Browse", StringComparison.OrdinalIgnoreCase)),

                        View = !isBasicRole
                            ? group.Any(role => role.Contains($"{group.Key}\\View {group.Key}", StringComparison.OrdinalIgnoreCase))
                            : group.Any(role => role.Contains($"{group.Key}\\View", StringComparison.OrdinalIgnoreCase)),

                        Add = !isBasicRole
                            ? group.Any(role => role.Contains($"{group.Key}\\Add {group.Key}", StringComparison.OrdinalIgnoreCase))
                            : isBasicRoleUserAction || isBasicRoleVersion || isBasicRoleUserGlossary || isBasicRoleUserNotification
                                ? false
                                : group.Any(role => role.Contains($"{group.Key}\\Add", StringComparison.OrdinalIgnoreCase)),

                        Edit = !isBasicRole
                            ? group.Any(role => role.Contains($"{group.Key}\\Edit {group.Key}", StringComparison.OrdinalIgnoreCase))
                            : isBasicRoleUserAction || isBasicRoleVersion || isBasicRoleUserNotification
                                ? false
                                : group.Any(role => role.Contains($"{group.Key}\\Edit", StringComparison.OrdinalIgnoreCase)),

                        Delete = !isBasicRole
                            ? group.Any(role => role.Contains($"{group.Key}\\Delete {group.Key}", StringComparison.OrdinalIgnoreCase))
                            : isBasicRoleUserAction || isBasicRoleVersion || isBasicRoleUserGlossary || isBasicRoleUserNotification
                                ? false
                                : group.Any(role => role.Contains($"{group.Key}\\Delete", StringComparison.OrdinalIgnoreCase))
                    };

                    // ============ الجزء الجديد: استخراج الصلاحيات الإضافية ============
                    var basicPermissions = new HashSet<string>
                    {
                    "Browse", "View", "Add", "Edit", "Delete"
                    };

                    // لكن عند البحث في RoleConsistent نستخدم الاسم الحقيقي
                    var roleConsistentEntityName = isBasicRoleIdentity
                        ? "Identity"  // الاسم الحقيقي في RoleConsistent
                        : entityName;

                    // الحصول على جميع الصلاحيات الممكنة لهذه الـ Entity
                    var allPossiblePermissions = GetAllPossiblePermissionsForEntity(roleConsistentEntityName);

                    // إنشاء مجموعة من أسماء الصلاحيات الموجودة فعلاً في الـ roles
                    var existingPermissions = new HashSet<string>();

                    // استخراج أسماء الصلاحيات من الـ roles
                    foreach (var role in group)
                    {
                        var permissionName = ExtractPermissionName(role, group.Key);

                        if (!string.IsNullOrEmpty(permissionName) && !basicPermissions.Contains(permissionName))
                        {
                            existingPermissions.Add(permissionName);
                        }
                    }

                    // إضافة كل الصلاحيات الممكنة مع قيمها (true/false)
                    foreach (var permission in allPossiblePermissions)
                    {
                        // نتجاوز الصلاحيات الأساسية لأنها موجودة في الخصائص المنفصلة
                        if (basicPermissions.Contains(permission))
                            continue;

                        // نتحقق إذا كانت الصلاحية موجودة في الـ roles
                        var hasPermission = existingPermissions.Contains(permission);

                        // نضيفها للـ CustomPermissions مع القيمة الصحيحة
                        permissions.CustomPermissions[permission] = hasPermission;
                    }

                    return permissions;
                })
                .ToList();
        }

        /// <summary>
        /// يستخرج اسم الصلاحية الحقيقي من الـ role string باستخدام Reflection
        /// </summary>
        /// <param name="role">الـ role string مثل "Notification Group\Browse Notifications of application"</param>
        /// <param name="groupKey">اسم المجموعة مثل "Notification Group"</param>
        /// <returns>اسم الصلاحية الحقيقي مثل "BrowseNotifications"</returns>
        private string ExtractPermissionName(string role, string groupKey)
        {
            // التحقق من صحة المدخلات
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(groupKey))
                return string.Empty;

            // الخطوة 1: الحصول على جميع الكلاسات المتداخلة (nested types) في RoleConsistent
            var roleClassTypes = typeof(RoleConsistent).GetNestedTypes(BindingFlags.Public | BindingFlags.Static);

            // الخطوة 2: البحث عبر كل كلاس للعثور على الـ role المطابق
            foreach (var classType in roleClassTypes)
            {
                var fields = classType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                    .Where(f => f.IsLiteral && !f.IsInitOnly);

                foreach (var field in fields)
                {
                    var value = field.GetValue(null) as string;

                    if (value == role)
                    {
                        return field.Name;
                    }
                }
            }

            // الخطوة 4: Fallback
            var withoutGroup = role.Replace($"{groupKey}\\", "");
            return withoutGroup.Split(' ')[0];
        }

        /// <summary>
        /// يجلب كل الصلاحيات الممكنة لـ Entity معين من RoleConsistent
        /// </summary>
        /// <param name="entityName">اسم الـ Entity (مثل "Trademark", "Language")</param>
        /// <returns>قائمة بكل أسماء الصلاحيات الممكنة لهذه الـ Entity</returns>
        private List<string> GetAllPossiblePermissionsForEntity(string entityName)
        {
            if (string.IsNullOrEmpty(entityName))
            {
                return new List<string>();
            }

            // التحقق من أن الـ Cache ليس null
            if (_entityPermissionsCache == null)
            {
                _entityPermissionsCache = new Dictionary<string, List<string>>();
            }

            lock (_cacheLock)
            {
                if (_entityPermissionsCache.TryGetValue(entityName, out var cachedPermissions))
                    return cachedPermissions;
            }

            var permissions = new List<string>();

            try
            {
                // الحصول على جميع الكلاسات المتداخلة في RoleConsistent
                var roleClassTypes = typeof(RoleConsistent).GetNestedTypes(BindingFlags.Public | BindingFlags.Static);

                if (roleClassTypes == null || !roleClassTypes.Any())
                {
                    lock (_cacheLock)
                    {
                        _entityPermissionsCache[entityName] = permissions;
                    }
                    return permissions;
                }

                bool entityFound = false;

                foreach (var classType in roleClassTypes)
                {
                    if (classType == null)
                        continue;

                    var classNameWithoutSpaces = Regex.Replace(classType.Name, @"\s+", "");

                    if (classNameWithoutSpaces.Equals(entityName, StringComparison.OrdinalIgnoreCase))
                    {
                        entityFound = true;

                        var fields = classType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                            .Where(f => f.IsLiteral && !f.IsInitOnly);

                        if (fields != null)
                        {
                            foreach (var field in fields)
                            {
                                if (field == null)
                                    continue;

                                var permissionName = field.Name;

                                if (permissionName == "ParentEntityName")
                                    continue;

                                if (permissionName == "Roles")
                                    continue;

                                permissions.Add(permissionName);
                            }
                        }

                        break;
                    }
                }

                // إذا لم يتم العثور على الـ Entity، نخزن قائمة فارغة
                lock (_cacheLock)
                {
                    _entityPermissionsCache[entityName] = permissions;
                }
            }
            catch (Exception ex)
            {
                // في حالة الخطأ، نعيد إنشاء الـ Cache ونخزن القائمة الفارغة
                lock (_cacheLock)
                {
                    if (_entityPermissionsCache == null)
                    {
                        _entityPermissionsCache = new Dictionary<string, List<string>>();
                    }
                    _entityPermissionsCache[entityName] = new List<string>();
                }
                return new List<string>();
            }

            return permissions;
        }
    }
}
