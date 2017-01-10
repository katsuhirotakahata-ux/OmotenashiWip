using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Transaction
{
    public class KaisoHistoryT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：SEQ</summary>
        public const string NO_SEQ = "NO_SEQ";

        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：車両ID</summary>
        public const string CD_VCL = "CD_VCL";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：回送指示区分</summary>
        public const string KB_KSSIJI = "KB_KSSIJI";

        /// <summary>カラム名：回送元駐車エリアコード</summary>
        public const string CD_KSMOTOPA = "CD_KSMOTOPA";

        /// <summary>カラム名：回送先駐車エリアコード</summary>
        public const string CD_KSSAKIPA = "CD_KSSAKIPA";

        /// <summary>カラム名：回送指示日時</summary>
        public const string DT_KSSIJI = "DT_KSSIJI";

        /// <summary>カラム名：回送応対社員コード</summary>
        public const string CD_KSOSYAIN = "CD_KSOSYAIN";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public KaisoHistoryT_DTO(string funcId, string user)
            : base("TVWL308T", funcId, user)
        {
        }

        #region 列プロパティ定義
        [PrimaryKey]
        [Column(NO_SEQ)]
        public string NoSeq { get; set; }

        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        [Column(CD_VCL)]
        public decimal? CdVehicle { get; set; }

        [Column(CD_RTT)]
        public decimal? CdRtt { get; set; }

        [Column(KB_KSSIJI)]
        public string KbKaisoSiji { get; set; }

        [Column(CD_KSMOTOPA)]
        public string CdKaisoOrgParking { get; set; }

        [Column(CD_KSSAKIPA)]
        public string CdKaisoDstParking { get; set; }

        [Column(DT_KSSIJI)]
        public DateTime? DtKaisoSiji { get; set; }

        [Column(CD_KSOSYAIN)]
        public string CdKaisoSyain { get; set; }

        #endregion 列プロパティ定義
    }
}
