using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 顧客車両情報検索コントロール
    /// </summary>
    public class SC9L00242Controller : BaseController<SC9L00242Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00242Controller()
            : base(new SC9L00242Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L00242";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = Request.Params["displayMode"];

                string parmaCamaraList = Request.Params["CameraList"];

                decimal cdRtt = 0;
                decimal.TryParse(Request.Params["RaitenTutiId"], out cdRtt);
                this.Model.CdRtt = cdRtt;

                string[] jamaraList = null;
                if (!string.IsNullOrWhiteSpace(parmaCamaraList))
                {
                    jamaraList = parmaCamaraList.Split(',');
                }

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 顔認識エリアのリロード処理
        /// </summary>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns></returns>
        public ActionResult ReloadFaceArea(string[] cameraList, decimal[] kaoTutiIdList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID);
                var facelist = l0SvcCon.FaceAuthenticationService.GetUnLinkedFaceInfoList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);

                SC9L00242FaceAreaData data = new SC9L00242FaceAreaData
                {
                    FaceChipList = facelist.Where(t => !kaoTutiIdList.Any(p => p == t.CdKaotuti)).ToList()
                };

                this.Model.FaceAreaData = data;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_FaceList", this.Model);
        }

        /// <summary>
        /// 紐付け済みのデータ更新
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="kaoTutiIdList">顔通知IDリスト</param>
        /// <returns></returns>
        public ActionResult ReloadLinkedFaceInfo(decimal cdRtt, decimal[] kaoTutiIdList)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:cdRtt=[{0}])", cdRtt);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 来店通知IDに紐付くデータを設定
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID);
                this.Model.LinkedFaceChipDataList = l0SvcCon.FaceAuthenticationService.GetLinkedFaceInfoList(cdRtt);

                // D&Dにて受け取った顔通知IDに紐付くデータを設定
                List<FaceChipData> ddFaceChipData = l0SvcCon.SC9L00242Service.GetKaotutiIdData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt, kaoTutiIdList);
                this.Model.LinkedFaceChipDataList.AddRange(ddFaceChipData);

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return PartialView("_Detail", Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 店内フロア一覧更新
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public ActionResult ReloadTenpoFloorInfo()
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID);
                //CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen); //NTPS殿API取り込み後コメントアウト解除
                //l0SvcCon.TenpoFloorService.GetTFloorInfo(cp); //NTPS殿API取り込み後コメントアウト解除

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return PartialView("_Ikisaki", Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 顔グループ展開
        /// </summary>
        /// <param name="GroupId"></param>
        /// <returns></returns>
        public ActionResult OpenFaceGroup(string GroupId)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID);
                var list = l0SvcCon.SC9L00242Service.GetGroupFaceInfoList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, GroupId);
                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                if (list.Count == 1)
                {
                    throw new Exception();
                }
                return PartialView("_FaceGroup", list);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }


        #endregion
    }
}
