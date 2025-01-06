using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 申し送りリストDTO
    /// </summary>
    public class TransferOfDTO
    {
        /// <summary>
        /// 申し送りリストID
        /// </summary>
        [Column("CD_MSOKLIST")]
        public decimal CdMsoklist { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Column("MJ_VALUE")]
        public string MjValue { get; set; }

        /// <summary>
        /// 通知区分
        /// </summary>
        [Column("KB_TUTI")]
        public string KbTuti { get; set; }

        /// <summary>
        /// 通知終了日
        /// </summary>
        [Column("DD_TUTIED")]
        public string DdTutied { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 完了来店受付ID
        /// </summary>
        [Column("CD_RTUKE")]
        public decimal CdRtuke { get; set; }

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
        /// 申し送り事項コード
        /// </summary>
        [Column("CD_MOUSI")]
        public string CdMousi { get; set; }
    }
}
