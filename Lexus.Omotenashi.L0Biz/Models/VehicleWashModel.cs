using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models.VehicleWash
{
    /// <summary>
    /// 予約登録情報
    /// </summary>
    public class VehicleWashReservationInfo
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
        /// 予約ID
        /// </summary>
        public decimal? yoyakuId { get; set; }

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
        /// 洗車開始終了時間
        /// </summary>
        public DateTime WashEndTime { get; set; }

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
    }
}
