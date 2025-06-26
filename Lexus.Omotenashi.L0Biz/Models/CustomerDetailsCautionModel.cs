using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の留意事項を扱うクラス
    /// </summary>
    public class CustomerDetailsCautionModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsCautionModel()
        {
        }

        /// <summary>
        /// 留意事項DTOで初期化
        /// </summary>
        /// <param name="dto">留意事項DTO</param>
        /// <param name="ryuui">カンマで分割された留意事項</param>
        public CustomerDetailsCautionModel(CautionDTO dto, string ryuui)
        {
            CdKaisya = dto.CdKaisya;
            CdTenpo = dto.CdTenpo;
            CdVcl = dto.CdVcl;
            CdCstmr = dto.CdCstmr;
            CdKotei = dto.CdKotei;
            MjRyuui = UnescapeCanma(ryuui);
            NoPriority = dto.NoPriority;
        }

        /// <summary>
        /// カンマをエスケープします。
        /// </summary>
        /// <param name="s">対象文字列</param>
        /// <returns>エスケープされた文字列</returns>
        private static string EscapeCanma(string s)
        {
            return s.Replace(",", "&H44;");
        }

        /// <summary>
        /// カンマのエスケープを解除します。
        /// </summary>
        /// <param name="s">エスケープされた文字列</param>
        /// <returns>元の文字列</returns>
        private static string UnescapeCanma(string s)
        {
            return s.Replace("&H44;", ",");
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "tenpoCd")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [JsonProperty(PropertyName = "vclCd")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "cstmrCd")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 工程コード
        /// (1:出迎え、2:店内、3:回送、4:引渡し、5:共通)
        /// </summary>
        [JsonProperty(PropertyName = "proc")]
        public string CdKotei { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [JsonProperty(PropertyName = "content")]
        public string MjRyuui { get; set; }

        /// <summary>
        /// 優先表示NO
        /// </summary>
        [JsonProperty(PropertyName = "noPriority")]
        public string NoPriority { get; set; }

        /// <summary>
        /// カンマがエスケープされた留意事項を取得します
        /// </summary>
        public string EscapeRyuui
        {
            get { return EscapeCanma(MjRyuui); }
        }
    }

    /// <summary>
    /// 留意事項の工程
    /// </summary>
    public class CustomerDetailsCautionProc
    {
        /// <summary>
        /// 出迎え
        /// </summary>
        public const string Welcome = "1";

        /// <summary>
        /// 店内
        /// </summary>
        public const string InStore = "2";

        /// <summary>
        /// 回送
        /// </summary>
        public const string Forwarding = "3";

        /// <summary>
        /// 引渡し
        /// </summary>
        public const string Delivery = "4";

        /// <summary>
        /// 共通
        /// </summary>
        public const string Common = "5";

        /// <summary>
        /// 全ての工程
        /// </summary>
        static private List<string> _all;

        /// <summary>
        /// 全ての工程を取得
        /// </summary>
        static public List<string> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<string>();
                    _all.Add(Welcome);
                    _all.Add(InStore);
                    _all.Add(Forwarding);
                    _all.Add(Delivery);
                    _all.Add(Common);
                }
                return _all;
            }
        }
    }
}
