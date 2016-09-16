using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Collections.Generic;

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
        public int CheckInputData { get; set; }

        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        public bool GetNonNotificationVehicleInfo { get; set; }

        /// <summary>
        /// 受信ナンバーから「車両位置情報取得」APIを用いて情報取得する
        /// </summary>
        public bool CheckVisitVehicleInfo { get; set; }

        /// <summary>
        /// 来店予定情報を取得する
        /// </summary>
        public List<TVWL201TDTO> GetReservationInfo { get; set; }
        //TODO 本当は戻り値はList<ReservationDTO>

        /// <summary>
        /// 車両情報を取得する
        /// </summary>
        public TVWL201TDTO GetNotificationCarInfo { get; set; }

        /// <summary>
        /// 未登録車両テーブルの車両情報を取得する
        /// </summary>
        public TVWL201TDTO GetUnRegisteredCarInfo { get; set; }

        /// <summary>
        /// 顧客情報を取得する
        /// </summary>
        public TVWL201TDTO GetCostomerInfo { get; set; }

        /// <summary>
        /// 未登録顧客テーブルの顧客情報を取得する
        /// </summary>
        public TVWL201TDTO GetUnRegisteredCostomerInfo { get; set; }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        public int CreateNonNotificationVehicleInfo { get; set; }

        /// <summary>
        /// 来店通知_顧客の作成
        /// </summary>
        public TVWL201TDTO CreateCostomerInfo { get; set; }

        /// <summary>
        /// オプション項目の値の取得
        /// </summary>
        public string GetOptionalItem { get; set; }
    }
}
