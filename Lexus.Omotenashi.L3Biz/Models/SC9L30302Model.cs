using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// お客様行先管理画面モデル
    /// </summary>
    public class SC9L30302Model
    {
        /// <summary>
        /// 店内エリア情報
        /// </summary>
        public IDictionary<string, Area> Areas { get; set; }

        /// <summary>
        /// スタッフ行動リスト
        /// </summary>
        public IEnumerable<SC9L30321Model.WorkCategory> StaffActions { get; set; }

        /// <summary>
        /// 洗車予約キー
        /// </summary>
        public class WashReserv
        {
            /// <summary>
            /// 車両ID
            /// </summary>
            public decimal CdVcl { get; set; }

            /// <summary>
            /// 洗車計画日
            /// </summary>
            public string DdWashPlan { get; set; }

            /// <summary>
            /// 洗車No
            /// </summary>
            public decimal NoWash { get; set; }
        }
    }
}
