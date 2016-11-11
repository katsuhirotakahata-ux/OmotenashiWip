using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// プリンタキューテーブル
    /// </summary>
    public class PrinterQueueT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：プリンタSEQ_NO</summary>
        public const string NO_PRSEQ = "NO_PRSEQ";

        /// <summary>カラム名：依頼元IP</summary>
        public const string MJ_CLIENTIP = "MJ_CLIENTIP";

        /// <summary>カラム名：依頼先プリンターID</summary>
        public const string CD_PRINTER = "CD_PRINTER";

        /// <summary>カラム名：依頼受信日時</summary>
        public const string DT_RECEIVE = "DT_RECEIVE";

        /// <summary>カラム名：書込内容(XMLの内容)</summary>
        public const string MJ_XML = "MJ_XML";

        /// <summary>カラム名：印刷完了日時</summary>
        public const string DT_PRINT = "DT_PRINT";

        /// <summary>カラム名：印刷完了区分</summary>
        public const string KB_PRINT = "KB_PRINT";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PrinterQueueT_DTO(string funcId, string user)
            : base("TVWL309T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// プリンタSEQ_NO
        /// </summary>
        [Column(NO_PRSEQ)]
        public int NoPrinterSeq { get; set; }

        /// <summary>
        /// 依頼元IP
        /// </summary>
        [Column(MJ_CLIENTIP)]
        public string MjIpReceive { get; set; }

        /// <summary>
        /// 依頼先プリンターID
        /// </summary>
        [Column(CD_PRINTER)]
        public string CdPrinterDest { get; set; }

        /// <summary>
        /// 依頼受信日時
        /// </summary>
        [Column(DT_RECEIVE)]
        public DateTime DtReceive { get; set; }

        /// <summary>
        /// 書込内容(XMLの内容)
        /// </summary>
        [Column(MJ_XML)]
        public string MjXml { get; set; }

        /// <summary>
        /// 印刷完了日時
        /// </summary>
        [Column(DT_PRINT)]
        public DateTime? DtPrint { get; set; }

        /// <summary>
        /// 印刷完了区分
        /// </summary>
        [Column(KB_PRINT)]
        public string KbPrint { get; set; }
        #endregion
    }
}
