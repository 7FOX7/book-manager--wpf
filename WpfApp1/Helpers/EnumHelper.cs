using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.Helpers
{
    public class EnumHelper
    {
        public static IEnumerable<string> GetDisplayValues<T>()
            where T : struct, Enum
        {
            var displayValues = new List<string>();

            foreach (T enumVal in Enum.GetValues<T>())
            {
                var member = typeof(T).GetMember(enumVal.ToString())[0];
                // get display name from the attribute, otherwise, use existing name
                string val = member.GetCustomAttribute<DisplayAttribute>()?.Name ?? enumVal.ToString();

                displayValues.Add(val);
            }

            return displayValues;
        }

        public static IEnumerable<string> MergeEnumAndCustom<T>(IEnumerable<string> customValues) 
            where T : struct, Enum
        {
            var displayValues = new List<string>(customValues);

            foreach (T enumVal in Enum.GetValues<T>())
            {
                var member = typeof(T).GetMember(enumVal.ToString())[0];
                // get display name from the attribute, otherwise, use existing name
                string val = member.GetCustomAttribute<DisplayAttribute>()?.Name ?? enumVal.ToString();

                displayValues.Add(val);
            }

            return displayValues;
        }

        // convert string back to its enum value
        public static T? GetEnumFromDisplayName<T>(string displayName) where T : struct, Enum
        {
            foreach (T enumVal in Enum.GetValues<T>())
            {
                var member = typeof(T).GetMember(enumVal.ToString())[0];
                // get display name from the attribute, otherwise, use existing name
                string val = member.GetCustomAttribute<DisplayAttribute>()?.Name ?? enumVal.ToString();
                
                if (val == displayName)
                {
                    return enumVal; 
                }
            }
            return null;
        }
    }
}
