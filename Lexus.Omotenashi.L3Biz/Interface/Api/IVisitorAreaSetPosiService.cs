using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
//using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVisitorAreaSetPosiService
    {
        /// <summary>
        /// 店内お客様位置登録
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        //int Set(CommonKey ck, VisitorAreaInfo arg);
        int Set(CommonParameter cp, VisitorAreaInfo arg);
    }
}
