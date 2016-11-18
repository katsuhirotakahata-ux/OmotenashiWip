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
    public class CustomerDetailsWorkStatusService : BaseService<L0ServiceContext, L0DbAccessContext>, ICustomerDetailsWorkStatusService
    {
        public CustomerDetailsWorkStatusService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 作業状況表示データ取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public CustomerDetailsWorkStatusModel GetWorkStatus(string CdKaisya, string CdTenpo, decimal rttId)
        {
            CustomerDetailsWorkStatusModel ret = new CustomerDetailsWorkStatusModel();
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
            CustomerDetailsWorkStatusDTO rData = this.DbContext.CustomerDetailsWorkStatus.GetCustomerDetailsWorkStatus(CdKaisya, CdTenpo, rttId);
            ret.SetRepositoryDto(rData);

            return ret;
        }

    }
}
