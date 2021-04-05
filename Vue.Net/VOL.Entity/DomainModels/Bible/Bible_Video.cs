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
    [Entity(TableCnName = "视频管理",TableName = "Bible_Video")]
    public class Bible_Video:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="VideoId")]
       [Column(TypeName="bigint")]
       [Required(AllowEmptyStrings=false)]
       public long VideoId { get; set; }

       /// <summary>
       ///标题
       /// </summary>
       [Display(Name ="标题")]
       [MaxLength(255)]
       [Column(TypeName="nvarchar(255)")]
       [Editable(true)]
       public string Title { get; set; }

       /// <summary>
       ///视频文件
       /// </summary>
       [Display(Name ="视频文件")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string VideoUrl { get; set; }

       /// <summary>
       ///音频文件
       /// </summary>
       [Display(Name ="音频文件")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string AudioUrl { get; set; }

       /// <summary>
       ///作业一
       /// </summary>
       [Display(Name ="作业一")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string taskone { get; set; }

       /// <summary>
       ///作业二
       /// </summary>
       [Display(Name ="作业二")]
       [Column(TypeName="nvarchar(max)")]
       [Editable(true)]
       public string tasktwo { get; set; }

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
       [Display(Name ="CreateDate")]
       [Column(TypeName="datetime")]
       public DateTime? CreateDate { get; set; }

       /// <summary>
       ///
       /// </summary>
       [Display(Name ="Creator")]
       [MaxLength(50)]
       [Column(TypeName="nvarchar(50)")]
       public string Creator { get; set; }

       /// <summary>
       ///是否启用
       /// </summary>
       [Display(Name ="是否启用")]
       [Column(TypeName="sbyte")]
       [Editable(true)]
       public sbyte? Enable { get; set; }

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
       [Display(Name ="ClassificationId")]
       [Column(TypeName="bigint")]
       [Editable(true)]
       [Required(AllowEmptyStrings=false)]
       public long ClassificationId { get; set; }

       
    }
}