using System.Runtime.Serialization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    #region 車両検索結果一覧情報の取得
    /// <summary>
    /// 車両検索結果一覧モデル
    /// </summary>
    public class SC9L30405Model
    {
        /// <summary>
        /// 車両検索結果情報配列
        /// </summary>
        public L30405_ViechleSerach[] VichleSearch { get; set; }
    }

    /// <summary>
    /// 車両検索結果情報モデル
    /// </summary>
    public class L30405_ViechleSerach
    {

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 駐車場エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdPArea { get; set; }
    }
    #endregion
}
