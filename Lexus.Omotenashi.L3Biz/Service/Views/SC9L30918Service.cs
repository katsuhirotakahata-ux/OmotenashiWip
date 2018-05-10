using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class SC9L30918Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30918Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30918Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        ///// <summary>
        ///// RFIDが更新可能かチェック(※DB内の重複チェック)
        ///// </summary>
        ///// <param name="cdKaisya">会社コード</param>
        ///// <param name="cdTenpo">店舗コード</param>
        ///// <param name="mjTagInfo">RFIDタグ情報</param>
        ///// <returns>true:更新可能(重複なし) false:更新不可(重複あり)</returns>
        //public bool IsUpdateRFID(string cdKaisya, string cdTenpo, string mjTagInfo)
        //{
        //    int result;
        //    result = DbContext.SC9L30918.CheckDuplicationRFID(cdKaisya, cdTenpo, mjTagInfo);

        //    return result>0 ? false:true;
        //}

        ///// <summary>
        ///// RFID登録情報更新
        ///// </summary>
        ///// <param name="cdKaisya">会社コード</param>
        ///// <param name="cdTenpo">店舗コード</param>
        ///// <param name="cdRtt">来店通知ID</param>
        ///// <param name="mjTagInfo">RFIDタグ情報</param>
        ///// <returns>SQL実行結果(更新行数)</returns>
        //public int UpdateRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string mjTagInfo)
        //{
        //    L0ServiceContext

        //    int result;
        //    result = DbContext.SC9L30918.UpdateRFID(cdKaisya, cdTenpo, cdRtt, mjTagInfo);

        //    return result;
        //}

    }
}
