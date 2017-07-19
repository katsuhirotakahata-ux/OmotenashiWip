using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ECareService : BaseService<L0ServiceContext, L0DbAccessContext>, IECareService
    {
        public ECareService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 取得対象期間(月)のデフォルト値
        /// </summary>
        private const int MONTH_DEFAULT = 3;

        /// <summary>
        /// 取得対象期間(月)の設定値マスタ業務ブロックコード
        /// </summary>
        private const string MONTH_BLOCK_CD = "L00";

        /// <summary>
        /// 取得対象期間(月)の設定値マスタ設定値コード
        /// </summary>
        private const string MONTH_SETTING_CD = "0006";

        /// <summary>
        /// eケア情報リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>eケア情報リスト</returns>
        public List<CustomerDetailsECareModel> GetECareList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("cdKaisya");
            }
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("cdTenpo");
            }

            // 対象期間を取得
            int months = MONTH_DEFAULT;
            var sm = ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, MONTH_BLOCK_CD, MONTH_SETTING_CD);
            if (sm != null)
            {
                if (int.TryParse(sm.SettingValue, out months) == false)
                {
                    months = MONTH_DEFAULT;
                }
            }
            DateTime date = DateTime.Now.Date.AddMonths(-months);

            // eケア情報を取得
            var dtoList = DbContext.CustomerDetails.GetECareList(cdKaisya, cdVcl, cdCstmr, date);
            var list = new List<CustomerDetailsECareModel>();
            foreach (var dto in dtoList)
            {
                list.Add(new CustomerDetailsECareModel(dto));
            }
            return list;
        }
    }
}
