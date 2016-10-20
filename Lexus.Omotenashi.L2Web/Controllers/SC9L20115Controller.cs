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
                //this.Model.VisitAreaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "1", new string[] {"A", "B"});

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                Log.Info(" 初期表示処理 終了");

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 来店エリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadVisitArea(string areaType, string[] cameraList)
        {
            try
            {
                Log.Info(" 来店エリア（部分更新）取得 開始");
                this.Model.VisitAreaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, areaType, cameraList);
                Log.Info(" 来店エリア（部分更新）取得 終了");
                return PartialView("_NotifyVisitList", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 店内エリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadStoreArea(string areaType, string[] cameraList)
        {



            return new EmptyResult();
        }

        /// <summary>
        /// 店内エリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadCloseArea(string areaType, string[] cameraList)
        {



            return new EmptyResult();
        }

        /// <summary>
        /// 店内エリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadDeleteArea(string areaType, string[] cameraList)
        {



            return new EmptyResult();
        }



        #endregion
    }
}
