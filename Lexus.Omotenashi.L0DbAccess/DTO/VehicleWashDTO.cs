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

        /// <summary>
        /// 整備完了予定日
        /// </summary>
        [Column("DD_SGYOED")]
        public string ddSeibiComp { get; set; }

        /// <summary>
        /// 整備完了予定時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string tmSeibiComp { get; set; }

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
        public double GetSpecTime()
        { 
            if (NO_HOURSPEC == 0)
            {
                return 60;
            }
            else
            {
                return 60.0 / this.NO_HOURSPEC;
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
        /// 実作業開始時間
        /// </summary>
        public DateTime DT_RWORKSTART { get; set; }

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
        /// 洗車開始時間(実績)
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? DT_WASH_START { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        [Column("KB_SCSUPPORT")]
        public string KB_SCSUPPORT { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        public bool delete { get; set; }

        /// <summary>
        /// 洗車車両の顧客情報
        /// </summary>
        public WashCustomerInfo cstmrInfo { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashInfoDTO() 
        {
            cstmrInfo = new WashCustomerInfo();
            delete = false;
        }
    }

    /// <summary>
    /// 洗車車両の顧客情報DTO
    /// </summary>
    public class WashCustomerInfo
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal cdRtt { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string cdWashStat { get; set; }

        /// <summary>
        /// お客様姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string knOkyakuse { get; set; }

        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string knOkyakume { get; set; }

        /// <summary>
        /// 使用者姓(カナ)
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string knSiyosei { get; set; }

        /// <summary>
        /// 使用者名(カナ)
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string knSiyomei { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("KJ_SIYOM")]
        public string knSiyosya { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        //public string dtWorkStat { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        //[Column("DT_WORKCOMP")]
        //public string dtWorkcomp { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        //[Column("DT_WORKCOMP")]
        //public string dtWorkStat { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string mjSyasyu { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        [Column("MJ_COLOR")]
        public string mjColor { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string kjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string kbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string cdNogyotai { get; set; }

        /// <summary>
        /// 車番
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string noNoseiri { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string fgRyuui { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string mjSensya { get; set; }

        /// <summary>
        /// 入出庫名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string mjMatigaisyutsu { get; set; }

        /// <summary>
        /// 引き渡し予定日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string ddHikiYotei { get; set; }

        /// <summary>
        /// 引き渡し予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string tmHikiYotei { get; set; }

        /// <summary>
        /// 受付時その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string mjSntagyme { get; set; }

        /// <summary>
        /// 室内清掃のみフラグ
        /// </summary>
        [Column("FG_SEISO")]
        public string fgSeiso { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        [Column("FG_SERVICE")]
        public string fgService { get; set; }

        /// <summary>
        /// 特急フラグフラグ
        /// </summary>
        [Column("FG_EXPRESS")]
        public string fgExpress { get; set; }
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


    /// <summary>
    /// アンドン情報
    /// </summary>
    public class WASH_ANDON_DTO
    {
        /// <summary>
        /// 洗車待ち合計
        /// </summary>
        [Column("WAIT_TOTAL")]
        public int WAIT_TOTAL { get; set; }

        /// <summary>
        /// 洗車待ち：無料
        /// </summary>
        [Column("WAIT_OMOTENASHI")]
        public int WAIT_OMOTENASHI { get; set; }

        /// <summary>
        /// 洗車待ち：SMB
        /// </summary>
        [Column("WAIT_SMB")]
        public int WAIT_SMB { get; set; }

        /// <summary>
        /// 洗車待ち：その他
        /// </summary>
        [Column("WAIT_OTHER")]
        public int WAIT_OTHER { get; set; }

        /// <summary>
        /// 洗車完了合計
        /// </summary>
        [Column("COMP_TOTAL")]
        public int COMP_TOTAL { get; set; }

        /// <summary>
        /// 洗車完了：無料
        /// </summary>
        [Column("COMP_OMOTENASHI")]
        public int COMP_OMOTENASHI { get; set; }

        /// <summary>
        /// 洗車完了：SMB
        /// </summary>
        [Column("COMP_SMB")]
        public int COMP_SMB { get; set; }

        /// <summary>
        /// 洗車完了：その他
        /// </summary>
        [Column("COMP_OTHER")]
        public int COMP_OTHER { get; set; }
    }
}

