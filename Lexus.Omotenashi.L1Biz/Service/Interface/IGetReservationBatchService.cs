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
        ///  SMB予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="kbCaller">呼び出し元区分</param>
        /// <param name="strCurrentDate">処理日</param>
        void GetReservationBatch(string strKaisya, string strTenpo, int kbCaller, string strCurrentDate = null);

        /// <summary>
        ///  現行i-CROP-J予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="strCurrentDate">処理日</param>
        void GetGenkouICJReservationBatch(string strKaisya, string strTenpo, string strCurrentDate = null);

        /// <summary>
        ///  次期i-CROP-J予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="serverUrl">サーバURL</param>
        /// <param name="sessionId">セッションId</param>
        /// <param name="strCurrentDate">処理日</param>
        void GetJikiICJReservationBatch(string strKaisya, string strTenpo, string serverUrl, string sessionId, string strCurrentDate = null);
    }
}