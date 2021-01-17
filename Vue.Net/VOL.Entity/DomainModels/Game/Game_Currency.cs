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
    [Entity(TableCnName = "个人农币",TableName = "Game_Currency",DetailTable =  new Type[] { typeof(Game_Currency_Record)})]
    public class Game_Currency:BaseEntity
    {
        /// <summary>
       ///
       /// </summary>
       [Key]
       [Display(Name ="CurrencyId")]
       [Column(TypeName="int")]
       [Required(AllowEmptyStrings=false)]
       public int CurrencyId { get; set; }

       /// <summary>
       ///用户名
       /// </summary>
       [Display(Name ="用户名")]
       [Column(TypeName="int")]
       [Editable(true)]
       public int? UserId { get; set; }

       /// <summary>
       ///农币金额
       /// </summary>
       [Display(Name ="农币金额")]
       [DisplayFormat(DataFormatString="10,2")]
       [Column(TypeName="decimal")]
       public decimal? Wallet { get; set; }

       [Display(Name ="")]
       [ForeignKey("CurrencyId")]
       public List<Game_Currency_Record> Game_Currency_Record { get; set; }

    }
}