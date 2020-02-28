using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 車両作業実績テーブルDTO
    /// </summary>
    public class TVWL313T_DTO
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public int RecordCount { get; set; }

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

    /// <summary>
    /// 洗車リストテーブル
    /// </summary>
    public class TVWL315T_DTO
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public int RecordCount { get; set; }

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

        /// <summary>
        /// 特急設定時間
        /// </summary>
        [Column("DT_SETEXPR")]
        public DateTime? dtSetExpr { get; set; }

        /// <summary>
        /// SMB引渡年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string ddHYotei { get; set; }

        /// <summary>
        /// SMB引渡時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string tmHYotei { get; set; }

        /// <summary>
        /// SMB実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string cdJisekiSt { get; set; }

        //おもてなし-1232対応
        /// <summary>
        /// 削除指定日時
        /// </summary>
        [Column("DT_DISABLED")]
        public DateTime? DtDisable { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        [Column("FL_RESTORE")]
        public string FlRestore { get; set; }
        //-------------------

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

        // おもてなし-1300 add start
        /// <summary>
        /// 洗車フラグ
        /// </summary>
        [Column("KB_SENSHA")]
        public string KbSensha { get; set; }
        // おもてなし-1300 add end
    }

    /// <summary>
    /// 洗車能力マスタ
    /// </summary>
    public class WashHourMasterDTO
    {
        [Column("DD_WASHPLAN")]
        public string DdWashplan { get; set; }
        [Column("TM_WASHHOUR")]
        public int TmWashHour { get; set; }
        [Column("NO_HOURSPEC")]
        public int NoHourSpec { get; set; }

        /// <summary>
        /// 1時間当たりの能力値を取得する
        /// </summary>
        /// <returns></returns>
        public double SpecTime
        {
            get
            {
                if (NoHourSpec == 0)
                {
                    return 60;
                }
                else
                {
                    return 60.0 / this.NoHourSpec;
                }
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
        public string DdWashplan { get; set; }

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
        /// 連携区分(01:SMB, 02:おもてなし)
        /// </summary>
        [Column("KB_LINK")]
        public string KbLink { get; set; }

        /// <summary>
        /// 作業開始予定時間
        /// </summary>
        public DateTime DtWorkStart { get; set; }

        /// <summary>
        /// 作業終了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// 洗車開始時間(実績)
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? DT_WASH_START { get; set; }

        /// <summary>
        /// 拭上開始時間(実績)
        /// </summary>
        [Column("DT_WIPEST")]
        public DateTime? DT_WIPE_START { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        [Column("KB_SCSUPPORT")]
        public string KbScSupport { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        public bool Delete { get; set; }

        /// <summary>
        /// 洗車車両の顧客情報
        /// </summary>
        public WashCustomerInfo CstmrInfo { get; set; }

        /// <summary>
        /// ソート条件
        /// </summary>
        public string odrStatus { get; set; }

        /// <summary>
        /// 拭き上げ開始実績日時
        /// </summary>
        [Column("DT_WIPEST")]
        public DateTime? wipeStartTime { get; set; }

        /// <summary>
        /// 特急設定時間
        /// </summary>
        [Column("DT_SETEXPR")]
        public DateTime? setExpressTime { get; set; }

        /// <summary>
        /// 洗車終了実績日時
        /// </summary>
        [Column("DT_WASHED")]
        public DateTime? washEndTime { get; set; }

        /// <summary>
        /// 拭き上げ終了実績日時
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? wipeEndTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime DtWorkStartDisp { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime DtWorkCompDisp { get; set; }

        /// <summary>
        /// 受付時戻り予定日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdUmodori { get; set; }

        /// <summary>
        /// 受付時戻り予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmUmodori { get; set; }

        /// <summary>
        /// 削除指定日時
        /// </summary>
        [Column("DT_DISABLED")]
        public DateTime? DtDisabled { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        [Column("FL_RESTORE")]
        public string FlRestore { get; set; }

        /// <summary>
        /// セルフ洗車紐づけ日時
        /// </summary>
        [Column("DT_RFIDLINK")]
        public string DtRfidLink { get; set; }

        /// <summary>
        /// 洗車RFタグ情報
        /// </summary>
        [Column("MJ_TAGINFO")]
        public string MjTagInfo { get; set; }

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string mjNyusyukko { get; set; }

        /// <summary>
        /// SMB引渡年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyoTei { get; set; }

        /// <summary>
        /// SMB引渡時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyoTei { get; set; }

        /// <summary>
        /// SMB実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CdSmbJiseKiST { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbYoYaKu { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashInfoDTO()
        {
            CstmrInfo = new WashCustomerInfo();
            Delete = false;
        }
    }

    /// <summary>
    /// 洗車車両の顧客情報DTO
    /// </summary>
    public class WashCustomerInfo
    {
        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime? kentiTime { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime? uketsukeTime { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 洗車ステータスコード
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string CdWashStat { get; set; }

        /// <summary>
        /// 拭上ステータスコード
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string CdWipeStat { get; set; }

        /// <summary>
        /// 作業ステータス文字列
        /// </summary>
        public string MjStatus { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// お客様姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// 名義人姓(カナ)
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 名義人名(カナ)
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 名義人名(漢字)
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string knSiyosya { get; set; }

        /// <summary>
        /// 作業開始予定時間
        /// </summary>
        public string DtWorkStat { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? workActStartTime { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public string DtWorkcomp { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? workActEndTime { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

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
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string FgRyuui { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 洗車名称
        /// </summary>
        [Column("MJ_SENSYA")]
        public string mjSensya { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string kbMatigaisyutsu { get; set; }

        /// <summary>
        /// 受付時戻り時間(日)
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUModori { get; set; }

        /// <summary>
        /// 受付時戻り時間(時分)
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUModori { get; set; }

        /// <summary>
        /// 入出庫名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string mjMatigaisyutsu { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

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
        public string MjSntagyme { get; set; }

        /// <summary>
        /// 室内清掃のみフラグ
        /// </summary>
        [Column("FG_SEISO")]
        public string FgSeiso { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        [Column("FG_SERVICE")]
        public string FgService { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        [Column("FG_SERVICE")]
        public string FgExpress { get; set; }

        /// <summary>
        /// 来店回数
        /// </summary>
        [Column("NO_WORKACT")]
        public string noWorkact { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? maintStartTime { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? maintEndTime { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? washStartTime { get; set; }

        /// <summary>
        /// 入庫状態フラグ 0:未入庫 1:入庫済
        /// </summary>
        [Column("FG_NYUKO")]
        public string fgNyuko { get; set; }

        /// <summary>
        /// 整備洗車フラグ 0:洗車 1:入整備洗車
        /// </summary>
        [Column("FG_SEIBI")]
        public string fgSeibi { get; set; }

        // おもてなし-1278 add start
        /// <summary>
        /// 受付時休憩外出区分
        /// </summary>
        [Column("FG_KYUKEIGAISYUTU")]
        public string fgKyukeigaisyutsu { get; set; }
        // おもてなし-1278 add end

    }

    /// <summary>
    /// SMB情報DTO
    /// </summary>
    public class SMBINFODTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaiSha { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenPo { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string CdSmbYoYaKu { get; set; }

        /// <summary>
        /// SMB実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CdSmbJiseKiST { get; set; }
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
        /// 洗車待ち：無料（複数来店目的）
        /// </summary>
        [Column("WAIT_MULTI")]
        public int WAIT_MULTI { get; set; }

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
        /// 洗車完了：無料（複数来店目的）
        /// </summary>
        [Column("COMP_MULTI")]
        public int COMP_MULTI { get; set; }

    }


    /// <summary>
    /// 洗車受付情報取得
    /// </summary>
    public class TVWL240V_DTO
    {

        /// <summary>
        /// 取得件数
        /// </summary>
        public int RecodeCount { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? CD_YOYAKU { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CD_UKEST { get; set; }

    }

    /// <summary>
    /// 洗車一覧並び替え情報
    /// </summary>
    public class WashListInfoDTO
    {
        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int NoWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CcVcl { get; set; }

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
        /// 実作業開始時間
        /// </summary>
        public DateTime DtRWorkStart { get; set; }

        /// <summary>
        /// 作業開始予定時間
        /// </summary>
        public DateTime DtWorkStart { get; set; }

        /// <summary>
        /// 作業終了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// 洗車開始時間(実績)
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? DT_WASH_START { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        [Column("KB_SCSUPPORT")]
        public string KbScSupport { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        public bool Delete { get; set; }

        /// <summary>
        /// 洗車一覧の顧客情報
        /// </summary>
        public WashListCustomerInfo CstmrInfo { get; set; }

        /// <summary>
        /// ソート条件
        /// </summary>
        public string odrStatus { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashListInfoDTO()
        {
            CstmrInfo = new WashListCustomerInfo();
            Delete = false;
        }
    }

    /// <summary>
    /// 洗車一覧の顧客情報DTO
    /// </summary>
    public class WashListCustomerInfo
    {
        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime? kentiTime { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime? uketsukeTime { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string CdWashStat { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// ステータス名称
        /// </summary>
        [Column("MJ_STATUS")]
        public string MjStatus { get; set; }

        /// <summary>
        /// お客様姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// 使用者姓(カナ)
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 使用者名(カナ)
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("KJ_SIYOM")]
        public string knSiyosya { get; set; }

        /// <summary>
        /// 作業開始予定時間
        /// </summary>
        public string DtWorkStat { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? workActStartTime { get; set; }


        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public string DtWorkcomp { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? workActEndTime { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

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
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string FgRyuui { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 洗車名称
        /// </summary>
        [Column("MJ_SENSYA")]
        public string mjSensya { get; set; }

        /// <summary>
        /// 入出庫名称
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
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
        public string MjSntagyme { get; set; }

        /// <summary>
        /// 室内清掃のみフラグ
        /// </summary>
        [Column("FG_SEISO")]
        public string FgSeiso { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        [Column("FG_SERVICE")]
        public string FgService { get; set; }

        /// <summary>
        /// 特急フラグ
        /// </summary>
        [Column("FG_EXPRESS")]
        public string FgExpress { get; set; }

        /// <summary>
        /// 来店回数
        /// </summary>
        [Column("NO_WORKACT")]
        public string noWorkact { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? maintStartTime { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? maintEndTime { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? washStartTime { get; set; }

        /// <summary>
        /// 洗車終了実績日時
        /// </summary>
        [Column("DT_WASHED")]
        public DateTime? washEndTime { get; set; }

        /// <summary>
        /// 拭き上げ開始実績日時
        /// </summary>
        [Column("DT_WIPEST")]
        public DateTime? wipeStartTime { get; set; }

        /// <summary>
        /// 拭き上げ終了実績日時
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? wipeEndTime { get; set; }

    }

    /// <summary>
    /// 来店者情報DTO
    /// </summary>
    public class VisitorInfoDTO
    {
        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string cdUmokuteki { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string kbUmatigaisyutu { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string ddSgyoed { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string tmSgyoed { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        [Column("KB_RESERV")]
        public string kbReserv { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        [Column("KB_LINK")]
        public string kblink { get; set; }

        // おもてなし-1278 add start
        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("FG_KYUKEIGAISYUTU")]
        public string fgkyukeigaisyutu { get; set; }
        // おもてなし-1278 add end
    }
}

