using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20218_洗車一覧ボードサービス
    /// </summary>
    public class SC9L20218Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20218Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20218Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 洗車一覧を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns></returns>
        public List<SC9L20218Detail> GetWashCarList(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            L0ServiceContext l0SvcCon = new L0ServiceContext("SC9L20218", this.ServiceContext);

            var list = new List<SC9L20218Detail>();
            return list;
        }
    }
}
