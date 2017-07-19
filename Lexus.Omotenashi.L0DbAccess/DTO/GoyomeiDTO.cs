using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// ご用命リストDTO
    /// </summary>
    public class GoyomeiDTO
    {
        /// <summary>
        /// ご用命リストID
        /// </summary>
        [Column("CD_GYMELIST")]
        public decimal CdGymelist { get; set; }

        /// <summary>
        /// 来店受付ID
        /// </summary>
        [Column("CD_RTUKE")]
        public decimal CdRtuke { get; set; }

        /// <summary>
        /// ご用命コード
        /// </summary>
        [Column("CD_GOYOMEI")]
        public string CdGoyomei { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Column("MJ_VALUE")]
        public string MjValue { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// データ作成アプリID
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// ご用命区分
        /// </summary>
        [Column("KB_GOYOMEI")]
        public string KbGoyomei { get; set; }
    }
}
