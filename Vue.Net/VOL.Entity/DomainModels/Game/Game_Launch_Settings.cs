using Newtonsoft.Json;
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
    [Entity(TableCnName = "游戏设置",TableName = "Game_Launch_Settings")]
    public class Game_Launch_Settings:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="SettingId")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long SettingId { get; set; }

       /// <summary>
       ///游戏编号
       /// </summary>
       [Display(Name ="游戏编号")]
       [Column(TypeName="bigint")]
       [Editable(true)]
       public long? LaunchId { get; set; }

       /// <summary>
       ///第几天
       /// </summary>
       [Display(Name ="第几天")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? Day { get; set; }

       /// <summary>
       ///预测信息
       /// </summary>
       [Display(Name ="预测信息")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       public decimal? Forecast { get; set; }

       /// <summary>
       ///地区
       /// </summary>
       [Display(Name ="地区")]
       [MaxLength(10)]
       [JsonIgnore]
       [Column(TypeName="nvarchar(10)")]
       [Editable(true)]
       public string Area { get; set; }

       /// <summary>
       ///游戏类型
       /// </summary>
       [Display(Name ="游戏类型")]
       [JsonIgnore]
       [Column(TypeName="int")]
       [Editable(true)]
       public int? GameType { get; set; }

       /// <summary>
       ///创建人
       /// </summary>
       [Display(Name ="创建人")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int CreateID { get; set; }

       /// <summary>
       ///创建时间
       /// </summary>
       [Display(Name ="创建时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///创建人
       /// </summary>
       [Display(Name ="创建人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       [Editable(true)]
       public string Creator { get; set; }

       /// <summary>
       ///修改时间
       /// </summary>
       [Display(Name ="修改时间")]
       [Column(TypeName="datetime")]
       public DateTime? ModifyDate { get; set; }

       /// <summary>
       ///修改人
       /// </summary>
       [Display(Name ="修改人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Modifier { get; set; }

       /// <summary>
       ///修改人Id
       /// </summary>
       [Display(Name ="修改人Id")]
       [Column(TypeName="int")]
       public int? ModifyID { get; set; }

       /// <summary>
       ///是否有效
       /// </summary>
       [Display(Name ="是否有效")]
       [Column(TypeName="sbyte")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public sbyte Enable { get; set; }

       
    }
}
