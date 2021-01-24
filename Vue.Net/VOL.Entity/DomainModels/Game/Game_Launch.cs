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
    [Entity(TableCnName = "审核游戏",TableName = "Game_Launch",DetailTable =  new Type[] { typeof(Game_Launch_Settings)})]
    public class Game_Launch:BaseEntity
    {
        /// <summary>
       ///游戏编号
       /// </summary>
       [Key]
       [Display(Name ="游戏编号")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long LaunchId { get; set; }

       /// <summary>
       ///游戏编号
       /// </summary>
       [Display(Name ="游戏编号")]
       [Column(TypeName="bigint")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public long No { get; set; }

       /// <summary>
       ///农作物
       /// </summary>
       [Display(Name ="农作物")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       [Editable(true)]
       public string Crops { get; set; }

       /// <summary>
       ///种植面积
       /// </summary>
       [Display(Name ="种植面积")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       public decimal? Measure { get; set; }

       /// <summary>
       ///单位面积产量
       /// </summary>
       [Display(Name ="单位面积产量")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       public decimal? MeasureYield { get; set; }

       /// <summary>
       ///地区
       /// </summary>
       [Display(Name ="地区")]
       [MaxLength(10)]
       [Column(TypeName="nvarchar(10)")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public string Area { get; set; }

       /// <summary>
       ///起始时间
       /// </summary>
       [Display(Name ="起始时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? StartDate { get; set; }

       /// <summary>
       ///截止时间
       /// </summary>
       [Display(Name ="截止时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? EndDate { get; set; }

       /// <summary>
       ///游戏类型
       /// </summary>
       [Display(Name ="游戏类型")]
       [Column(TypeName="int")]
       [Editable(true)]
       public int? GameType { get; set; }

       /// <summary>
       ///收益金额
       /// </summary>
       [Display(Name ="收益金额")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public decimal SumOfMoney { get; set; }

       /// <summary>
       ///单价
       /// </summary>
       [Display(Name ="单价")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public decimal UnitPrice { get; set; }

       /// <summary>
       ///单元数
       /// </summary>
       [Display(Name ="单元数")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int UnitsNumber { get; set; }

       /// <summary>
       ///是否启用
       /// </summary>
       [Display(Name ="是否启用")]
       [Column(TypeName="sbyte")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public sbyte Enable { get; set; }

       /// <summary>
       ///审核状态
       /// </summary>
       [Display(Name ="审核状态")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int AuditStatus { get; set; }

       /// <summary>
       ///审核人
       /// </summary>
       [Display(Name ="审核人")]
       [MaxLength(20)]
       [Column(TypeName="nvarchar(20)")]
       public string Auditor { get; set; }

       /// <summary>
       ///审核时间
       /// </summary>
       [Display(Name ="审核时间")]
       [Column(TypeName="datetime")]
       public DateTime? AuditDate { get; set; }

       /// <summary>
       ///修改人
       /// </summary>
       [Display(Name ="修改人")]
       [Column(TypeName="int")]
       public int? ModifyID { get; set; }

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
       [MaxLength(30)]
       [Column(TypeName="nvarchar(30)")]
       public string Modifier { get; set; }

       /// <summary>
       ///发起人
       /// </summary>
       [Display(Name ="发起人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       [Editable(true)]
       public string Creator { get; set; }

       /// <summary>
       ///发起时间
       /// </summary>
       [Display(Name ="发起时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///审核人ID
       /// </summary>
       [Display(Name ="审核人ID")]
       [Column(TypeName="int")]
       public int? AuditID { get; set; }

       /// <summary>
       ///总投资
       /// </summary>
       [Display(Name ="总投资")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public decimal TotalPrice { get; set; }

       /// <summary>
       ///发起人
       /// </summary>
       [Display(Name ="发起人")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int CreateID { get; set; }

       /// <summary>
       ///预测均值
       /// </summary>
       [Display(Name ="预测均值")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public decimal ForecastAverage { get; set; }

       /// <summary>
       ///是否结算
       /// </summary>
       [Display(Name ="是否结算")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int IsSettlement { get; set; }

       [Display(Name ="")]
       [ForeignKey("LaunchId")]
       public List<Game_Launch_Settings> Game_Launch_Settings { get; set; }

    }
}