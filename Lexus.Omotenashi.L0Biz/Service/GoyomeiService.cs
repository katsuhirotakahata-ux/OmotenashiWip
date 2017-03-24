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
        /// <param name="cdRtuke">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>ご用命リスト</returns>
        public List<GoyomeiModel> LoadGoyomeiList(string cdYoyaku, string cdRtuke, string cdCstmr, string cdVcl)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdYoyaku:{0}, cdRtuke:{1}, cdCstmr:{2}, cdVcl:{3}", cdYoyaku, cdRtuke, cdCstmr, cdVcl));

            List<GoyomeiModel> modelList = new List<GoyomeiModel>();

            List<GoyomeiDTO> dtoList = this.DbContext.Goyomei.GetGoyomeiList(cdYoyaku, cdRtuke, cdCstmr, cdVcl);

            foreach (GoyomeiDTO dto in dtoList)
            {
                modelList.Add(new GoyomeiModel(dto));
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return modelList;
        }

        /// <summary>
        /// ご用命リストを保存します。
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="modelList">ご用命リスト</param>
        /// <param name="cdYoyaku">予約ID：来店予定詳細のみ</param>
        /// <returns>正常終了時は"OK"</returns>
        public string CommitGoyomeiList(string cdCstmr, string cdVcl, List<GoyomeiModel> modelList, string cdYoyaku = null)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. cdCstmr:{0}, cdVcl:{1}, modelList:{2}, cdYoyaku:{3}", cdCstmr, cdVcl, modelList, cdYoyaku));

                foreach (GoyomeiModel model in modelList)
                {
                    if (string.IsNullOrEmpty(model.MjValue))
                    {
                        // ご用命の内容がない場合は次の処理に移る
                        continue;
                    }
                    else if (string.IsNullOrEmpty(model.CdGymelist) && model.CdStatus == L0Constant.TVWL021TConst.CD_STATUS.Effectiveness)
                    {
                        // ご用命リストIDが無く、ステータスが有効の場合は作成
                        this.DbContext.Goyomei.CreateGoyomeiList(cdYoyaku, model.CdRtuke, cdCstmr, cdVcl, model.CdGoyomei, model.MjValue);
                    }
                    else if (!string.IsNullOrEmpty(model.CdGymelist) && model.KbSmb == 0)
                    {
                        // ご用命リストIDが有り、SMBその他ご用命以外の場合は更新
                        this.DbContext.Goyomei.UpdateGoyomeiList(model.CdRtuke, model.CdStatus, model.CdGymelist);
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
