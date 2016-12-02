using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;


namespace Lexus.Omotenashi.L1Web.Controllers
{
    public class SC9L10101Controller : BaseController<SC9L10101Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L10101Controller()
            : base(new SC9L10101Model())
        {

        }

        #endregion

        public ActionResult Index(string date)
        {
            if (string.IsNullOrEmpty(date)) {
                DateTime today = DateTime.Now;
                date = today.ToString("yyyyMMdd");
            }
            try
            {
                Log.Info(" 初期表示処理 開始");
                // 表示用データ取得
                this.Model = this.Context.SC9L10101Service.GetReservationData(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, date);

                Log.Info(" 初期表示処理 終了");
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }
    }
}
