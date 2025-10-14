using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L1Biz;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1Biz.Models;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    public interface IGetReservationBatchService
    {
        /// <summary>
        ///  予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="param">パラメータモデル</param>
        void GetReservationBatch(GetReservationBatchParamModel param);


        /// <summary>
        /// 次期J予約の削除
        /// </summary>
        /// <returns></returns>
        bool DeleteReservationJikiJ();

    }
}