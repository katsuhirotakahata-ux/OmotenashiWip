using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L00252Model : BaseModel
    {
        /// <summary>
        /// 設定値マスタ(L3-0023:SMB洗車引渡時のN分前着工時間)
        /// </summary>
        public string SMBHikiBefTime { get; set; }

        /// <summary>
        /// 設定値マスタ(L3-0024:外出時のN分前着工時間)
        /// </summary>
        public string TenpoRetBefTime { get; set; }

        /// <summary>
        /// 作業時間設定情報
        /// </summary>
        public List<WashTimeMasterInfo> rWorkTime { get; set; }

        /// <summary>
        /// 作業人数設定情報(追加設定)
        /// </summary>
        public List<WashWorkerNumInfo> lWashWorkerNum { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00252Model() 
        {
            lWashWorkerNum = new List<WashWorkerNumInfo>();
            rWorkTime = new List<WashTimeMasterInfo>();
        }
    }

    /// <summary>
    /// 個別パラメータ
    /// </summary>
    public class SC9L00252SettingParameter
    {
        /// <summary>
        /// 設定値マスタ(L3-0023:SMB洗車引渡時のN分前着工時間)
        /// </summary>
        public string SMBHikiBefTime { get; set; }

        /// <summary>
        /// 設定値マスタ(L3-0024:外出時のN分前着工時間)
        /// </summary>
        public string TenpoRetBefTime { get; set; }
    }

    /// <summary>
    /// 洗車作業時間情報
    /// </summary>
    public class SC9L00252WashTime
    {

        /// <summary>
        /// 行番号
        /// </summary>
        public decimal row { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        public string flbase { get; set; }

        /// <summary>
        /// 洗車枠開始時間
        /// </summary>
        public string start { get; set; }

        /// <summary>
        /// 洗車枠終了時間
        /// </summary>
        public string end { get; set; }

        /// <summary>
        /// 1時間あたりの洗車人数
        /// </summary>
        public decimal pNumber { get; set; }
    }

    /// <summary>
    /// 洗車作業人数情報
    /// </summary>
    public class SC9L00252WashWorkerNumber
    {
        /// <summary>
        /// 行番号
        /// </summary>
        public decimal row { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        public string flbase { get; set; }

        /// <summary>
        /// 1時間あたりの洗車人数
        /// </summary>
        public decimal pNumber { get; set; }

        /// <summary>
        /// 1時間あたりの洗車台数
        /// </summary>
        public decimal vehicle { get; set; }

    }


}
