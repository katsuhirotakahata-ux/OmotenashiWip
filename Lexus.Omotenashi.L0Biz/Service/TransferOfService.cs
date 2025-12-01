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
using Lexus.Omotenashi.Common.DbUtil;
using System.Data;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class TransferOfService : BaseService<L0ServiceContext, L0DbAccessContext>, ITransferOfService
    {
        public TransferOfService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 申し送りリストを読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="cdRtuke">完了来店受付ID</param>
        /// <param name="editMode">編集モード(0:編集不可, 1:編集可)</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>申し送りリスト</returns>
        public TransferOfListModel LoadTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, decimal cdRtuke, int editMode, decimal cdYoyaku, decimal cdRtt)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdCstmr:{2}, cdVcl:{3}, ddTutied:{4}, cdRtuke:{5}, editMode:{6}", cdKaisya, cdTenpo, cdCstmr, cdVcl, ddTutied, cdRtuke, editMode));

            TransferOfListModel modelList = new TransferOfListModel()
            {
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
                CdCstmr = cdCstmr,
                CdVcl = cdVcl,
                EditMode = editMode,
                TransferOfMasterList = new List<TransferOfMasterModel>(),
                TransferOfList = new List<TransferOfModel>()
            };

            List<TransferOfMasterDTO> masterDtoList = this.DbContext.TransferOfMaster.GetTransferOfMasterList(cdKaisya, cdTenpo);

            foreach (TransferOfMasterDTO dto in masterDtoList)
            {
                var model = new TransferOfMasterModel(dto);
                // 振り分け
                if (L0Constant.TVWL025MConst.CD_MOUSI.FuncControlItmeRange.Contains(model.CdMousi))
                {
                    // 機能制御設定項目に該当する場合
                    model.FgFuncSetting = 1;
                }
                else
                {
                    // 機能制御設定項目に該当しない場合
                    model.FgFuncSetting = 0;
                }
                modelList.TransferOfMasterList.Add(model);
            }

            DateTime dtTaiten = this.DbContext.TransferOf.GetLeaveDate(cdRtuke);

            var rsepresentYoyakuId = cdYoyaku;

            if (cdYoyaku != 0)
            {
                // 予約IDが存在する場合、代表予約IDを取得
                rsepresentYoyakuId = ServiceContext.ReservationService.GetRepresentYoyakuIdFromCdYoyaku(cdYoyaku);
            }

            List<TransferOfDTO> dtoList = this.DbContext.TransferOf.GetTransferOfList(ddTutied, rsepresentYoyakuId, cdRtt, cdRtuke);

            foreach (TransferOfDTO dto in dtoList)
            {
                if (string.IsNullOrEmpty(dto.CdMousi))
                {
                    modelList.TransferOfList.Add(new TransferOfModel(dto, dtTaiten));
                }
                else
                {
                    foreach (TransferOfMasterModel item in modelList.TransferOfMasterList)
                    {
                        if (item.CdMousi == dto.CdMousi)
                        {
                            item.CdMsoklist = dto.CdMsoklist;
                            item.KbTuti = dto.KbTuti;
                            item.DdTutied = dto.DdTutied;
                            item.DtSakusei = dto.DtSakusei.ToString();
                            item.DtKosin = dto.DtKosin.ToString();
                            item.KbSelect = 1;
                        }
                    }
                }
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return modelList;
        }

        /// <summary>
        /// 申し送りを保存します。
        /// </summary>
        /// <param name="modelList">申し送りリスト</param>
        /// <returns>正常終了時は"OK"</returns>
        public string CommitTransferOfList(TransferOfListModel modelList)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, CdCstmr:{2}, CdVcl:{3}, EditMode:{4}, TransferOfList:{5}, CdRtt:{6}", modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, modelList.EditMode, modelList.TransferOfList.Count, modelList.CdRtt));

            // 編集可能モードの場合に保存処理を行う
            if (modelList.EditMode == 1)
            {
                decimal cdRtt = 0;
                string cdStatus = L0Constant.TVWL022TConst.CD_STATUS.Effectiveness;
                if (modelList.CdRtt != 0)
                {
                    DataTable dt = this.DbContext.NotifyVisitInfomation.GetNotifyVisitInfoOrg(modelList.CdRtt);
                    if (dt.Rows.Count > 0)
                    {
                        string cdUkest = dt.Rows[0].Field<string>("CD_UKEST");
                        if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(cdUkest))
                        {
                            cdRtt = modelList.CdRtt;
                        }
                        else if (L2Constant.TVWL225TConst.CD_UKEST.Leaving.Equals(cdUkest))
                        {
                            cdRtt = modelList.CdRtt;
                            cdStatus = L0Constant.TVWL021TConst.CD_STATUS.Complete;
                        }
                    }
                }

                foreach (TransferOfMasterModel model in modelList.TransferOfMasterList)
                {
                    if (model.CdMsoklist == 0 && model.KbSelect == 1)
                    {
                        // 申し送り入力マスタを取得
                        string code = null;
                        TransferOfMasterDTO mstData =
                            this.DbContext.TransferOfMaster.GetTransferOfMaster(modelList.CdKaisya, modelList.CdTenpo, model.CdMousi);
                        if (mstData != null)
                        {
                            // マスタに存在する場合は、該当の申し送りコードにて作成
                            code = model.CdMousi;
                        }

                        // 申し送りリストIDが0、選択フラグが1の場合は作成
                        this.DbContext.TransferOf.CreateTransferOfList(modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, model.MjValue, model.KbTuti, model.DdTutied, code, cdRtt, cdStatus, modelList.CdYoyaku, modelList.CdRtt, model.DtSakusei, model.DtKosin);
                    }
                    else if (model.CdMsoklist != 0 && model.KbSelect == 0)
                    {
                        // 選択フラグが0の場合は削除
                        this.DbContext.TransferOf.DeleteTransferOfList(model.CdMsoklist);
                    }
                    else if (model.CdMsoklist != 0 && model.KbEdit == 1)
                    {
                        // 編集フラグが1の場合は更新
                        this.DbContext.TransferOf.UpdateTransferOfList(model.KbTuti, model.DdTutied, cdRtt, model.CdMsoklist, model.MjValue, model.DtKosin);
                    }
                }
                foreach (TransferOfModel model in modelList.TransferOfList)
                {
                    if (string.IsNullOrEmpty(model.MjValue) && model.KbDelete == 1)
                    {
                        // 削除フラグが1の場合は削除
                        this.DbContext.TransferOf.DeleteTransferOfList(model.CdMsoklist);
                    }
                    else if (model.CdMsoklist == 0 && model.KbDelete == 0)
                    {
                        // 申し送りリストIDが0、削除フラグが0の場合は作成
                        this.DbContext.TransferOf.CreateTransferOfList(modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, model.MjValue, model.KbTuti, model.DdTutied, null, cdRtt, cdStatus, modelList.CdYoyaku, modelList.CdRtt, model.DtSakusei, model.DtKosin);
                    }
                    else if (model.CdMsoklist != 0 && model.KbDelete == 1)
                    {
                        // 削除フラグが1の場合は削除
                        this.DbContext.TransferOf.DeleteTransferOfList(model.CdMsoklist);
                    }
                    else if (model.CdMsoklist != 0 && model.KbEdit == 1)
                    {
                        // 編集フラグが1の場合は更新
                        this.DbContext.TransferOf.UpdateTransferOfList(model.KbTuti, model.DdTutied, cdRtt, model.CdMsoklist, model.MjValue, model.DtKosin);
                    }
                }
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return "OK";
        }

        /// <summary>
        /// 来店通知の受付ステータスを取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知の受付ステータス</returns>
        public string GetCdUkest(decimal cdRtt)
        {
            return GetRaitenTuti(cdRtt).CdUkest;
        }

        /// <summary>
        /// 申し送り入力マスタ（メモマスタ）を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>申し送り入力マスタリスト</returns>
        public List<TransferOfMasterDTO> GetMasterList(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}", cdKaisya, cdTenpo));

            List<TransferOfMasterDTO> masterDtoList = this.DbContext.TransferOfMaster.GetTransferOfMasterList(cdKaisya, cdTenpo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return masterDtoList;
        }

        /// <summary>
        /// 来店通知IDを更新します。
        /// </summary>
        /// <param name="cdYoyaku">代表予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public void UpdateCdRtt(decimal cdYoyaku, decimal cdRtt)
        {
            // 引数.代表予約IDが0でない場合、申し送り情報を取得
            if (cdYoyaku == 0)
            {
                return;
            }

            var CdMSOKLists = new List<decimal>();

            //申し送りリストIDを取得
            DataTable dt = this.DbContext.TransferOf.GetCdMSOKList(cdYoyaku);

            if (dt != null && dt.Rows.Count != 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    CdMSOKLists.Add(Convert.ToDecimal(row["CD_MSOKLIST"]));
                }
            }
            else
            {
                return;
            }

            //申し送りリストIDが取得できた場合、来店通知IDを更新
            this.DbContext.TransferOf.UpdateCdRtt(cdRtt, CdMSOKLists);

        }

        /// <summary>
        /// 予約IDを更新し、重複している申し送りが存在すれば、重複分を削除します。
        /// </summary>
        /// <param name="cdYoyakuOld">旧代表予約ID</param>
        /// <param name="cdYoyakuNew">新代表予約ID</param>
        /// <returns></returns>
        public void UpdateCdYoyaku(decimal cdYoyakuOld, decimal cdYoyakuNew)
        {
            // 予約IDの更新
            this.DbContext.TransferOf.UpdateCdYoyaku(cdYoyakuOld, cdYoyakuNew);

            // 重複している申し送りの削除
            DeleteOverlappingTransferOfList(cdYoyakuNew);
        }

        /// <summary>
        /// 引数.代表予約IDに紐づく申し送りに対し、引数.予約IDリスト分データを複製します。
        /// </summary>
        /// <param name="cdYoyaku">代表予約ID</param>
        /// <param name="cdYoyakuList">予約IDリスト(予約IDのカンマ区切りリスト)</param>
        /// <returns></returns>
        public void CopyTransferOfList(decimal cdYoyaku, string cdYoyakuList)
        {
            // 予約IDリストをカンマ区切りで分割する
            var cdYoyakus = cdYoyakuList.Split(',');

            if (cdYoyakus.Count() == 1)
            {
                //予約IDリストの件数が1件の場合、複製の必要がないため処理を終了
                return;
            }

            // 代表予約IDを除いた予約IDリストを作成
            var copyCdYoyakus = cdYoyakus.Where(x => x != cdYoyaku.ToString());

            foreach (var item in copyCdYoyakus)
            {
                // 申し送り情報を複製
                this.DbContext.TransferOf.CopyTransferOfList(cdYoyaku, item);
            }
        }

        /// <summary>
        /// 重複している申し送りを削除します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns></returns>
        public void DeleteOverlappingTransferOfList(decimal cdYoyaku)
        {
            // 重複している申し送り情報の取得
            var dt = this.DbContext.TransferOf.GetOverlappingTransferOfList(cdYoyaku);

            if (dt == null || dt.Rows.Count <= 1)
            {
                // 重複している申し送り情報が1件以下の場合は処理を終了する
                return;
            }

            // 削除対象リスト
            var deleteList = new List<decimal>();

            for (var i = 1; i < dt.Rows.Count; i++)
            {
                // 対象の申し送りコード
                var cdMousi = dt.Rows[i].Field<string>("CD_MOUSI");

                if (dt.Rows[i - 1].Field<string>("CD_MOUSI") == cdMousi)
                {
                    // i-1件目の内部変数.申し送りリスト.申し送りコードとi件目の内部変数.申し送りリスト.申し送りコードが同じ場合
                    if (cdMousi != null)
                    {
                        // 申し送りコードがNULLでない場合
                        deleteList.Add(Convert.ToDecimal(dt.Rows[i]["CD_MSOKLIST"]));
                    }
                    else
                    {
                        // 申し送りコードがNULLの場合
                        if (dt.Rows[i - 1].Field<string>("MJ_VALUE") == dt.Rows[i].Field<string>("MJ_VALUE"))
                        {
                            // i-1件目の内部変数.申し送りリスト.内容とi件目の内部変数.申し送りリスト.内容が同じ場合
                            deleteList.Add(Convert.ToDecimal(dt.Rows[i]["CD_MSOKLIST"]));
                        }
                    }
                }
            }

            if (deleteList.Count > 0)
            {
                // 申し送りリストの削除対象が存在する場合、重複申し送りの削除
                this.DbContext.TransferOf.DeleteOverlappingTransferOfList(deleteList);
            }

        }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        private NotifyVisitModel GetRaitenTuti(decimal cdRtt)
        {
            var raitenData = new NotifyVisitModel();
            var dtRaitenTuti = this.DbContext.ReceptionRepository.GetRaitenTutiData(cdRtt);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return raitenData;
            }

            CommonUtil.SetDTOValueFromDataTable(raitenData, dtRaitenTuti);
            return raitenData;
        }
    }
}
