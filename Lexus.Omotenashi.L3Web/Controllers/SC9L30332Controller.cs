using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Reflection;
using Lexus.Omotenashi.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30332Controller : BaseController<SC9L30332Model>
    {
        
        private const string FUNC_ID = "SC9L30332";

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Controller()
            : base(new SC9L30332Model())
        {
        }
        #endregion

        #region ローカル変数
        private CommonParameter cp = null;
        private void SetCommonParam(string func)
        {
            cp = new CommonParameter(func, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
        }
        #endregion

        #region ローカルクラス
        /// <summary>
        /// 統合画面フロア毎のお客様モデル
        /// </summary>
        public class PartialFloorInfo
        {
            /// <summary>
            /// フロアコード
            /// </summary>
            public string cdTFloor { get; set; }

            /// <summary>
            /// お客様情報(データobject)
            /// </summary>
            public List<PartialViewResult> chip { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public PartialFloorInfo()
            {
                chip = new List<PartialViewResult>();
            }
        }
        #endregion

        /// <summary>
        /// 初期描画
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // 初期パラメータ取得
            this.Model = this.Context.SC9L30332.GetInitParameter(this.cp);

            Model.cdKaisya = cp.cdKaisya;        // 会社コード
            Model.cdTenpo = cp.cdTenpo;          // 店舗コード

            // タブ情報設定
            ViewBag.SC9L30336Model = Model.Tab;

            Log.Trace(cp.TraceEnd());
            return View(this.Model);
        }
        
        #region お客様情報取得処理
        /// <summary>
        /// 全フロアのお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetAllCstmrInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // フロア毎のデータを渡す
            List<PartialFloorInfo> ret = new List<PartialFloorInfo>();

            try
            {
                // 全顧客情報を取得する
                List<SC9L30337Model> cstmr = Context.SC9L30332.GetAllCstmrInfo(cp);


                // フロアのリストを取得する
                for (int i = 0; i < cstmr.Count; i++) 
                {

                    if ((ret.Where(o => o.cdTFloor == cstmr[i].FloorCode).ToList().Count) > 0)
                        continue;

                    // フロア追加
                    ret.Add(new PartialFloorInfo()
                    {
                        cdTFloor = cstmr[i].FloorCode
                    });

                }

                // フロアに顧客情報を紐づける
                for (int i = 0; i < ret.Count; i++) 
                {
                    List<SC9L30337Model> targetCstmr = cstmr.Where(o => o.FloorCode == ret[i].cdTFloor).ToList();
                    for (int j = 0 ; j < targetCstmr.Count ; j++)
                    {
                        ret[i].chip.Add(ConvertChip(targetCstmr[j]));
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// 各フロアのお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetTFloorCstmrInfo(string cdTFloor)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            PartialFloorInfo ret = new PartialFloorInfo();

            try
            {
                List<SC9L30337Model> cstmr = Context.SC9L30332.GetTFloorCstmrInfo(cp, cdTFloor);

                // フロアコード登録
                ret.cdTFloor = cdTFloor;
                for (int i = 0; i < cstmr.Count; i++)
                {
                    ret.chip.Add(ConvertChip(cstmr[i]));
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// 来店毎のお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetRttCstmrInfo(decimal rttId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            List<PartialViewResult> ret = new List<PartialViewResult>();

            try
            {
                List<SC9L30337Model> cstmr = Context.SC9L30332.GetRttCstmrInfo(cp, rttId);
                for (int i = 0; i < cstmr.Count; i++) 
                {
                    ret.Add(ConvertChip(cstmr[i]));
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// チップ毎のお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetChipCstmrInfo(decimal rttId, decimal noChip)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            SC9L30337Model ret = new SC9L30337Model();
            
            try
            {
                ret = Context.SC9L30332.GetChipCstmrInfo(cp, rttId, noChip);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return Json(ConvertChip(ret));

        }

        /// <summary>
        /// チップをhtmlにコンバートする
        /// </summary>
        /// <param name="cstmr"></param>
        /// <returns></returns>
        private PartialViewResult ConvertChip(SC9L30337Model cstmr)
        {
            return PartialView("_SC9L30337", cstmr);
        }

        #endregion


        #region お客様移動処理
        /// <summary>
        /// フロア移動
        /// </summary>
        [HttpPost]
        public ActionResult SetMoveVisitor(string rttid, string chipNo, 
                                           string orgTFloor, string orgTArea, string dstTFloor, string dstTArea, 
                                           string tsiji)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            decimal rtt = Int32.Parse(rttid);
            decimal chipno = Int32.Parse(chipNo);

            int ret = -ReturnCode.ERR_MODULE;

            var l0context = new L0ServiceContext(FUNC_ID, Context);

            try
            {
                this.Context.Start();

                var va = new VisitorAreaInfo();
                va.RttCd = Int32.Parse(rttid);
                va.ChipNo = Int32.Parse(chipNo);
                va.TAreaCd = dstTArea;
                va.TSijiFlag = Boolean.Parse(tsiji);
                ret = Context.SC9L30332.MoveVisitor(this.cp, va, orgTArea);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, String.Format("Visitor Move prevTArea[{0}] -> nextTArea[{1}]", orgTArea, dstTArea)));

                this.Context.Success();

            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            if (ret == ReturnCode.SUCCESS)
            {
                // 人エリア移動通知
                Context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, this.cp, rtt, chipno, orgTFloor, dstTArea, dstTFloor, dstTArea, "");

                // 顧客情報更新通知
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, decimal.Parse(rttid), decimal.Parse(chipNo), dstTArea, "");
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// 退店処理
        /// </summary>
        /// <param name="rttid"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetTaitenVisitor(string rttid, string chipNo, string cstmrId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            int ret = -ReturnCode.ERR_MODULE;

            var l0context = new L0ServiceContext(FUNC_ID, Context);

            var outsideInfo = new RegistOutside();
            outsideInfo.RttCd = Decimal.Parse(rttid);
            outsideInfo.ChipNo = Decimal.Parse(chipNo);
            outsideInfo.CstmrCd = Decimal.Parse(cstmrId);
            outsideInfo.ExistKbn = "1";

            try
            {
                this.Context.Start();

                // 退店処理

                ret = Context.SC9L30332.RegistOutside(this.cp, outsideInfo);

                // 退店通知
                if (ret == ReturnCode.SUCCESS)
                {
                    Context.L3PushNotify.SendNotifyVisitorTenpoOut(FUNC_ID, cp, outsideInfo.RttCd, outsideInfo.ChipNo, outsideInfo.CstmrCd, outsideInfo.ExistKbn);
                }

                this.Context.Success();
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            if (ret == ReturnCode.SUCCESS)
            {
                // 顧客情報更新通知
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(this.cp.cdKaisya, this.cp.cdTenpo, outsideInfo.RttCd);
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }
        #endregion

        #region スタッフ情報
        /// <summary>
        /// SC情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetScInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            try
            {
                // 設定値を取得する
                cp.GetSettingMaster(L3Constant.L00, new L0ServiceContext(FUNC_ID, Context));

                // スタッフ情報取得
                var ret = Context.SC9L30332.GetStaffData(this.cp);

                Log.Trace(cp.TraceEnd());
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Log.Trace(cp.TraceEnd());
                return Json(ReturnCode.ERR_SEQUENCE);
            }
        }

        /// <summary>
        /// スタッフ紐づけ
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetStaffBind(string rttId, string scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // SC紐づけ
            int ret = SetScBind(rttId, scId, true);

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// スタッフ紐づけ解除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetStaffUnbind(string rttId, string scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // SC紐づけ
            int ret = SetScBind(rttId, scId, false);

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// SC紐づけ処理
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <param name="Set"></param>
        /// <returns></returns>
        private int SetScBind(string rttId, string scId, bool SetSc) 
        {
            int ret = -ReturnCode.ERR_MODULE;
            try
            {
                // 設定値を取得する
                cp.GetSettingMaster(L3Constant.L00, new L0ServiceContext(FUNC_ID, Context));

                this.Context.Start();

                var rttCd = Decimal.Parse(rttId);
                ret = Context.SC9L30332.SetStaffBindInfo(cp, rttCd, scId, SetSc);

                // 通知送信
                if (ret == ReturnCode.SUCCESS) 
                {
                    // SC紐づけ通知
                    this.Context.L3PushNotify.SendNotifyVisitorSetSc(FUNC_ID, cp, rttCd, SetSc);

                    // SC在店設定変更通知
                    this.Context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);
                }

                this.Context.Success();

            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            return ret;
        }
        #endregion

    }
}
