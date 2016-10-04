using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20121Controller : BaseController<SC9L20121Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20121Controller()
            : base(new SC9L20121Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20121";

        /// <summary>
        /// 日時フォーマット
        /// </summary>
        private const string FMT_DT1 = "yyyyMMdd";

        /// <summary>
        /// 日時フォーマット
        /// </summary>
        private const string FMT_DT2 = "yyyy年MM月dd日";

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知履歴画面表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string selectedDate, string dateFlg)
        {
            try
            {
                Log.Info(" 初期表示処理 開始");
                string formatDate = "";
                if (string.IsNullOrEmpty(selectedDate))
                {
                    selectedDate = DateTime.Now.ToString(FMT_DT1);
                    formatDate = DateTime.Now.ToString(FMT_DT2) + "(" + GetWeek((int)DateTime.Now.DayOfWeek) + ")";
                }
                else {
                    DateTime sDate = DateTime.ParseExact(selectedDate, "yyyyMMdd", null);
                    if (dateFlg == "-1"){
                        sDate = sDate.AddDays(-1);
                    }
                    else if (dateFlg == "1")
                    {
                        sDate = sDate.AddDays(1);
                    } 
                    selectedDate = sDate.ToString(FMT_DT1);
                    formatDate = sDate.ToString(FMT_DT2) + "(" + GetWeek((int)sDate.DayOfWeek) + ")";
                }

                //this.Model = this.Context.SC9L20121Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, selectedDate);
                this.Model = this.Context.SC9L20121Service.GetInitData("01", "085", selectedDate);
                this.Model.selectedDate = selectedDate;
                this.Model.formatDate = formatDate;

                Log.Info(" 初期表示処理 終了");

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }
        #endregion

        #region 非公開関数

        private string GetWeek(int week) {
            string weekName = "";
            switch (week) {
                case 0:
                    weekName = "日";
                    break;
                case 1:
                    weekName = "月";
                    break;
                case 2:
                    weekName = "火";
                    break;
                case 3:
                    weekName = "水";
                    break;
                case 4:
                    weekName = "木";
                    break;
                case 5:
                    weekName = "金";
                    break;
                case 6:
                    weekName = "土";
                    break;
            }
            return weekName;
        }

        #endregion
    }
}
