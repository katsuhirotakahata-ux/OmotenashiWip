using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)のモデルクラス
    /// </summary>
    public class SC9L20115Model : BaseModel
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20115Model()
        {
            VisitAreaData = new SC9L20115AreaData();
            ComingStoreAreaData = new SC9L20115AreaData();
            ClosedAreaData = new SC9L20115AreaData();
            DeleteAreaData = new SC9L20115AreaData();
        }

        #endregion

        #region 公開プロパティ
        /// <summary>
        /// 端末ID
        /// </summary>
        public string cdTanmatu { get; set; }

        /// <summary>
        /// 通知除外設定
        /// </summary>
        public string cdZyogai { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<TVWL206MDTO> raitenmokutekiList { get; set; }

        /// <summary>
        /// 来店エリアチップデータ
        /// </summary>
        public SC9L20115AreaData VisitAreaData { get; set; }

        /// <summary>
        /// 店内エリアチップデータ
        /// </summary>
        public SC9L20115AreaData ComingStoreAreaData { get; set; }

        /// <summary>
        /// 退店エリアチップデータ
        /// </summary>
        public SC9L20115AreaData ClosedAreaData { get; set; }

        /// <summary>
        /// 削除/非通知エリアチップデータ
        /// </summary>
        public SC9L20115AreaData DeleteAreaData { get; set; }

        /// <summary>
        /// 来店履歴エリアチップデータ
        /// </summary>
        public SC9L20115AreaData VisitHistoryAreaData { get; set; }

        /// <summary>
        /// アンドンエリア情報
        /// </summary>
        public SC9L20115AndonAreaData AndonData { get; set; }

        /// <summary>
        /// 顔認証エリアの表示対象リストの初期選択値
        /// </summary>
        public string FaceAreaInitDispType { get; set; }

        /// <summary>
        /// 顔認証エリア情報
        /// </summary>
        public SC9L20115FaceAreaData FaceAreaData { get; set; }

        /// <summary>
        /// ゲートカメラ情報リスト
        /// </summary>
        public List<SC9L20115GateCameraData> GateCameraList { get; set; }

        /// <summary>
        /// 顔カメラ情報リスト
        /// </summary>
        public List<SC9L20115GateCameraData> FaceCameraList { get; set; }

        /// <summary>
        /// アバターアイコンリスト
        /// </summary>
        public List<FaceChipData> AvatarIconList { get; set; }

        /// <summary>
        /// カメラ設定画面表示フラグ
        /// </summary>
        public string isDispGKSetting { get; set; }

        /// <summary>
        /// 顔カメラ設定画面表示フラグ
        /// </summary>
        public string isDispKCSetting { get; set; }

        /// <summary>
        /// ラウンジ残席管理実施有無区分
        /// </summary>
        public string IsDispLoungeAndon { get; set; }

        /// <summary>
        /// 洗車待ち時間取得間隔
        /// </summary>
        public string DelayTime { get; set; }

        /// <summary>
        ///  HurryUp!表示までの時間
        /// </summary>
        public int HurryUpDisplayTime { get; set; }

        /// <summary>
        /// 来店目的未選択時のエラーメッセージ
        /// </summary>
        public string MSG20115009 { get; set; }

        /// <summary>
        /// 「もしかして選択」未選択時のエラーメッセージ
        /// </summary>
        public string MSG20115010 { get; set; }

        /// <summary>
        /// 洗車予約を行ったいる際に、削除・非通知に操作をした場合の確認メッセージ
        /// </summary>
        public string MSG20115011 { get; set; }

        /// <summary>
        /// 待ち/外出未選択時のエラーメッセージです
        /// </summary>
        public string MSG20115012 { get; set; }

        /// <summary>
        /// 「洗車」及び「サービス飛び込み」は、両方選択することはできません。
        /// </summary>
        public string MSG20115013 { get; set; }

        /// <summary>
        /// 戻り予定時間の表示間隔
        /// </summary>
        public string ModoriTimeInterval { get; set; }

        /// <summary>
        /// 店内アンドンデータ
        /// </summary>
        public TenpoAreaModel.AreaEmpty AreaAndonData { get; set; }

        /// <summary>
        /// 来店目的リスト
        /// </summary>
        public List<MokutekiMasterModel> VisitPurposeList { get; set; }

        /// <summary>
        /// 洗車管理有無区分
        /// </summary>
        public string KbWashManage { get; set; }

        /// <summary>
        /// 予約候補リスト
        /// </summary>
        public List<OptionReservationDTO> OptionReservationList { get; set; }

        /// <summary>
        /// 共通通知基板サーバ
        /// </summary>
        public string commonSvName { get; set; }

        /// <summary>
        /// ポータルサイトURL
        /// </summary>
        public string portalUrl { get; set; }
        #endregion

        #region 公開関数

        /// <summary>
        /// 座席人数を表す画像名を取得
        /// </summary>
        /// <param name="num">シート人数</param>
        /// <returns>画面表示用文字</returns>
        public string GetSeatPictureName(int num)
        {
            switch (num)
            {
                case 1:
                    return "ico_lounge1.png";
                case 2:
                    return "ico_lounge2.png";
                case 3:
                    return "ico_lounge3.png";
            }

            return "ico_lounge4.png";
        }

        /// <summary>
        /// 空座席人数を表す画像名を取得
        /// </summary>
        /// <param name="num">空き座席数</param>
        /// <returns>画面表示用文字</returns>
        public string GetTableEmptyString(int? num)
        {
            switch (num)
            {
                case null:
                    return "-";
                case 0:
                    return "FULL";
            }

            return num.ToString();
        }

        /// <summary>
        /// サービス飛び込みに改行コードを付けて変換
        /// </summary>
        /// <param name="MjMokuteki">目的名（サービス飛び込み）</param>
        /// <returns>画面表示用文字</returns>
        public string GetWaikInService(string MjMokuteki)
        {
            string service = MjMokuteki.Substring(0, 5) + "<br />" + MjMokuteki.Substring(5, 2);
            return service;
        }

        /// <summary>
        /// Miraieｶﾌｪに改行コードを付けて変換
        /// </summary>
        /// <param name="MjMokuteki">目的名（Miraieｶﾌｪ）</param>
        /// <returns>画面表示用文字</returns>
        public string GetMiraieCafe(string MjMokuteki)
        {
            string service = MjMokuteki.Substring(0, 6) + "<br />" + MjMokuteki.Substring(6, 3);
            return service;
        }

        /// <summary>
        /// Miraieｲﾍﾞに改行コードを付けて変換
        /// </summary>
        /// <param name="MjMokuteki">目的名（Miraieｲﾍﾞ）</param>
        /// <returns>画面表示用文字</returns>
        public string GetMiraieEvent(string MjMokuteki)
        {
            string service = MjMokuteki.Substring(0, 6) + "<br />" + MjMokuteki.Substring(6, 3);
            return service;
        }

        #endregion
    }
}
