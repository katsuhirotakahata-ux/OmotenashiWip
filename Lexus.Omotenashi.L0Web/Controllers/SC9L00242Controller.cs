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
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 特徴、行先登録 ポップアップコントロール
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

        /// <summary>
        /// 来店表示(管理モニター)
        /// </summary>
        private const string PARENT_RAITENHYOJI = "1";

        /// <summary>
        /// 来店詳細
        /// </summary>
        private const string PARENT_RAITENSHOSAI = "2";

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
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = Request.Params["displayMode"];
                this.Model.CdKaisya = UserInfo.CdKaisya;
                this.Model.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
                string parmaCamaraList = Request.Params["CameraList"];

                decimal cdRtt = 0;
                decimal.TryParse(Request.Params["RaitenTutiId"], out cdRtt);
                this.Model.CdRtt = cdRtt;

                string[] jamaraList = null;
                if (!string.IsNullOrWhiteSpace(parmaCamaraList))
                {
                    jamaraList = parmaCamaraList.Split(',');
                }

                // アバターアイコン取得
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                this.Model.AvatarIconList = l0SvcCon.FaceAuthenticationService.GetAvatarIconList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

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
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="displayMode">ディスプレイモード</param>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <param name="kaoTutiIdList">顔通知IDリスト</param>
        /// <returns></returns>
        public ActionResult ReloadFaceArea(decimal cdRtt, string displayMode, string[] cameraList, decimal[] kaoTutiIdList)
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
                // 来店通知へ未紐付けの顔データを取得
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                var facelist = l0SvcCon.FaceAuthenticationService.GetUnLinkedFaceInfoList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);

                if (kaoTutiIdList != null)
                {
                    facelist = facelist.Where(t => !kaoTutiIdList.Any(p => p == t.CdKaotuti)).ToList();
                }

                SC9L00242FaceAreaData data = new SC9L00242FaceAreaData
                {
                    FaceChipList = facelist
                };

                if (displayMode == PARENT_RAITENSHOSAI)
                {
                    // 来店詳細画面の場合

                    List<FaceChipData> linkedFaceList = new List<FaceChipData>();
                    linkedFaceList = l0SvcCon.FaceAuthenticationService.GetLinkedFaceInfoList(cdRtt);

                    // 来店詳細から通知される顔通知リストを確認し、来店通知に紐付いていた顔が
                    // 紐付け解除されたかを確認する
                    // 紐付が解除されていた顔は、顔通知リストへ表示する
                    if (kaoTutiIdList != null && linkedFaceList != null)
                    {
                        foreach (var faceChip in linkedFaceList)
                        {
                            if (faceChip.CdKaotuti == 0)
                            {
                                continue;
                            }

                            bool addFlag = true;
                            foreach (var kaoTutiId in kaoTutiIdList)
                            {
                                if (kaoTutiId == faceChip.CdKaotuti)
                                {
                                    addFlag = false;
                                    break;
                                }
                            }
                            if (addFlag == true)
                            {
                                data.FaceChipList.Add(faceChip);
                            }
                        }
                    }
                    else if (kaoTutiIdList == null && linkedFaceList != null)
                    {
                        // 来店詳細から通知される顔通知リストが空の場合は、
                        // 来店通知に紐付く顔を全て顔通知リストに表示する
                        foreach (var faceChip in linkedFaceList)
                        {
                            if (faceChip.CdKaotuti != 0)
                            {
                                data.FaceChipList.Add(faceChip);
                            }
                        }
                    }
                }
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
        /// <param name="displayMode">画面表示モード</param>
        /// <param name="kaoTutiIdList">顔通知IDリスト</param>
        /// <returns></returns>
        public ActionResult ReloadLinkedFaceInfo(decimal cdRtt, string displayMode, decimal[] kaoTutiIdList)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:cdRtt=[{0}])", cdRtt);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                // 来店通知IDに紐付くデータを設定
                this.Model.LinkedFaceChipDataList = l0SvcCon.FaceAuthenticationService.GetLinkedFaceInfoList(cdRtt);

                // 来店表示(管理モニター)
                if (displayMode == PARENT_RAITENHYOJI)
                {
                    // D&Dにて受け取った顔通知IDに紐付くデータを追加
                    if (kaoTutiIdList != null)
                    {
                        if (this.Model.LinkedFaceChipDataList == null)
                        {
                            List<FaceChipData> dataList = new List<FaceChipData>();
                            this.Model.LinkedFaceChipDataList = dataList;
                        }
                        List<FaceChipData> ddFaceChipData = l0SvcCon.SC9L00242Service.GetKaotutiIdData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt, kaoTutiIdList);
                        this.Model.LinkedFaceChipDataList.AddRange(ddFaceChipData);
                    }
                }
                // 来店詳細
                else if (displayMode == PARENT_RAITENSHOSAI)
                {
                    bool addFlag = false;
                    if (kaoTutiIdList != null)
                    {
                        // 来店通知IDに紐付くデータを取得
                        List<FaceChipData> dataList = new List<FaceChipData>();
                        List<FaceChipData> ddFaceChipData = l0SvcCon.SC9L00242Service.GetKaotutiIdData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt, kaoTutiIdList);

                        // 来店詳細から受け取った顔通知リストの順に顔データを特徴エリアに追加する
                        foreach (var kaoTutiId in kaoTutiIdList)
                        {
                            // 来店通知に紐付け済みデータの中に、指定の顔通知IDのデータがある場合、追加する
                            foreach (var faceChip in this.Model.LinkedFaceChipDataList)
                            {
                                if (faceChip.CdKaotuti == kaoTutiId)
                                {
                                    dataList.Add(faceChip);
                                    addFlag = true;
                                    break;
                                }
                            }
                            if (addFlag == false)
                            {
                                // 紐付け済みデータに無い場合、来店通知に未紐付けのデータを追加する
                                // (データは顔通知IDを元に取得したデータを利用する)
                                FaceChipData addFaceChip = new FaceChipData();

                                foreach (var faceChip in ddFaceChipData)
                                {
                                    if (faceChip.CdKaotuti == kaoTutiId)
                                    {
                                        addFaceChip = faceChip;
                                        break;
                                    }
                                }

                                dataList.Add(addFaceChip);
                            }
                            addFlag = false;
                        }
                        this.Model.LinkedFaceChipDataList = dataList;
                    }
                    else
                    {
                        // 来店詳細から受け取った顔通知リストが空の場合は、
                        // 特徴エリアは何も表示しない
                        this.Model.LinkedFaceChipDataList = new List<FaceChipData>();
                    }
                }

                this.Model.CdKaisya = UserInfo.CdKaisya;
                this.Model.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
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
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public ActionResult ReloadTenpoFloorInfo(decimal cdRtt)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen);
                List<TenpoFloorModel> infoList = l0SvcCon.TenpoFloorService.GetTFloorInfo(cp);
                string tareaCd = l0SvcCon.SC9L00242Service.GetTareaCd(cdRtt);

                Model.tAreaCd = tareaCd;
                Model.TenpoFloorList = infoList;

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
        /// 登録更新
        /// </summary>
        /// <param name="data">画面情報</param>
        /// <returns></returns>
        public string Update(SC9L00242Model data)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                if (data == null)
                {
                    Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    throw new ArgumentException("Invalid value of argument [data]");
                }

                string param = string.Format("(param:cdRtt=[{0}])", data.CdRtt);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                if (data.CdRtt == 0)
                {
                    Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    throw new ArgumentException("Invalid value of argument [data.CdRtt]");
                }

                // 顔チップリストを更新
                VisitNoticeLinkedFaceData faceData = new VisitNoticeLinkedFaceData();
                faceData.CdRtt = data.CdRtt;
                if (data.LinkedFaceChipDataList == null)
                {
                    faceData.FaceChipList = new List<FaceChipData>();
                }
                else
                {
                    faceData.FaceChipList = data.LinkedFaceChipDataList;
                }
                l0SvcCon.FaceAuthenticationService.UpdateLinkedFaceInfo(faceData);

                // 店内行先エリアコードと行先フロアコードを更新
                l0SvcCon.SC9L00242Service.UpdateTAreaCdAndTFloorCd(data.CdRtt, data.tAreaCd, data.tFloorCd);

                // PUSH送信
                Dictionary<string, string> Params = new Dictionary<string, string>();
                SendNotify("2150", UserInfo.CdKaisya, UserInfo.CdSyozoTen, Params);

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return "({" + "\"ResultCode\":" + "\"OK\"" + "})";
            }
            catch (ApplicationException appEx)
            {
                Log.Error(appEx);
                Log.Error(appEx.StackTrace);
                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return "({" + "\"ResultCode\":" + "\"7000\"" + ",\"Message\":\"" + Message[Msg.MSG20115001] + "\"" + "})";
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

                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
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

        /// <summary>
        /// グルーピング表示可
        /// </summary>
        public bool HasFaceGroup(string GroupId)
        {
            var result = false;
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                result = l0SvcCon.SC9L00242Service.HasGroupFace(UserInfo.CdKaisya, UserInfo.CdSyozoTen, GroupId);
                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            return result;
        }

        #endregion


        #region 非公開関数
        /// <summary>
        /// 通知送信処理
        /// </summary>
        private void SendNotify(string pushId, string KaisyaCd, string TenpoCd, Dictionary<string, string> param)
        {
            try
            {
                // 通知送信
                L0ServiceContext context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                context.GeneralPurposeNotification.Notify(KaisyaCd, TenpoCd, pushId, param);
                Log.Info(String.Format("Push Notify Send Complete (Id:" + pushId + ")"));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("Push Notify Send Err pushId:{0}, FuncId:{1}, UserID:{2}, ErrMsg:{3}, StackTrace:{4}", pushId, FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
        }
        #endregion
    }
}
