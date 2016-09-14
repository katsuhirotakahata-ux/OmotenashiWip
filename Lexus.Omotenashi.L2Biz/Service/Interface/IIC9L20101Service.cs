using Lexus.Omotenashi.L2Biz.DTO;
using System;
using System.Xml;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20101_ナンバー通知APIのインターフェイス
    /// </summary>
    public interface IIC9L20101Service
    {
        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <returns>終了コード</returns>
        string CheckInputData(XmlDocument xml);

        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>来店通知_非通知車両情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        bool CheckNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// 受信ナンバーから「車両位置情報取得」APIを用いて情報取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>車両位置情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        bool CheckVisitVehicleInfo(string kaisyaCd, string tenpoCd, string rttCd);

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tohoFg">徒歩来店フラグ</param>
        /// <param name="kentiDt">検知日時</param>
        /// <param name="uketsikeDt">受付日時</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="gKameraCd">ゲートカメラコード</param>
        /// <param name="syasyuKb">車種区分</param>
        /// <param name="rttKb">通知区分</param>
        /// <param name="ukestCd">受付ステータス</param>
        /// <param name="ukesyaCd">受付ユーザーID</param>
        /// <param name="sksisyaCd">データ作成ユーザーID</param>
        /// <param name="ksnsyaCd">データ更新ユーザーID</param>
        /// <param name="sksikinoCd">データ作成アプリID</param>
        /// <param name="ksnkinoCd">データ更新アプリID</param>
        /// <returns>処理結果</returns>
        int CreateNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string tohoFg, DateTime kentiDt, DateTime uketsikeDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string gKameraCd, string syasyuKb, string rttKb, string ukestCd, string ukesyaCd, string sksisyaCd, string ksnsyaCd, string sksikinoCd, string ksnkinoCd);
    }
}
