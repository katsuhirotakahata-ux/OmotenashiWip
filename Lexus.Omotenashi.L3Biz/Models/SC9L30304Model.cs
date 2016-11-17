using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 呈茶実績登録画面モデル
    /// </summary>
    public class SC9L30304Model
    {
        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        ///  顧客情報の集合
        /// </summary>
        public L30304_Visitor[] VisitorData { get; set; }

        /// <summary>
        /// 呈茶マスタリスト
        /// </summary>
        public L30304_Drink[] DrinkData { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30304Model()
        {
            VisitorData = null;
            DrinkData = null;
        }
    }

    /// <summary>
    /// 顧客情報
    /// </summary>
    public class L30304_Visitor
    {
        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string mjSkaoimg { get; set; }

        /// <summary>
        /// 続柄
        /// </summary>
        [Column("KB_ZOKUGARA")]
        public string kbZokugara { get; set; }

        /// <summary>
        /// ドリンクID
        /// </summary>
        [Column("CD_DRINK")]
        public string cdDrink { get; set; }

    }

    /// <summary>
    /// 呈茶マスタリスト
    /// </summary>
    public class L30304_Drink
    {
        /// <summary>
        /// ドリンクID
        /// </summary>
        [Column("CD_DRINK")]
        public string cdDrink { get; set; }

        /// <summary>
        /// ドリンク名称
        /// </summary>
        [Column("MJ_DNAME")]
        public string drinkName { get; set; }
    }

}
