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
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="editMode">編集モード(0:編集不可, 1:編集可)</param>
        /// <returns>ご用命リスト</returns>
        public GoyomeiListModel LoadGoyomeiList(decimal cdYoyaku, decimal cdRtuke, decimal cdCstmr, decimal cdVcl, int editMode)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdYoyaku:{0}, cdRtuke:{1}, cdCstmr:{2}, cdVcl:{3}, editMode:{4}", cdYoyaku, cdRtuke, cdCstmr, cdVcl, editMode));

            GoyomeiListModel modelList = new GoyomeiListModel()
            {
                CdYoyaku = cdYoyaku,
                CdRtuke = cdRtuke,
                CdCstmr = cdCstmr,
                CdVcl = cdVcl,
                EditMode = editMode,
                GoyomeiList = new List<GoyomeiModel>()
            };

            List<GoyomeiDTO> dtoList = this.DbContext.Goyomei.GetGoyomeiList(cdYoyaku, cdRtuke, cdCstmr, cdVcl);

            foreach (GoyomeiDTO dto in dtoList)
            {
                modelList.GoyomeiList.Add(new GoyomeiModel(dto));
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
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. CdYoyaku:{0}, CdRtuke:{1}, CdCstmr:{2}, CdVcl:{3}, EditMode:{4}, GoyomeiList:{5}", modelList.CdYoyaku, modelList.CdRtuke, modelList.CdCstmr, modelList.CdVcl, modelList.EditMode, modelList.GoyomeiList.Count));

                // 編集可能モードの場合に保存処理を行う
                if (modelList.EditMode == 1)
                {
                    foreach (GoyomeiModel model in modelList.GoyomeiList)
                    {
                        if (string.IsNullOrEmpty(model.MjValue))
                        {
                            // ご用命の内容がない場合は次の処理に移る
                            continue;
                        }
                        else if (model.CdGymelist == 0 && model.CdStatus == L0Constant.TVWL021TConst.CD_STATUS.Effectiveness)
                        {
                            // ご用命リストIDが0、ステータスが有効の場合は作成
                            this.DbContext.Goyomei.CreateGoyomeiList(modelList.CdYoyaku, model.CdRtuke, modelList.CdCstmr, modelList.CdVcl, model.CdGoyomei, model.MjValue);
                        }
                        else if (model.CdGymelist != 0 && model.KbSmb == 0)
                        {
                            // ご用命リストIDが0以外で、SMBその他ご用命以外の場合は更新
                            this.DbContext.Goyomei.UpdateGoyomeiList(model.CdRtuke, model.CdStatus, model.CdGymelist);
                        }
                    }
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
    }
}
