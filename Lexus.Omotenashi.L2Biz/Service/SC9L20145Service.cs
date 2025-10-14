using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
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
            if (searchType == SEARCH_TYPE_DEL)
            {
                DataTable dt = this.DbContext.SC9L20145Repository.ExclusiveCheck(kaisyaCd, tenpoCd, searchType, KaoTutiId);

                if (dt == null || dt.Rows.Count == 0)
                {
                    throw new Exception();
                }
                else
                {
                    L0DbAccess.DTO.TVWL226TDTO dto = new L0DbAccess.DTO.TVWL226TDTO();
                    CommonUtil.SetDTOValueFromDataTable(dto, dt);

                    string kbZyoutai = string.Empty;
                    if (dto.CdKaotoroku == 0)
                    {
                        // 顔登録IDがなければ、状態区分[0:新規]
                        kbZyoutai = L2Constant.TVWL226TConst.KB_ZYOUTAI.New;
                    }
                    else
                    {
                        // 顔登録IDが存在する場合は、紐づくおもてなし顧客の有無を判断
                        DataTable omtenashiCstDt = this.DbContext.SC9L20145Repository.GetOmotenashiKokyaku(dto.CdKaotoroku);
                        if (omtenashiCstDt == null || omtenashiCstDt.Rows.Count == 0)
                        {
                            kbZyoutai = L2Constant.TVWL226TConst.KB_ZYOUTAI.New;
                        }
                        else
                        {
                            kbZyoutai = L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered;
                        }
                    }
                    ret = this.DbContext.SC9L20145Repository.ResetDeleteFaceInfo(KaoTutiId, kbZyoutai);
                }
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
                    TVWL229TDTO dto = new TVWL229TDTO();
                    CommonUtil.SetDTOValueFromDataTable(dto, dt);
                    if (dto.CdKaotoroku == 0)
                    {
                        ret = this.DbContext.SC9L20145Repository.ResetDeleteFaceInfo(dto.CdKaotuti.ToString(), L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                    }
                    else
                    {
                        // 顔登録IDが存在する場合は、紐づくおもてなし顧客の有無を判断
                        DataTable omtenashiCstDt = this.DbContext.SC9L20145Repository.GetOmotenashiKokyaku(dto.CdKaotoroku);
                        if (omtenashiCstDt == null || omtenashiCstDt.Rows.Count == 0)
                        {
                            ret = this.DbContext.SC9L20145Repository.ResetDeleteFaceInfo(dto.CdKaotuti.ToString(), L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                        }
                        else
                        {
                            ret = this.DbContext.SC9L20145Repository.ResetNonNotifFaceInfo(dto.CdKaotuti.ToString());
                        }
                    }
                    // 顔認証非通知設定を削除する
                    ret = this.DbContext.SC9L20145Repository.DeleteNonNotifFaceInfo(KaoTouHttId);
                }
            }
            return ret;
        }
        #endregion

        #region 非公開関数


        #endregion
    }
}
