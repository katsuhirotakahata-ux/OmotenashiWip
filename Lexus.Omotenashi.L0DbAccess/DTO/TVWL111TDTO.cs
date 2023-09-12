using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 施設予約DTO
    /// </summary>
    public class TVWL111TDTO
    {
        /// <summary>
        /// 施設コード
        /// </summary>
        [Column("CD_SISETU")]
        public decimal CdSisetu { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("NO_SEQ")]
        public decimal NoSeq { get; set; }

        /// <summary>
        /// 利用開始日
        /// </summary>
        [Column("DD_KAISI")]
        public string DdKaisi { get; set; }

        /// <summary>
        /// 利用開始時刻
        /// </summary>
        [Column("DT_KAISI")]
        public string DtKaisi { get; set; }

        /// <summary>
        /// 利用終了日
        /// </summary>
        [Column("DD_SYURYO")]
        public string DdSyuryo { get; set; }

        /// <summary>
        /// 利用終了時刻
        /// </summary>
        [Column("DT_SYURYO")]
        public string DtSyuryo { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// 作成ユーザＩＤ
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// 更新ユーザＩＤ
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// 作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// 更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

        /// <summary>
        /// 複製元予約ID
        /// </summary>
        [Column("CD_ORIGYOYAKU")]
        public decimal CdOrigyoyaku { get; set; }

        /// <summary>
        /// 複製フラグ
        /// </summary>
        [Column("KB_COPY")]
        public string KbCopy { get; set; }
    }
}
