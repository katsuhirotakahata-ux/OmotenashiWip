using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster
{
    /// <summary>
    /// 洗車作業時間情報
    /// </summary>
    public class WashTimeMasterInfo
    {
        ///// <summary>
        ///// 洗車枠計画日
        ///// </summary>
        //public string ddWashSpec { get; set; }

        /// <summary>
        /// 洗車枠設定番号
        /// </summary>
        public int noSetting { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        public string flWDefault { get; set; }

        /// <summary>
        /// 洗車枠開始時間
        /// </summary>
        public string tmWSpecSt { get; set; }

        /// <summary>
        /// 洗車枠終了時間
        /// </summary>
        public string tmWSpecEd { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        public int noWPeople { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public DateTime? dtkoshin { get; set; }
    }

    /// <summary>
    /// 洗車作業人数情報
    /// </summary>
    public class WashWorkerNumInfo
    {
        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        public decimal noWPeople { get; set; }

        /// <summary>
        /// 1時間あたりの洗車台数
        /// </summary>
        public decimal noHourSpec { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        public string flWDefault { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public DateTime? dtkoshin { get; set; }
    }

    /// <summary>
    /// 洗車台数作業人数情報
    /// </summary>
    public class VehicleWashNumInfo
    {
        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        public int noWPeople { get; set; }

        /// <summary>
        /// 1時間あたりの洗車台数
        /// </summary>
        public int noHourSpec { get; set; }
    }
}
