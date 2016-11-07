using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店者情報
    /// </summary>
    public class OC9L00213Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00213Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00213Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public OC9L00213Model Load(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd)
        {
            var data = new OC9L00213Model();
            return data;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">保存データ</param>
        public void Commit(OC9L00213Model model)
        {

        }
    }
}
