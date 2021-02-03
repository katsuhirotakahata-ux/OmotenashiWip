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
        /// <returns>申し送りリスト</returns>
        public TransferOfListModel LoadTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, decimal cdRtuke, int editMode)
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
            List<TransferOfDTO> dtoList = this.DbContext.TransferOf.GetTransferOfList(cdKaisya, cdTenpo, cdCstmr, cdVcl, ddTutied, cdRtuke);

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
                            item.DtSakusei = dto.DtSakusei.ToString("yyyy/MM/dd");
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
                        this.DbContext.TransferOf.CreateTransferOfList(modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, model.MjValue, model.KbTuti, model.DdTutied, code, cdRtt, cdStatus);
                    }
                    else if (model.CdMsoklist != 0 && model.KbSelect == 0)
                    {
                        // 選択フラグが0の場合は削除
                        this.DbContext.TransferOf.DeleteTransferOfList(model.CdMsoklist);
                    }
                    else if (model.CdMsoklist != 0 && model.KbEdit == 1)
                    {
                        // 編集フラグが1の場合は更新
                        this.DbContext.TransferOf.UpdateTransferOfList(model.KbTuti, model.DdTutied, cdRtt, model.CdMsoklist);
                    }
                }
                foreach (TransferOfModel model in modelList.TransferOfList)
                {
                    if (string.IsNullOrEmpty(model.MjValue))
                    {
                        // 申し送りの内容がない場合は次の処理に移る
                        continue;
                    }
                    else if (model.CdMsoklist == 0 && model.KbDelete == 0)
                    {
                        // 申し送りリストIDが0、削除フラグが0の場合は作成
                        this.DbContext.TransferOf.CreateTransferOfList(modelList.CdKaisya, modelList.CdTenpo, modelList.CdCstmr, modelList.CdVcl, model.MjValue, model.KbTuti, model.DdTutied, null, cdRtt, cdStatus);
                    }
                    else if (model.CdMsoklist != 0 && model.KbDelete == 1)
                    {
                        // 削除フラグが1の場合は削除
                        this.DbContext.TransferOf.DeleteTransferOfList(model.CdMsoklist);
                    }
                    else if (model.CdMsoklist != 0 && model.KbEdit == 1)
                    {
                        // 編集フラグが0の場合は更新
                        this.DbContext.TransferOf.UpdateTransferOfList(model.KbTuti, model.DdTutied, cdRtt, model.CdMsoklist);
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
