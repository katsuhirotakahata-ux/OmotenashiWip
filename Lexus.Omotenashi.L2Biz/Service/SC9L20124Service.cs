using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.DTO;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.Entity;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20124_非通知追加確認サービス
    /// </summary>
    public class SC9L20124Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20124Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20124Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知DTO</returns>
        public TVWL201TDTO GetNotifyVisitInfo(decimal notifyVisitId) 
        {
            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20124Repository.GetNotifyVisitInfo(notifyVisitId);

            if(dt.Rows.Count < 1){
                return null;
            }

            TVWL201TDTO dto = new TVWL201TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        public List<TVWL202MDTO> GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.SC9L20124Repository.GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<TVWL202MDTO> list = new List<TVWL202MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="entity">TVWL208TテーブルEntity</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(TVWL208TEntity entity, decimal rttCd)
        {
            // 非通知車両IDを取得
            entity.CdHtsyaryo = this.DbContext.SC9L20124Repository.GetHtsyaryoCd();

            // 非通知車両情報の登録
            return this.DbContext.SC9L20124Repository.CreateNonNotificationInfo(entity, rttCd);
        }

        /// <summary>
        /// Push通知処理
        /// </summary>
        public void SendPush() 
        {
            // TODO:Push処理を実装

        }
        #endregion
    }
}
