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
        public ReservationInfoModel(DataRow dr)
        {
            if (!(dr["CD_TAREA"] is DBNull))
            {
                CdTarea = dr["CD_TAREA"].ToString();
            }
            if (!(dr["MJ_TABLENO"] is DBNull))
            {
                MjTableno = dr["MJ_TABLENO"].ToString();
            }
            if (!(dr["CD_YOYAKU"] is DBNull))
            {
                CdYoyaku = (decimal)dr["CD_YOYAKU"];
            }
            if (!(dr["CD_RTT"] is DBNull))
            {
                CdRtt = (decimal)dr["CD_RTT"];
            }
            if (!(dr["KN_OKYAKUSE"] is DBNull))
            {
                KnOkyakuse = dr["KN_OKYAKUSE"].ToString();
            }
            if (!(dr["KN_OKYAKUME"] is DBNull))
            {
                KnOkyakume = dr["KN_OKYAKUME"].ToString();
            }
            if (!(dr["KJ_OKYAKUM"] is DBNull))
            {
                KjOkyakum = dr["KJ_OKYAKUM"].ToString();
            }
            if (!(dr["DD_KAISI"] is DBNull))
            {
                MjMoku = dr["DD_KAISI"].ToString();
            }
            if (!(dr["DD_KAISI"] is DBNull))
            {
                DdKaisi = dr["DD_KAISI"].ToString();
            }
            if (!(dr["DT_KAISI"] is DBNull))
            {
                DtKaisi = dr["DT_KAISI"].ToString();
            }
            if (!(dr["DD_SYURYO"] is DBNull))
            {
                DdSyuryo = dr["DD_SYURYO"].ToString();
            }
            if (!(dr["DT_SYURYO"] is DBNull))
            {
                DtSyuryo = dr["DT_SYURYO"].ToString();
            }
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
