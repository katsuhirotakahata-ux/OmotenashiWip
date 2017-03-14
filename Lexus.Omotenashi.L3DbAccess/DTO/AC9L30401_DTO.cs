using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 車両情報DTO
    /// </summary>
    public class AC9L30401_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal cdRtt { get; set; }

        /// <summary>
        /// 回送指示区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string kbKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車場エリアコード
        /// </summary>
        [Column("CD_ORGPAREA")]
        public string cdOrgParking { get; set; }

        /// <summary>
        /// 回送先駐車場エリアコード
        /// </summary>
        [Column("CD_DSTPAREA")]
        public string cdDstParking { get; set; }

        /// <summary>
        /// 応対社員コード
        /// </summary>
        [Column("CD_KASYAIN")]
        public string cdKaisoSyain { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string cdUmokuteki { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column("CD_STTSWORK")]
        public string cdSttswork { get; set; }

        /// <summary>
        /// 駐車場区分
        /// </summary>
        [Column("KB_PAREA")]
        public string kbParea { get; set; }

        /// <summary>
        /// 移動先の駐車場区分
        /// </summary>
        [Column("NEXT_KB_PAREA")]
        public string nextKbParea { get; set; }

        /// <summary>
        /// 洗車場最終入場日時
        /// </summary>
        [Column("DT_LASTWASH")]
        public DateTime dtLastwash { get; set; }

        /// <summary>
        /// サービス作業終了日時
        /// </summary>
        [Column("DT_SERVCEND")]
        public DateTime dtServcend { get; set; }

        /// <summary>
        /// SMB連携区分
        /// </summary>
        [Column("KB_SMBLINK")]
        public string kbSmbLink { get; set; }
    }
}
