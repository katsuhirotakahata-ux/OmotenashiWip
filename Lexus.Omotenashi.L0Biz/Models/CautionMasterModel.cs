using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 留意事項入力マスタModel
    /// </summary>
    public class CautionMasterModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CautionMasterModel()
        {
        }

        /// <summary>
        /// 留意事項入力マスタDTOで初期化
        /// </summary>
        /// <param name="dto">留意事項DTO</param>
        public CautionMasterModel(CautionMasterDTO dto)
        {
            CdRyuui = dto.CdRyuui;
            MjText = dto.MjText;
            MjValue = dto.MjValue;
            KbSelect = 0;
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
        /// ボタン名称
        /// </summary>
        public string MjText { get; set; }

        /// <summary>
        /// 登録文字列
        /// </summary>
        public string MjValue { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public string DtKosin { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        public int KbSelect { get; set; }

        /// <summary>
        /// 編集フラグ
        /// </summary>
        public int KbEdit { get; set; }

        /// <summary>
        /// 優先表示NO
        /// </summary>
        public string NoPriority { get; set; }
    }
}
