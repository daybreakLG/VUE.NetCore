using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VOL.Core.Swagger
{
    /// <summary>
    /// Api系统分组枚举值
    /// </summary>
    public enum ApiGroupNames
    {
        [GroupInfo(Title = "基础数据", Description = "基础数据相关接口", Version = "v1")]
        Sys,
        [GroupInfo(Title = "Builder代码生成", Description = "VOL.Builder 代码业务相关接口", Version = "v1")]
        Builder,
        [GroupInfo(Title = "订单管理", Description = "订单管理相关接口", Version = "v1")]
        Order,
    }
}
