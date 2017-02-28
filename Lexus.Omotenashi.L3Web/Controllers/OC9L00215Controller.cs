using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00215Controller : BaseController<OC9L00215Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00215Controller()
            : base(new OC9L00215Model())
        {
        }

        public const string FuncId = "OC9L00215";

        //
        // GET: /OC9L00215/
        public ActionResult Index()
        {
            return View();
        }

        private static string GetStringNullOrValue(string str)
        {
            return (str == null ? "<null>" : str);
        }

        /// <summary>
        /// 来店者メモ情報の初期描画データを読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public object Load(string cdKaisya, string cdTenpo, decimal cstmrId, decimal rttId, decimal chipNo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rrtId:{2}", cdKaisya, cdTenpo, rttId));

            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            var visitor = l0Context.OC9L00215Service.GetVisitorChipInfo(cdKaisya, cdTenpo, cstmrId, rttId, chipNo);
            visitor.errMsg = new string[] { Message[Msg.MSG00215001]};

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(visitor);
        }

        /// <summary>
        /// 来店者メモ情報の初期描画データを読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public OC9L00215Model GetModel(string cdKaisya, string cdTenpo, decimal cstmrId, decimal rttId, decimal chipNo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rrtId:{2}", cdKaisya, cdTenpo, rttId));

            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            OC9L00215Model model = l0Context.OC9L00215Service.GetVisitorChipInfo(cdKaisya, cdTenpo, cstmrId, rttId, chipNo);
            model.errMsg = new string[] { l0Context.GetMessage.GetMessage(Msg.MSG00215001, cdKaisya, cdTenpo) };

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return model;
        }

        /// <summary>
        /// 来店者メモ情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public object GetVisitorInfo(string cdKaisya, string cdTenpo, decimal cstmrId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, cstmrId:{2}", cdKaisya, cdTenpo, cstmrId));

            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            var visitor = l0Context.OC9L00215Service.GetVisitorInfo(cdKaisya, cdTenpo, cstmrId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(visitor);
        }
        
        /// <summary>
        /// チップ情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttID"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public object GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rttID:{2}, chipNo:{3}", cdKaisya, cdTenpo, rttId, chipNo));

            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            var visitor = l0Context.OC9L00215Service.GetChipInfo(cdKaisya, cdTenpo, rttId, chipNo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(visitor);
        }

        /// <summary>
        /// 指定店内エリア内に同じ来店通知IDのチップの数
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="cdTare"></param>
        /// <returns></returns>
        public object GetSameTenpoAreaChipCnt(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo, string cdTare)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rttID:{2}, chipNo:{3}", cdKaisya, cdTenpo, rttId, cdTare));

            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            var cnt = l0Context.OC9L00215Service.GetSameTenpoAreaChipCnt(cdKaisya, cdTenpo, rttId, chipNo, cdTare);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(cnt);
        }
        /// <summary>
        /// コミット
        /// </summary>
        public object Commit(OC9L00215SetModel wrtData, List<OC9L00215VisitorInfo> visitorMemo)
        {
            string err = "OK";
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0} cdTenpo:{1} rttId:{2} memo:{0} memo:{0}",
                                    wrtData.cdKaisya, wrtData.cdTenpo, wrtData.rttId, wrtData.chipNo, wrtData.cdTArea, wrtData.cdTableNo));

            // メモ入力情報をチェック
            string[] errStr = IsMemoShiftJIS(visitorMemo);
            if (errStr != null && errStr.Length > 0)
                return Json(string.Format(Message[Msg.MSG00215002], String.Join(",", errStr.Select(o => o == null ? "<null>" : o.ToString()))));

            try
            {
                // トランザクション開始
                this.Context.Start();
                
                // L0のサービス
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                ////店内エリア登録の更新が必要
                if (wrtData.IsAreaChange) 
                {
                    l0Context.TenpoAreaService.SetTenpoAreaInfo(wrtData.cdKaisya, wrtData.cdTenpo, wrtData.rttId, wrtData.chipNo, wrtData.cdTArea, wrtData.cdTableNo);
                    Log.Info("funcid:" + GetStringNullOrValue(FuncId) + ","  + 
                             "userid:" + GetStringNullOrValue(UserInfo.CdSyain) + "@" + GetStringNullOrValue(UserInfo.CdSyozoTen) +                   
                             ",Visitor Move prevTArea[" + wrtData.prevCdTArea + "," +  GetStringNullOrValue(wrtData.prevCdTableNo) + "] " + 
                                        "-> nextTArea[" + wrtData.cdTArea + "," +  GetStringNullOrValue(wrtData.cdTableNo) + "]");
                }

                if (wrtData.chipMerge)
                {
                    // コピーチップ統合処理
                    l0Context.VisitorChipService.SetCopyChip(wrtData.cdKaisya, wrtData.cdTenpo, wrtData.rttId, -1, wrtData.chipNo, "1", wrtData.cdTArea);
                }

                // 呈茶指示
                if (wrtData.kbTeicya == L3Constant.DB.KB_TSIJIOPR.REGIST)
                {
                    ServingInstructInfo Siji = new ServingInstructInfo();
                    Siji.instructKbn = L3Constant.DB.KB_TSIJIOPR.REGIST;
                    Siji.rttCd = wrtData.rttId;
                    Siji.chipNo = wrtData.chipNo;
                    l0Context.TeicyaService.SetSiji(wrtData.cdKaisya, wrtData.cdTenpo, new ServingInstructInfo[] { Siji }, true);
                }

                // 来店者メモ情報を保存
                if ((visitorMemo != null) && (visitorMemo.Count > 0))
                {
                    // 来店者メモ情報を登録する
                    l0Context.OC9L00215Service.SetVisitorMemoInfo(wrtData.cdKaisya, wrtData.cdTenpo, visitorMemo);
                }

                // 顧客情報更新通知
                if (wrtData.IsAreaChange || wrtData.chipMerge)
                {
                    var info = l0Context.SendNotifyUpdateCustomerInfoService.GetUpdateCustomerInfo(wrtData.cdKaisya, wrtData.cdTenpo, wrtData.rttId, wrtData.chipNo);
                    var ret = l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(wrtData.cdKaisya,
                        wrtData.cdTenpo,
                        wrtData.rttId,
                        info.CustomerId,
                        wrtData.prevCdTArea,
                        wrtData.prevCdTableNo);
                }
                
                // コミット
                this.Context.Success();
            }
            catch (Exception ex)
            {
                // ロールバック
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FuncId, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                err = Message[Msg.MSG00215001].ToString();
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(err);
        }

        /// <summary>
        /// メモに登録できない文字があるか確認する
        /// </summary>
        /// <param name="data"></param>
        private string[] IsMemoShiftJIS(List<OC9L00215VisitorInfo> data)
        {
            string[] errStr = { };
            if (data == null)
                return errStr;

            for (int i = 0; i < data.Count; i++)
            {
                // nullは飛ばす
                if (data[i].MjRtMemo == null)
                    continue;

                // 入力チェック
                Validator.IsShiftJIS(data[i].MjRtMemo, out errStr);
                if (errStr != null && errStr.Length > 0)
                    break;
            }
            return errStr;
        }

    }
}
