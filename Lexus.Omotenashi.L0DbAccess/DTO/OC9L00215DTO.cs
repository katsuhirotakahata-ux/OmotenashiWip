using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// テーブル情報
    /// </summary>
    public class OC9L00215TableInfoDTO
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string kbTArea { get; set; }

        /// <summary>
        /// 店内エリア名称
        /// </summary>
        [Column("MJ_TANAME")]
        public string mjTAreaName { get; set; }

        /// <summary>
        /// テーブルNo区分
        /// </summary>
        [Column("CD_TABLENO")]
        public string cdTableNo { get; set; }
    }

    /// <summary>
    /// 来店者メモ情報
    /// </summary>
    public class OC9L00215VisitorInfoDTO
    {

        /// <summary>
        /// 対象レコード件数
        /// </summary>
        public int cnt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal cstmrId { get; set; }

        /// <summary>
        /// 前回呈茶名称
        /// </summary>
        [Column("MJ_DNAME")]
        public string mjDrink { get; set; }

        /// <summary>
        /// 前回呈茶実績
        /// </summary>
        [Column("DT_TJISSEKI")]
        public DateTime? dtTJisseki { get; set; }

        /// <summary>
        /// 来店者メモ
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string mjRtMemo { get; set; }

    }

    /// <summary>
    /// チップ情報
    /// </summary>
    public class OC9L00215ChipInfoDTO
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        [Column("CD_KAOTUTI")]
        public decimal KaotutiId { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// テーブルNo区分
        /// </summary>
        [Column("CD_TABLENO")]
        public string cdTableNo { get; set; }

    }

}

