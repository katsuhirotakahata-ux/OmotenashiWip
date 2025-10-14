using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の作業状況を扱うクラス
    /// </summary>
    public class OC9L00214Model
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00214Model()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepositoryDto(OC9L00214DTO para)
        {
            if (para.mjMokuteki != null) 
            {
                // 来店通知来店目的名称には目的が複数ある場合は'/'区切りで登録されているため先頭を表示する
                string[] wMokuteki = para.mjMokuteki.Split('/');
                if (wMokuteki.Length > 0)
                    this.mjMokuteki = wMokuteki[0];
            }

            this.mjNyusyukko = para.mjNyusyukko;
            this.DtDelivery = para.ddModori;
            this.TmDelivery = para.tmModori;
            this.answerSC = para.kjSyainmei;
            this.DaisyaName = para.MjDaisyaName;
            this.DaisyaAddNumber = para.kjDaisyaRikuun + " " + para.kbDaisyaSyasyu + " " + para.cdDaisyaGyotai + " " + para.noDaisyaNo;

            DateTime deliveryDate = DateTime.MaxValue; // 引渡日
            DateTime.TryParseExact(para.ddModori, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out deliveryDate);

            DateTime now = DateTime.Now;
            DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0); // 当日
            Boolean nextDayFlag = false; // 日跨ぎ判定(日を跨いだ場合: true、跨がない場合: false)

            // 来店目的「サービス」かつ車両の作業ステータス「整備完了」、引渡日が当日以降となる場合
            if (para.CdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&
                para.CdStatusWork == L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE &&
                today < deliveryDate)
            {
                nextDayFlag = true;
            }

            this.workStatus = ConvUtil.GetWorkStatusText(para.CdUmokuteki, para.CdStatusWork, nextDayFlag);
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? rttCd { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 入出庫名称
        /// </summary>
        public string mjNyusyukko { get; set; }

        /// <summary>
        /// 代車 (型式、色)
        /// </summary>
        public string DaisyaName { get; set; }

        /// <summary>
        /// 代車 (登録No)
        /// </summary>
        public string DaisyaAddNumber { get; set; }

        /// <summary>
        /// 代車 (場所)
        /// </summary>
        public string DaisyaPlace { get; set; }

        /// <summary>
        /// 引渡し日
        /// </summary>
        public string DtDelivery { get; set; }

        /// <summary>
        /// 引渡し時間
        /// </summary>
        public string TmDelivery { get; set; }

        /// <summary>
        /// 作業状況
        /// </summary>
        public string workStatus { get; set; }

        /// <summary>
        /// 応対SC
        /// </summary>
        public string answerSC { get; set; }


    }
}
