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
    [Entity(TableCnName = "赞助明细",TableName = "Bible_Mall_Order")]
    public class Bible_Mall_Order:BaseEntity
    {
        /// <summary>
       ///发起时间
       /// </summary>
       [Display(Name ="发起时间")]
       [Column(TypeName="datetime")]
       [Required(AllowEmptyStrings=false)]
       public DateTime CreateDate { get; set; }

       /// <summary>
       ///发起人
       /// </summary>
       [Display(Name ="发起人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Creator { get; set; }

       /// <summary>
       ///备注
       /// </summary>
       [Display(Name ="备注")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string Remark { get; set; }

       /// <summary>
       ///推广编码
       /// </summary>
       [Display(Name ="推广编码")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long AffiliateId { get; set; }

       /// <summary>
       ///第三方支付交易号
       /// </summary>
       [Display(Name ="第三方支付交易号")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string TransactionNo { get; set; }

       /// <summary>
       ///单价
       /// </summary>
       [Display(Name ="单价")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Required(AllowEmptyStrings=false)]
       public decimal UnitPrice { get; set; }

       /// <summary>
       ///用户id
       /// </summary>
       [Display(Name ="用户id")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long UserId { get; set; }

       /// <summary>
       ///订单实付金额
       /// </summary>
       [Display(Name ="订单实付金额")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Required(AllowEmptyStrings=false)]
       public decimal OrderTotal { get; set; }

       /// <summary>
       ///数量
       /// </summary>
       [Display(Name ="数量")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Quantity { get; set; }

       /// <summary>
       ///商品名称
       /// </summary>
       [Display(Name ="商品名称")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string ProductName { get; set; }

       /// <summary>
       ///商品ID
       /// </summary>
       [Display(Name ="商品ID")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long ProductId { get; set; }

       /// <summary>
       ///修改时间
       /// </summary>
       [Display(Name ="修改时间")]
       [Column(TypeName="datetime")]
       [Required(AllowEmptyStrings=false)]
       public DateTime ModifyDate { get; set; }

       /// <summary>
       ///是否有效
       /// </summary>
       [Display(Name ="是否有效")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Enable { get; set; }

       /// <summary>
       ///排序
       /// </summary>
       [Display(Name ="排序")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long OrderNo { get; set; }

       /// <summary>
       ///支付时间
       /// </summary>
       [Display(Name ="支付时间")]
       [Column(TypeName="datetime")]
       public DateTime? PaymentTime { get; set; }

       /// <summary>
       ///主键
       /// </summary>
       [Key]
       [Display(Name ="主键")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long MallOrderId { get; set; }

       /// <summary>
       ///修改人
       /// </summary>
       [Display(Name ="修改人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Modifier { get; set; }

       /// <summary>
       ///分类(1.商户A 2.商户B 3.商户C)
       /// </summary>
       [Display(Name ="分类(1.商户A 2.商户B 3.商户C)")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Category { get; set; }

       /// <summary>
       ///订单来源(1 安卓* 2 苹果)
       /// </summary>
       [Display(Name ="订单来源(1 安卓* 2 苹果)")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Source { get; set; }

       /// <summary>
       ///支付渠道(1 微信 * 2 支付宝)
       /// </summary>
       [Display(Name ="支付渠道(1 微信 * 2 支付宝)")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int PaymentType { get; set; }

       /// <summary>
       ///状态(0.未支付 1.已取消 2.已付款)
       /// </summary>
       [Display(Name ="状态(0.未支付 1.已取消 2.已付款)")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Status { get; set; }

       
    }
}