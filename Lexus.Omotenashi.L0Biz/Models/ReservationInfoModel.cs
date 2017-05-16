using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class ReservationInfoModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ReservationInfoModel()
        {
        }

        /// <summary>
        /// 施設予約情報で初期化
        /// </summary>
        /// <param name="dto"></param>
        public ReservationInfoModel(DataTable dto)
        {
            CdTarea = dto.Rows[0]["CD_TAREA"].ToString();
            MjTableno = dto.Rows[0]["MJ_TABLENO"].ToString();
            CdYoyaku = (decimal)dto.Rows[0]["CD_YOYAKU"];
            CdRtt = (decimal)dto.Rows[0]["CD_RTT"];
            KnOkyakuse = dto.Rows[0]["KN_OKYAKUSE"].ToString();
            KnOkyakume = dto.Rows[0]["KN_OKYAKUME"].ToString();
            KjOkyakum = dto.Rows[0]["KJ_OKYAKUM"].ToString();
            MjMoku = dto.Rows[0]["MJ_MOKUA"].ToString();
            DdKaisi = dto.Rows[0]["DD_KAISI"].ToString();
            DtKaisi = dto.Rows[0]["DT_KAISI"].ToString();
            DdSyuryo = dto.Rows[0]["DD_SYURYO"].ToString();
            DtSyuryo = dto.Rows[0]["DT_SYURYO"].ToString();
        }
        

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        public string MjTableno { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 通知用来店目的名称(AppleWatch)
        /// </summary>
        public string MjMoku { get; set; }

        /// <summary>
        /// 利用開始日
        /// </summary>
        public string DdKaisi { get; set; }

        /// <summary>
        /// 利用開始時刻
        /// </summary>
        public string DtKaisi { get; set; }

        /// <summary>
        /// 利用終了日
        /// </summary>
        public string DdSyuryo { get; set; }

        /// <summary>
        /// 利用終了時刻
        /// </summary>
        public string DtSyuryo { get; set; }
    }
}
