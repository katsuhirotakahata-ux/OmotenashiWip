using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// ToDoリストDTO
    /// </summary>
    public class TodoDTO
    {
        /// <summary>
        /// ToDoリストID
        /// </summary>
        [Column("CD_TODOID")]
        public decimal CdTodoid { get; set; }

        /// <summary>
        /// 工程コード
        /// </summary>
        [Column("CD_KOTEI")]
        public string CdKotei { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("CD_RNBAN")]
        public string CdRnban { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Column("MJ_NAIYO")]
        public string MjNaiyo { get; set; }

        /// <summary>
        /// 通知
        /// </summary>
        [Column("MJ_TUTI")]
        public string MjTuti { get; set; }

        /// <summary>
        /// 担当者コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }
    }
}
