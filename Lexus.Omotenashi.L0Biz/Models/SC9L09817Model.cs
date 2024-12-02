using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09817_CSV出力ログ画面モデル
    /// </summary>
    public class SC9L09817Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// CSV最大出力期間
        /// </summary>
        public int CsvMaxOutputDate { get; set; }

        /// <summary>
        /// CSV出力ログリスト
        /// </summary>
        public List<SC9L09817CsvOutputLog> CsvOutputLogList { get; set; }

        /// <summary>
        /// 逆転メッセージ
        /// </summary>
        public string GyakutenMessage { get; set; }

        /// <summary>
        /// 最大出力期間メッセージ
        /// </summary>
        public string MaxDateOverMessage { get; set; }
    }

    /// <summary>
    /// CSV出力ログモデル
    /// </summary>
    public class SC9L09817CsvOutputLog
    {
        /// <summary>
        /// 出力日時
        /// </summary>
        public DateTime DtSyuturyoku { get; set; }

        /// <summary>
        /// 出力ユーザー
        /// </summary>
        public string CdSyuturyoku { get; set; }

        /// <summary>
        /// 分類
        /// </summary>
        public string KbBunrui { get; set; }

        /// <summary>
        /// 出力期間開始
        /// </summary>
        public DateTime DdSyuturyokuSt { get; set; }

        /// <summary>
        /// 出力期間終了
        /// </summary>
        public DateTime DdSyuturyokuEd { get; set; }
    }
}
