using Lexus.Omotenashi.L2Biz.DTO;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// C9L20101_ナンバー通知APIのモデルクラス
    /// </summary>
    public class IC9L20101ViewModel
    {
        /// <summary>
        /// 入力チェック
        /// </summary>
        public string CheckInputData { get; set; }

        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        public bool GetNonNotificationVehicleInfo { get; set; }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        public int CreateNonNotificationVehicleInfo { get; set; }
    }
}
