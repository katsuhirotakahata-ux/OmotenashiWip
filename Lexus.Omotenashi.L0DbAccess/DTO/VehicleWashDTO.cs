using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class TVWL313T_DTO
    {
        /// <summary>会社コード</summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>車両ID</summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>店舗コード</summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>予約ID</summary>
        [Column("CD_YOYAKU")]
        public decimal? CdYoyaku { get; set; }

        /// <summary>来店通知ID</summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>整備開始実績日時</summary>
        [Column("DT_MAINTST")]
        public DateTime? DtMaintStart { get; set; }

        /// <summary>整備終了実績日時</summary>
        [Column("DT_MAINTED")]
        public DateTime? DtMaintEnd { get; set; }

        /// <summary>整備ステータス</summary>
        [Column("CD_MAINTSTAT")]
        public string CdMaintStatus { get; set; }

        /// <summary>洗車計画日</summary>
        [Column("DD_WASHPLAN")]
        public string DdWashPlan { get; set; }

        /// <summary>洗車No</summary>
        [Column("NO_WASH")]
        public int NoWash { get; set; }

        /// <summary>洗車開始実績日時</summary>
        [Column("DT_WASHST")]
        public DateTime? DtWashStart { get; set; }

        /// <summary>洗車終了実績日時</summary>
        [Column("DT_WASHED")]
        public DateTime? DtWashEnd { get; set; }

        /// <summary>洗車ステータス</summary>
        [Column("CD_WASHSTAT")]
        public string CdWashStatus { get; set; }

        /// <summary>洗車作業社員コード</summary>
        [Column("CD_WASHSYAIN")]
        public string CdWashSyain { get; set; }

        /// <summary>拭上開始実績日時</summary>
        [Column("DT_WIPEST")]
        public DateTime? DtWipeStart { get; set; }

        /// <summary>拭上終了実績日時</summary>
        [Column("DT_WIPEED")]
        public DateTime? DtWipeEnd { get; set; }

        /// <summary>拭上ステータス</summary>
        [Column("CD_WIPESTAT")]
        public string CdWipeStatus { get; set; }

        /// <summary>拭上作業社員コード</summary>
        [Column("CD_WIPESYAIN")]
        public string CdWipeSyain { get; set; }

        [Column("DT_SAKUSEI")]
        public DateTime? DtSakusei { get; set; }
        [Column("DT_KOSIN")]
        public DateTime? DtKosin { get; set; }
        [Column("CD_SKSISYA")]
        public string CdSksiSya { get; set; }
        [Column("CD_KSNSYA")]
        public string CdKsnSya { get; set; }
        [Column("CD_SKSIKINO")]
        public string CdSksiKino { get; set; }
        [Column("CD_KSNKINO")]
        public string CdKsnKino { get; set; }
    }

    public class TVWL315T_DTO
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
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashPlan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int NoWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        [Column("KB_RESERV")]
        public string KbReserv { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        [Column("KB_LINK")]
        public string KbLink { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        [Column("KB_SCSUPPORT")]
        public string KbScSupport { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column("KB_DELETE")]
        public string KbDelete { get; set; }

        [Column("DT_SAKUSEI")]
        public DateTime? DtSakusei { get; set; }
        [Column("DT_KOSIN")]
        public DateTime? DtKosin { get; set; }
        [Column("CD_SKSISYA")]
        public string CdSksiSya { get; set; }
        [Column("CD_KSNSYA")]
        public string CdKsnSya { get; set; }
        [Column("CD_SKSIKINO")]
        public string CdSksiKino { get; set; }
        [Column("CD_KSNKINO")]
        public string CdKsnKino { get; set; }
    }

    public class TVWL314M_DTO
    {
        [Column("CD_KAISYA")]
        public string CD_KAISYA { get; set; }
        [Column("CD_TENPO")]
        public string CD_TENPO { get; set; }
        [Column("DD_WASHPLAN")]
        public string DD_WASHPLAN { get; set; }
        [Column("TM_WASHHOUR")]
        public int TM_WASHHOUR { get; set; }
        [Column("NO_HOURSPEC")]
        public int NO_HOURSPEC { get; set; }
        [Column("DT_SAKUSEI")]
        public DateTime? DT_SAKUSEI { get; set; }
        [Column("DT_KOSIN")]
        public DateTime? DT_KOSIN { get; set; }
        [Column("CD_SKSISYA")]
        public string CD_SKSISYA { get; set; }
        [Column("CD_KSNSYA")]
        public string CD_KSNSYA { get; set; }
        [Column("CD_SKSIKINO")]
        public string CD_SKSIKINO { get; set; }
        [Column("CD_KSNKINO")]
        public string CD_KSNKINO { get; set; }
    }

    public class WashHourMasterDTO 
    {
        [Column("DD_WASHPLAN")]
        public string DD_WASHPLAN { get; set; }
        [Column("TM_WASHHOUR")]
        public int TM_WASHHOUR { get; set; }
        [Column("NO_HOURSPEC")]
        public int NO_HOURSPEC { get; set; }

        /// <summary>
        /// 1時間当たりの能力値を取得する
        /// </summary>
        /// <returns></returns>
        public int GetSpecTime() 
        { 
            if (NO_HOURSPEC == 0)
            {
                return 60;
            }
            else
            {
                return 60 / this.NO_HOURSPEC;
            }
        }
    }

    /// <summary>
    /// 洗車並び替え情報
    /// </summary>
    public class WashInfoDTO
    {
        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DD_WASHPLAN { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int NO_WASH { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CD_VCL { get; set; }
        
        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? CD_YOYAKU { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? CD_RTT { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        [Column("KB_RESERV")]
        public string KB_RESERV { get; set; }

        /// <summary>
        /// 作業開始予定時間
        /// </summary>
        public DateTime DT_WORKSTART { get; set; }

        /// <summary>
        /// 作業終了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime DT_WORKCOMP { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        public string KB_SCSUPPORT { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        public bool delete { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashInfoDTO() 
        {
            delete = false;
        }
    }

    /// <summary>
    /// 設定値マスタ
    /// </summary>
    public class SystemSettingDTO
    {
        /// <summary>
        /// 業務ブロック
        /// </summary>
        [Column("CD_GMBLOCK")]
        public string CD_GMBLOCK { get; set; }

        /// <summary>
        /// 設定コード
        /// </summary>
        [Column("CD_SETTING")]
        public string CD_SETTING { get; set; }

        /// <summary>
        /// 設定名称
        /// </summary>
        [Column("MJ_SETTING")]
        public string MJ_SETTING { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        [Column("MJ_SETVALUE")]
        public string MJ_SETVALUE { get; set; }
    }
}

