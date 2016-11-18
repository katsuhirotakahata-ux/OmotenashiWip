using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 
    /// </summary>
    public class CustomerDetailsWorkStatusDTO
    {
        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string mjNyusyukko { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyaName { get; set; }

        /// <summary>
        /// 代車登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string kjDaisyaRikuun { get; set; }
        
        /// <summary>
        /// 代車登録ＮＯ車種区分
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string kbDaisyaSyasyu { get; set; }
        
        /// <summary>
        /// 代車登録ＮＯ業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string cdDaisyaGyotai { get; set; }
        
        /// <summary>
        /// 代車登録ＮＯ整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string noDaisyaNo { get; set; }

        /// <summary>
        /// 応対SC名称
        /// </summary>
        [Column("CD_OUTAISC")]
        public string mjOutaiSc { get; set; }

        /// <summary>
        /// 引渡日
        /// </summary>
        [Column("DD_MODORI")]
        public string ddModori { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [Column("TM_MODORI")]
        public string tmModori { get; set; }
    }
}
