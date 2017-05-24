using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顔認証情報を保持するクラス
    /// </summary>
    public class FaceChipData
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
        /// 顔画像(SS)パス
        /// </summary>
        [Column("MJ_SSKAOIMG")]
        public string MjSSkaoimg { get; set; }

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
        /// グループID
        /// </summary>
        [Column("CD_GROUP")]
        public string GroupCd { get; set; }
        
        /// <summary>
        /// 顔検知カメラコード
        /// </summary>
        [Column("CD_KCAMERA")]
        public string CdKcamera { get; set; }

        /// <summary>
        /// 顔検知カメラ名称
        /// </summary>
        [Column("MJ_KCAMERANM")]
        public string MjKcameranm { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 続柄区分
        /// </summary>
        [Column("KB_ZOKUGARA")]
        public string KbZokugara { get; set; }

        /// <summary>
        /// 呈茶不要区分
        /// </summary>
        [Column("KB_THUYO")]
        public string KbThuyo { get; set; }

        /// <summary>
        /// アイコンフラグ
        /// </summary>
        [Column("FG_ICON")]
        public string FgIcon { get; set; }

        /// <summary>
        /// グルーピングフラグ
        /// </summary>
        [Column("FG_GROUPING")]
        public string FgGrouping { get; set; }
    }
}
