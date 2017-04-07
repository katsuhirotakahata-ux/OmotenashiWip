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
        }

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


    }
}
