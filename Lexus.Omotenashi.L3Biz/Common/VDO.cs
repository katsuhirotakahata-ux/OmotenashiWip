using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// 共通キークラス
    /// </summary>
    public class CommonKey
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string KaisyaCd { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string TenpoCd { get; set; }

        /// <summary>
        /// 端末ID
        /// </summary>
        public string TanmatuID { get; set; }

        /// <summary>
        /// 設定値マスタのデータ
        /// </summary>
        public List<SettingMasterModel> SettingMaster { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CommonKey() 
        {
            this.KaisyaCd = "";
            this.TenpoCd = "";
            this.TanmatuID = "";
            this.SettingMaster = new List<SettingMasterModel>();
        }
    }
}
