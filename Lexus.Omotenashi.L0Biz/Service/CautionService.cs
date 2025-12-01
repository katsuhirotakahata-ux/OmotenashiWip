using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 留意事項
    /// </summary>
    public class CautionService : BaseService<L0ServiceContext, L0DbAccessContext>, ICautionService
    {
        public CautionService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 留意事項を読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="editMode">編集モード(0:編集不可, 1:編集可)</param>
        /// <returns>留意事項リスト</returns>
        public CautionListModel LoadCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, int editMode)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, cdCstmr:{3}, editMode:{4}", cdKaisya, cdTenpo, cdVcl, cdCstmr, editMode));

            CautionListModel modelList = new CautionListModel()
            {
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
                CdVcl = cdVcl,
                CdCstmr = cdCstmr,
                EditMode = editMode,
                CautionMasterList = new List<CautionMasterModel>(),
                CautionList = new List<CautionModel>()
            };

            List<CautionMasterDTO> masterDtoList = this.DbContext.CautionMaster.GetCautionMasterList(cdKaisya, cdTenpo);

            foreach (CautionMasterDTO dto in masterDtoList)
            {
                modelList.CautionMasterList.Add(new CautionMasterModel(dto));
            }

            List<CautionDTO> dtoList = this.DbContext.Caution.GetCautionList(cdKaisya, cdTenpo, cdVcl, cdCstmr);

            foreach (CautionDTO dto in dtoList)
            {
                if (string.IsNullOrEmpty(dto.CdRyuui))
                {
                    modelList.CautionList.Add(new CautionModel(dto));
                }
                else
                {
                    foreach (CautionMasterModel item in modelList.CautionMasterList)
                    {
                        if (item.CdRyuui == dto.CdRyuui)
                        {
                            item.CdRyui = dto.CdRyui;
                            item.KbSelect = 1;
                            item.DtSakusei = dto.DtSakusei.ToString();
                            item.DtKosin = dto.DtKosin.ToString();
                            item.NoPriority = dto.NoPriority;
                            break;
                        }
                    }
                }
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return modelList;
        }

        /// <summary>
        /// 留意事項を保存する
        /// </summary>
        /// <param name="modelList">留意事項リスト</param>
        /// <returns>正常終了時は"OK"</returns>
        public string CommitCautionList(CautionListModel modelList)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, CdVcl:{2}, CdCstmr:{3}, EditMode:{4}, CautionList:{5}", modelList.CdKaisya, modelList.CdTenpo, modelList.CdVcl, modelList.CdCstmr, modelList.EditMode, modelList.CautionList.Count));

                // 編集可能モードの場合に保存処理を行う
                if (modelList.EditMode == 1)
                {
                    foreach (CautionMasterModel model in modelList.CautionMasterList)
                    {
                        if (model.CdRyui == 0 && model.KbSelect == 1)
                        {
                            // 留意事項入力マスタを取得
                            string code = null;
                            CautionMasterDTO mstData =
                                this.DbContext.CautionMaster.GetCautionMaster(modelList.CdKaisya, modelList.CdTenpo, model.CdRyuui);
                            if (mstData != null)
                            {
                                // マスタに存在する場合は、該当の留意事項コードにて作成
                                code = model.CdRyuui;
                            }

                            // 選択フラグが1の場合は作成
                            this.DbContext.Caution.CreateCautionList(modelList.CdKaisya, modelList.CdTenpo, modelList.CdVcl, modelList.CdCstmr, model.MjValue, code, model.DtSakusei, model.DtKosin, model.NoPriority);
                        }
                        else if (model.CdRyui != 0 && model.KbSelect == 0)
                        {
                            // 留意事項IDが0以外で、削除フラグが1の場合は削除
                            this.DbContext.Caution.DeleteCautionList(model.CdRyui);
                        }
                        else if (model.CdRyui != 0 && model.KbEdit == 1)
                        {
                            // 留意事項IDが0以外で、編集フラグが1の場合は更新
                            // 留意事項入力マスタを取得
                            string code = null;
                            CautionMasterDTO mstData =
                                this.DbContext.CautionMaster.GetCautionMaster(modelList.CdKaisya, modelList.CdTenpo, model.CdRyuui);
                            if (mstData != null)
                            {
                                // マスタに存在する場合は、該当の留意事項コードにて作成
                                code = model.MjValue;
                            }
                            this.DbContext.Caution.UpdateCautionList(code, model.CdRyui, model.DtKosin, model.NoPriority);
                        }
                    }
                    foreach (CautionModel model in modelList.CautionList)
                    {
                        if (string.IsNullOrEmpty(model.MjRyuui) && model.KbDelete == 1)
                        {
                            // 留意事項がない、削除フラグが1の場合は削除
                            this.DbContext.Caution.DeleteCautionList(model.CdRyui);
                        }
                        else if (model.CdRyui == 0 && model.KbDelete == 0)
                        {
                            // 留意事項IDが0、削除フラグが0の場合は作成
                            this.DbContext.Caution.CreateCautionList(modelList.CdKaisya, modelList.CdTenpo, modelList.CdVcl, modelList.CdCstmr, model.MjRyuui, null, model.DtSakusei, model.DtKosin, model.NoPriority);
                        }
                        else if (model.CdRyui != 0 && model.KbDelete == 1)
                        {
                            // 留意事項IDが0以外で、削除フラグが1の場合は削除
                            this.DbContext.Caution.DeleteCautionList(model.CdRyui);
                        }
                        else if (model.CdRyui != 0 && model.KbEdit == 1)
                        {
                            // 留意事項IDが0以外で、編集フラグが1の場合は更新
                            this.DbContext.Caution.UpdateCautionList(model.MjRyuui, model.CdRyui, model.DtKosin, model.NoPriority);
                        }
                    }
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
        /// 留意事項入力マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項入力マスタリスト</returns>
        public List<CautionMasterDTO> GetMasterList(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}", cdKaisya, cdTenpo));

            List<CautionMasterDTO> masterDtoList = this.DbContext.CautionMaster.GetCautionMasterList(cdKaisya, cdTenpo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return masterDtoList;
        }

    }
}
