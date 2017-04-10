using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class GoyomeiMasterModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public GoyomeiMasterModel()
        {
        }

        /// <summary>
        /// ご用命入力補助マスタDTOで初期化
        /// </summary>
        /// <param name="dto">ご用命入力補助マスタDTO</param>
        public GoyomeiMasterModel(GoyomeiMasterDTO dto)
        {
            CdGoyomei = dto.CdGoyomei;
            MjText = dto.MjText;
            MjValue = dto.MjValue;
            KbSelect = 0;
        }

        /// <summary>
        /// ご用命リストID
        /// </summary>
        public decimal CdGymeList { get; set; }

        /// <summary>
        /// ご用命コード
        /// </summary>
        public string CdGoyomei { get; set; }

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
        /// 選択フラグ
        /// </summary>
        public int KbSelect { get; set; }
    }
}
