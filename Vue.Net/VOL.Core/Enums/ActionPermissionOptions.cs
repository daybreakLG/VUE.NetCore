using System;
using System.Collections.Generic;
using System.Text;

namespace VOL.Core.Enums
{
    public enum ActionPermissionOptions
    {
        [EnumDisplayName(displayName = "新建")]
        Add = 0,
        [EnumDisplayName(displayName = "删除")]
        Delete = 1,
        [EnumDisplayName(displayName = "编辑")]
        Update = 2,
        [EnumDisplayName(displayName = "查询")]
        Search = 3,
        [EnumDisplayName(displayName = "导出")]
        Export = 4,
        [EnumDisplayName(displayName = "审核")]
        Audit,
        [EnumDisplayName(displayName = "上传")]
        Upload,//上传文件
        [EnumDisplayName(displayName = "导入")]
        Import, //导入表数据Excel
        [EnumDisplayName(displayName = "查看")]
        Look, //查看
        [EnumDisplayName(displayName = "查看1")]
        Look2,
        [EnumDisplayName(displayName = "查看2")]
        Look3,
        [EnumDisplayName(displayName = "查看3")]
        Look4
    }
}
