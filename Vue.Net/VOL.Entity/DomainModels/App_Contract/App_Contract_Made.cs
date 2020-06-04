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
    [Entity(TableCnName = "签订合同管理",TableName = "App_Contract_Made")]
    public class App_Contract_Made:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="Id")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int Id { get; set; }

       /// <summary>
       ///签订合同编号
       /// </summary>
       [Display(Name ="签订合同编号")]
       [MaxLength(20)]
       [Column(TypeName="nvarchar(20)")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public string MadeNo { get; set; }

       /// <summary>
       ///合同名称
       /// </summary>
       [Display(Name ="合同名称")]
       [MaxLength(200)]
       [Column(TypeName="nvarchar(200)")]
       [Editable(true)]
       public string Name { get; set; }

       /// <summary>
       ///合同类别
       /// </summary>
       [Display(Name ="合同类别")]
       [Column(TypeName="int")]
       [Editable(true)]
       public int? Type { get; set; }

       /// <summary>
       ///甲方
       /// </summary>
       [Display(Name ="甲方")]
       [MaxLength(30)]
       [Column(TypeName="nvarchar(30)")]
       [Editable(true)]
       public string Creator { get; set; }

       /// <summary>
       ///乙方
       /// </summary>
       [Display(Name ="乙方")]
       [MaxLength(20)]
       [Column(TypeName="nvarchar(20)")]
       [Editable(true)]
       public string Auditor { get; set; }

       /// <summary>
       ///金额
       /// </summary>
       [Display(Name ="金额")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       [Required(AllowEmptyStrings=false)]
       public decimal Money { get; set; }

       /// <summary>
       ///签订状态
       /// </summary>
       [Display(Name ="签订状态")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int AuditStatus { get; set; }

       /// <summary>
       ///甲方签订(签名图片)
       /// </summary>
       [Display(Name ="甲方签订(签名图片)")]
       [MaxLength(200)]
       [Column(TypeName="nvarchar(200)")]
       public string CreatorDetailUrl { get; set; }

       /// <summary>
       ///乙方签订(签名图片)
       /// </summary>
       [Display(Name ="乙方签订(签名图片)")]
       [MaxLength(200)]
       [Column(TypeName="nvarchar(200)")]
       public string AuditorDetailUrl { get; set; }

       /// <summary>
       ///付款人
       /// </summary>
       [Display(Name ="付款人")]
       [MaxLength(30)]
       [Column(TypeName="nvarchar(30)")]
       [Required(AllowEmptyStrings=false)]
       public string Payer { get; set; }

       /// <summary>
       ///是否有效
       /// </summary>
       [Display(Name ="是否有效")]
       [Column(TypeName="sbyte")]
       public sbyte? Enable { get; set; }

       /// <summary>
       ///签订人ID
       /// </summary>
       [Display(Name ="签订人ID")]
       [Column(TypeName="int")]
       public int? AuditId { get; set; }

       /// <summary>
       ///签订时间
       /// </summary>
       [Display(Name ="签订时间")]
       [Column(TypeName="datetime")]
       public DateTime? AuditDate { get; set; }

       /// <summary>
       ///最后修改人ID
       /// </summary>
       [Display(Name ="最后修改人ID")]
       [Column(TypeName="int")]
       public int? ModifyID { get; set; }

       /// <summary>
       ///最新后修改时间
       /// </summary>
       [Display(Name ="最新后修改时间")]
       [Column(TypeName="datetime")]
       public DateTime? ModifyDate { get; set; }

       /// <summary>
       ///付款人ID
       /// </summary>
       [Display(Name ="付款人ID")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int PayerId { get; set; }

       /// <summary>
       ///最后修改人
       /// </summary>
       [Display(Name ="最后修改人")]
       [MaxLength(30)]
       [Column(TypeName="nvarchar(30)")]
       public string Modifier { get; set; }

       /// <summary>
       ///甲方ID
       /// </summary>
       [Display(Name ="甲方ID")]
       [Column(TypeName="int")]
       public int? CreateID { get; set; }

       /// <summary>
       ///起草时间
       /// </summary>
       [Display(Name ="起草时间")]
       [Column(TypeName="datetime")]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///合同内容
       /// </summary>
       [Display(Name ="合同内容")]
       [Column(TypeName="nvarchar(max)")]
       public string Content { get; set; }

       
    }
}