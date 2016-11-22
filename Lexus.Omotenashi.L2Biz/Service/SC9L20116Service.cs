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
    /// SC9L20116_来店情報 受付詳細画面サービス
    /// </summary>
    public class SC9L20116Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20116Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20116Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        public TVWL225TDTO GetNotifyVisitInfo(decimal notifyVisitId)
        {
            TVWL225TDTO dto = new TVWL225TDTO();

            DataTable dt = this.DbContext.SC9L20116Repository.GetNotifyVisitInfo(notifyVisitId);

            if (dt != null && dt.Rows.Count != 0)
            {
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }
            return dto;
        }

        /// <summary>
        /// 来店通知チップのステータスチェック
        /// </summary>
        /// <returns>true/false</returns>
        public bool CheckNotifyVisitInfo(decimal notifyVisitId)
        {
            return this.DbContext.SC9L20116Repository.CheckNotifyVisitInfo(notifyVisitId);
        }

        /// <summary>
        /// 来店目的情報を更新する
        /// </summary>
        /// <returns>true/false</returns>
        public void UpdateNotifyVisitInfo(decimal notifyVisitId, DateTime DtUketsike, string CdUkest, string CdUkesya)
        {
            this.DbContext.SC9L20116Repository.UpdateNotifyVisitInfo(notifyVisitId, DtUketsike, CdUkest, CdUkesya);
        }


        #endregion

        
    }
}
