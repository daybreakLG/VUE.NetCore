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
        //[GroupInfo(Title = "登录认证", Description = "登录认证相关接口", Version = "v1")]
        //Org,
        [GroupInfo(Title = "BridgeMaking 业务", Description = "BridgeMaking 业务相关接口", Version = "v1")]
        BridgeMaking,
        [GroupInfo(Title = "基础数据", Description = "基础数据相关接口", Version = "v1")]
        Sys,
    }
}
