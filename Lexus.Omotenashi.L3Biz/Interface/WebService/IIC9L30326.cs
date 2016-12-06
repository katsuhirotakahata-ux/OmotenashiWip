using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IHogeService
    {
        /// <summary>
        /// エリア情報一覧取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        //int Set(CommonKey ck, VisitorAreaInfo arg);
        int Set();
    }
}
