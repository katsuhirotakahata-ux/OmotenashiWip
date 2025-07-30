

using System;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class IncomeCustomerInfo
    {
        /// <summary>
        /// お客様名
        /// </summary>
        public string KjOkyakuName { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        public string MjWtanto { get; set; }

        /// <summary>
        /// 車番(すべて)
        /// </summary>
        public string Syaban { get; set; }

        /// <summary>
        /// 車番(ナンバーのみ)
        /// </summary>
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string MjMokua { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui { get; set; }

        /// <summary>
        /// 完了予定時刻
        /// </summary>
        public string TmSgyoed { get; set; }

        /// <summary>
        /// エリア名とテーブル名
        /// </summary>
        public string MjTaname { get; set; }

        /// <summary>
        /// 呈茶お好み
        /// </summary>
        public string MjRtmemo { get; set; }

        /// <summary>
        /// 呈茶実績日時
        /// </summary>
        public string DtTeicya { get; set; }
    }
}
