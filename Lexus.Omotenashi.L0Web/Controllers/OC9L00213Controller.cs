using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Reflection;
using System.IO;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class OC9L00213Controller : BaseController<OC9L00213Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00213Controller()
            : base(new OC9L00213Model())
        {
        }

        //
        // GET: /OC9L00213/

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        [HttpPost]
        public object Load(string KaisyaCode, string TenpoCode, decimal RaitenTutiId, string CustomerId, string ChipNo, string TAreaCd, decimal SyaryoId, string DisplayType)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}, CustomerId:{3}, ChipNo:{4}, TAreaCd:{5}", KaisyaCode, TenpoCode, RaitenTutiId, CustomerId, ChipNo, TAreaCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
            var person = l0Context.OC9L00213.Load(KaisyaCode, TenpoCode, RaitenTutiId);

            person.ChipNo = ChipNo;
            person.TAreaCd = TAreaCd;
            person.DisplayType = DisplayType;
            person.MSG00213001 = Message[Msg.MSG00213001];

            // 変更前の来店客リストを取得
            List<decimal> befRaitenCastIdList = l0Context.OC9L00213.GetRaitenKyakuList(RaitenTutiId);
            person.BefRaitenCastIdList = string.Join(",", befRaitenCastIdList.ToArray());
            @ViewData["OC9L00213Model"] = person;

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return PartialView("_OC9L00213");
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="DisplayType">表示タイプ 0：来店者情報、1：関係者情報、2：編集不可</param>
        /// <returns>来店者情報</returns>
        public OC9L00213Model GetModel(string KaisyaCode, string TenpoCode, decimal? RaitenTutiId, decimal? CustomerId, string ChipNo, string TAreaCd, decimal? SyaryoId, string DisplayType)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}, CustomerId:{3}, ChipNo:{4}, TAreaCd:{5}", KaisyaCode, TenpoCode, RaitenTutiId, CustomerId, ChipNo, TAreaCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
            OC9L00213Model person;
            if (DisplayType == "1")
            {
                //関係者情報
                person = l0Context.OC9L00213.Load((decimal)SyaryoId, (decimal)CustomerId);
            }
            else if (DisplayType == "2")
            {
                //編集不可
                person = new OC9L00213Model();
            }
            else
            {
                //来店者情報
                person = l0Context.OC9L00213.Load(KaisyaCode, TenpoCode, (decimal)RaitenTutiId);
            }

            person.ChipNo = ChipNo;
            person.TAreaCd = TAreaCd;
            person.DisplayType = DisplayType;
            person.MSG00213001 = l0Context.GetMessage.GetMessage(Msg.MSG00213001, KaisyaCode, TenpoCode);
            person.RaitenTutiId = (decimal)RaitenTutiId;

            // 変更前の来店客リストを取得
            List<decimal> befRaitenCastIdList = l0Context.OC9L00213.GetRaitenKyakuList((decimal)RaitenTutiId);
            person.BefRaitenCastIdList = string.Join(",", befRaitenCastIdList.ToArray());
            return person;
        }

        /// <summary>
        /// 来店者情報を保存します。
        /// </summary>
        /// <param name="person">来店者情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public ActionResult Commit(OC9L00213Model model)
        {
            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);

            try
            {
                Log.Trace(string.Format("Begin."));
                var watch = Stopwatch.StartNew();

                if (model.visitorList != null)
                {
                    foreach (OC9L00213VisitorModel visitor in model.visitorList)
                    {
                        Log.Trace(string.Format("rttCd:{0}, kaotutiCd:{1}, cstmrCd:{2}, okyakuseKn{3}, okyakumeKn{4}, okyakumKj{5}, zokugaraKb{6}",
                            visitor.rttCd, visitor.kaotutiCd, visitor.cstmrCd, visitor.okyakuseKn, visitor.okyakumeKn, visitor.okyakumKj, visitor.zokugaraKb));
                    }

                    // 続柄区分順にソートする
                    model.visitorList.Sort((a, b) => a.zokugaraKb - b.zokugaraKb);
                }

                // トランザクション開始
                this.Context.Start();

                List<object> faceChipList = new List<object>();
                decimal newCstId = 0;

                // 変更前の来店客リスト
                List<decimal> befRaitenCastIdList = new List<decimal>();
                if (string.IsNullOrWhiteSpace(model.BefRaitenCastIdList))
                {
                    befRaitenCastIdList = l0Context.OC9L00213.GetRaitenKyakuList(model.RaitenTutiId);
                }
                else
                {
                    string[] cust = model.BefRaitenCastIdList.Split(',');
                    foreach (string item in cust)
                    {
                        befRaitenCastIdList.Add(decimal.Parse(item));
                    }
                }

                // 変更がある場合のみ
                if (model.visitorList != null)
                {
                    foreach (OC9L00213VisitorModel visitor in model.visitorList)
                    {
                        switch (visitor.actionFlg)
                        {
                            case 0://add
                                //newCstId = l0Context.FaceAuthenticationService.UpdateFacePicFromVisitChip(visitor.kaiyaCd, visitor.tenpoCd, visitor.rttCd, visitor.kaotutiCd,
                                                                                               //visitor.okyakuseKn, visitor.okyakumeKn, visitor.okyakumKj, visitor.zokugaraKb.ToString(), true);
                                // 返却リストへ設定
                                faceChipList.Add(new { KaoTutiId = visitor.kaotutiCd, CstmrId = newCstId });
                                break;
                            case 1://modify
                                //newCstId = l0Context.FaceAuthenticationService.UpdateFacePicFromVisitChip(visitor.kaiyaCd, visitor.tenpoCd, visitor.rttCd, visitor.kaotutiCd,
                                                                                               //visitor.okyakuseKn, visitor.okyakumeKn, visitor.okyakumKj, visitor.zokugaraKb.ToString(), false);
                                // 返却リストへ設定
                                faceChipList.Add(new { KaoTutiId = visitor.kaotutiCd, CstmrId = newCstId });
                                break;
                            case 2://del
                                //l0Context.FaceAuthenticationService.UnLinkFacePicFromVisitChip(visitor.kaiyaCd, visitor.tenpoCd, visitor.rttCd, visitor.kaotutiCd);
                                break;
                        }
                    }
                }

                // 変更後の来店客リストを取得
                List<decimal> aftRaitenCastIdList = l0Context.OC9L00213.GetRaitenKyakuList(model.RaitenTutiId);

                var newList = aftRaitenCastIdList.Except<decimal>(befRaitenCastIdList);
                var delList = befRaitenCastIdList.Except<decimal>(aftRaitenCastIdList);

                var rnt = -1;

                //「12．来店者情報を更新」の「1-3)（削除の場合）来店者情報を削除する」を実施した場合
                if (delList.Any())
                {
                    //「AC9L30312_来店者情報登録」APIの「DelVisitor」関数を実行
                    rnt = l0Context.VisitorService.DelVisitor(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.RaitenTutiId, delList.ToArray());
                }

                //「12．来店者情報を更新」の「1-1)（追加の場合）来店者情報を追加する」を実施した場合
                if (newList.Any())
                {
                    //「AC9L30312_来店者情報登録」APIの「CreateVisitor」関数を実行
                    rnt = l0Context.VisitorService.CreateVisitor(UserInfo.CdKaisya, UserInfo.CdSyozoTen, newList.ToArray());
                }

                // トランザクション終了[コミット]
                this.Context.Success();

                if (rnt == 0)
                {
                    //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.RaitenTutiId, false);
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return Json(new { ResultCode = "OK", FaceChipList = faceChipList });
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return Json(new { ResultCode = ex.Message, FaceChipList = "" });
            }
        }

        /// <summary>
        /// 来店客リスト作成
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RelationVal">続柄コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        [HttpPost]
        public int InsertFaceDragRelationChip(string FaceNotifyId, string RelationVal, decimal RaitenTutiId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. FaceNotifyId:{0}, RelationVal:{1}, RaitenTutiId:{2}", FaceNotifyId, RelationVal, RaitenTutiId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
            int ret = l0Context.OC9L00213.InsertFaceDragRelationChip(FaceNotifyId, RelationVal, RaitenTutiId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// 未紐づけ顔画像情報取得
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <returns></returns>
        public ActionResult GetFaceAddList(string KaisyaCode, string TenpoCode, string[] JogaiKaoTutiId, string[] cameraCdList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            OC9L00213Model model = new OC9L00213Model();

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:KaisyaCode=[{0}], TenpoCode=[{1}], JogaiKaoTutiId=[{2}])"
                , KaisyaCode, TenpoCode, JogaiKaoTutiId == null ? "" : string.Join(",", JogaiKaoTutiId));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
                this.Model = l0Context.OC9L00213.GetNotPeggingFaceInfoList(KaisyaCode, TenpoCode, JogaiKaoTutiId, cameraCdList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_OC9L00213_FaceAddList", this.Model);
        }

        /// <summary>
        /// 未紐づけ顔画像情報取得
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <returns></returns>
        public ActionResult GroupFaceArea(string KaisyaCode, string TenpoCode, string[] JogaiKaoTutiId, string groupCd)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            OC9L00213Model model = new OC9L00213Model();

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:KaisyaCode=[{0}], TenpoCode=[{1}], JogaiKaoTutiId=[{2}])"
                , KaisyaCode, TenpoCode, JogaiKaoTutiId == null ? "" : string.Join(",", JogaiKaoTutiId));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
                this.Model = l0Context.OC9L00213.GetNotPeggingFaceInfoList(KaisyaCode, TenpoCode, null, null, groupCd);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_OC9L00213_FacePopup", this.Model);
        }

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        [HttpPost]
        public int DelFaceChip(string FaceNotifyId, decimal RaitenTutiId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. FaceNotifyId:{0}, RaitenTutiId:{1}", FaceNotifyId, RaitenTutiId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
            int ret = l0Context.OC9L00213.DelFaceChip(FaceNotifyId, RaitenTutiId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// 同伴者分割
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        [HttpPost]
        public int CopyFaceChip(decimal rttCd, decimal CstmrCd, decimal ChipNo, string TAreaCd)
        {
            //「AC9L30322 コピーチップ登録」を呼び出し、コピーチップを作成する
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. rttCd:{0}, CstmrCd:{1}, ChipNo:{2}, TAreaCd:{3}", rttCd, CstmrCd, ChipNo, TAreaCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
            try
            {
                // トランザクション開始
                l0Context.Start();

                // 「AC9L30322 コピーチップ登録」を呼び出し、コピーチップを作成する
                L0Biz.Models.VisitorChip.CopyChipResult copyChipResult = l0Context.VisitorChipService.SetCopyChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, rttCd, CstmrCd, ChipNo, VisitorChipService.OPERATION_COPY, TAreaCd);

                //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, rttCd, (int)(copyChipResult.CopyChipNo), "2");

                // コミット
                l0Context.Success();

                // SC9L30302 お客様行先管理へのPush通知
                L0ServiceContext l0ContextPush = new L0ServiceContext("OC9L00213", this.Context);
                Dictionary<string, string> pushParams = new Dictionary<string, string>();
                pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                pushParams.Add("rttCd", rttCd.ToString());

                //SC9L30302 お客様行先管理へのPush通知
                l0ContextPush.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "4150", pushParams);
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                l0Context.Abort();

                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return 0;
        }
    }
}
