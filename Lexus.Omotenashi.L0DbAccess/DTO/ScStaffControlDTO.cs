using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    #region 応対スタッフ情報
    public class OUTAI_STAFF_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("NO_SEQ")]
        public int NoSeq { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名役職
        /// </summary>
        [Column("MJ_SYAINYAKU")]
        public string KjSyainMeiYaku { get; set; }
    }
    #endregion

    #region スタッフ行動
    public class STAFF_SCHEDULE_DTO
    {
        /// <summary>
        /// 件数
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 戻り区分
        /// </summary>
        [Column("KB_SCMODORI")]
        public string KbScModori { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        [Column("DT_SCMODORI")]
        public DateTime? DtScModori { get; set; }
    }
    #endregion

    
    /// <summary>
    /// スタッフスケジュールテーブル
    /// </summary>
    public class STAFF_SCHEDULE2T_DTO : CommonDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";
        
        /// <summary>カラム名：社員コード</summary>
        public const string CD_SYAIN = "CD_SYAIN";

        /// <summary>カラム名：行動区分</summary>
        public const string KB_ACTION = "KB_ACTION";

        /// <summary>カラム名：戻り区分</summary>
        public const string KB_SCMODORI = "KB_SCMODORI";

        /// <summary>カラム名：戻り時間</summary>
        public const string DT_SCMODORI = "DT_SCMODORI";

                /// <summary>カラム名：会社コード</summary>
        public const string CD_HANBAITEN = "CD_HANBAITEN";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public STAFF_SCHEDULE2T_DTO(string funcId, string user)
            : base("TVWL317T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 取得件数
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [CommonPrimaryKey]
        [Column(CD_KAISYA)]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [CommonPrimaryKey]
        [Column(CD_TENPO)]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [CommonPrimaryKey]
        [Column(CD_SYAIN)]
        public string cdSyain { get; set; }

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column(KB_ACTION)]
        public string kbAction { get; set; }

        /// <summary>
        /// 戻り区分
        /// </summary>
        [Column(KB_SCMODORI)]
        public string kbScModori { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        [Column(DT_SCMODORI)]
        public DateTime? dtScModori { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [Column(CD_HANBAITEN)]
        public string hanbaitenCd { get; set; }
        #endregion
    }

}
