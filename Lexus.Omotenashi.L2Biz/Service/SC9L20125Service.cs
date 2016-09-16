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
    /// SC9L20125_非通知設定管理画面サービス
    /// </summary>
    public class SC9L20125Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20125Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20125Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20125Model GetInitData(string kaisyaCd, string tenpoCd) 
        {
            SC9L20125Model model = new SC9L20125Model();

            // 非通知種別リスト取得
            model.NonNotifyTypeList = GetNonNotifyTypeList(kaisyaCd, tenpoCd);

            // 非通知車両リスト取得
            model.NonNotifyVclList = GetNonNotifyVclList(kaisyaCd, tenpoCd, string.Empty, string.Empty, string.Empty);

            return model;
        }

        /// <summary>
        /// 検索時の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20125Model GetSearchData(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber)
        {
            SC9L20125Model model = new SC9L20125Model();

            // 非通知車両リスト取得
            model.NonNotifyVclList = GetNonNotifyVclList(kaisyaCd, tenpoCd, nonNotifyType, memo, regNumber);

            return model;
        }

        /// <summary>
        /// 非通知車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        public int DeleteNonNotifyVcl(decimal htsyaryoCd)
        {
            return this.DbContext.SC9L20125Repository.DeleteNonNotifyInfo(htsyaryoCd);
        }

        /// <summary>
        /// Push通知処理
        /// </summary>
        public void SendPush()
        {
            // TODO:Push処理を実装

        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// 非通知種別情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報リスト</returns>
        private List<NonNotifyTypeData> GetNonNotifyTypeList(string kaisyaCd, string tenpoCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.SC9L20125Repository.GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<NonNotifyTypeData> list = new List<NonNotifyTypeData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 非通知車両情報リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">登録No</param>
        /// <returns>非通知車両情報リスト</returns>
        private List<SC9L20125ChipData> GetNonNotifyVclList(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber)
        {
            // 非通知車両情報を取得
            DataTable dt = this.DbContext.SC9L20125Repository.GetNonNotifyVclList(kaisyaCd, tenpoCd, nonNotifyType, memo, regNumber);

            List<SC9L20125ChipData> list = new List<SC9L20125ChipData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }
        
        #endregion
    }
}
