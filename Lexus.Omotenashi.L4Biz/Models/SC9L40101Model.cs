using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;

namespace Lexus.Omotenashi.L4Biz.Models
{
    public class SC9L40101Model
    {
        /// <summary>
        /// プッシュ通知ユーザーID：[機能ID]@[会社コード][店舗コード]
        /// </summary>
        public string PushUserId { set; get; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { set; get; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { set; get; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { set; get; }

        /// <summary>
        /// 社員コード
        /// </summary>
        public string CdSyain { set; get; }

        /// <summary>
        /// 洗車待ち・完了台数
        /// </summary>
        public VehicleWashNumberModel VehicleWashNumber { set; get; }

        /// <summary>
        /// 洗車情報リスト
        /// </summary>
        public List<WashWaitVehicleInfo> WashWaitVehicleList { set; get; }

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        public int WashWaitTime { get; set; }

        /// <summary>
        /// 作業人数
        /// </summary>
        public int WorkerNumber { get; set; }

        /// <summary>
        /// 一時間当たりの洗車台数
        /// </summary>
        public int WashNumberPerHour { get; set; }

        /// <summary>
        /// Lexus店か
        /// </summary>
        /// <remarks>True:レクサス店 False:レクサス店以外</remarks>
        public bool IsLexus { get; set; }

        /// <summary>
        /// 共通通知基板サーバ
        /// </summary>
        public string commonSvName { get; set; }
    }
}
