using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のお客様担当者を扱うクラス
    /// </summary>
    public class CustomerDetailsPersonStaffModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsPersonStaffModel()
        {
        }

        /// <summary>
        /// 担当者DTOで初期化
        /// </summary>
        /// <param name="tdo">担当者DTO</param>
        public CustomerDetailsPersonStaffModel(StaffDTO dto)
        {
            CdTenpo = dto.CdSyozoten;
            CdSyain = dto.CdSyain;
            KjSyainMei = dto.KjSyainmei;
            CdPeaSyain = dto.CdPeaSyain;
            KjPeaSyainMei = dto.KjPeaSyainmei;
        }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "tenpoCd")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 担当者コード
        /// </summary>
        [JsonProperty(PropertyName = "staffCd")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 担当者名
        /// </summary>
        [JsonProperty(PropertyName = "staffName")]
        public string KjSyainMei { get; set; }

        /// <summary>
        /// ペア担当者コード
        /// </summary>
        [JsonProperty(PropertyName = "pairStaffCd")]
        public string CdPeaSyain { get; set; }

        /// <summary>
        /// ペア担当者名
        /// </summary>
        [JsonProperty(PropertyName = "pairStaffName")]
        public string KjPeaSyainMei { get; set; }
    }
}
