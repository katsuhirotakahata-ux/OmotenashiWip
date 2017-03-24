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

namespace Lexus.Omotenashi.L0Biz.Service
{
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
        /// <returns>留意事項</returns>
        public List<CautionModel> LoadCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, cdCstmr:{3}", cdKaisya, cdTenpo, cdVcl, cdCstmr));

            List<CautionModel> modelList = new List<CautionModel>();

            List<CautionDTO> dtoList = this.DbContext.Caution.GetCautionList(cdKaisya, cdTenpo, cdVcl, cdCstmr);

            foreach (CautionDTO dto in dtoList)
            {

                modelList.Add(new CautionModel(dto));
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return modelList;
        }

        /// <summary>
        /// 留意事項を保存する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="modelList">留意事項</param>
        /// <returns>正常終了時は"OK"</returns>
        public string CommitCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, List<CautionModel> modelList)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, cdCstmr:{3}, modelList:{4}", cdKaisya, cdTenpo, cdVcl, cdCstmr, modelList));

                foreach (CautionModel model in modelList)
                {
                    if (string.IsNullOrEmpty(model.MjRyuui))
                    {
                        // 留意事項がない場合は次の処理に移る
                        continue;
                    }
                    else if (model.CdRyui == 0 && model.KbDelete == 0)
                    {
                        // 留意事項IDが0、削除フラグが0の場合は作成
                        this.DbContext.Caution.CreateCautionList(cdKaisya, cdTenpo, cdVcl, cdCstmr, model.MjRyuui);
                    }
                    else if (model.KbDelete == 1)
                    {
                        // 削除フラグが1の場合は削除
                        this.DbContext.Caution.DeleteCautionList(model.CdRyui);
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
