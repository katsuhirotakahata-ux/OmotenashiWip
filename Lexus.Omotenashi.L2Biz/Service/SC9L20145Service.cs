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
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20145_非通知設定管理(顔認証)画面サービス
    /// </summary>
    public class SC9L20145Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20145Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20145Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        /// <summary>
        /// 検索タイプ:0：削除
        /// </summary>
        private const string SEARCH_TYPE_DEL = "0";

        /// <summary>
        /// 検索タイプ:1：非通知
        /// </summary>
        private const string SEARCH_TYPE_NON = "1";

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<SC9L20145Detail> GetInitData(string kaisyaCd, string tenpoCd)
        {
            return SearchDetail(kaisyaCd, tenpoCd, SEARCH_TYPE_DEL);
        }

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <returns></returns>
        public List<SC9L20145Detail> SearchDetail(string kaisyaCd, string tenpoCd, string searchType)
        {
            List<SC9L20145Detail> dto = new List<SC9L20145Detail>();

            DataTable AllInOne = this.DbContext.SC9L20145Repository.GetNonNotificationInfoList(kaisyaCd, tenpoCd, searchType);

            CommonUtil.SetDTOListValueFromDataTable(dto, AllInOne);

            return dto;
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <returns></returns>
        public int Reset(string kaisyaCd, string tenpoCd, string searchType, string KaoTutiId, string KaoTourokuId, string KaoTouHttId)
        {
            int ret =0;
            L0ServiceContext l0SvcCnt = new L0ServiceContext(ProgramId);
            if (searchType == SEARCH_TYPE_DEL)
            {
                DataTable dt = this.DbContext.SC9L20145Repository.ExclusiveCheck(kaisyaCd, tenpoCd, searchType, KaoTutiId);

                if (dt == null || dt.Rows.Count == 0)
                {
                    throw new Exception();
                }
                else
                {
                    ret = this.DbContext.SC9L20145Repository.ResetDeleteFaceInfo(KaoTutiId);
                }

                l0SvcCnt.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2280", null);
            }
            else
            {
                DataTable dt = this.DbContext.SC9L20145Repository.ExclusiveCheck(kaisyaCd, tenpoCd, searchType, KaoTouHttId);
                if (dt == null || dt.Rows.Count == 0)
                {
                    throw new Exception();
                }
                else
                {
                    if (string.IsNullOrEmpty(dt.Rows[0][0].ToString()) || dt.Rows[0][0].ToString() == "0")
                    {
                        ret = this.DbContext.SC9L20145Repository.ResetDeleteFaceInfo(dt.Rows[0]["CD_KAOTUTI"].ToString());
                    }
                    else
                    {
                        ret = this.DbContext.SC9L20145Repository.ResetNonNotifFaceInfo(KaoTutiId);
                        ret = this.DbContext.SC9L20145Repository.DeleteNonNotifFaceInfo(KaoTouHttId);
                    }
                }
                l0SvcCnt.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2290", null);
            }
            return ret;
        }
        #endregion

        #region 非公開関数


        #endregion
    }
}
