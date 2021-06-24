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
    [Entity(TableCnName = "赞助主题",TableName = "Bible_Sponsor_Topic")]
    public class Bible_Sponsor_Topic:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="SponsorTopicId")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long SponsorTopicId { get; set; }

       /// <summary>
       ///简介
       /// </summary>
       [Display(Name ="简介")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       [Editable(true)]
       public string Title { get; set; }

       /// <summary>
       ///项目详情
       /// </summary>
       [Display(Name ="项目详情")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string Content { get; set; }

       /// <summary>
       ///是否启用
       /// </summary>
       [Display(Name ="是否启用")]
       [Column(TypeName="sbyte")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public sbyte Enable { get; set; }

       /// <summary>
       ///发起人
       /// </summary>
       [Display(Name ="发起人")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Creator { get; set; }

       /// <summary>
       ///时间
       /// </summary>
       [Display(Name ="时间")]
       [Column(TypeName="datetime")]
       [Editable(true)]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="Modifier")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Modifier { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="ModifyDate")]
       [Column(TypeName="datetime")]
       public DateTime? ModifyDate { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="DetailUrl")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       public string DetailUrl { get; set; }

       /// <summary>
       ///开始时间
       /// </summary>
       [Display(Name ="开始时间")]
       [Column(TypeName="datetime")]
       public DateTime? StartDate { get; set; }

       /// <summary>
       ///截止时间
       /// </summary>
       [Display(Name ="截止时间")]
       [Column(TypeName="datetime")]
       public DateTime? EndDate { get; set; }

       
    }
}