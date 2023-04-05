using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using VOL.Core.Enums;
using VOL.Core.Filters;

namespace VOL.Core.Extensions
{
    public static class EnumExtension
    {
        /// <summary>
        /// 获取枚举TestEnum的displayName
        /// </summary>
        /// <param name="oa">枚举项</param>
        /// <returns>枚举项的displayName</returns>
        public static string GetDisplayName(this Enum oa)
        {
            string disName = "";
            Type type = oa.GetType();
            string name = Enum.GetName(type, oa);
            FieldInfo field = type.GetField(name);
            EnumDisplayNameAttribute attribute = Attribute.GetCustomAttribute(field, typeof(EnumDisplayNameAttribute)) as EnumDisplayNameAttribute;
            disName = attribute == null ? null : attribute.displayName;
            return disName;
        }
    }
}
