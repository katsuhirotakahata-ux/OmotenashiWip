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
        /// 作業開始時間 
        /// </summary>
        public DateTime workStartTime { get; set; }

        /// <summary>
        /// 作業終了時間 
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
        /// 登録番号
        /// </summary>
        public string addNumber { get; set; }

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
        public bool IsBinFull() 
        {
            bool ret = true;

            // 予約枠がない
            if (this.MaxSetCnt == 0) 
                return ret;

            // 指定時枠に埋まっているか確認する
            for (int i = 0; i < schedule.Count; i++) 
            {
                if (schedule[i].data.Count == 0) 
                {
                    ret = false;
                    break;
                }
            }

            return ret;
        }

        /// <summary>
        /// 残り時間枠を取得する
        /// </summary>
        /// <param name="TargetTime">Default:0分、以外:現在時刻</param>
        /// <returns></returns>
        public int GetRemainTime(DateTime TargetTime) 
        {
            int time = 0;

            // この時間帯がいっぱいか確認する
            if (this.IsBinFull() == true) 
            {
                return 60;
            }

            int stIndex = 0;
            // ターゲット開始枠を探す
            for (int i = 0; i < schedule.Count; i++) 
            {
                if (schedule[i].StartTime <= TargetTime && TargetTime < schedule[i].EndTime) 
                {
                    stIndex = i;
                    break;
                }
            }

            // その時間帯での残りの時間を算出する
            for (int j = 0; j < schedule.Count; j++)
            {
                if (schedule[j].data.Count > 0)
                {
                    // 枠が開いていないので加算
                    time += param.GetSpecTime();
                }
                else
                {
                    // 枠が空いているので抜ける
                    break;
                }
            } 
            
            return time;
        }

        /// <summary>
        /// 現在時刻からの空きがあるかを確認する
        /// </summary>
        /// <param name="TargetTime">Default:0分、以外:現在時刻</param>
        /// <returns></returns>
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
        /// コンストラクタ
        /// </summary>
        public TimeSchedule() 
        {
            this.data = new List<WashInfoDTO>();
        }
    }

}
