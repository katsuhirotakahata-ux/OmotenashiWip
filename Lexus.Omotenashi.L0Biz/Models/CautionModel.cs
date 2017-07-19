using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 留意事項モデル
    /// </summary>
    public class CautionModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CautionModel()
        {
        }

        /// <summary>
        /// 留意事項DTOで初期化
        /// </summary>
        /// <param name="dto">留意事項DTO</param>
        public CautionModel(CautionDTO dto)
        {
            CdRyui = dto.CdRyui;
            CdRyuui = dto.CdRyuui;
            MjRyuui = dto.MjRyuui;
            DtSakusei = dto.DtSakusei.ToString("yyyy/MM/dd");
            KbDelete = 0;
        }

        /// <summary>
        /// 留意事項ID
        /// </summary>
        public decimal CdRyui { get; set; }

        /// <summary>
        /// 留意事項コード
        /// </summary>
        public string CdRyuui { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DtSakusei { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        public int KbDelete { get; set; }
    }
}
