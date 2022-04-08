using System;
using System.Collections.Generic;
using System.Text;

namespace VOL.Core.Filters
{
    /// <summary>
    /// 定义一个Attribute类,作用域为字段(tips:可以是枚举的字段,也可以是类的字段)
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    class EnumDisplayNameAttribute : Attribute
    {
        public string displayName;
    }
}
