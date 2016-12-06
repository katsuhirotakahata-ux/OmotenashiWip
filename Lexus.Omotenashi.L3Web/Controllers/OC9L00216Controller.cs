using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00216Controller : BaseController<OC9L00216Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00216Controller()
            : base(new OC9L00216Model())
        {
        }

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "OC9L00216";

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, decimal cdRtt, decimal chipNo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rttId:{2}, chipNo:{3}", cdKaisya, cdTenpo, cdRtt, chipNo));

            try
            {
                // 表示項目を取得する
                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.Context);
                Model = L0Service.OC9L00216.GetTeicyaJissekiInfo(cdKaisya, cdTenpo, cdRtt, chipNo);
                // 顔画像パス基準位置設定取得
                ViewBag.FaceCameraImagePathBase = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE];
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return View(Model);
        }

        /// <summary>
        /// 呈茶指示登録APIを呼び出すメソッド
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="aData">呈茶指示データクラス</param>
        /// <returns>処理結果</returns>
        public object SetSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo aData)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}", kaisyaCd, tenpoCd));

            string err = "OK";
            try
            {
                // トランザクション開始
                this.Context.Start();

                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.Context);
                int ret = L0Service.TeicyaService.SetSiji(kaisyaCd, tenpoCd, new ServingInstructInfo[] { aData });

                // コミット
                this.Context.Success();

                // PUSH通知
                SendNotify4020(kaisyaCd, tenpoCd, aData.rttCd.ToString(), aData.chipNo.ToString());

            }
            catch (ArgumentException ex)
            {
                err = "引数エラー:" + ex.Message;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                err = "アプリエラー:" + ex.Message;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                err = "例外エラー:" + ex.Message;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(err);
        }

        /// <summary>
        /// 呈茶実績登録APIを呼び出すメソッド
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="aData">呈茶実績データクラス</param>
        /// <returns>処理結果</returns>
        public object SetJisseki(string kaisyaCd, string tenpoCd, ServingResultInfo aData)
        {
            string err = "OK";
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}", kaisyaCd, tenpoCd));

            int ret = 0;
            try
            {
                // トランザクション開始
                this.Context.Start();

                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.Context);

                if (aData.CustomerInfoArray == null)
                    aData.CustomerInfoArray = new CustomerInfoArray[]{};

                ret = L0Service.TeicyaService.SetJisseki(kaisyaCd, tenpoCd, aData);

                // コミット
                this.Context.Success();

                // PUSH通知
                SendNotify4020(kaisyaCd, tenpoCd, aData.RttCd.ToString(), aData.RchipNo.ToString());

            }
            catch (ArgumentException ex)
            {
                err = "引数エラー:" + ex.Message;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                err = "アプリエラー:" + ex.Message;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                err = "例外エラー:" + ex.Message;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(err);
        }

        
        /// <summary>
        /// プッシュ通知送信処理
        /// </summary>
        private void SendNotify4020(string KaisyaCd, string TenpoCd, string rttCd, string ChipNo) 
        {
            var param = new Dictionary<string, string>();
            param["kaisyaCd"] = KaisyaCd;
            param["tenpoCd"] = TenpoCd;
            param["rttCd"] = rttCd;
            param["ChipNo"] = ChipNo;
            SendNotify("4020", KaisyaCd, TenpoCd, param);
        }
        /// <summary>
        /// プッシュ通知送信処理
        /// </summary>
        private void SendNotify(string pushId,string KaisyaCd, string TenpoCd, Dictionary<string, string> param)
        {
            try
            {
                // 通知送信
                L0ServiceContext context = new L0ServiceContext(FUNC_ID);
                context.GeneralPurposeNotification.Notify(KaisyaCd, TenpoCd, pushId, param);
                Log.Info(String.Format("Push Notify Send Complete (Id:" + pushId + ")"));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("Push Notify Send Err pushId:{0}, FuncId:{1}, UserID:{2}, ErrMsg:{3}, StackTrace:{4}", pushId, FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
        }

    }
}
