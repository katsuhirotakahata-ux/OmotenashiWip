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
        private CommonParameter cp
        {
            get
            {
                StackFrame stackFrame = new StackFrame(1);
                return new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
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
            try
            {
                // 洗車マスタ情報取得
                Model = this.Context.SC9L00252Service.GetVehicleMaster(cp);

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
        /// 時間設定画面取得
        /// </summary>
        /// <returns></returns>
        public ActionResult GetTimeView()
        {
            return PartialView("_SC9L00253");
        }

        /// <summary>
        /// コミット
        /// </summary>
        /// <returns></returns>
        public ActionResult Commit(List<SC9L00252WashWorkerNumber> WWN, List<SC9L00252WashTime> WT)
        {

            try
            {
                Log.Trace(cp.TraceStart("SC9L00253 Commit"));

                this.Context.Start();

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
                        return Json("1");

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

                this.Context.Success();

                Log.Trace(cp.TraceStart("SC9L00253 Commit"));
                return Json("0");
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex.Message);
                return Json("1");
            }
        }
        #endregion

    }
}
