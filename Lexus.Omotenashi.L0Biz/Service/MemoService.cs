using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class MemoService : BaseService<L0ServiceContext, L0DbAccessContext>, IMemoService
    {
        #region コンストラクタ
        public MemoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開定数

        #endregion

        #region メソッド
        /// <summary>
        /// Customer Info Boardでメモを削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public int Remove(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Remove Begin. kaisyaCd:{0}, tenpoCd:{1}, vclCd:{2}, cstmrCd:{3}"
                                    , kaisyaCd, tenpoCd, vclCd, cstmrCd));
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (vclCd == 0)
                throw new ArgumentException("Argment Err (vclCd)");

            if (cstmrCd == 0)
                throw new ArgumentException("Argment Err (cstmrCd)");

            // 申し送りリストの更新
            int ret = this.DbContext.MemoRepository.Remove(kaisyaCd, tenpoCd, vclCd, cstmrCd);

            Log.Trace(string.Format("Remove End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }
        #endregion
    }
}