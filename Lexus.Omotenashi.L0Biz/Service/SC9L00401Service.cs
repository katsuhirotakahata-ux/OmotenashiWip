using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L00401_画面遷移メニューサービス
    /// </summary>
    public class SC9L00401Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L00401Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00401Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数
        /// <summary>
        /// 共通コード
        /// </summary>
        public static class CommonCode
        {
            /// <summary>
            /// 会社コード(全会社共通)
            /// </summary>
            public static readonly string KaisyaCode = "  ";

            /// <summary>
            /// 店舗コード(全店舗共通)
            /// </summary>
            public static readonly string TenpoCode = "   ";

        }
        #endregion


        #region 公開関数

        /// <summary>
        /// メニュー情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メニュー情報リスト</returns>
        public List<SC9L00401MenuInformation> GetMenuInformationList(string cdKaisya, string cdTenpo)
        {
            // ご用命情報取得
            DataTable menuInfo = this.DbContext.SC9L00401.GetMenuInfoList(cdKaisya, cdTenpo);

            List<SC9L00401MenuInformation> list = new List<SC9L00401MenuInformation>();

            if (menuInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, menuInfo);
            }

            return list;
        }

        /// <summary>
        /// 外部メニュー情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>外部サイトメニュー追加情報リスト</returns>
        public List<SC9L00401ExternalMenuInformation> GetExternalMenuInformationList(string cdKaisya, string cdTenpo)
        {
            // ご用命情報取得
            DataTable menuInfo = this.DbContext.SC9L00401.GetExternalMenuInformationList(cdKaisya, cdTenpo);

            List<SC9L00401ExternalMenuInformation> list = new List<SC9L00401ExternalMenuInformation>();

            if (menuInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, menuInfo);
            }

            return list;
        }

        /// <summary>
        /// 未読のお知らせ件数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        public int GetNoticeCountService(string cdKaisya, string cdSyain)
        {
            return this.DbContext.SC9L00401.GetNoticeCount(cdKaisya, cdSyain);
        }

        #endregion
    }
}
