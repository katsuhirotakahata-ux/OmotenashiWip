using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models.VehicleWash
{
    /// <summary>
    /// 予約登録情報
    /// </summary>
    public class VehicleWashReservInfo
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
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? yoyakuId { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        public string kbLink { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? rttId { get; set; }

        /// <summary>
        /// 洗車完了予定時間
        /// </summary>
        public DateTime WashCompleteTime { get; set; }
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
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? yoyakuId { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        public string kbLink { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? rttId { get; set; }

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
        public string ddSeibiComp { get; set; }

        /// <summary>
        /// 整備完了予定時間
        /// </summary>
        public string tmSeibiComp { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        public string kbScSuport { get; set; }
    }


    public class WashWaitList 
    {
        /// <summary>
        /// タイムテーブル
        /// </summary>
        public List<TimeTable> TimeTable { get; set; }

        /// <summary>
        /// 洗車待ちリスト
        /// </summary>
        public List<WashInfoDTO> data { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WashWaitList()
        {
            data = new List<WashInfoDTO>();
        }
    }

    public class WashInfo
    {
        public string DD_WASHPLAN { get; set; }
        public int NO_WASH { get; set; }
        public decimal CD_VCL { get; set; }
        public decimal? CD_YOYAKU { get; set; }
        public decimal? CD_RTT { get; set; }
        public string KB_RESERV { get; set; }
        public DateTime DT_WORKCOMP { get; set; }

        public void SetConvertDTOtoModel(WashInfoDTO data)
        {
            this.DD_WASHPLAN = data.DD_WASHPLAN;
            this.NO_WASH = data.NO_WASH;
            this.CD_VCL = data.CD_VCL;
            this.CD_YOYAKU = data.CD_YOYAKU;
            this.CD_RTT = data.CD_RTT;
            this.KB_RESERV = data.KB_RESERV;
            this.DT_WORKCOMP = data.DT_WORKCOMP;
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
        public string InteriorOnly { get; set; }

        /// <summary>
        /// 整備フラグ
        /// </summary>
        public string MainteFlg { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        public string Sntagyme { get; set; }

        /// <summary>
        /// サービス判断フラグ
        /// </summary>
        public string FgService { get; set; }

        /// <summary>
        /// 特急フラグ
        /// </summary>
        public string FgExpress { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        public string CdStatus { get; set; }

    }

    /// <summary>
    /// 洗車計画時間情報
    /// </summary>
    public class TimeTable
    {
        /// <summary>
        /// 時間帯の情報
        /// </summary>
        public WashHourMasterDTO param { get; set; }

        /// <summary>
        /// 時間帯の登録可能数
        /// </summary>
        public int MaxSetCnt { get; set; }

        /// <summary>
        /// 時間割
        /// </summary>
        public List<TimeSchedule> schedule { get; set; }
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TimeTable() 
        {
            schedule = new List<TimeSchedule>();
        }

        /// <summary>
        /// 時間枠が全て埋まっているか確認
        /// </summary>
        /// <returns></returns>
        public bool IsFull(int min)
        {
            var query = schedule.Where(s => min <= s.StartTime.Minute);
            if (query.Any())
                return query.All(s => s.data.Count > 0);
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

            for (int i = 0; i < this.schedule.Count; i++) 
            {
                // 終了時間より後の時
                if (this.schedule[i].EndTime > DateTime.Now && this.schedule[i].data.Count == 0)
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
        public List<WashInfoDTO> data { get; set; }

        /// <summary>
        /// 所属時間帯の1台にかかる洗車時間分数
        /// </summary>
        public double HourPerAmount { get; set; }

        /// <summary>
        /// 割当済みかのフラグ
        /// </summary>
        public bool Used
        {
            get
            {
                return data.Count > 0;
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TimeSchedule() 
        {
            this.data = new List<WashInfoDTO>();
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
