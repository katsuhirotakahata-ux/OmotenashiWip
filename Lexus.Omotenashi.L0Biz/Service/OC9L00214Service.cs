using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00214Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00214Service
    {
        public OC9L00214Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 作業状況を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public OC9L00214Model GetWorkStatus(string CdKaisya, string CdTenpo, decimal rttId)
        {
            OC9L00214Model ret = new OC9L00214Model();
            ret.CdKaisya = CdKaisya;
            ret.CdTenpo = CdTenpo;
            ret.rttCd = rttId;

            // 会社コードエラー
            if (String.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コードエラー
            if (String.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 作業状況を取得
            OC9L00214DTO rData = this.DbContext.OC9L00214.GetCustomerDetailsWorkStatus(CdKaisya, CdTenpo, rttId);
            ret.SetRepositoryDto(rData);

            return ret;
        }

    }
}
