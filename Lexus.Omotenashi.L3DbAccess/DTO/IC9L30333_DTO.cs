using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO.IC9L30333
{
    /// <summary>
    /// 店内エリア情報を保持するデータクラス
    /// </summary>
    public class IC9L30333AreaInfoDataDTO
    {
        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string KbnTarea { get; set; }

        /// <summary>
        /// 店内エリア名称
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTAName { get; set; }

        /// <summary>
        /// 表示順序
        /// </summary>
        [Column("NU_DSPORDRA")]
        public decimal NoDispodr { get; set; }

        /// <summary>
        /// 容量
        /// </summary>
        [Column("CAPACITY_TABLE")]
        public string CapacityTable { get; set; }

        /// <summary>
        /// 空き数
        /// </summary>
        [Column("EMPTY_TABLE")]
        public string EmptyTable { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        [Column("KB_MANSEKI")]
        public string KbnManseki { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        [Column("FL_SELECT")]
        public string FlSelection { get; set; }

        /// <summary>
        /// 作業通知選択フラグ
        /// </summary>
        [Column("FL_WORKNOTI")]
        public string FlWorNotiection { get; set; }

        /// <summary>
        /// 店内移動通知選択フラグ
        /// </summary>
        [Column("FL_FLOORMOVE")]
        public string FlFlorMove { get; set; }

    }
}