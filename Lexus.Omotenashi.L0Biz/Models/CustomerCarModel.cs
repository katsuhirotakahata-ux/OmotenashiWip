
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 重要メモ情報Model
    /// </summary>
    public class CustomerCarModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerCarModel()
        {
        }

        /// <summary>
        /// 重要メモで初期化
        /// </summary>
        /// <param name="dto">重要メモDTO</param>
        public CustomerCarModel(CustomerCarDTO dto)
        {
            CdDcstmr = dto.CdDcstmr;
            CdNoRikusi = dto.CdNoRikusi;
            KbNoSyasyu = dto.KbNoSyasyu;
            CdNoGyotai = dto.CdNoGyotai;
            NoNoSeiri = dto.NoNoSeiri;
        }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支コード
        /// </summary>
        public string CdNoRikusi { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        public string KbNoSyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        public string CdNoGyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        public string NoNoSeiri { get; set; }

    }
}
