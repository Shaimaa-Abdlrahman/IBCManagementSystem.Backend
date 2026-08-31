using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models;
using Application.Utilities.Attributes;

namespace Infrastructure.Utilities
{
    public static class VersioningUtilities
    {
        public static List<string> GetFieldsThatNeedToBeVersioned<T>(bool getAll = false) where T : IVersionable
        {
            var fieldNames = new List<string>();
            if (Attribute.IsDefined(typeof(T), typeof(VersionedAttribute)))
            {
                fieldNames.AddRange(typeof(T)
                                .GetProperties()
                                .Where(
                                prop => getAll || (
                                        !Attribute.IsDefined(prop, typeof(IgnoreVersioningAttribute))))
                                .Where(prop =>
                                            !IsList(prop)
                                        && !IsEntityOrSubclass(prop))
                                .Select(prop => prop.Name));
            }
            else
                fieldNames.AddRange(typeof(T)
                                  .GetProperties()
                                  .Where(
                                  prop => getAll || (
                                      Attribute.IsDefined(prop, typeof(VersionedAttribute))
                                  && !Attribute.IsDefined(prop, typeof(IgnoreVersioningAttribute))
                                ))
                                  .Where(prop =>
                                     !IsList(prop)
                                  && !IsEntityOrSubclass(prop))
                                  .Select(prop => prop.Name));

            return fieldNames;
        }

        private static bool IsList(PropertyInfo property)
        {
            var propertyType = property.PropertyType;
            return propertyType.IsGenericType &&
                   typeof(IEnumerable).IsAssignableFrom(propertyType);
        }

        private static bool IsEntityOrSubclass(PropertyInfo property)
        {
            var propertyType = property.PropertyType;
            return typeof(EntityDTO).IsAssignableFrom(propertyType);
        }


    }
}
