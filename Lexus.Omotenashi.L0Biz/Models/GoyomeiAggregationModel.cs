using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// お客様情報編集モデル
    /// </summary>
    public class GoyomeiAggregationModel : BaseModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public GoyomeiAggregationModel()
        {
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 来店受付ID
        /// </summary>
        public decimal CdRtuke { get; set; }

        /// <summary>
        /// 来店受付ID
        /// </summary>
        public GoyomeiAggregationType CdType { get; set; }

        public enum GoyomeiAggregationType 
        {
            Reservation = "10",
            Reception = "20",
            Recepted = "30"
        }

    }
}
