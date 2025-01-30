using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Configuration;
using System.IO;
using Lexus.Omotenashi.L0DbAccess;
using System.Reflection;
using static Lexus.Omotenashi.Common.Constant.L0Constant.TVWL003MConst;
using Lexus.Omotenashi.L0DbAccess.Interface;
using static Lexus.Omotenashi.Common.Constant.L0Constant;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)サービス
    /// </summary>
    public class SC9L20115Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20115Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20115Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        #region 終了コード

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 排他エラー
            /// </summary>
            public static readonly string ExclusiveError = "7000";

        }

        #endregion

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知チップ表示エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="cameraCd">取得除外ゲートカメラコード</param>
        /// <returns>エリア情報</returns>
        public SC9L20115AreaData GetAreaData(string kaisyaCd, string tenpoCd, string type, string[] cameraCd = null) 
        {
            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            SC9L20115AreaData ret = new SC9L20115AreaData();
            ret.dispAreaType = type;
            ret.kaisyaCode = kaisyaCd;
            ret.tenpoCode = tenpoCd;
            L0ServiceContext l0SvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);
            var tempVisitChipList = GetRaitenInfoList(kaisyaCd, tenpoCd, type, cameraCd);
            ret.ZyuyoFlg = GetSetteingMasterValue(kaisyaCd, tenpoCd, "L00", "0050", "0");
            List<string> cdCstmrList = new List<string>();
            if (tempVisitChipList != null && tempVisitChipList.Any())
            {
                cdCstmrList = tempVisitChipList
                                          .Where(chip => chip.CdCstmr!=0)
                                          .Select(chip => chip.CdCstmr.ToString())
                                          .Distinct()
                                          .ToList();
            }
            List<L0DbAccess.DTO.TVWL010TDTO> cstmrList = new List<L0DbAccess.DTO.TVWL010TDTO>();
            var cstmrDict = new Dictionary<decimal?, string>();
            var zyuyoMemoDict = new Dictionary<decimal, string>();
            if (cdCstmrList != null && cdCstmrList.Any())
            {
                cstmrList = l0DbCon.CustomerDetails.GetLtcFlag(cdCstmrList, kaisyaCd);
                if (cstmrList != null && cstmrList.Any())
                {
                    cstmrDict = cstmrList.ToDictionary(dto => dto.CdCstmr, dto => dto.KbLtc);
                }
                if (ret.ZyuyoFlg.Equals("1") && cstmrList != null && cstmrList.Any())
                {
                    List<ZyuyoMemoModel> zyuyoMemoModels = l0SvcCon.ZyuyoMemoService.GetZyuyoMemoNew(kaisyaCd, cstmrList);
                    if (zyuyoMemoModels != null && zyuyoMemoModels.Any())
                    {
                        zyuyoMemoDict = zyuyoMemoModels.ToDictionary(zyuyoMemoModel => zyuyoMemoModel.CdCstmr, zyuyoMemoModel => zyuyoMemoModel.MjZyuyoMem);
                    }
                }
            }
            // 入出庫区分の編集
            foreach (SC9L20115VisitChipData visitChip in tempVisitChipList)
            {
                if (cstmrDict != null && cstmrDict.Count > 0)
                {
                    if (cstmrDict.TryGetValue(visitChip.CdCstmr, out var matchingKbLtc))
                    {
                        //ltcフラグ確認
                        visitChip.KbLtc = matchingKbLtc;
                    }
                    if (ret.ZyuyoFlg.Equals("1") && zyuyoMemoDict != null && zyuyoMemoDict.Count > 0)
                    {
                        //重要メモ取得
                        if (zyuyoMemoDict.TryGetValue(visitChip.CdCstmr, out var memo))
                        {
                            visitChip.ZyuyoMemo = memo;
                        }
                    }
                }
                // 登録元区分が現行i-CROP-Jまたは次期i-CROP-Jである場合
                // 入出庫区分と名称を空固定に変更する
                if (visitChip.KbTorokmot == L1Constant.TVWL101TConst.KB_TOROKMOT.CurrentICJ
                    || visitChip.KbTorokmot == L1Constant.TVWL101TConst.KB_TOROKMOT.NextICJ)
                {
                    visitChip.CdNyusyukko = string.Empty;
                    visitChip.MjKatudo = string.Empty;
                }
                //予約候補有無確認
                if (L2Constant.TVWL225TConst.FG_YOTEI.Off.Equals(visitChip.FgYotei) && !String.IsNullOrEmpty(visitChip.NoNoseiri)  && !String.IsNullOrEmpty(visitChip.CdGCamera))
                {
                    visitChip.KbYoyakukoho = CheckTempReservation(kaisyaCd, tenpoCd, DateTime.Now.Date.ToString("yyyyMMdd"), visitChip);
                }
                //予約の紐づけ先が候補か確認
                if (L2Constant.TVWL225TConst.FG_YOTEI.On.Equals(visitChip.FgYotei))
                {
                    visitChip.KbTemp = CheckKbTempTVWL101T(visitChip.CdYoyaku);
                }
            }
            ret.VisitChipList = tempVisitChipList;
            return ret;
        }

        /// <summary>
        /// アンドン情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20115AndonAreaData GetAndonData(string kaisyaCd, string tenpoCd)
        {
            SC9L20115AndonAreaData andonData = new SC9L20115AndonAreaData();
            // 来店目的情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetAndonInfo(kaisyaCd, tenpoCd);
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOValueFromDataTable(andonData, dt);
            }

            return andonData;
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        public int DeleteVisitChip(decimal RaitenTutiId)
        {
            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteVisitChip(RaitenTutiId);
        }

        /// <summary>
        /// 複製先来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="userId">ユーザID</param>
        /// <returns>更新結果</returns>
        public int DeleteCopyVisitChip(decimal RaitenTutiId, string userId)
        {
            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteCopyVisitChip(RaitenTutiId, userId);
        }


        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        public int DeleteCancelVisitChip(decimal RaitenTutiId)
        {
            L0ServiceContext l0SvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);

            string uketukeStatus = l0SvcCon.ReceptionService.GetUndoUketukeStatus(RaitenTutiId);

            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteCancelVisitChip(RaitenTutiId, uketukeStatus);
        }

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="cameraCode">更新した来店チップのカメラコード</param>
        /// <param name="TutiIdList">通知IDリスト</param>
        /// <param name="tFloorCode">店内フロアコード(店内管理へPush時に使用)</param>
        /// <param name="kbDel">削除区分(店内管理へPush時に使用)</param>
        public void ExecutPush(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string cameraCode, Dictionary<string, string> TutiIdList, string tFloorCode = "", string kbDel = "")
        {
            // 通知IDの指定無しの場合
            if (!TutiIdList.Any())
            {
                return;
            }

            L0ServiceContext l0SvcCnt = new L0ServiceContext(this.ProgramId);

            Task pushTask = Task.Run(() =>
            {
                foreach (var item in TutiIdList)
                {
                    switch (item.Key)
                    {
                        case "SC9L20115":
                            // SC9L20115 来店表示(管理モニター)への通知処理
                            SendPushToSC9L20115(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, cameraCode, raitenTutiId);
                            break;
                        case "StoreManagement":
                            // 店内管理への通知処理
                            SendPushToStoreManagement(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, raitenTutiId, kbDel, tFloorCode);
                            break;
                        case "SC9L30805":
                            // AppleWatch(洗車リスト)への通知処理
                            SendPushToAppleWatch(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, raitenTutiId);
                            break;
                        case "AppleWatch":
                            // AppleWatchへの通知処理
                            SendPushToAppleWatch(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, raitenTutiId);
                            break;
                        case "VisitChipDelete":
                            // AppleWatchへの通知処理
                            SendPushToSC9L20115AndAppleWatch(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, cameraCode, raitenTutiId);
                            break;
                        default:
                            // 上記以外へ通知処理
                            SendPushCommon(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, null);
                            break;
                    }
                }
            });
        }

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns>ゲートカメラ情報</returns>
        public List<SC9L20115GateCameraData> GetGateCameraList(string kaisyaCd, string tenpoCd, string[] cameraList) 
        {
            List<SC9L20115GateCameraData> list = new List<SC9L20115GateCameraData>();

            // ゲートカメラ情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetGkameraInfoList(kaisyaCd, tenpoCd);
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            foreach (var item in list)
            {
                if (cameraList == null || cameraList.Length == 0)
                {
                    item.IsSelect = true; 
                }
                else if (cameraList.Contains(item.CdGcamera))
                {
                    item.IsSelect = false;
                }
                else
                {
                    item.IsSelect = true; 
                }
            }

            return list;
        }

        /// <summary>
        /// 顔カメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns>ゲートカメラ情報</returns>
        public List<SC9L20115GateCameraData> GetFaceCameraList(string kaisyaCd, string tenpoCd, string[] cameraList)
        {
            List<SC9L20115GateCameraData> list = new List<SC9L20115GateCameraData>();

            // ゲートカメラ情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetFaceCameraInfoList(kaisyaCd, tenpoCd);
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            foreach (var item in list)
            {
                if (cameraList == null || cameraList.Length == 0)
                {
                    item.IsSelect = true;
                }
                else if (cameraList.Contains(item.CdGcamera))
                {
                    item.IsSelect = false;
                }
                else
                {
                    item.IsSelect = true;
                }
            }

            return list;
        }


        /// <summary>
        /// 入庫来店予約情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>入庫来店予約情報リスト</returns>
        public List<SC9L20115NyukoRaitenYoyaku> GetNyuukoRaitenYoyaku(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal RaitenTutiId)
        {
            // 入庫来店予約情報リスト
            List<SC9L20115NyukoRaitenYoyaku> dateList = new List<SC9L20115NyukoRaitenYoyaku>();

            // 来店通知IDから入庫来店予約情報取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetNyuukoRaitenYoyakuFromRaitenTuuti(cdKaisya, cdTenpo, dtRaiten, RaitenTutiId);
            // 来店通知IDから入庫来店予約情報取得を取得できなかった場合
            if (dt.Rows.Count == 0)
            {
                // 当日出庫予約内で来店予定時間の早い予約の入庫来店予約情報取得(同時刻に複数予約が有る場合は複数取得)
                dt = this.DbContext.SC9L20115Repository.GetNyuukoRaitenYoyaku(cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten);
            }

            // 取得した入庫来店予約情報取得をリストに詰める
            CommonUtil.SetDTOListValueFromDataTable(dateList, dt);

            return dateList;
        }


        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        public decimal GetRaitentuutiId()
        {
            decimal id;

            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            id = l0DbCon.NotifyVisitRepository.GetRttCd();

            return id;
        }

        /// <summary>
        /// 来店通知IDをCdVcl,CdCstmrから取得
        /// </summary>
        public decimal GetCdRttFromCdVclCdCstmr(string CdKaisya, string TempoCd,decimal? OutCdVcl, decimal? OutCdCstmr)
        {
            decimal cdRtt;

            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            //cdRtt = l0DbCon.NotifyVisitRepository.GetRttCd();
            cdRtt = l0DbCon.NotifyVisitRepository.GetCdRttFromCdVclCdCstmr(CdKaisya,TempoCd,OutCdVcl,OutCdCstmr);

            return cdRtt;
        }



        /// <summary>
        /// 来店通知を作成
        /// </summary>
        /// <param name="id">新規来店通知ID</param>
        /// <param name="yoyaku">来店予約情報</param>
        /// <param name="RaitenTutiId">出庫来店通知</param>
        /// <returns>作成件数</returns>
        public int InsertRaitenTuuti(decimal id, SC9L20115NyukoRaitenYoyaku yoyaku, decimal RaitenTutiId)
        {
            // 時間に変更
            var date = System.DateTime.ParseExact(yoyaku.DtYoyaku + yoyaku.TmYotei, "yyyyMMddHHmm", null);

            var raitenTuuti = new L2DbAccess.DTO.TVWL225TDTO()
                {
                    CdRtt = id,
                    DtKenti = date,
                    DtUketsike = date,
                    KbInout = L2Constant.TVWL225TConst.KB_INOUT.In,
                    CdYoyaku = yoyaku.CdYoyaku,
                    CdUkest = L2Constant.TVWL225TConst.CD_UKEST.Leaving,
                    CdUkesya = this.UserId.Split('@')[0],
                    DtTaiten = date
                };

            return this.DbContext.SC9L20115Repository.InsertRaitenTuuti(raitenTuuti, RaitenTutiId);

        }


        /// <summary>
        /// 来店通知ID更新
        /// </summary>
        /// <param name="Yoyakuid">予約ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新件数</returns>
        public int UpdateRaitenTutiId(decimal Yoyakuid, decimal RaitenTutiId)
        {
            // 来店通知ID更新
            return this.DbContext.SC9L20115Repository.UpdateRaitenTutiId(Yoyakuid, RaitenTutiId);

        }

        /// <summary>
        /// 顔登録ID取得
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>顔登録ID</returns>
        public decimal CheckKaoToroku(decimal kokyakuId)
        {
            // 顧客基本の登録状況取得
            var kokyakuKihon = this.DbContext.SC9L20115Repository.GetKokyakuKihon(kokyakuId);

            if (kokyakuKihon != null)
            {
                var kokyakuKihonKaotorokuId = kokyakuKihon.CdKaotoroku ?? 0;

                if (kokyakuKihonKaotorokuId != 0)
                {
                    return kokyakuKihonKaotorokuId;
                }
            }

            // 顧客関連顔情報の登録状況取得
            var kokyakuKanrenKao = this.DbContext.SC9L20115Repository.GetKokyakuKanrenKao(kokyakuId);

            decimal kokyakuKanrenKaoTorokuId = 0;
            foreach (DataRow kokyakuKanrenKaoRow in kokyakuKanrenKao.Rows)
            {
                var zokugara = kokyakuKanrenKaoRow["KB_ZOKUGARA"].ToString();
                if (zokugara == "0")
                {
                    kokyakuKanrenKaoTorokuId = Convert.ToDecimal(kokyakuKanrenKaoRow["CD_KAOTOROKU"]);
                }
            }
            return kokyakuKanrenKaoTorokuId;
        }

        /// <summary>
        /// 顧客基本登録有無取得
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>顔登録有無</returns>
        public bool CheckKokyakuKihon(decimal kokyakuId)
        {
            var kokyakuKihon = this.DbContext.SC9L20115Repository.GetKokyakuKihon(kokyakuId);

            if (kokyakuKihon == null)
            {
                return false;
            }

            var sei = kokyakuKihon.KnOkyakuse ?? "";
            var mei = kokyakuKihon.KnOkyakume ?? "";
            if (sei == "" && mei == "")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 車両情報結合
        /// </summary>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dropSyaryoId">ドロップ先車両ID</param>
        /// <param name="dragKokyakuId">ドラッグ元顧客ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        public void CombineCarInfo(decimal dropRaitenTutiId, decimal dropSyaryoId, decimal dragKokyakuId, decimal dragRaitenTutiId)
        {
            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            var newSyaryoId = l0DbCon.NotifyVisitRepository.GetVclCd();

            // ドロップ先の車両基本をドラッグ元の車両基本としても追加
            this.DbContext.SC9L20115Repository.RegisterNewVcl(newSyaryoId, dragKokyakuId, dropSyaryoId);

            // 顧客関連性の車両IDを新規追加
            this.DbContext.SC9L20115Repository.RegisterKokyakuKanrensei(dragKokyakuId, newSyaryoId);

            // ドラッグ元来店通知の車両情報修正
            this.DbContext.SC9L20115Repository.MargeRaitenTutiCarInfo(dropRaitenTutiId, dragRaitenTutiId);
        }

        /// <summary>
        /// 来店通知の車両情報マージ
        /// </summary>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        public void CombineChipCarInfo(decimal dropRaitenTutiId, decimal dragRaitenTutiId)
        {
            // ドロップ先来店通知の来店予定有りフラグと車両情報をドラッグ元来店通知にマージ
            this.DbContext.SC9L20115Repository.MargeRaitenTutiCarInfo(dropRaitenTutiId, dragRaitenTutiId);
        }

        /// <summary>
        /// 今回来店のみ顔紐づけ処理
        /// </summary>
        /// <param name="draggedFaceList">ドラッグ元顔リスト</param>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dropKokyakuId">ドロップ先顧客ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        public void TempRegisterFaceLink(List<FaceChipData> draggedFaceList, decimal dropRaitenTutiId, decimal dropKokyakuId, decimal dragRaitenTutiId)
        {
            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            foreach (FaceChipData draggedFace in draggedFaceList)
            {
                // 顔通知履歴の状態区分を1（連携前）に修正
                l0DbCon.FaceAuthenticationRepository.UpdateFaceNotificationHistory(draggedFace.CdKaotuti, L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);

                // お連れ様の場合、顧客IDを新規採番
                if (draggedFace.KbZokugara != TVWL013TConst.KB_ZOKUGARA.Principal)
                {
                    draggedFace.CdCstmr = l0DbCon.NotifyVisitRepository.GetCstmrCd();
                }

                // ドロップ先の来店客リストの顔通知IDをドラッグ元のにして来店客リストに追加
                this.DbContext.SC9L20115Repository.MargeRaitenKyakuList(dropRaitenTutiId, dragRaitenTutiId, draggedFace.CdCstmr);
            }
        }

        /// <summary>
        /// 予約削除済処理
        /// </summary>
        /// <param name="yoyakuId">予約ID</param>
        public void UpdateDeleteYoyaku(decimal yoyakuId)
        {
            this.DbContext.SC9L20115Repository.UpdateYoyakuStatus(yoyakuId, L1Constant.TVWL101TConst.CD_STATUS.Delete);
        }

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        public void DeleteRaitenkyaku(decimal raitenTutiId)
        {
            this.DbContext.SC9L20115Repository.DeleteRaitenkyakuList(raitenTutiId);
        }

        /// <summary>
        /// 顧客基本の顔情報を更新
        /// </summary>
        /// <param name="kaotorokuId">顔登録ID</param>
        /// <param name="kokyakuId">顧客ID</param>
        public void UpdateKokyakuKihonKao(decimal kaotorokuId, decimal kokyakuId)
        {
            this.DbContext.SC9L20115Repository.UpdateKokyakuKihonKao(kaotorokuId, kokyakuId);
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 来店通知リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店目的リスト</returns>
        private List<SC9L20115VisitChipData> GetRaitenInfoList(string kaisyaCd, string tenpoCd, string type, string[] cameraCdList = null)
        {
            List<SC9L20115VisitChipData> chipList = new List<SC9L20115VisitChipData>();

            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetVisitNoticeList(kaisyaCd, tenpoCd, type, cameraCdList);

            if (dt.Rows.Count >= 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(chipList, dt);
                string carPicturePath = ConfigurationManager.AppSettings["CarPicturePath"];
                string facePicturePath = ConfigurationManager.AppSettings["FacePicturePath"];
                foreach (var item in chipList)
                {
                    if (!string.IsNullOrWhiteSpace(item.MjVclpicnm))
                    {
                        item.MjVclpicnm = Path.Combine(carPicturePath, item.MjVclpicnm);
                    }
                    else
                    {
                        item.MjVclpicnm = string.Empty;
                    }

                    if (!string.IsNullOrWhiteSpace(item.MjSkaoimg))
                    {
                        item.MjSkaoimg = Path.Combine(facePicturePath, item.MjSkaoimg);
                    }
                }
            }

            return chipList;
        }

        /// <summary>
        /// 予約候補有無確認
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="dtYoyaku"></param>
        /// <param name="visitchip"></param>
        /// <returns></returns>
        private string CheckTempReservation(string cdKaisya,string cdTenpo,string dtYoyaku, SC9L20115VisitChipData visitchip)
        {
            string ret = L2Constant.TVWL225TConst.KB_YOYAKUKOHO.Nothing;
            int cnt = this.DbContext.SC9L20115Repository.GetYoyakuKohoCount(cdKaisya,cdTenpo,dtYoyaku,visitchip.NoNoseiri);
            
            //候補が1件か複数かどうかの区分
            if(cnt > 1)
            {
                ret = L2Constant.TVWL225TConst.KB_YOYAKUKOHO.Multi;
            }
            else if(cnt == 1)
            {
                ret = L2Constant.TVWL225TConst.KB_YOYAKUKOHO.Have;

            }
            else
            {
                ret = L2Constant.TVWL225TConst.KB_YOYAKUKOHO.Nothing;
            }

            return ret;
        }

        /// <summary>
        /// 予約候補有無確認
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="dtYoyaku"></param>
        /// <param name="visitchip"></param>
        /// <returns></returns>
        private string CheckKbTempTVWL101T(decimal CdYoyaku)
        {
            TVWL101TDTO dto = new TVWL101TDTO();
            dto = this.DbContext.SC9L20115Repository.CheckKbTempTVWL101T(CdYoyaku);


            return dto.KbTemp;
        }

        #region 通知関連
        /// <summary>
        /// 共通通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        private void SendPushCommon(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, Dictionary<string, string> param)
        {
            string logParam = string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], tutiId=[{2}]", kaisyaCd, tenpoCd, tutiId);
            Log.Info("SendPush " + logParam);

            // Push通知
            svcCon.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L20115 来店表示(管理モニター)への通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="cameraCode">ゲートカメラコード</param>
        private void SendPushToSC9L20115(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, string cameraCode, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // ゲートカメラコード
            param.Add("CAMERACODE", cameraCode);

            // 来店通知ID
            param.Add("TUTI", raitenTutiId.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L30302 お客様行先管理への通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="tFloorCode">店内フロアコード</param>
        private void SendPushToStoreManagement(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, decimal raitenTutiId, string kbDel, string tFloorCode)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 会社コード
            param.Add("kaisyaCd", kaisyaCd);

            // 店舗コード
            param.Add("tenpoCd", tenpoCd);

            // 来店通知ID
            param.Add("rttCd", raitenTutiId.ToString());

            // 削除区分
            param.Add("deleteKb", kbDel);

            // 店内フロアコード
            param.Add("tFloorCd", tFloorCode);

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// AppleWatchへの通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        private void SendPushToAppleWatch(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 来店通知ID
            param.Add("TUTI", raitenTutiId.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L20115 来店表示(管理モニター)とAppleWatchへの通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="cameraCode">ゲートカメラコード</param>
        private void SendPushToSC9L20115AndAppleWatch(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, string cameraCode, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // ゲートカメラコード
            param.Add("CAMERACODE", cameraCode);

            // 来店通知ID
            param.Add("TUTI", raitenTutiId.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }
        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string kaisyaCd,string tenpoCd,string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext(this.ProgramId);
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }
            return settingData.SettingValue.Trim();
        }
        #endregion

        #endregion
    }
}
