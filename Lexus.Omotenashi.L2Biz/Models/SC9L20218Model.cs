using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 洗車一覧ボード
    /// </summary>
    public class SC9L20218Model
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
        /// お客様名
        /// </summary>
        public string KnOkyakuseum { get; set; }

        /// <summary>
        /// 車番
        /// </summary>
        public string NoSeiriNo { get; set; }

        /// <summary>
        /// 洗車待ち・完了台数
        /// </summary>
        public VehicleWashNumberModel VehicleWashNumber { set; get; }

        /// <summary>
        /// 詳細
        /// </summary>
        public List<SC9L20218Detail> Details { get; set; }

    }
}
