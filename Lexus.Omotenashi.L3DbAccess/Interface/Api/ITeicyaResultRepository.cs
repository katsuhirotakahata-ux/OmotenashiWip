using System.Data.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface ITeicyaResultRepository
    {

        /// <summary>
        /// 来店者_店内情報の更新
        /// </summary>
        /// <param name="dto">来店者_店内情報テーブルDTO</param>
        /// <param name="nextTeicyaTime">次回呈茶予定までの間隔</param>
        /// <param name="isTeicyaTime">時間経過による呈茶必要</param>
        /// <returns>更新件数</returns>
        int UpdateVisitorTenpoInfo(VisitorTenpoInfoT_DTO dto, string nextTeicyaTime, string isTeicyaTime);

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="dto">来店者/同伴者ステータスDTO</param>
        /// <returns>更新件数</returns>
        int UpdateVisitorStatus(VisitorStatusT_DTO dto);

        /// <summary>
        /// 呈茶実績履歴を追加する
        /// </summary>
        /// <param name="dto">呈茶実績履歴DTO</param>
        /// <returns>作成結果</returns>
        int InsertTeicyaActualHistory(TeicyaActualHistoryT_DTO dto);
    }
}
