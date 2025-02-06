using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class SC9L00254DTO
    {
        /// <summary>
        /// 移動時間
        /// </summary>
        [Column("DT_MOVE")]
        public DateTime DtMove { get; set; }

        /// <summary>
        /// フロア名
        /// </summary>
        [Column("MJ_TFLOORP")]
        public string MjTfloorp { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTaname { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableNo { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbRchip { get; set; }

    }
}
