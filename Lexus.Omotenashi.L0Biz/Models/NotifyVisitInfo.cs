using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店通知情報データクラス
    /// </summary>
    public class NotifyVisitInfo
    {
        /// <summary>
        /// 来店通知テーブルEntity
        /// </summary>
        public TVWL225TDTO Notification { get; set; }

        /// <summary>
        /// おもてなし_車両基本テーブルEntity
        /// </summary>
        public TVWL011TDTO VehicleInfo { get; set; }

        /// <summary>
        /// おもてなし_顧客基本テーブルEntity
        /// </summary>
        public TVWL010TDTO CustomerInfo { get; set; }

        /// <summary>
        /// 来訪リストテーブルEntityList
        /// </summary>
        public List<TVWL101TDTO> PlanInfoList { get; set; }

        /// <summary>
        /// 徒歩フラグ（0：徒歩でない、1：徒歩）
        /// </summary>
        public string FgToho { get; set; }

        /// <summary>
        /// 再来店フラグ
        /// </summary>
        public string FgSraiten { get; set; }

        /// <summary>
        /// 前回来店日時
        /// </summary>
        public DateTime? DtZraiten { get; set; }

        /// <summary>
        /// 通知処理する通知IDのリスト
        /// </summary>
        public string[] TutiIds { get; set; }

        #region STEP1廃止
        
        ///// <summary>
        ///// 来店通知_車両テーブルEntity
        ///// </summary>
        //public TVWL202TDTO VehicleInfo { get; set; }

        ///// <summary>
        ///// 来店通知_顧客テーブルEntity
        ///// </summary>
        //public TVWL203TDTO CustomerInfo { get; set; }

        ///// <summary>
        ///// 来店通知_予定テーブルEntity
        ///// </summary>
        //public TVWL204TDTO PlanInfo { get; set; }

        ///// <summary>
        ///// 来店通知_eケアテーブルEntityリスト
        ///// </summary>
        //public List<TVWL205TDTO> EcareInfos { get; set; }
        #endregion

    }
}
