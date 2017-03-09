using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115の顔認証情報を保持するクラス
    /// </summary>
    public class SC9L20115FaceChipData
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        [Column("CD_KAOTUTI")]
        public decimal CdKaotuti { get; set; }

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
        /// 状態区分
        /// </summary>
        [Column("KB_ZYOUTAI")]
        public string KbZyoutai { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CdCstmr { get; set; }

        /// <summary>
        /// 氏名カナ姓
        /// </summary>
        [Column("KN_SISEI")]
        public string KnSisei { get; set; }

        /// <summary>
        /// 氏名カナ名
        /// </summary>
        [Column("KN_SIMEI")]
        public string KnSimei { get; set; }

        /// <summary>
        /// 使用者カナ姓
        /// </summary>
        [Column("KN_SSISEI")]
        public string KnSSisei { get; set; }

        /// <summary>
        /// 使用者カナ名
        /// </summary>
        [Column("KN_SSIMEI")]
        public string KnSSimei { get; set; }

        /// <summary>
        /// 続柄区分
        /// </summary>
        [Column("KB_ZOKUGARA")]
        public string KbZokugara { get; set; }

        /// <summary>
        /// グループID
        /// </summary>
        [Column("CD_GROUP")]
        public string GroupCd { get; set; }

        /// <summary>
        /// 顔検知カメラ名称
        /// </summary>
        [Column("MJ_KCAMERANM")]
        public string MjKcameranm { get; set; }
    }
}
