using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleCondition;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_予約情報モデル
    /// </summary>
    public class SC9L00243Reservation : BaseModel
    {
        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 来店時刻(hh:mm)
        /// </summary>
        public string TmComstore { get; set; }

        /// <summary>
        /// 担当TS
        /// </summary>
        public string TantoTs { get; set; }

        /// <summary>
        /// 目的動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeM { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        public string KbUmatigaisyutu { get; set; }

        /// <summary>
        /// 休憩外出フラグ（0:休憩外出でない、1:休憩外出である）
        /// </summary>
        public string FgKyukeigaisyutu { get; set; }

        /// <summary>
        /// 受付時戻り予定日時
        /// </summary>
        public string DtUmodori { get; set; }

        /// <summary>
        /// 待ち外出表示有無
        /// </summary>
        public bool IsWaitOutView { get; set; }

        /// <summary>
        /// 明細部
        /// </summary>
        public List<SC9L00243ReservationDetail> Detail { get; set; }

        /// <summary>
        /// 作業進捗
        /// </summary>
        public WorkSequence WorkSequence { get; set; }

        /// <summary>
        /// 来店目的にサービスが含まれるかどうかを判定する
        /// </summary>
        /// <returns>true/false</returns>
        public bool ConteintsService()
        {

            bool result = false;
            foreach (SC9L00243ReservationDetail detail in Detail)
            {
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.Service.Equals(detail.CdUmokuteki))
                {
                    result = true;
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// 作業進捗を表示するかどうかを判定する
        /// </summary>
        /// <returns>true/false</returns>
        public bool IsViewWorkSequence()
        {
            // 作業進捗管理を実施しない場合
            if (L0Constant.TVWL003MConst.L0.WorkProgressManageKbn.Off.Equals(KbWorkProgressManage))
            {
                return false;
            }

            bool result = false;
            foreach (SC9L00243ReservationDetail detail in Detail)
            {
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.Service.Equals(detail.CdUmokuteki)
                    || L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(detail.CdUmokuteki))
                {
                    result = true;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// 予約内容を黄色で表示するかを判定する
        /// </summary>
        /// <returns>true/false</returns>
        public bool IsYellowTitle()
        {

            bool result = false;

            // 目的未設定
            if (Detail.Count == 0)
            {
                result = true;
            }
            else
            {
                foreach (SC9L00243ReservationDetail detail in Detail)
                {
                    // 洗車来店か目的未設定を含んでいたら予約内容を黄色で表示
                    if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit.Equals(detail.CdUmokuteki)
                        || L2Constant.TVWL221MConst.CD_MOKUTEKI.VisitPurposeNotSet.Equals(detail.CdUmokuteki))
                    {
                        result = true;
                        break;
                    }
                }
            }

            return result;
        }
        
        /// <summary>
        /// 洗車管理有無区分
        /// </summary>
        public string KbWashManage { get; set; }

        /// <summary>
        /// 作業進捗管理有無区分
        /// </summary>
        public string KbWorkProgressManage { get; set; }
    }
}