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
    public class TVWL022TDTO
    {
        /// <summary>
        /// 申し送りリストID
        /// </summary>
        [Column("CD_MSOKLIST")]
        public decimal CdMsoklist { get; set; }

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
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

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
        public string DdStatus { get; set; }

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
        /// 申し送りコード
        /// </summary>
        [Column("CD_MOUSI")]
        public string CdMousi { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 複製元申し送りリストID
        /// </summary>
        [Column("CD_ORIGMSOKLIST")]
        public decimal CdOrigmsoklist { get; set; }

        /// <summary>
        /// 複製フラグ
        /// </summary>
        [Column("KB_COPY")]
        public string KbCopy { get; set; }
    }
}
