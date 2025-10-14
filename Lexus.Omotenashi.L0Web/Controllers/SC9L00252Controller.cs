using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;


namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public class SC9L00252Controller : BaseController<SC9L00252Model>
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L00252";

        private const string OK = "0";
        private const string TERMINAL_ERR = "1";
        private const string SERVER_ERR = "2";

        #endregion

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00252Controller()
            : base(new SC9L00252Model())
        {
        }
        #endregion

        #region 共通関数
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter wcp = null;
        public CommonParameter cp 
        {
            get 
            {
                if (wcp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    wcp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                    return wcp;
                }
                else
                {
                    return wcp;
                }
            }
        }
        #endregion

        #region 初期処理
        /// <summary>
        /// 初期表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View(GetModel());
        }

        /// <summary>
        /// 洗車設定を取得
        /// </summary>
        /// <returns></returns>
        public ActionResult GetMasterData()
        {
            return Json(GetModel());
        }

        /// <summary>
        /// モデルを取得する
        /// </summary>
        /// <returns></returns>
        private SC9L00252Model GetModel() 
        {
            SC9L00252Model model = new SC9L00252Model();

            try
            {
                // 設定値を取得する
                cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

                // 洗車マスタ情報取得
                model = this.Context.SC9L00252Service.GetVehicleMaster(cp);

            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
            }
            return model;
        }
        #endregion

        #region 時間入力ポップアップ
        /// <summary>
        /// 時間設定画面取得
        /// </summary>
        /// <returns></returns>
        public ActionResult GetTimeView()
        {
            return PartialView("_SC9L00253");
        }
        #endregion

        #region 登録/通知
        /// <summary>
        /// コミット
        /// </summary>
        /// <returns></returns>
        public ActionResult Commit(SC9L00252Model model, List<SC9L00252WashWorkerNumber> WWN, List<SC9L00252WashTime> WT, SC9L00252SettingParameter SP)
        {

            try
            {
                Log.Trace(cp.TraceStart("SC9L00253 Commit"));

                this.Context.Start();

                L0ServiceContext L0Context = new L0ServiceContext(FUNC_ID, Context);

                // 設定値を取得する
                cp.GetSettingMaster(L3Constant.L03, L0Context);

                // 排他制御チェック  1:作業時間設定画面
                //                   2:作業人数設定画面
                //                   3:smbの引渡時間N分前
                //                   4:外出戻りの引渡時間N分前
                if ((this.Context.VehicleWashMaster.IsChangedWashTimeMaster(cp, model.rWorkTime) == false &&
                     this.Context.VehicleWashMaster.IsChangedWashWorkerNumMaster(cp, model.lWashWorkerNum) == false) ||
                     cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_SMB) != model.SMBHikiBefTime ||
                     cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_OUT) != model.TenpoRetBefTime)
                {
                    return Json(TERMINAL_ERR);
                }

                // 作業時間データ
                List<WashWorkerNumInfo> tWWN = new List<WashWorkerNumInfo>();
                foreach (SC9L00252WashWorkerNumber obj in WWN){
                    WashWorkerNumInfo work = new WashWorkerNumInfo()
                    {
                        flWDefault = obj.flbase,
                        noWPeople = obj.pNumber,
                        noHourSpec = obj.vehicle
                    };
                    tWWN.Add(work);
                }

                // 作業人数データ
                int i = 0;
                List<WashTimeMasterInfo> tWT = new List<WashTimeMasterInfo>();
                foreach (SC9L00252WashTime obj in WT){

                    int wInt = 0;
                    if (int.TryParse(obj.pNumber.ToString(), out wInt) == false)
                        return Json(SERVER_ERR);

                    WashTimeMasterInfo work = new WashTimeMasterInfo()
                    {
                        noSetting = i,
                        flWDefault = obj.flbase,
                        tmWSpecSt = obj.start.Replace(":" ,""),
                        tmWSpecEd = obj.end.Replace(":", ""),
                        noWPeople = (int)obj.pNumber
                    };
                    tWT.Add(work);
                    i++;
                }

                // 洗車枠登録
                int ret = this.Context.VehicleWashMaster.SetWashWasterInfo(cp, tWT, tWWN);

                // SMB預り時のN分前の変更があれば更新 
                if (model.SMBHikiBefTime != SP.SMBHikiBefTime) 
                {
                    SetSettingMaster(L0Context, SP.SMBHikiBefTime, L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_SMB);
                }

                // 外出戻り時のN分前の変更があれば更新
                if (model.TenpoRetBefTime != SP.TenpoRetBefTime)
                {
                    SetSettingMaster(L0Context, SP.TenpoRetBefTime, L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_OUT);
                }

                this.Context.Success();

                // 通知送信
                if (ret == 0)
                    CommitSendNotify();

                Log.Trace(cp.TraceStart("SC9L00253 Commit"));
                return Json(OK);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                Log.Error(ex.StackTrace);
                this.Context.Abort();
                return Json(SERVER_ERR);
            }
        }

        /// <summary>
        /// 設定値を更新する
        /// </summary>
        private void SetSettingMaster(L0ServiceContext L0Context, string val, string gmblock, string cdSetting) 
        {
            // 設定値マスタを更新
            int ret = L0Context.SettingMaster.SetSettingMaster(cp.cdKaisya, cp.cdTenpo, gmblock, cdSetting, val);
            if (ret != 0) 
            {
                throw new ApplicationException(string.Format("update SettingMaster GBLOCK:{0} CD:{1}", gmblock, cdSetting));
            }
        }


        /// <summary>
        /// 登録時の通知処理
        /// </summary>
        public void CommitSendNotify() 
        {
            try
            {
                L0ServiceContext context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                context.GeneralPurposeNotification.Notify(cp.cdKaisya, cp.cdTenpo, "2340", new Dictionary<string, string>() { });
                context.GeneralPurposeNotification.Notify(cp.cdKaisya, cp.cdTenpo, "4380", new Dictionary<string, string>() { });

                Log.Info(String.Format("Push Notify Send Complete (Id:2340,4380)"));
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                Log.Error(ex.StackTrace);
            }
        }
        #endregion

    }
}
