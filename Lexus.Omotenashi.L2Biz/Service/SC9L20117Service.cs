using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20117_洗車詳細画面サービス
    /// </summary>
    public class SC9L20117Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20117Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20117Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// 洗車情報を取得
        /// </summary>
        /// <returns>洗車情報</returns>
        public List<SC9L20117Detail> GetWashCarInfo()
        {
            List<SC9L20117Detail> detail = new List<SC9L20117Detail>();

            DataTable dt = this.DbContext.SC9L20117Repository.GetWashCarInfo();

            if (dt != null && dt.Rows.Count != 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(detail, dt);
            }
            return detail;
        }

        #endregion

        
    }
}
