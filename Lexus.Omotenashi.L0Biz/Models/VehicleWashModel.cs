using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models.VehicleWash
{
    #region 共通
    /// <summary>
    /// コンバート後の洗車計画
    /// </summary>
    public class ConvertWashPlan
    {
        /// <summary>
        /// 結果
        /// </summary>
        public int result { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string plan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        public int no { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ConvertWashPlan()
        {
        }

        public ConvertWashPlan(string aPlan, int aNo)
        {
            plan = aPlan;
            no = aNo;
        }
    }
    #endregion

    /// <summary>
    /// 予約登録情報
    /// </summary>
    public class VehicleWashReservInfo
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? YoyakuId { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        public string KbLink { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? RttId { get; set; }

        /// <summary>
        /// 洗車完了予定時間
        /// </summary>
        public DateTime WashCompleteTime { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        public string DdSaGyoEnd { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        public string TmSagyoEnd { get; set; }

        /// <summary>
        /// 引渡予定日
        /// </summary>
        public string DdHYotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        public string TmHYotei { get; set; }

        /// <summary>
        /// 実績ステータス
        /// </summary>
        public string CdJisekiSt { get; set; }

        //おもてなし-1232対応
        /// <summary>
        /// 削除指定日時
        /// </summary>
        public DateTime? DtDisable { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        public string FlRestore { get; set; }
        //-------------------

        // おもてなし-1300 add start 項目追加
        /// <summary>
        /// 洗車区分
        /// </summary>
        public string KbSensha { get; set; }
        // おもてなし-1300 add end 項目追加
    }

    /// <summary>
    /// 洗車待ち時間
    /// </summary>
    public class WashWaitInfo
    {
        /// <summary>
        /// 登録結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string WashDate { get; set; }

        /// <summary>
        /// 洗車番号
        /// </summary>
        public int WashNo { get; set; }

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        public int WaitTime { get; set; }

        /// <summary>
        /// 洗車開始予定時間
        /// </summary>
        public DateTime WashStartTime { get; set; }

        /// <summary>
        /// 洗車終了予定時間
        /// </summary>
        public DateTime WashEndTime { get; set; }

    }

    /// <summary>
    /// 洗車待ち情報登録
    /// </summary>
    public class SetReservWashInfo
    {
        /// <summary>
        /// 登録結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? YoyakuId { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        public string KbLink { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? RttId { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string WashDate { get; set; }

        /// <summary>
        /// 洗車番号
        /// </summary>
        public int WashNo { get; set; }

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        public int WaitTime { get; set; }

        /// <summary>
        /// 洗車開始予定時間
        /// </summary>
        public DateTime WashStartTime { get; set; }

        /// <summary>
        /// 洗車終了予定時間
        /// </summary>
        public DateTime WashEndTime { get; set; }

        /// <summary>
        /// 整備完了予定日
        /// </summary>
        public string DdSeibiComp { get; set; }

        /// <summary>
        /// 整備完了予定時間
        /// </summary>
        public string TmSeibiComp { get; set; }

        /// <summary>
        /// 引渡予定日
        /// </summary>
        public string DdHYotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        public string TmHYotei { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        public string KbScSuport { get; set; }

        /// <summary>
        /// 特急設定時間
        /// </summary>
        public DateTime? dtSetExpress { get; set; }

        /// <summary>
        /// 実績ステータス
        /// </summary>
        public string CdJisekiSt { get; set; }

        //おもてなし-1232対応
        /// <summary>
        /// 削除指定日時
        /// </summary>
        public DateTime? DtDisable { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        public string FlRestore { get; set; }
        //-------------------

        // おもてなし-1300 add start 項目追加
        /// <summary>
        /// 洗車区分
        /// </summary>
        public string KbSensha { get; set; }
        // おもてなし-1300 add end 項目追加
    }

    /// <summary>
    /// 洗車予約情報
    /// </summary>
    public class WashWaitList
    {
        /// <summary>
        /// タイムテーブル
        /// </summary>
        public List<TimeTable> TimeTable { get; set; }

        /// <summary>
        /// 洗車待ちリスト
        /// </summary>
        public List<WashInfoDTO> Data { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashWaitList()
        {
            Data = new List<WashInfoDTO>();
        }
    }

    /// <summary>
    /// 洗車待ち車両情報
    /// </summary>
    public class WashWaitVehicleInfo
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal rttId { get; set; }

        /// <summary>
        /// お客様 - 性
        /// </summary>
        public string custmrSei { get; set; }

        /// <summary>
        /// お客様 - 名 
        /// </summary>
        public string custmrMei { get; set; }

        /// <summary>
        /// 使用者 - 性
        /// </summary>
        public string userSei { get; set; }

        /// <summary>
        /// 使用者 - 名 
        /// </summary>
        public string userMei { get; set; }

        /// <summary>
        /// 使用者 
        /// </summary>
        public string user { get; set; }

        /// <summary>
        /// 作業開始予定時間 
        /// </summary>
        public DateTime workStartTime { get; set; }

        /// <summary>
        /// 作業開始時間 
        /// </summary>
        public DateTime? workActStartTime { get; set; }

        /// <summary>
        /// 作業終了予定時間 
        /// </summary>
        public DateTime workEndTime { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        public DateTime? workActEndTime { get; set; }

        /// <summary>
        /// 表示用着工予定時間
        /// </summary>
        public DateTime dispStartTime { get; set; }

        /// <summary>
        /// 表示用完了予定時間
        /// </summary>
        public DateTime dispEndTime { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        public string model { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// 陸支コード
        /// </summary>
        public string riksim { get; set; }

        /// <summary>
        /// 車種コード
        /// </summary>
        public string kbsyasyu { get; set; }

        /// <summary>
        /// 業態コード
        /// </summary>
        public string gyotai { get; set; }

        /// <summary>
        /// 登録番号
        /// </summary>
        public string addNumber { get; set; }

        /// <summary>
        /// 洗車名称
        /// </summary>
        public string mjSensya { get; set; }

        /// <summary>
        /// 待ち外出名称
        /// </summary>
        public string mjMatigaisyutsu { get; set; }

        /// <summary>
        /// 引き渡し日時
        /// </summary>
        public string Hikiwatasi { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string ryui { get; set; }

        /// <summary>
        /// 室内清掃のみフラグ
        /// </summary>
        public string interiorOnly { get; set; }

        /// <summary>
        /// 整備フラグ
        /// </summary>
        public string mainteFlg { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        public string Sntagyme { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        public string fgService { get; set; }

        /// <summary>
        /// 特急フラグ
        /// </summary>
        public string FgExpress { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        public string CdStatus { get; set; }

        /// <summary>
        /// 受付時戻り予定日
        /// </summary>
        public string DdUmodori { get; set; }

        /// <summary>
        /// 受付時戻り予定時間
        /// </summary>
        public string TmUmodori { get; set; }

        /// <summary>
        /// 入庫状態フラグ 0:未入庫 1:入庫済
        /// </summary>
        public string FgNyuko { get; set; }

        /// <summary>
        /// 整備洗車フラグ 0:洗車 1:整備洗車
        /// </summary>
        public string FgSeibi { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashWaitVehicleInfo()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="dto"></param>
        public WashWaitVehicleInfo(WashInfoDTO dto)
        {
            riksim = dto.CstmrInfo.kjRikusim;       // 陸支コード
            gyotai = dto.CstmrInfo.cdNogyotai;      // 業態コード
            kbsyasyu = dto.CstmrInfo.kbNosyasyu;    // 車種区分
            addNumber = dto.CstmrInfo.NoNoseiri;
            cdVcl = dto.CdVcl;
            color = dto.CstmrInfo.MjColor;
            mjSensya = dto.CstmrInfo.mjSensya;      // 目的名称
            Hikiwatasi = dto.CstmrInfo.tmHikiYotei; // 引渡時間
            custmrMei = dto.CstmrInfo.KnOkyakume;
            custmrSei = dto.CstmrInfo.KnOkyakuse;
            interiorOnly = dto.CstmrInfo.FgSeiso;
            mainteFlg = dto.CstmrInfo.FgService;
            model = dto.CstmrInfo.MjSyasyu;
            rttId = dto.CdRtt.HasValue ? dto.CdRtt.Value : 1m;
            ryui = dto.CstmrInfo.FgRyuui;
            userMei = dto.CstmrInfo.KnSiyomei;
            userSei = dto.CstmrInfo.KnSiyosei;
            user = dto.CstmrInfo.knSiyosya;         // 使用者
            workEndTime = dto.DtWorkComp;
            workStartTime = dto.DtWorkStart;
            workActStartTime = dto.DT_WASH_START;   // 洗車開始時間
            workActEndTime = dto.wipeEndTime;       // 拭上完了時間(実績)
            fgService = dto.CstmrInfo.FgService;
            Sntagyme = dto.CstmrInfo.MjSntagyme;
            CdStatus = dto.CstmrInfo.CdWashStat;
            FgExpress = dto.CstmrInfo.FgExpress;
            dispStartTime = dto.DtWorkStartDisp;
            dispEndTime = dto.DtWorkCompDisp;
            // 入出庫区分名称
            mjMatigaisyutsu = dto.CstmrInfo.mjMatigaisyutsu;
            // 外出戻り情報
            DdUmodori = dto.DdUmodori;
            TmUmodori = dto.TmUmodori;
            FgNyuko = dto.CstmrInfo.fgNyuko;    //入庫状態フラグ
            FgSeibi = dto.CstmrInfo.fgSeibi;    //整備洗車フラグ
            
        }
    }

    /// <summary>
    /// 洗車車両情報
    /// </summary>
    public class WashVehicleInfo
    {
        /// <summary>
        /// No.
        /// </summary>
        public decimal rowNum { get; set; }

        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        public DateTime? kentiTime { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        public DateTime? uketsukeTime { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal rttId { get; set; }

        /// <summary>
        /// お客様 - 性
        /// </summary>
        public string custmrSei { get; set; }

        /// <summary>
        /// お客様 - 名 
        /// </summary>
        public string custmrMei { get; set; }

        /// <summary>
        /// 名義人 - 性
        /// </summary>
        public string userSei { get; set; }

        /// <summary>
        /// 名義人 - 名 
        /// </summary>
        public string userMei { get; set; }

        /// <summary>
        /// 名義人 
        /// </summary>
        public string user { get; set; }

        /// <summary>
        /// 作業開始予定時間 
        /// </summary>
        public DateTime workStartTime { get; set; }

        /// <summary>
        /// 作業開始時間 
        /// </summary>
        public DateTime? workActStartTime { get; set; }

        /// <summary>
        /// 作業終了予定時間 
        /// </summary>
        public DateTime workEndTime { get; set; }

        /// <summary>
        /// 作業終了時間 
        /// </summary>
        public DateTime? workActEndTime { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        public string model { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// 陸支コード
        /// </summary>
        public string riksim { get; set; }

        /// <summary>
        /// 車種コード
        /// </summary>
        public string kbsyasyu { get; set; }

        /// <summary>
        /// 業態コード
        /// </summary>
        public string gyotai { get; set; }

        /// <summary>
        /// 登録番号
        /// </summary>
        public string addNumber { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        public string noWash { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string washPlanDate { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 洗車名称
        /// </summary>
        public string mjSensya { get; set; }

        /// <summary>
        /// 待ち外出名称
        /// </summary>
        public string mjMatigaisyutsu { get; set; }

        /// <summary>
        /// 引き渡し日時
        /// </summary>
        public string Hikiwatasi { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string ryui { get; set; }

        /// <summary>
        /// 室内清掃のみフラグ
        /// </summary>
        public string interiorOnly { get; set; }

        /// <summary>
        /// 整備フラグ
        /// </summary>
        public string mainteFlg { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        public string Sntagyme { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        public string fgService { get; set; }

        /// <summary>
        /// 特急変更可フラグ
        /// </summary>
        public string IsChangeExpress { get; set; }

        /// <summary>
        /// 特急フラグ
        /// </summary>
        public string FgExpress { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        public string CdStatus { get; set; }

        /// <summary>
        /// 作業ステータス名称
        /// </summary>
        public string mjStatus { get; set; }

        /// <summary>
        /// 来店回数
        /// </summary>
        public string noWorkAct { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        public DateTime? maintStartTime { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        public DateTime? maintEndTime { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        public DateTime? washStartTime { get; set; }

        /// <summary>
        /// 洗車終了実績日時
        /// </summary>
        public DateTime? washEndTime { get; set; }

        /// <summary>
        /// 拭き上げ開始実績日時
        /// </summary>
        public DateTime? wipeStartTime { get; set; }

        /// <summary>
        /// 拭き上げ終了実績日時
        /// </summary>
        public DateTime? wipeEndTime { get; set; }

        /// <summary>
        /// 削除指定日時
        /// </summary>
        public DateTime? disabledTime { get; set; }

        // おもてなし-1300 del start
        ///// <summary>
        ///// 洗車枠削除可能フラグ
        ///// </summary>
        //public bool IsCancelable { get; set; }
        // おもてなし-1300 del end

        /// <summary>
        /// 洗車枠削除済みフラグ
        /// </summary>
        public bool IsCanceled { get; set; }

        // おもてなし-1300 del start
        ///// <summary>
        ///// 復元フラグ
        ///// </summary>
        //public bool IsRestore { get; set; }
        // おもてなし-1300 del end
    }

    /// <summary>
    /// 洗車計画時間情報
    /// </summary>
    public class TimeTable
    {
        /// <summary>
        /// 時間帯の情報
        /// </summary>
        public WashHourMasterDTO Param { get; set; }

        /// <summary>
        /// 時間割
        /// </summary>
        public List<TimeSchedule> Schedule { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TimeTable()
        {
            Schedule = new List<TimeSchedule>();
        }

        /// <summary>
        /// 時間枠が全て埋まっているか確認
        /// </summary>
        /// <returns></returns>
        public bool IsFull(int min)
        {
            var query = Schedule.Where(s => min <= s.StartTime.Minute);
            if (query.Any())
                return query.All(s => s.Data.Count > 0);
            else
                return true;
        }

        /// <summary>
        /// 現在時刻からの空きがあるかを確認する
        /// </summary>
        /// <param name="TargetTime">Default:0分、以外:現在時刻</param>
        /// <returns>時間内枠インデックス</returns>
        public int? GetEmptyFrame()
        {
            int? ret = null;

            for (int i = 0; i < this.Schedule.Count; i++)
            {
                // 終了時間より後の時
                if (this.Schedule[i].EndTime > DateTime.Now && this.Schedule[i].Data.Count == 0)
                {
                    ret = i;
                    break;
                }
            }
            return ret;
        }
    }

    /// <summary>
    /// 洗車計画時間の時間割
    /// </summary>
    public class TimeSchedule
    {
        /// <summary>
        /// 開始時間
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 終了時間
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 指定時間に割り当てた洗車計画
        /// </summary>
        public List<WashInfoDTO> Data { get; set; }

        /// <summary>
        /// 所属時間帯の1台にかかる洗車時間分数
        /// </summary>
        public double HourPerAmount
        {
            get
            {
                return (EndTime - StartTime).TotalMinutes;
            }
        }

        /// <summary>
        /// 割当済みかのフラグ
        /// </summary>
        public bool Used
        {
            get
            {
                return Data.Count > 0;
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TimeSchedule()
        {
            this.Data = new List<WashInfoDTO>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool IsInTime(DateTime target)
        {
            return StartTime <= target && target < EndTime;
        }
    }

    /// <summary>
    /// 作業開始予定時間取得
    /// </summary>
    public class WorkTimeInfo
    {
        /// <summary>
        /// 取得結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 洗車開始予定時間
        /// </summary>
        public DateTime washStartTime { get; set; }

        /// <summary>
        /// 拭上開始予定時間
        /// </summary>
        public DateTime wipeStartTime { get; set; }

    }

    /// <summary>
    /// 洗車計画時間情報
    /// </summary>
    public class NowWashPlanInfo
    {
        /// <summary>
        /// 取得結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 洗車開始予定時間
        /// </summary>
        public DateTime DtWashStart { get; set; }

        /// <summary>
        /// 拭上開始予定時間
        /// </summary>
        public DateTime DtWipeEnd { get; set; }

    }

    /// <summary>
    /// 洗車計画情報
    /// </summary>
    public class WashPlanInfo
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        public decimal noWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? cdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? rttId { get; set; }

        /// <summary>
        /// 予約区分 01:無料洗車(可変枠)、02:予約区分(固定枠)
        /// </summary>
        public string kbReserv { get; set; }

        /// <summary>
        /// 連携区分 01:SMB、02:おもてなし
        /// </summary>
        public string kbLink { get; set; }

        /// <summary>
        /// SC応援区分 0:なし、1:あり、
        /// </summary>
        public string kbScSupport { get; set; }

        /// <summary>
        /// 特急設定時間
        /// </summary>
        public DateTime? dtExpress { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        public DateTime? dtWorkComp { get; set; }
    }

    #region "アンドン"
    /// <summary>
    /// 洗車件数
    /// </summary>
    public class VehicleWashNumberModel
    {
        /// <summary>
        /// 洗車待ち情報
        /// </summary>
        public VehicleWashWait wait { get; set; }

        /// <summary>
        /// 洗車完了情報
        /// </summary>
        public VehicleWashComp comp { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleWashNumberModel()
        {
            wait = new VehicleWashWait();
            comp = new VehicleWashComp();
        }
    }

    /// <summary>
    /// 洗車の件数
    /// </summary>
    public class VehicleWashWait
    {
        /// <summary>
        /// 総計
        /// </summary>
        public int TotalNumber { get; set; }

        /// <summary>
        /// 無料洗車の待ち件数
        /// </summary>
        public int FreeNumber { get; set; }

        /// <summary>
        /// サービス洗車の待ち件数
        /// </summary>
        public int MaintNumber { get; set; }

        /// <summary>
        /// その他の待ち件数
        /// </summary>
        public int OtherNumber { get; set; }
    }

    /// <summary>
    /// 洗車待ちの件数
    /// </summary>
    public class VehicleWashComp
    {
        /// <summary>
        /// 総計
        /// </summary>
        public int TotalNumber { get; set; }

        /// <summary>
        /// 無料洗車の待ち件数
        /// </summary>
        public int FreeNumber { get; set; }

        /// <summary>
        /// サービス洗車の待ち件数
        /// </summary>
        public int MaintNumber { get; set; }

        /// <summary>
        /// その他の待ち件数
        /// </summary>
        public int OtherNumber { get; set; }
    }
    #endregion
}
