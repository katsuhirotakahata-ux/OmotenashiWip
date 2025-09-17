using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Api;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// トランザクションデータ削除サービス
    /// </summary>
    class BC9L09907Service : BaseService<L0ServiceContext, L0DbAccessContext>, IBC9L09907Service
    {
        /// <summary>
        /// 販売店コード置換キーワード
        /// </summary>
        private const string CD_HANBAITEN = ":CD_HANBAITEN";

        /// <summary>
        /// 会社コード置換キーワード
        /// </summary>
        private const string CD_KAISYA = ":CD_KAISYA";

        /// <summary>
        /// 店舗コード置換キーワード
        /// </summary>
        private const string CD_TENPO = ":CD_TENPO";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09907Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// SQL文実行処理
        /// </summary>
		/// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="sqlStr">SQL文</param>
        public void SQLImplement(string cdHanbaiten, string cdKaisya, string cdTenpo, string sqlStr)
        {
            //実行件数
            int ret = 0;
            //販売店コード置換
            sqlStr = sqlStr.Replace(CD_HANBAITEN, "'" + cdHanbaiten + "'");
            //会社コード置換
            sqlStr = sqlStr.Replace(CD_KAISYA, "'" + cdKaisya + "'");
            //店舗コード置換
            sqlStr = sqlStr.Replace(CD_TENPO, "'" + cdTenpo + "'");
            //SQL実施
            ret = this.DbContext.BC9L09907.SQLImplement(sqlStr);
            //実行件数
            Log.Info("実行件数：" + ret);
        }
    }
}
