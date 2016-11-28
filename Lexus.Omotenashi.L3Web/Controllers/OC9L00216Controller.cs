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

        ///
        [HttpPost]
        public object Load(string kaisyaCd, string tenpoCd, int rttCd, int rchipNo)
        {
            return View("_OC9L00216");
        }


        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, decimal cdRtt, int chipNo)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            try
            {
                // 表示項目を取得する
                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID);
                Model = L0Service.OC9L00216.GetTeicyaJissekiInfo(cdKaisya, cdTenpo, cdRtt, chipNo);
            }
            catch (ArgumentException ex)
            {
                Model.Result = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            catch (ApplicationException ex)
            {
                Model.Result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            catch (Exception ex)
            {
                Model.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Info(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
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

                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID);
                ret = L0Service.TeicyaService.SetSiji(kaisyaCd, tenpoCd, dataList);

                // コミット
                this.Context.Success();

                // PUSH通知
                if (ret == ReturnCode.SUCCESS)
                {
                    var ck = new CommonKey
                    {
                        KaisyaCd = kaisyaCd,
                        TenpoCd = tenpoCd
                    };
                    var pushResult = this.Context.L3PushNotify.SendNotifyTeicya(FUNC_ID, ck, dataList[0].rttCd, dataList[0].chipNo);
                    if (pushResult.Result != PushNotify.OK)
                    {
                    }
                }
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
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

                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID);
                ret = L0Service.TeicyaService.SetJisseki(kaisyaCd, tenpoCd, dataList);

                // コミット
                this.Context.Success();

                // PUSH通知
                if (ret == ReturnCode.SUCCESS)
                {
                    var ck = new CommonKey
                    {
                        KaisyaCd = kaisyaCd,
                        TenpoCd = tenpoCd
                    };
                    var pushResult = this.Context.L3PushNotify.SendNotifyTeicya(FUNC_ID, ck, dataList.RttCd, dataList.RchipNo);
                    if (pushResult.Result != PushNotify.OK)
                    {
                    }
                }
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Info(LogUtil.CreateCommonEndMsg(kaisyaCd, tenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetTeicyaList(string CdKaisya, string CdTenpo)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(CdKaisya, CdTenpo));

            OC9L00216Model ret = new OC9L00216Model();
            try
            {
                // トランザクション開始
                this.Context.Start();

                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID);

                ret = L0Service.OC9L00216.GetTeicyaList(CdKaisya, CdTenpo);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                ret.Result = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Info(LogUtil.CreateCommonEndMsg(CdKaisya, CdTenpo));
            return Json(ret, JsonRequestBehavior.AllowGet); ;
        }


    }
}
