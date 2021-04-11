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
    [Entity(TableCnName = "赞助明细",TableName = "Bible_Sponsor_Record")]
    public class Bible_Sponsor_Record:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="RecordId")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int RecordId { get; set; }

       /// <summary>
       ///赞赏金额
       /// </summary>
       [Display(Name ="赞赏金额")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       public decimal? Currency { get; set; }

       /// <summary>
       ///留言
       /// </summary>
       [Display(Name ="留言")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string Description { get; set; }

       /// <summary>
       ///发起时间
       /// </summary>
       [Display(Name ="发起时间")]
       [Column(TypeName="datetime")]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///发起人
       /// </summary>
       [Display(Name ="发起人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Creator { get; set; }

       /// <summary>
       ///发起人
       /// </summary>
       [Display(Name ="发起人")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int CreateID { get; set; }

       /// <summary>
       ///订单号
       /// </summary>
       [Display(Name ="订单号")]
       [MaxLength(100)]
       [Column(TypeName="nvarchar(100)")]
       public string OrderId { get; set; }

       /// <summary>
       ///支付人id
       /// </summary>
       [Display(Name ="支付人id")]
       [Column(TypeName="bigint")]
       public long? BuyerId { get; set; }

       /// <summary>
       ///支付人名字
       /// </summary>
       [Display(Name ="支付人名字")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string Buyer { get; set; }

       /// <summary>
       ///支付时间
       /// </summary>
       [Display(Name ="支付时间")]
       [Column(TypeName="datetime")]
       public DateTime? PayDate { get; set; }

       /// <summary>
       ///支付方式 1 支付宝 2 微信
       /// </summary>
       [Display(Name ="支付方式 1 支付宝 2 微信")]
       [Column(TypeName="int")]
       public int? PayType { get; set; }

       /// <summary>
       ///开通方式：1 代理开通 2 用户开通 
       /// </summary>
       [Display(Name ="开通方式：1 代理开通 2 用户开通 ")]
       [Column(TypeName="int")]
       public int? OpenType { get; set; }

       
    }
}