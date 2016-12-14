using System.Runtime.Serialization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    #region 駐車不可台数設定情報の取得
    /// <summary>
    /// 駐車不可台数設定モデル
    /// </summary>
    public class SC9L30403Model
    {
        /// <summary>
        /// 結果コード
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 駐車不可台数情報配列
        /// </summary>
        public L30403_PareaDisable[] PareaDisable { get; set; }
    }

    /// <summary>
    /// 駐車不可台数情報モデル
    /// </summary>
    public class L30403_PareaDisable
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdParea { get; set; }

        /// <summary>
        /// 駐車場名称
        /// </summary>
        [Column("MJ_PANAME")]
        public string MjPaname { get; set; }

        /// <summary>
        /// 最大駐車可能台数
        /// </summary>
        [Column("NU_CAPACITY")]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 最大不可台数
        /// </summary>
        [Column("NU_DISABLE")]
        public int NuDisable { get; set; }
    }
    #endregion

    #region 駐車不可台数の更新
    /// <summary>
    /// 駐車不可台数更新時のパラメータ
    /// </summary>
    [DataContract]
    public class L30403_PareaM
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [DataMember()]
        public string PareaCd { get; set; }

        /// <summary>
        /// 駐車不可台数
        /// </summary>
        [DataMember()]
        public int DisableNu { get; set; }
    }
    #endregion
}
