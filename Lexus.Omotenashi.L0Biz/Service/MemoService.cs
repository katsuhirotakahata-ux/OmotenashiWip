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
        public int Remove(string kaisyaCd, string tenpoCd, string vclCd, string cstmrCd)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (String.IsNullOrEmpty(vclCd))
                throw new ArgumentException("Argment Err (vclCd)");

            if (String.IsNullOrEmpty(cstmrCd))
                throw new ArgumentException("Argment Err (cstmrCd)");


            int ret = 0;
            // 申し送りリストの更新
            ret = this.DbContext.MemoRepository.Remove(kaisyaCd, tenpoCd, vclCd, cstmrCd);
            return ret;
        }
        #endregion
    }
}