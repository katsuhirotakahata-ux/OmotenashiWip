using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 来店通知情報データクラス
    /// </summary>
    public class NotifyVisitInfo
    {
        /// <summary>
        /// 来店通知テーブルEntity
        /// </summary>
        public TVWL201TDTO Notification { get; set; }

        /// <summary>
        /// 来店通知_車両テーブルEntity
        /// </summary>
        public TVWL202TDTO VehicleInfo { get; set; }

        /// <summary>
        /// 来店通知_顧客テーブルEntity
        /// </summary>
        public TVWL203TDTO CustomerInfo { get; set; }

        /// <summary>
        /// 来店通知_予定テーブルEntity
        /// </summary>
        public TVWL204TDTO PlanInfo { get; set; }

        /// <summary>
        /// 来店通知_eケアテーブルEntityリスト
        /// </summary>
        public List<TVWL205TDTO> EcareInfos { get; set; }


    }
}
