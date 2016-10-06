using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20115Controller : BaseController<SC9L20115Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20115Controller()
            : base(new SC9L20115Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20115";

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店表示(管理モニター)画面表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                Log.Info(" 初期表示処理 開始");

                // モデル作成
                this.Model = this.Context.SC9L20115Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, FUNC_ID, UserInfo.CdSyain);
                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //List<SelectListItem> selectList = new List<SelectListItem>();

                //foreach (var item in this.Model.raitenmokutekiList)
                //{
                //    selectList.Add(new SelectListItem { Text = item.MjMoku, Value = item.CdMokuteki });
                //}
                //ViewData["visitPurposeSel"] = selectList;
                //int i = 0;
                //foreach (var item in this.Model.raitenInfoList) {
                //    i++;
                //    if (!string.IsNullOrEmpty(item.CdMokuteki))
                //    {
                //        ViewData["visitPurposeSel" + i] = item.CdMokuteki;
                //    }
                //    else
                //    {
                //        ViewData["visitPurposeSel" + i] = "";
                //    }
                //}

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
    }
}
