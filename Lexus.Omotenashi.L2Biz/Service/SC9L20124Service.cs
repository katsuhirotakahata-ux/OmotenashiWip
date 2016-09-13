using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.DTO;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2Biz.Models;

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
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusim">登録ＮＯ陸支名称</param>
        /// <param name="syasyu">登録ＮＯ車種区分</param>
        /// <param name="gyotai">登録ＮＯ業態コード</param>
        /// <param name="seiri">登録ＮＯ整理番号</param>
        /// <param name="htSyubetuCd">非通知種別コード</param>
        /// <param name="htMemo">非通知メモ</param>
        /// <param name="httrDt">非通知登録日時</param>
        /// <param name="htTrmei">非通知登録社員名</param>
        /// <param name="nowDt">現在日時</param>
        /// <param name="userid">ユーザーID</param>
        /// <param name="appId">アプリID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(string kaisyaCd, string tenpoCd, string regNoRikusim, string regNoSyasyu
                                           , string regNoGyotai, string regNoSeiri, string htSyubetuCd, string htMemo
                                           , DateTime httrDt, string htTrmei, DateTime nowDt, string userid, string appId)
        {
            // 非通知車両IDを取得
            decimal htsyaryoId = this.DbContext.SC9L20124Repository.GetHtsyaryoCd();

            // 非通知車両情報の登録
            int result = this.DbContext.SC9L20124Repository.CreateNonNotificationInfo(htsyaryoId, kaisyaCd, tenpoCd, regNoRikusim, 
                regNoSyasyu, regNoGyotai, regNoSeiri, htSyubetuCd, htMemo, httrDt, htTrmei, nowDt, userid, appId);










            return 0;
        }

        #endregion
    }
}
