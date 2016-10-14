using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 車両ステータステーブル
    /// </summary>
    public class TVWL306T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：駐車エリアCD</summary>
        public const string CD_PARKING_AREA = "CD_PAREA";

        /// <summary>カラム名：作業ステータスID</summary>
        public const string CD_STTS_WORK = "CD_STTSWORK";

        /// <summary>カラム名：回送ステータス区分</summary>
        public const string KB_STTS_KAISO = "KB_KAISOST";

        /// <summary>カラム名：車両在店区分</summary>
        public const string KB_VHC_ZAITEN = "KB_VCZAITEN";

        /// <summary>カラム名：納車時駐車エリアCD</summary>
        public const string CD_PA_NOUSYA = "CD_PANOUSYA";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306T_DTO(string funcId, string user)
            : base("TVWL306T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [PrimaryKey]
        [Column(CD_RTT)]
        public int CdRtt { get; set; }

        /// <summary>
        /// 駐車エリアCD
        /// </summary>
        [Column(CD_PARKING_AREA)]
        public string CdParkingArea { get; set; }

        /// <summary>
        /// 作業ステータスID
        /// </summary>
        [Column(CD_STTS_WORK)]
        public string CdSttsWork { get; set; }

        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        [Column(KB_STTS_KAISO)]
        public string KbSttsKaiso { get; set; }

        /// <summary>
        /// 車両在店区分
        /// </summary>
        [Column(KB_VHC_ZAITEN)]
        public string KbZaiten { get; set; }

        /// <summary>
        /// 納車時駐車エリアCD
        /// </summary>
        [Column(CD_PA_NOUSYA)]
        public string CdPaNousya { get; set; }
        #endregion
    }
}
