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
    [Entity(TableCnName = "文章管理",TableName = "Bible_Topic")]
    public class Bible_Topic:BaseEntity
    {
        /// <summary>
       ///标题
       /// </summary>
       [Display(Name ="标题")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       [Editable(true)]
       public string Title { get; set; }

       /// <summary>
       ///内容
       /// </summary>
       [Display(Name ="内容")]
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
       ///所属类别
       /// </summary>
       [Display(Name ="所属类别")]
       [Column(TypeName="bigint")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public long ClassificationId { get; set; }

       /// <summary>
       ///排序
       /// </summary>
       [Display(Name ="排序")]
       [Column(TypeName="int")]
       [Editable(true)]
       public int? OrderNo { get; set; }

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
       [Key]
       [Display(Name ="TopicId")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long TopicId { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="CreateDate")]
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
       ///封面地址
       /// </summary>
       [Display(Name ="封面地址")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string Url { get; set; }

       /// <summary>
       ///文章地址
       /// </summary>
       [Display(Name ="文章地址")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       [Editable(true)]
       public string DetailUrl { get; set; }

       /// <summary>
       ///视频地址
       /// </summary>
       [Display(Name ="视频地址")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string VideoUrl { get; set; }

       /// <summary>
       ///音频地址
       /// </summary>
       [Display(Name ="音频地址")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string AudioUrl { get; set; }

       
    }
}