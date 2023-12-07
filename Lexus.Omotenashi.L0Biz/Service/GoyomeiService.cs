using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class GoyomeiService : BaseService<L0ServiceContext, L0DbAccessContext>, IGoyomeiService
    {
        public GoyomeiService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// ご用命リストを読み込みます。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtuke">来店受付ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="editMode">編集モード(0:編集不可, 1:編集可)</param>
        /// <param name="dispMode">予約画面:1, 退店後の受付画面:2</param>
        /// <returns>ご用命リスト</returns>
        public GoyomeiListModel LoadGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string yoyakuDt, string yoteiTm, int editMode, int dispMode = 0)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdYoyaku:{0}, cdRtuke:{1}, cdKaisya:{2}, cdTenpo:{3}, cdCstmr:{4}, cdVcl:{5}, editMode:{6}, dispMode:{7}", cdYoyaku, cdRtuke, cdKaisya, cdTenpo, cdCstmr, cdVcl, editMode, dispMode));

            GoyomeiListModel modelList = new GoyomeiListModel()
            {
                CdYoyaku = cdYoyaku,
                CdRtuke = cdRtuke,
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
                CdCstmr = cdCstmr,
                CdVcl = cdVcl,
                EditMode = editMode,
                GoyomeiMasterList = new List<GoyomeiMasterModel>(),
                GoyomeiList = new List<GoyomeiModel>(),
                GoyomeiViewList = new List<GoyomeiModel>()
            };

            List<GoyomeiMasterDTO> masterDtoList = this.DbContext.GoyomeiMaster.GetGoyomeiMasterList(cdKaisya, cdTenpo);

            foreach (GoyomeiMasterDTO dto in masterDtoList)
            {
                modelList.GoyomeiMasterList.Add(new GoyomeiMasterModel(dto));
            }

            if ((!string.IsNullOrEmpty(yoyakuDt) && !string.IsNullOrEmpty(yoteiTm)) || cdRtuke != 0)
            {
                List<GoyomeiDTO> dtoList = this.DbContext.Goyomei.GetGoyomeiList(cdYoyaku, cdRtuke, cdKaisya, cdTenpo, cdCstmr, cdVcl, yoyakuDt, yoteiTm);

                foreach (GoyomeiDTO dto in dtoList)
                {
                    if (string.IsNullOrEmpty(dto.CdGoyomei) || dto.CdGoyomei.Trim() == "0")
                    {
                        modelList.GoyomeiList.Add(new GoyomeiModel(dto));
                    }
                    else
                    {
                        foreach (GoyomeiMasterModel item in modelList.GoyomeiMasterList)
                        {
                            if (item.CdGoyomei == dto.CdGoyomei)
                            {
                                item.CdGymeList = dto.CdGymelist;
                                item.KbSelect = 1;
                                break;
                            }
                        }
                    }
                    // 表示用
                    modelList.GoyomeiViewList.Add(new GoyomeiModel(dto));
                }
            }

            // 表示用に選択されていないマスタを追加
            foreach (GoyomeiMasterModel item in modelList.GoyomeiMasterList)
            {
                if (item.KbSelect != 1)
                {
                    GoyomeiModel model = new GoyomeiModel();
                    model.CdGoyomei = item.CdGoyomei;
                    model.KbDelete = 1;
                    model.KbSmb = 0;
                    model.MjValue = item.MjValue;
                    modelList.GoyomeiViewList.Add(model);
                }
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return modelList;
        }

        /// <summary>
        /// ご用命リストを保存します。
        /// </summary>
        /// <param name="modelList">ご用命リスト</param>
        /// <returns>正常終了時は"OK"</returns>
        public string CommitGoyomeiList(GoyomeiListModel modelList)
        {
            return CommitGoyomeiList(modelList, "0");
        }

        /// <summary>
        /// ご用命リストを保存します。
        /// </summary>
        /// <param name="modelList">ご用命リスト</param>
        /// <returns>正常終了時は"OK"</returns>
        public string CommitGoyomeiList(GoyomeiListModel modelList, string fgCallResave)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. CdYoyaku:{0}, CdRtuke:{1}, CdKaisya:{2}, CdTenpo:{3}, CdCstmr:{4}, CdVcl:{5}, EditMode:{6}, GoyomeiList:{7}", modelList.CdYoyaku, modelList.CdRtuke, modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, modelList.EditMode, modelList.GoyomeiList.Count));

                // 編集可能モードの場合に保存処理を行う
                if (modelList.EditMode == 1)
                {
                    decimal cdRtt = 0;
                    string cdStatus = L0Constant.TVWL021TConst.CD_STATUS.Effectiveness;
                    if (modelList.CdRtuke != 0)
                    {
                        DataTable dt = this.DbContext.NotifyVisitInfomation.GetNotifyVisitInfoOrg(modelList.CdRtuke);
                        if (dt.Rows.Count > 0)
                        {
                            string cdUkest = dt.Rows[0].Field<string>("CD_UKEST");
                            if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(cdUkest))
                            {
                                cdRtt = modelList.CdRtuke;
                            } else if(L2Constant.TVWL225TConst.CD_UKEST.Leaving.Equals(cdUkest)) {
                                cdRtt = modelList.CdRtuke;
                                cdStatus = L0Constant.TVWL021TConst.CD_STATUS.Complete;
                            }
                        }
                    }

                    foreach (GoyomeiMasterModel model in modelList.GoyomeiMasterList)
                    {
                        if (model.CdGymeList == 0 && model.KbSelect == 1) {

                            string kbGoyomei = L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation;
                            if (fgCallResave != "1")
                            {
                                kbGoyomei = L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore;
                            }

                            // ご用命入力補助マスタを取得
                            string code = null;
                            GoyomeiMasterDTO mstData = 
                                this.DbContext.GoyomeiMaster.GetGoyomeiMaster(modelList.CdKaisya, modelList.CdTenpo, model.CdGoyomei);
                            if (mstData != null)
                            {
                                // マスタに存在する場合は、該当のご用命コードにて作成
                                code = model.CdGoyomei;
                            }

                            // ご用命リストIDが0、選択フラグが1の場合は作成
                            this.DbContext.Goyomei.CreateGoyomeiList(modelList.CdYoyaku, cdRtt, modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, code, model.MjValue, modelList.DtYoyaku, modelList.TmYotei, kbGoyomei, cdStatus);
                        }
                        else if (model.CdGymeList != 0 && model.KbSelect == 1 && fgCallResave == "1")
                        {
                            // ご用命リストIDが0以外で、選択フラグが1の場合は更新
                            this.DbContext.Goyomei.UpdateGoyomeiList(model.CdGymeList, modelList.DtYoyaku, modelList.TmYotei);
                        }
                        else if (model.CdGymeList != 0 && model.KbSelect == 0)
                        {
                            // ご用命リストIDが0以外で、選択フラグが0の場合は削除
                            this.DbContext.Goyomei.DeleteGoyomeiList(model.CdGymeList);
                        }
                    }
                    foreach (GoyomeiModel model in modelList.GoyomeiList)
                    {
                        if (string.IsNullOrEmpty(model.MjValue))
                        {
                            // ご用命の内容がない場合は次の処理に移る
                            continue;
                        }
                        
                        if (model.CdGymelist == 0 && model.KbDelete == 0)
                        {
                            string kbGoyomei = L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation;
                            if (fgCallResave != "1")
                            {
                                kbGoyomei = L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore;
                            }

                            // ご用命リストIDが0、削除フラグが0の場合は作成
                            this.DbContext.Goyomei.CreateGoyomeiList(modelList.CdYoyaku, cdRtt, modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, model.CdGoyomei, model.MjValue, modelList.DtYoyaku, modelList.TmYotei, kbGoyomei, cdStatus);
                        }
                        else if (model.CdGymelist != 0 && model.KbSmb == 0 && model.KbDelete == 0 && fgCallResave == "1")
                        {
                            // ご用命リストIDが0以外で、SMBその他ご用命以外で、削除フラグが0の場合は更新
                            this.DbContext.Goyomei.UpdateGoyomeiList(model.CdGymelist, modelList.DtYoyaku, modelList.TmYotei);
                        }
                        else if (model.CdGymelist != 0 && model.KbSmb == 0 && model.KbDelete == 1)
                        {
                            // ご用命リストIDが0以外で、SMBその他ご用命以外で、削除フラグが1の場合は削除
                            this.DbContext.Goyomei.DeleteGoyomeiList(model.CdGymelist);
                        }
                    }
                    UpdateGoyomeiAggregation(new GoyomeiAggregationModel { CdKaisya = modelList.CdKaisya, CdTenpo = modelList.CdTenpo, CdCstmr = modelList.CdCstmr, CdVcl = modelList.CdVcl, CdRtuke = cdRtt });
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
            }
            catch (Exception ex)
            {
                // トランザクションのロックによるタイムアウトである場合、
                // ログ出力をINFOレベルにする
                string exMessage;
                if (DBUtil.IsTransactionTimeoutException(ex, out exMessage))
                {
                    Log.Info(ex);

                    // タイムアウトエラーがexの中のException(InnerException)にある場合、
                    // ex.Messageではタイムアウトエラーの判断ができなくなるため、
                    // DBUtil.IsTransactionTimeoutException()のexMessageを返す
                    return exMessage;
                }
                else
                {
                    Log.Error(ex);
                }
                
                return ex.Message;
            }
        }

        /// <summary>
        /// 指定された区分のご用命を更新します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtYoyaku">予約年月日 (YYYYMMDD)</param>
        /// <param name="tmYotei">予約時間 (HHMM)</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">内容</param>
        /// <param name="kbGoyomei">ご用命区分</param>
        public void MergeGoyomei(decimal cdYoyaku, string dtYoyaku, string tmYotei, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string kbGoyomei)
        {
            // 内容がなければご用命を削除する
            if (string.IsNullOrEmpty(mjValue))
            {
                this.DbContext.Goyomei.DeleteGoyomei(cdKaisya, cdTenpo, cdYoyaku, kbGoyomei);
            }
            else
            {
                this.DbContext.Goyomei.MergeGoyomei(cdYoyaku, dtYoyaku, tmYotei, cdKaisya, cdTenpo, cdCstmr, cdVcl, cdGoyomei, mjValue, kbGoyomei);
            }
        }

        /// <summary>
        /// 来店受付IDを更新します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        public void UpdateCdRtuke(decimal cdYoyaku, decimal cdRtt)
        {
            this.DbContext.Goyomei.UpdateCdRtuke(cdYoyaku, cdRtt);
        }

        /// <summary>
        /// ご用命マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命マスタリスト</returns>
        public List<GoyomeiMasterDTO> GetMasterList(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}", cdKaisya, cdTenpo));

            List<GoyomeiMasterDTO> masterDtoList = this.DbContext.GoyomeiMaster.GetGoyomeiMasterList(cdKaisya, cdTenpo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return masterDtoList;
        }

        /// <summary>
        /// ご用命集約情報更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="goyomeiType">ご用命集約更新種別</param>
        public void UpdateGoyomeiAggregation(GoyomeiAggregationModel goyomeiAgg) 
        {
            // ご用命集約情報を削除
            if (!string.IsNullOrEmpty(goyomeiAgg.CdKaisya) && !string.IsNullOrEmpty(goyomeiAgg.CdTenpo) && goyomeiAgg.CdCstmr != 0 && goyomeiAgg.CdVcl != 0)
            {
                // 予約時
                this.DbContext.GoyomeiMaster.DeleteTVWL042T(goyomeiAgg.CdKaisya, goyomeiAgg.CdTenpo, goyomeiAgg.CdCstmr, goyomeiAgg.CdVcl);
                // 受付完了前
                this.DbContext.GoyomeiMaster.DeleteTVWL043T(goyomeiAgg.CdKaisya, goyomeiAgg.CdTenpo, goyomeiAgg.CdCstmr, goyomeiAgg.CdVcl);
            }

            // 受付完了後
            if (goyomeiAgg.CdRtuke != 0)
            {
                this.DbContext.GoyomeiMaster.DeleteTVWL044T(goyomeiAgg.CdRtuke);
            }

            // 集約対象の存在チェック
            DataTable dt = this.DbContext.GoyomeiMaster.GetGoyomeiInfo(goyomeiAgg.CdKaisya, goyomeiAgg.CdTenpo, goyomeiAgg.CdCstmr, goyomeiAgg.CdVcl);

            // ご用命集約情報を作成
            if (dt != null && dt.Rows.Count != 0)
            {
                if (!string.IsNullOrEmpty(goyomeiAgg.CdKaisya) && !string.IsNullOrEmpty(goyomeiAgg.CdTenpo) && goyomeiAgg.CdCstmr != 0 && goyomeiAgg.CdVcl != 0)
                {
                    // 予約時
                    this.DbContext.GoyomeiMaster.InsertTVWL042T(goyomeiAgg.CdKaisya, goyomeiAgg.CdTenpo, goyomeiAgg.CdCstmr, goyomeiAgg.CdVcl);
                    // 受付完了前
                    this.DbContext.GoyomeiMaster.InsertTVWL043T(goyomeiAgg.CdKaisya, goyomeiAgg.CdTenpo, goyomeiAgg.CdCstmr, goyomeiAgg.CdVcl);
                }
                // 受付完了後
                if (goyomeiAgg.CdRtuke != 0) 
                {
                    this.DbContext.GoyomeiMaster.InsertTVWL044T(goyomeiAgg.CdRtuke);
                }
            }            
        }

        /// <summary>
        /// ご用命集約情報更新(予約ID)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        public void UpdateGoyomeiAggregation(string cdKaisya, string cdTenpo, decimal cdYoyaku) 
        {
            GoyomeiAggregationModel goyomeiAgg = new GoyomeiAggregationModel();
            goyomeiAgg.CdKaisya = cdKaisya;
            goyomeiAgg.CdTenpo = cdTenpo;
            goyomeiAgg.CdRtuke = 0;

            // 来店予定リストDBから車両ID、顧客IDの取得
            DataTable gokyakuInfo = this.DbContext.GoyomeiMaster.GetGokyakuInfo(cdKaisya, cdTenpo, cdYoyaku);
            if (gokyakuInfo.Rows.Count > 0)
            {
                goyomeiAgg.CdVcl = Convert.ToDecimal(gokyakuInfo.Rows[0]["CD_VCL"]);
                goyomeiAgg.CdCstmr = Convert.ToDecimal(gokyakuInfo.Rows[0]["CD_CSTMR"]);
                if (gokyakuInfo.Rows[0]["CD_RTT"] != DBNull.Value)
                {
                    goyomeiAgg.CdRtuke = Convert.ToDecimal(gokyakuInfo.Rows[0]["CD_RTT"]);
                }
            }

            // ご用命集約情報更新
            UpdateGoyomeiAggregation(goyomeiAgg);
            
        }

        /// <summary>
        /// ご用命集約情報更新(来店通知ID)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        public void UpdateGoyomeiAggregation(decimal cdRtt)
        {
            GoyomeiAggregationModel goyomeiAgg = new GoyomeiAggregationModel();

            // 来店通知DBから車両ID、顧客IDの取得
            DataTable gokyakuInfo = this.DbContext.GoyomeiMaster.GetGokyakuInfo(cdRtt);
            if (gokyakuInfo.Rows.Count > 0)
            {
                goyomeiAgg.CdKaisya = gokyakuInfo.Rows[0]["CD_KAISYA"].ToString();
                goyomeiAgg.CdTenpo = gokyakuInfo.Rows[0]["CD_TENPO"].ToString();
                goyomeiAgg.CdVcl = Convert.ToDecimal(gokyakuInfo.Rows[0]["CD_VCL"]);
                goyomeiAgg.CdCstmr = Convert.ToDecimal(gokyakuInfo.Rows[0]["CD_CSTMR"]);
                goyomeiAgg.CdRtuke = Convert.ToDecimal(gokyakuInfo.Rows[0]["CD_RTT"]);
            }

            // ご用命集約情報更新
            UpdateGoyomeiAggregation(goyomeiAgg);

        }

        /// <summary>
        /// ご用命集約情報更新(全体)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public void UpdateGoyomeiAggregation(string cdKaisya, string cdTenpo)
        {
            GoyomeiAggregationModel goyomeiAgg = new GoyomeiAggregationModel();
            goyomeiAgg.CdKaisya = cdKaisya;
            goyomeiAgg.CdTenpo = cdTenpo;

            // ご用命情報を取得
            DataTable goyomeiInfo = this.DbContext.GoyomeiMaster.GetGoyomeiInfo(cdKaisya, cdTenpo);
            foreach (DataRow item in goyomeiInfo.Rows)
            {
                if (item["CD_VCL"] != null)
                {
                    goyomeiAgg.CdVcl = Convert.ToDecimal(item["CD_VCL"]);
                }
                if (item["CD_CSTMR"] != null)
                {
                    goyomeiAgg.CdCstmr = Convert.ToDecimal(item["CD_CSTMR"]);
                }
                if (item["CD_RTUKE"] != null && !string.IsNullOrEmpty(item["CD_RTUKE"].ToString()))
                {
                    goyomeiAgg.CdRtuke = Convert.ToDecimal(item["CD_RTUKE"]);
                }
                else 
                {
                    goyomeiAgg.CdRtuke = 0;
                }

                // ご用命集約情報更新
                UpdateGoyomeiAggregation(goyomeiAgg);
            }
        }

        /// <summary>
        /// 重複しているご用命を削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        public void DeleteOverlappingGoyomei(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string dtYoyaku, string tmYotei)
        {
            //対象顧客のご用命を取得
            List<GoyomeiDTO> dtoList = this.DbContext.Goyomei.GetGoyomeiList(cdKaisya, cdTenpo, cdCstmr, cdVcl, dtYoyaku, tmYotei);

            if (dtoList.Count <= 1)
            {
                return;
            }

            //重複チェック
            for (int i = 0; i + 1 < dtoList.Count; i++)
            {
                for (int checkIndex = i + 1; checkIndex < dtoList.Count; checkIndex++)
                {
                    //ご用命コードが 0 又は null、空文字の場合ご用命の内容で比較
                    if (dtoList[i].CdGoyomei == L0Constant.TVWL021TConst.CD_GOYOMEI.Flee || string.IsNullOrEmpty(dtoList[i].CdGoyomei))
                    {
                        //内容が一致した場合
                        if (dtoList[i].MjValue == dtoList[checkIndex].MjValue)
                        {
                            //削除対象の確定処理
                            //2件ともご用命区分がおもてなし('3'または'4')以外の場合削除せず重複チェックに戻る
                            if (!(dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore) &&
                                !(dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore))
                            {
                                continue;
                            }
                            //比較した2件のうち、片方のご用命区分がおもてなし('3'または'4')以外、もう片方のご用命区分がおもてなし('3'または'4')の場合
                            //ご用命区分がおもてなしのご用命を削除対象とする
                            else if ((dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore) &&
                                !(dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore))
                            {
                                this.DbContext.Goyomei.DeleteGoyomeiList(dtoList[i].CdGymelist);
                            }
                            else if (!(dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore) &&
                                (dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore))
                            {
                                this.DbContext.Goyomei.DeleteGoyomeiList(dtoList[checkIndex].CdGymelist);
                            }
                            //2件ともご用命区分がおもてなし('3'または'4')の場合
                            //ご用命リストIDが小さい1件を削除対象とする
                            else if ((dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[i].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore) &&
                                (dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Reservation ||
                                dtoList[checkIndex].KbGoyomei == L0Constant.TVWL021TConst.KB_GOYOMEI.Comstore))
                            {
                                this.DbContext.Goyomei.DeleteGoyomeiList(dtoList[i].CdGymelist);
                            }
                        }
                    }
                    else
                    {
                        //内容が一致した場合
                        if (dtoList[i].CdGoyomei == dtoList[checkIndex].CdGoyomei)
                        {
                            //ご用命リストIDが小さい1件を削除
                            this.DbContext.Goyomei.DeleteGoyomeiList(dtoList[i].CdGymelist);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 予約削除区分を更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="Cstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <param name="deleteOrRestoreFlg">削除/復元フラグ(0:復元　1:削除)</param>
        public void UpdateKbDelReserve(string cdKaisya, string cdTenpo, decimal Cstmr, decimal cdVcl, string dtYoyaku, string tmYotei, string deleteOrRestoreFlg)
        {
            this.DbContext.Goyomei.UpdateKbDelReserve(cdKaisya, cdTenpo, Cstmr, cdVcl, dtYoyaku, tmYotei, deleteOrRestoreFlg);
        }
    }
}
