using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店目的
    /// </summary>
    public class PurposeModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PurposeModel()
        {
        }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        public string CdSmbYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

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
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// 来店日(yyyyMMdd)
        /// </summary>
        public string DdRaiten { get; set; }

        /// <summary>
        /// 来店時間(HHmm)
        /// </summary>
        public string TmRaiten { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 変更前来店目的コード
        /// </summary>
        public string CdMokutekiOld { get; set; }

        /// <summary>
        /// 来店目的名称(AppleWatch用)
        /// </summary>
        public string MjMokua { get; set; }

        /// <summary>
        /// 来店目的名称(PC用)
        /// </summary>
        public string MjMokup { get; set; }

        /// <summary>
        /// 待ち外出区分（1:待ち、2:外出）
        /// </summary>
        public string KbMatigaisyutu { get; set; }

        /// <summary>
        /// 休憩外出フラグ（0:休憩外出でない、1:休憩外出である）
        /// </summary>
        public string FgKyukeigaisyutu { get; set; }

        /// <summary>
        /// 外出の戻り予定日(yyyyMMdd)
        /// </summary>
        public string DdModori { get; set; }

        /// <summary>
        /// 外出の戻り予定時間(HHmm)
        /// </summary>
        public string TmModori { get; set; }

        /// <summary>
        /// 駐車場利用の戻り予定日(yyyyMMdd)
        /// </summary>
        public string DdPModori { get; set; }

        /// <summary>
        /// 駐車場利用の戻り予定時間(HHmm)
        /// </summary>
        public string TmPModori { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        public string MjMem { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string KbDelete { get; set; }

        /// <summary>
        /// 登録元区分
        /// </summary>
        public string KbTorokmot { get; set; }

        /// <summary>
        /// サービスの情報
        /// </summary>
        public PurposeServiceModel Service { get; set; }

        /// <summary>
        /// 商談情報リスト
        /// </summary>
        public List<SyameiModel> SyoudanList { get; set; }

        /// <summary>
        /// 施設予約リスト
        /// </summary>
        public List<FacilityReservationModel> FacilityReservationList { get; set; }
    }
}
