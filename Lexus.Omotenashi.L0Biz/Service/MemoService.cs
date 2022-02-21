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
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        public int Remove(decimal rttId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Remove Begin. rttId:{0}"
                                    , rttId));
            // 必須項目チェック
            if (rttId == 0)
                throw new ArgumentException("Argment Err (rttId)");

            // 申し送りリストの更新
            int ret = this.DbContext.MemoRepository.Remove(rttId);

            Log.Trace(string.Format("Remove End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }
        #endregion
    }
}