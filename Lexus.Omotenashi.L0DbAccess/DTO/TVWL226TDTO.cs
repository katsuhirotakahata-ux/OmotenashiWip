using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary> 
    /// 来店通知DTO
    /// </summary> 
    public class TVWL226TDTO
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        [Column("CD_KAOTUTI")]
        public decimal CdKaotuti { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 顔通知日時
        /// </summary>
        [Column("DT_KAOTUTI")]
        public DateTime DtKaotuti { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [Column("CD_KAOTOROKU")]
        public decimal CdKaotoroku { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string MjLkaoimg { get; set; }

        /// <summary>
        /// 状態区分
        /// </summary>
        [Column("KB_ZYOUTAI")]
        public string KbZyoutai { get; set; }

        /// <summary>
        /// 顔画像(SS)パス
        /// </summary>
        [Column("MJ_SSKAOIMG")]
        public string MjSskaoimg { get; set; }

        /// <summary>
        /// グループID
        /// </summary>
        [Column("CD_GROUP")]
        public decimal CdGroup { get; set; }
    }
}
