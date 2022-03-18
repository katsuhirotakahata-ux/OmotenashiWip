using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITransferOfService
    {
        TransferOfListModel LoadTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, decimal cdRtuke, int editMode, decimal cdYoyaku = 0, decimal cdRtt = 0);
        //TransferOfListModel LoadTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, decimal cdRtuke, int editMode, decimal cdYoyaku, decimal cdRtt);
        string CommitTransferOfList(TransferOfListModel modelList);
        string GetCdUkest(decimal cdRtt);

        /// <summary>
        /// 申し送り入力マスタ（メモマスタ）を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>申し送り入力マスタリスト</returns>
        List<TransferOfMasterDTO> GetMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店通知IDを更新します。
        /// </summary>
        /// <param name="cdYoyaku">代表予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        void UpdateCdRtt(decimal cdYoyaku, decimal cdRtt);

        /// <summary>
        /// 予約IDを更新し、重複している申し送りが存在すれば、重複分を削除します。
        /// </summary>
        /// <param name="cdYoyakuOld">旧代表予約ID</param>
        /// <param name="cdYoyakuNew">新代表予約ID</param>
        /// <returns></returns>
        void UpdateCdYoyaku(decimal cdYoyakuOld, decimal cdYoyakuNew);

        /// <summary>
        /// 引数.代表予約IDに紐づく申し送りに対し、引数.予約IDリスト分データを複製します。
        /// </summary>
        /// <param name="cdYoyaku">代表予約ID</param>
        /// <param name="cdYoyakuList">予約IDリスト(予約IDのカンマ区切りリスト)</param>
        /// <returns></returns>
        void CopyTransferOfList(decimal cdYoyaku, string cdYoyakuList);

        /// <summary>
        /// 重複している申し送りを削除します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns></returns>
        void DeleteOverlappingTransferOfList(decimal cdYoyaku);

    }
}
