using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Web.Controllers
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

        private L0ServiceContext l0ServiceContent = null;

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        [HttpPost]
        public object Load(string KaisyaCode, string TenpoCode, decimal RaitenTutiId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}", KaisyaCode, TenpoCode, RaitenTutiId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00213", this.Context);
            var person = l0Context.OC9L00213.Load(KaisyaCode, TenpoCode, RaitenTutiId);

            @ViewData["person"] = person;

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return PartialView("_OC9L00213");
        }

        /// <summary>
        /// 来店者情報を保存します。
        /// </summary>
        /// <param name="person">来店者情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(OC9L00213Model model)
        {
            try
            {
                Log.Trace(string.Format("Begin."));
                var watch = Stopwatch.StartNew();
                foreach (OC9L00213VisitorModel visitor in model.visitorList)
                {
                    Log.Trace(string.Format("rttCd:{0}, kaotutiCd:{1}, cstmrCd:{2}, okyakuseKn{3}, okyakumeKn{4}, okyakumKj{5}, zokugaraKb{6}",
                        visitor.rttCd, visitor.kaotutiCd, visitor.cstmrCd, visitor.okyakuseKn, visitor.okyakumeKn, visitor.okyakumKj, visitor.zokugaraKb));
                }

                L0ServiceContext l0Context = new L0ServiceContext("SC9L20116", this.Context);
                var modifyFlg = false;
                var deleteFlg = false;
                List<decimal> deleteList = new List<decimal>();

                foreach (OC9L00213VisitorModel visitor in model.visitorList)
                {
                    switch (visitor.actionFlg)
                    {
                        case 0://add
                            l0Context.FaceAuthenticationService.LinkFacePicToVisitChip(visitor.kaiyaCd, visitor.tenpoCd, visitor.rttCd, visitor.kaotutiCd,
                                                                                           visitor.okyakuseKn, visitor.okyakumeKn, visitor.okyakumKj, visitor.zokugaraKb.ToString());
                            break;
                        case 1://modify
                            l0Context.FaceAuthenticationService.UpdateFacePicFromVisitChip(visitor.kaiyaCd, visitor.tenpoCd, visitor.rttCd, visitor.kaotutiCd,
                                                                                           visitor.okyakuseKn, visitor.okyakumeKn, visitor.okyakumKj, visitor.zokugaraKb.ToString());
                            if (!modifyFlg)
                            {
                                modifyFlg = true;
                            }
                            break;
                        case 2://del
                            l0Context.FaceAuthenticationService.UnLinkFacePicFromVisitChip(visitor.kaiyaCd, visitor.tenpoCd, visitor.rttCd, visitor.kaotutiCd);
                            if (!deleteFlg)
                            {
                                deleteFlg = true;
                            }
                            deleteList.Add(visitor.cstmrCd);
                            break;
                    }
                }

                Dictionary<string, string> Parameter = new Dictionary<string, string>();
                if (modifyFlg || deleteFlg)
                {
                    Parameter["KAIYACD"] = model.visitorList[0].kaiyaCd;
                    Parameter["TENPOCD"] = model.visitorList[0].tenpoCd.PadRight(3, ' ');
                    Parameter["TUTI"] = model.visitorList[0].rttCd.ToString();
                }

                if (modifyFlg)
                {
                    l0ServiceContent.VisitorService.SetMainChipCustomer(model.visitorList[0].kaiyaCd
                                                                     , model.visitorList[0].tenpoCd.PadRight(3, ' ')
                                                                     , model.visitorList[0].rttCd);
                    l0ServiceContent.GeneralPurposeNotification.Notify(model.visitorList[0].kaiyaCd
                                                                     , model.visitorList[0].tenpoCd.PadRight(3, ' ')
                                                                     , "4240"
                                                                     , Parameter);
                }

                if (deleteFlg)
                {
                    l0ServiceContent.VisitorService.DelVisitor(model.visitorList[0].kaiyaCd
                                                                     , model.visitorList[0].tenpoCd.PadRight(3, ' ')
                                                                     , model.visitorList[0].rttCd
                                                                     , deleteList.ToArray());
                    l0ServiceContent.GeneralPurposeNotification.Notify(model.visitorList[0].kaiyaCd
                                                                     , model.visitorList[0].tenpoCd.PadRight(3, ' ')
                                                                     , "4250"
                                                                     , Parameter);
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return ex.Message;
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

    }
}
