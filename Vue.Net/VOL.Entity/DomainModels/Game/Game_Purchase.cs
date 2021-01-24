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
    [Entity(TableCnName = "购买记录",TableName = "Game_Purchase",DetailTable =  new Type[] { typeof(Game_Purchase_Settings)})]
    public class Game_Purchase:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="PurchaseId")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long PurchaseId { get; set; }

       /// <summary>
       ///游戏编号
       /// </summary>
       [Display(Name ="游戏编号")]
       [Column(TypeName="bigint")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public long LaunchId { get; set; }

       /// <summary>
       ///游戏编号
       /// </summary>
       [Display(Name ="游戏编号")]
       [Column(TypeName="bigint")]
       [Editable(true)]
       public long? No { get; set; }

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
       ///游戏类型
       /// </summary>
       [Display(Name ="游戏类型")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int GameType { get; set; }

       /// <summary>
       ///购买单元数
       /// </summary>
       [Display(Name ="购买单元数")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public decimal PurchasesNumber { get; set; }

       /// <summary>
       ///购买人Id
       /// </summary>
       [Display(Name ="购买人Id")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int CreateID { get; set; }

       /// <summary>
       ///购买时间
       /// </summary>
       [Display(Name ="购买时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///购买人
       /// </summary>
       [Display(Name ="购买人")]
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
       ///修改时间
       /// </summary>
       [Display(Name ="修改时间")]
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

       /// <summary>
       ///审核时间
       /// </summary>
       [Display(Name ="审核时间")]
       [Column(TypeName="datetime")]
       public DateTime? AuditDate { get; set; }

       /// <summary>
       ///审核人
       /// </summary>
       [Display(Name ="审核人")]
       [MaxLength(20)]
       [Column(TypeName="nvarchar(20)")]
       public string Auditor { get; set; }

       /// <summary>
       ///审核人ID
       /// </summary>
       [Display(Name ="审核人ID")]
       [Column(TypeName="int")]
       public int? AuditID { get; set; }

       /// <summary>
       ///审核状态
       /// </summary>
       [Display(Name ="审核状态")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int AuditStatus { get; set; }

       /// <summary>
       ///游戏排名
       /// </summary>
       [Display(Name ="游戏排名")]
       [Column(TypeName="int")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public int Ranking { get; set; }

       /// <summary>
       ///预测均值
       /// </summary>
       [Display(Name ="预测均值")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public decimal ForecastAverage { get; set; }

       [Display(Name ="")]
       [ForeignKey("PurchaseId")]
       public List<Game_Purchase_Settings> Game_Purchase_Settings { get; set; }

    }
}