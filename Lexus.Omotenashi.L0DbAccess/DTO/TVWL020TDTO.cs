using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 通知履歴DTO
    /// </summary>
    public class TVWL020TDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 通知ID
        /// </summary>
        [Column("CD_TUTI")]
        public string CdTuti { get; set; }

        /// <summary>
        /// 通知連番
        /// </summary>
        [Column("NO_TUTI")]
        public string NoTuti { get; set; }

        /// <summary>
        /// 送信年月日
        /// </summary>
        [Column("DD_TUTI")]
        public string DdTuti { get; set; }

        /// <summary>
        /// 送信時間
        /// </summary>
        [Column("TM_TUTI")]
        public string TmTuti { get; set; }

        /// <summary>
        /// 通知内容
        /// </summary>
        [Column("MJ_TUTI")]
        public string MjTuti { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }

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
        /// データ作成アプリID
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリID
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }
    }
}