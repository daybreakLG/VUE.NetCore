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
    [Entity(TableCnName = "资源内容", TableName = "Bible_Resource")]
    public class Bible_Resource : BaseEntity
    {
        /// <summary>
        ///
        /// </summary>
        [Key]
        [Display(Name = "ResourceId")]
        [Column(TypeName = "bigint")]
        [Required(AllowEmptyStrings = false)]
        public long ResourceId { get; set; }

        /// <summary>
        ///所属视频
        /// </summary>
        [Display(Name = "所属视频")]
        [Column(TypeName = "bigint")]
        [Required(AllowEmptyStrings = false)]
        public long RelationId { get; set; }

        /// <summary>
        ///类型
        /// </summary>
        [Display(Name = "类型")]
        [Column(TypeName = "sbyte")]
        [Required(AllowEmptyStrings = false)]
        public sbyte ResourseType { get; set; }

        /// <summary>
        ///内容
        /// </summary>
        [Display(Name = "内容")]
        [MaxLength(255)]
        [Column(TypeName = "nvarchar(255)")]
        public string Content { get; set; }

        /// <summary>
        ///手机号码
        /// </summary>
        [Display(Name = "手机号码")]
        [MaxLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string Tel { get; set; }

        /// <summary>
        ///是否显示
        /// </summary>
        [Display(Name = "是否显示")]
        [Column(TypeName = "sbyte")]
        public sbyte? Enable { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Column(TypeName = "datetime")]
        public DateTime? CreateDate { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        [Display(Name = "创建人")]
        [MaxLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Creator { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        [Display(Name = "创建人")]
        [Column(TypeName = "int")]
        [Required(AllowEmptyStrings = false)]
        public int CreateID { get; set; }

        /// <summary>
        ///
        /// </summary>
        [Display(Name = "OrderNo")]
        [Column(TypeName = "int")]
        public int? OrderNo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [Display(Name = "ModifyDate")]
        [Column(TypeName = "datetime")]
        public DateTime? ModifyDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [Display(Name = "ModifyID")]
        [Column(TypeName = "int")]
        public int? ModifyID { get; set; }

        /// <summary>
        ///
        /// </summary>
        [Display(Name = "Modifier")]
        [MaxLength(255)]
        [Column(TypeName = "nvarchar(255)")]
        public string Modifier { get; set; }
        
        
        [NotMapped]
        public string Title { get; set; }
    }
}