namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 顧客コード取得結果モデル（顧客コード＋客区分）
    /// </summary>
    public class OkyakuCdInfo
    {
        /// <summary>客区分：ai客</summary>
        public const string KBN_AI = "I";

        /// <summary>客区分：J客</summary>
        public const string KBN_J = "J";

        /// <summary>顧客コード（基幹顧客ID）</summary>
        public string CdOkyaku { get; set; }

        /// <summary>客区分（"I"=ai客、"J"=J客）</summary>
        public string KbnKyaku { get; set; }
    }
}
