using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// スタッフスケジュールテーブル
    /// </summary>
    public class ScOutaiT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：シーケンス</summary>
        public const string NO_SEQ = "NO_SEQ";

        /// <summary>カラム名：社員コード</summary>
        public const string CD_SYAIN = "CD_SYAIN";

        /// <summary>カラム名：社員名役職</summary>
        public const string MJ_SYAINYAKU = "MJ_SYAINYAKU";

        /// <summary>カラム名：販売店コード</summary>
        public const string CD_HANBAITEN = "CD_HANBAITEN";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ScOutaiT_DTO(string funcId, string user)
            : base("TVWL318T", funcId, user)
        {
        }

        #region 列プロパティ定義

        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_TENPO)]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [PrimaryKey]
        [Column(CD_RTT)]
        public decimal rttId { get; set; }

        /// <summary>
        /// シーケンス番号
        /// </summary>
        [PrimaryKey]
        [Column(NO_SEQ)]
        public int noSeq { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column(CD_SYAIN)]
        public string cdSyain { get; set; }

        /// <summary>
        /// 社員名役職
        /// </summary>
        [Column(MJ_SYAINYAKU)]
        public string mjSyainYaku { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [Column(CD_HANBAITEN)]
        public string cdHanbaiten { get; set; }
        #endregion
    }
}
