using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 申し送り入力マスタModel
    /// </summary>
    public class TransferOfMasterModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TransferOfMasterModel()
        {
        }

        /// <summary>
        /// 申し送り入力マスタDTOで初期化
        /// </summary>
        /// <param name="dto">申し送り入力マスタDTO</param>
        public TransferOfMasterModel(TransferOfMasterDTO dto)
        {
            CdMousi = dto.CdMousi;
            MjText = dto.MjText;
            MjValue = dto.MjValue;
            KbTuti = "10";
            KbSelect = 0;
        }

        /// <summary>
        /// 申し送りリストID
        /// </summary>
        public decimal CdMsoklist { get; set; }

        /// <summary>
        /// 申し送り事項コード
        /// </summary>
        public string CdMousi { get; set; }

        /// <summary>
        /// ボタン名称
        /// </summary>
        public string MjText { get; set; }

        /// <summary>
        /// 登録文字列
        /// </summary>
        public string MjValue { get; set; }

        /// <summary>
        /// 通知区分
        /// </summary>
        public string KbTuti { get; set; }

        /// <summary>
        /// 通知終了日
        /// </summary>
        public string DdTutied { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public string DtKosin { get; set; }

        /// <summary>
        /// 編集フラグ
        /// </summary>
        public int KbEdit { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        public int KbSelect { get; set; }

        /// <summary>
        /// 機能設定項目フラグ
        /// </summary>
        public int FgFuncSetting { get; set; }

    }
}
