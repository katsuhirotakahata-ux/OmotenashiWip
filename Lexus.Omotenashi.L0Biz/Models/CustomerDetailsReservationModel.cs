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
    /// 顧客詳細の予約情報を扱うクラス
    /// </summary>
    public class CustomerDetailsReservationModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsReservationModel()
        {
        }

        /// <summary>
        /// 予約情報DTOで初期化
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="nyusyukkoDict"></param>
        /// <param name="ukestCd"></param>
        public CustomerDetailsReservationModel(ReservationDTO dto, Dictionary<string, string> nyusyukkoDict, string ukestCd = null)
        {
            CdYoyaku = decimal.Parse(dto.CdYoyaku);
            CdKaisya = dto.CdKaisya;
            CdTenpo = dto.CdTenpo;
            DtYoyaku = dto.DtYoyaku;
            TmYotei = dto.TmYotei;
            CdSmbYoyaku = dto.CdSmbyoyaku;
            CdMokuteki = dto.CdMokuteki;
            MjMokuP = dto.MjMokup;
            CdNyusyukko = dto.CdNyushukko;
            if (!string.IsNullOrEmpty(CdNyusyukko) && nyusyukkoDict.ContainsKey(CdNyusyukko))
            {
                MjNyusyukko = nyusyukkoDict[CdNyusyukko];
            }
            MjDaisyame = dto.MjDaisyame;
            MjMem = dto.MjMem;
            CdStatus = dto.CdStatus;
            if (!string.IsNullOrEmpty(dto.CdVcl))
            {
                CdVcl = decimal.Parse(dto.CdVcl);
            }
            if (!string.IsNullOrEmpty(dto.CdCstmr))
            {
                CdCstmr = decimal.Parse(dto.CdCstmr);
            }
            if (!string.IsNullOrEmpty(dto.CdRtt))
            {
                CdRtt = decimal.Parse(dto.CdRtt);
            }
            if (!string.IsNullOrEmpty(dto.CdTodoid))
            {
                CdTodoId = decimal.Parse(dto.CdTodoid);
            }
            DdHkYotei = dto.DdHkyotei;
            TmHkYotei = dto.TmHkyotei;
            DdSgyoed = dto.DdSgyoed;
            TmSgyoed = dto.TmSgyoed;
            
            KbLYoyaku = dto.KbLyoyaku;
            Checked = (ukestCd != CD_UKEST_DONE || CdRtt != 0);
            OriginalDtYoyaku = dto.DtYoyaku;
            OriginalTmYotei = dto.TmYotei;
            OriginalCdMokuteki = dto.CdMokuteki;
        }

        /// <summary>
        /// 受付完了の受付ステータス
        /// </summary>
        private const string CD_UKEST_DONE = "30";

        /// <summary>
        /// 予約情報DTOを取得します。
        /// </summary>
        /// <returns></returns>
        public ReservationDTO GetReservationDTO()
        {
            ReservationDTO dto = new ReservationDTO();
            dto.CdYoyaku = (CdYoyaku == 0) ? string.Empty : CdYoyaku.ToString();
            dto.CdKaisya = CdKaisya;
            dto.CdTenpo = CdTenpo;
            dto.DtYoyaku = DtYoyaku ?? string.Empty;
            dto.TmYotei = string.IsNullOrEmpty(TmYotei) ? "0000" : TmYotei;
            dto.CdMokuteki = CdMokuteki ?? string.Empty;
            dto.MjMokup = MjMokuP ?? string.Empty;
            dto.CdNyushukko = CdNyusyukko ?? string.Empty;
            dto.MjMem = MjMem ?? string.Empty;
            dto.CdVcl = (CdVcl == 0) ? string.Empty : CdVcl.ToString();
            dto.CdCstmr = (CdCstmr == 0) ? string.Empty : CdCstmr.ToString();
            dto.CdRtt = (CdRtt == 0) ? string.Empty : CdRtt.ToString();
            dto.CdTodoid = (CdTodoId == 0) ? string.Empty : CdTodoId.ToString();
            dto.DdSgyoed = DdSgyoed ?? string.Empty;
            dto.TmSgyoed = TmSgyoed ?? string.Empty;
            return dto;
        }

        /// <summary>
        /// 予約情報Modelを取得します。
        /// </summary>
        /// <returns></returns>
        public ReservationModel GetReservationModel()
        {
            ReservationModel model = new ReservationModel();
            model.CdYoyaku = (CdYoyaku == 0) ? string.Empty : CdYoyaku.ToString();
            model.MjMokup = MjMokuP ?? string.Empty;
            model.CdMokuteki = CdMokuteki ?? string.Empty;
            model.DtYoyaku = DtYoyaku ?? string.Empty;
            model.TmYotei = string.IsNullOrEmpty(TmYotei) ? "0000" : TmYotei;
            model.MjMem = MjMem ?? string.Empty;
            model.CdTodoid = CdTodoId.ToString();
            model.DdSgyoed = DdSgyoed ?? string.Empty;
            model.TmSgyoed = TmSgyoed ?? string.Empty;
            return model;
        }

        /// <summary>
        /// 予約ID
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuId")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "tenpoCd")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuDate")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約時刻
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuTime")]
        public string TmYotei { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [JsonProperty(PropertyName = "smbYoyakuId")]
        public string CdSmbYoyaku { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [JsonProperty(PropertyName = "mokutekiCd")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PCモニタ)
        /// </summary>
        [JsonProperty(PropertyName = "mokutekiNamePc")]
        public string MjMokuP { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [JsonProperty(PropertyName = "nyusyukkoCd")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 入出庫区分名
        /// </summary>
        [JsonProperty(PropertyName = "nyusyukkoName")]
        public string MjNyusyukko { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [JsonProperty(PropertyName = "daisyaName")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [JsonProperty(PropertyName = "memo")]
        public string MjMem { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [JsonProperty(PropertyName = "status")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [JsonProperty(PropertyName = "vclCd")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "cstmrCd")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [JsonProperty(PropertyName = "rttCd")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 利用者顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "userCstmrCd")]
        public decimal CdUserCstmr { get; set; }

        /// <summary>
        /// ToDoID
        /// </summary>
        [JsonProperty(PropertyName = "todoId")]
        public decimal CdTodoId { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        [JsonProperty(PropertyName = "deliveryDate")]
        public string DdHkYotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [JsonProperty(PropertyName = "deliveryTime")]
        public string TmHkYotei { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [JsonProperty(PropertyName = "workEndDate")]
        public string DdSgyoed { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [JsonProperty(PropertyName = "workEndTime")]
        public string TmSgyoed { get; set; }

        /// <summary>
        /// L予約フラグ
        /// </summary>
        [JsonProperty(PropertyName = "lYoyakuFlag")]
        public string KbLYoyaku { get; set; }

        /// <summary>
        /// 新規作成フラグ
        /// </summary>
        [JsonProperty(PropertyName = "newRowFlag")]
        public string KbNewRow { get; set; }

        /// <summary>
        /// チェック
        /// </summary>
        [JsonProperty(PropertyName = "checked")]
        public bool Checked { get; set; }

        /// <summary>
        /// 元の予約年月日
        /// </summary>
        [JsonProperty(PropertyName = "originalYoyakuDate")]
        public string OriginalDtYoyaku { get; set; }

        /// <summary>
        /// 元の予約時刻
        /// </summary>
        [JsonProperty(PropertyName = "originalYoyakuTime")]
        public string OriginalTmYotei { get; set; }

        /// <summary>
        /// 元の来店目的コード
        /// </summary>
        [JsonProperty(PropertyName = "originalMokutekiCd")]
        public string OriginalCdMokuteki { get; set; }
    }
}
