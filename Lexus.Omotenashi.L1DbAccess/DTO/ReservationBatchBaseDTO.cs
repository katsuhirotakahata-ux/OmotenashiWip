
namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    /// <summary>
    /// 来店予定取得バッチ機能の顧客情報、車両情報の基底DTOクラス
    /// </summary>
    public class ReservationBatchBaseDTO
    {
        /// <summary>
        /// 基幹顧客区分 (1:ai21、2:i-CROP-J)
        /// </summary>
        public string KB_DCSTMR { get; set; }
    }
}
