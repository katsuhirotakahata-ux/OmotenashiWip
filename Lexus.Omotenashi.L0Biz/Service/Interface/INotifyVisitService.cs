using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店通知APIのInterfaceクラス
    /// </summary>
    public interface INotifyVisitService
    {
        /// <summary>
        /// 来店通知関連処理用のインターフェース
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <param name="isSendMail">メール送信フラグ</param>
        /// <param name="skipZyuyoMemoHaramochiUpdate">
        /// true指定時は重要メモ取得時の腹持ち更新(ふりわけくんAPI)をスキップし、ローカルの腹持ちテーブルから直接取得する。          <br />
        /// 呼び出し元で既に腹持ち更新済みであることが前提（例：IC9L20101 ナンバー受信IF）。既定値はfalseで、従来動作から変更なし。
        /// </param>
        /// <returns>終了コード</returns>
        string Notify(NotifyVisitInfo info, bool isSendMail = false, bool skipZyuyoMemoHaramochiUpdate = false);

        // TODO
        // これ以降の処理はL2のナンバー受信と共通化したほうがいい

        /// <summary>
        /// 車両ID採番
        /// </summary>
        /// <returns>車両ID</returns>
        decimal GetVclCd();

        /// <summary>
        /// 顧客ID採番
        /// </summary>
        /// <returns>顧客ID</returns>
        decimal GetCstmrCd();

        /// <summary>
        /// 来店通知物理削除
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns></returns>
        int DeleteRaitentuti(NotifyVisitModel notifyVisitModel);

        /// <summary>
        /// ai21、またはi-CROP-Jの顧客予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="ai21Kbn">true:ai21 false:i-CROP-J</param>
        /// <param name="CdDcstmr">顧客ID</param>
        /// <param name="customerEntity">顧客Entity</param>
        /// <returns></returns>
        void GetCustomersYobiKbn(string kaisyaCd, string tenpoCd, bool ai21Kbn, string CdDcstmr, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri, ref TVWL010TDTO customerEntity);

        /// <summary>
        /// ai21、またはi-CROP-Jの検索結果.お客様コードからおもてなし顧客基本を検索
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdDcstmr"></param>
        /// <returns></returns>
        DataTable GetCarAndCostomerInfoListForOmtns(string kaisyaCd, string CdDcstmr);


        /// <summary>
        /// 来店通知から複製先店舗の来店通知を検索
        /// </summary>
        /// <param name="notifyVisitModel">来店通知</param>
        /// <returns>複製先の来店通知</returns>
        NotifyVisitModel GetCopyRaitenTuti(NotifyVisitModel notifyVisitModel, VisitPurposeModel copyReservation);

        /// <summary>
        /// 複製先予約の予約IDから複製先店舗の来店通知を検索
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtKenti">検知日時</param>
        /// <returns></returns>
        NotifyVisitModel GetCopyRaitenTutiFromYoyaku(string CdKaisya, string CdTenpo, decimal cdYoyaku, DateTime dtKenti);

        /// <summary>
        /// 来店通知と予約の紐づけ
        /// </summary>
        /// <param name="notifyVisitModel">来店通知</param>
        /// <param name="Reservation">予約</param>
        /// <returns></returns>
        string ConnectRaitenTutiToReservation(NotifyVisitModel notifyVisitModel, VisitPurposeModel Reservation);

        /// <summary>
        /// おもてなしDB更新処理
        /// </summary>
        /// <param name="customerEntity">おもてなし_顧客基本</param>
        /// <param name="carEntity">おもてなし_車両基本</param>
        /// <returns></returns>
        int RegistNotifyVisitinfo(TVWL010TDTO customerEntity, TVWL011TDTO carEntity, TVWL013TDTO renkeiEntity);
        
        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="rikush">陸支名称</param>
        /// <returns>陸支名称DB存在有無</returns>
        /// <remarks></remarks>
        int CheckRikush(string rikush);

        /// <summary>
        /// 顧客関連情報取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdKanrencstmr">関連顧客ID</param>
        /// <returns></returns>
        int GetRenKeiInfo(decimal CdVcl, decimal CdCstmr, decimal CdKanrencstmr);

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdKotei">工程コード</param>
        /// <returns></returns>
        string GetFgRyuui(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr, string[] CdKotei);

        /// <summary>
        /// リコール情報取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <returns></returns>
        bool IsRecall(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl);

    }
}
