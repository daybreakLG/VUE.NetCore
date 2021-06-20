/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果数据库字段发生变化，请在代码生器重新生成此Model
 */
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VOL.Entity.SystemModels;

namespace VOL.Entity.DomainModels
{
<<<<<<< HEAD:Vue.Net/VOL.Entity/DomainModels/Contract/Contract_Template.cs
    [Entity(TableCnName = "合同范文管理",TableName = "Contract_Template")]
    public class Contract_Template:BaseEntity
    {
        /// <summary>
       ///序号
       /// </summary>
       [Key]
       [Display(Name ="序号")]
=======
    [Table("Sys_Dictionary")]
    [Entity(TableCnName = "字典数据",DetailTable =  new Type[] { typeof(Sys_DictionaryList)},DetailTableCnName = "字典明细")]
    public class Sys_Dictionary:BaseEntity
    {
        /// <summary>
       ///字典ID
       /// </summary>
       [Key]
       [Display(Name ="字典ID")]
>>>>>>> master:开发版dev/Vue.NetCore/Vue.Net/VOL.Entity/DomainModels/System/Sys_Dictionary.cs
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Dic_ID { get; set; }

       /// <summary>
<<<<<<< HEAD:Vue.Net/VOL.Entity/DomainModels/Contract/Contract_Template.cs
       ///合同名称
       /// </summary>
       [Display(Name ="合同名称")]
       [MaxLength(200)]
       [Column(TypeName="nvarchar(200)")]
       [Editable(true)]
       public string Name { get; set; }

       /// <summary>
       ///合同类型
       /// </summary>
       [Display(Name ="合同类型")]
       [MaxLength(5)]
       [Column(TypeName="nvarchar(5)")]
       [Editable(true)]
       public string Type { get; set; }

       /// <summary>
       ///编号位数
       /// </summary>
       [Display(Name ="编号位数")]
       [Column(TypeName="int")]
       [MaxLength(1)]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int No { get; set; }

       /// <summary>
       ///创建时间
       /// </summary>
       [Display(Name ="创建时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///甲方(起草人)
       /// </summary>
       [Display(Name ="甲方(起草人)")]
       [MaxLength(30)]
       [Column(TypeName="nvarchar(30)")]
       [Editable(true)]
       public string Creator { get; set; }

       /// <summary>
       ///是否启用
       /// </summary>
       [Display(Name ="是否启用")]
       [Column(TypeName="sbyte")]
       [Editable(true)]
       public sbyte? Enable { get; set; }
=======
       ///字典编号
       /// </summary>
       [Display(Name ="字典编号")]
       [MaxLength(100)]
       [Column(TypeName="nvarchar(100)")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public string DicNo { get; set; }

       /// <summary>
       ///字典名称
       /// </summary>
       [Display(Name ="字典名称")]
       [MaxLength(100)]
       [Column(TypeName="nvarchar(100)")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public string DicName { get; set; }
>>>>>>> master:开发版dev/Vue.NetCore/Vue.Net/VOL.Entity/DomainModels/System/Sys_Dictionary.cs

       /// <summary>
       ///父级ID
       /// </summary>
       [Display(Name ="父级ID")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int ParentId { get; set; }

       /// <summary>
<<<<<<< HEAD:Vue.Net/VOL.Entity/DomainModels/Contract/Contract_Template.cs
       ///审核人
       /// </summary>
       [Display(Name ="审核人")]
       [MaxLength(20)]
       [Column(TypeName="nvarchar(20)")]
       public string Auditor { get; set; }

       /// <summary>
       ///合同内容
       /// </summary>
       [Display(Name ="合同内容")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string Content { get; set; }

       /// <summary>
       ///创建人ID
       /// </summary>
       [Display(Name ="创建人ID")]
=======
       ///配置项
       /// </summary>
       [Display(Name ="配置项")]
       [MaxLength(10000)]
       [Column(TypeName="nvarchar(10000)")]
       [Editable(true)]
       public string Config { get; set; }

       /// <summary>
       ///sql语句
       /// </summary>
       [Display(Name ="sql语句")]
       [MaxLength(10000)]
       [Column(TypeName="nvarchar(10000)")]
       [Editable(true)]
       public string DbSql { get; set; }

       /// <summary>
       ///DBServer
       /// </summary>
       [Display(Name ="DBServer")]
       [MaxLength(10000)]
       [Column(TypeName="nvarchar(10000)")]
       public string DBServer { get; set; }

       /// <summary>
       ///排序号
       /// </summary>
       [Display(Name ="排序号")]
       [Column(TypeName="int")]
       [Editable(true)]
       public int? OrderNo { get; set; }

       /// <summary>
       ///备注
       /// </summary>
       [Display(Name ="备注")]
       [MaxLength(2000)]
       [Column(TypeName="nvarchar(2000)")]
       [Editable(true)]
       public string Remark { get; set; }

       /// <summary>
       ///是否启用
       /// </summary>
       [Display(Name ="是否启用")]
       [Column(TypeName="tinyint")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public byte Enable { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="CreateID")]
>>>>>>> master:开发版dev/Vue.NetCore/Vue.Net/VOL.Entity/DomainModels/System/Sys_Dictionary.cs
       [Column(TypeName="int")]
       public int? CreateID { get; set; }

       /// <summary>
       ///最后修改人
       /// </summary>
       [Display(Name ="最后修改人")]
       [MaxLength(30)]
       [Column(TypeName="nvarchar(30)")]
       public string Modifier { get; set; }

       /// <summary>
<<<<<<< HEAD:Vue.Net/VOL.Entity/DomainModels/Contract/Contract_Template.cs
       ///最后修改时间
       /// </summary>
       [Display(Name ="最后修改时间")]
       [Column(TypeName="datetime")]
       public DateTime? ModifyDate { get; set; }

       /// <summary>
       ///最后修改人ID
       /// </summary>
       [Display(Name ="最后修改人ID")]
=======
       ///创建时间
       /// </summary>
       [Display(Name ="创建时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="ModifyID")]
>>>>>>> master:开发版dev/Vue.NetCore/Vue.Net/VOL.Entity/DomainModels/System/Sys_Dictionary.cs
       [Column(TypeName="int")]
       public int? ModifyID { get; set; }

       /// <summary>
       ///合同静态页
       /// </summary>
       [Display(Name ="合同静态页")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string DetailUrl { get; set; }

       /// <summary>
       ///审核时间
       /// </summary>
       [Display(Name ="审核时间")]
       [Column(TypeName="datetime")]
       public DateTime? AuditDate { get; set; }

       /// <summary>
       ///审核人ID
       /// </summary>
       [Display(Name ="审核人ID")]
       [Column(TypeName="int")]
       public int? AuditId { get; set; }

<<<<<<< HEAD:Vue.Net/VOL.Entity/DomainModels/Contract/Contract_Template.cs
       
=======
       [Display(Name ="字典明细")]
       [ForeignKey("Dic_ID")]
       public List<Sys_DictionaryList> Sys_DictionaryList { get; set; }

>>>>>>> master:开发版dev/Vue.NetCore/Vue.Net/VOL.Entity/DomainModels/System/Sys_Dictionary.cs
    }
}