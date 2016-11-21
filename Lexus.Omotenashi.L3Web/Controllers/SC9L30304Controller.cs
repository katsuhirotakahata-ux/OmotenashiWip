using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30304Controller : BaseController<OC9L00216Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30304";

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        //private L3ServiceContext _serviceContext = null;

        public SC9L30304Controller()
            : base(new OC9L00216Model())
        {
            //_serviceContext = new L3ServiceContext(FUNC_ID);
            //_serviceContext.SetUserIdFunc(new Func<string>(() =>
            //{
            //    var userId = Request.Cookies["L3Omotenashi.UserId"];
            //    if (userId != null)
            //        return userId.Value;
            //    else
            //        return "unknown";
            //}));
        }

        /// <summary>
        /// Test
        /// </summary>
        public ActionResult Test()
        {
            L0ServiceContext L0service = new L0ServiceContext("SC9L30304");
            var ret = L0service.OC9L00216.GetTeicyaJissekiInfo("L3", "304", 304001, 1);
            //L0service.OC9L00216.
            return View(ret);
            //this.Context.
        }
        

        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index(
            string kaisyaCd = "L3",
            string tenpoCd = "304",
            int rttCd = 304001,
            int rchipNo = 1)
        {

            Log.Info(LogUtil.CreateCommonStartMsg(kaisyaCd, tenpoCd));

            try
            {
                // トランザクション開始
                this.Context.Start();

                // 表示項目を取得する
                L0ServiceContext L0Service = new L0ServiceContext("SC9L30304");
                Model = L0Service.OC9L00216.GetTeicyaJissekiInfo(kaisyaCd, tenpoCd, rttCd, rchipNo);


                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                Model.Result = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                Model.Result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                Model.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Info(LogUtil.CreateCommonEndMsg(kaisyaCd, tenpoCd));
            return View(Model);
        }

        /// <summary>
        /// 呈茶指示登録APIを呼び出すメソッド
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="aData">呈茶指示データクラス</param>
        /// <returns>処理結果</returns>
        [HttpPost]
        public ActionResult SetSiji(string kaisyaCd, string tenpoCd, string aData)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(kaisyaCd, tenpoCd));

            // aDataの解析
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(ServingInstructInfo[]));
            byte[] bytes = Encoding.UTF8.GetBytes(aData);
            MemoryStream ms = new MemoryStream(bytes);
            ServingInstructInfo[] dataList = (ServingInstructInfo[])serializer.ReadObject(ms);

            int ret = 0;
            try
            {
                // トランザクション開始
                this.Context.Start();

                L0ServiceContext L0Service = new L0ServiceContext("SC9L30304");
                ret = L0Service.TeicyaService.SetSiji(kaisyaCd, tenpoCd, dataList);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                Model.Result = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                Model.Result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                Model.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Info(LogUtil.CreateCommonEndMsg(kaisyaCd, tenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 呈茶実績登録APIを呼び出すメソッド
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="aData">呈茶実績データクラス</param>
        /// <returns>処理結果</returns>
        [HttpPost]
        public ActionResult SetJisseki(string kaisyaCd, string tenpoCd, string aData)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(kaisyaCd, tenpoCd));

            // aDataの解析
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(ServingResultInfo));
            byte[] bytes = Encoding.UTF8.GetBytes(aData);
            MemoryStream ms = new MemoryStream(bytes);
            ServingResultInfo dataList = (ServingResultInfo)serializer.ReadObject(ms);

            int ret = 0;
            try
            {
                // トランザクション開始
                this.Context.Start();

                L0ServiceContext L0Service = new L0ServiceContext("SC9L30304");
                ret = L0Service.TeicyaService.SetJisseki(kaisyaCd, tenpoCd, dataList);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                Model.Result = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                Model.Result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                Model.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Info(LogUtil.CreateCommonEndMsg(kaisyaCd, tenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }
    }
}