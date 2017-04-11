using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20141_来店目的登録IFのデータアクセスクラスInterface
    /// </summary>
    public interface IIC9L20141Repository
    {
        /// <summary>
        /// 来店目的情報を更新
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="matiazukariKb">待ち/外出区分</param>
        /// <param name="modoriDd">戻り予定日</param>
        /// <param name="modoriTm">戻り予定日時</param>
        /// <returns>処理結果</returns>
        int UpdateIC9L20141(decimal rttCd, decimal cdCstmr, decimal cdVcl, string mokutekiCd, string matiazukariMj, string matiazukariKb, string modoriDd, string modoriTm);

        /// <summary>
        /// 来店目的以外の情報を更新
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="matiazukariKb">待ち/外出区分</param>
        /// <param name="modoriDd">戻り予定日</param>
        /// <param name="modoriTm">戻り予定日時</param>
        /// <returns>処理結果</returns>
        int UpdateRtt(decimal rttCd, decimal cdCstmr, decimal cdVcl, string mokutekiCd, string matiazukariMj, string matiazukariKb, string modoriDd, string modoriTm);

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(string notifyVisitId);
        
        /// <summary>
        /// 予約情報を取得する
        /// </summary>
        /// <param name="yoyakuId">予約ID</param>
        /// <returns>予約情報</returns>
        DataTable GetYoyakuInfo(decimal yoyakuId);
        
        /// <summary>
        /// 来店目的コードに紐付く来店目的分類を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRaitenMokuteki">来店目的コード</param>
        /// <returns>来店目的情報</returns>
        DataTable GetKbRaitenMokuteki(string kaisyaCd, string tenpoCd, string cdRaitenMokuteki);

        /// <summary>
        /// その他ご用命事項を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdSntagymeList">ご用命コードリスト</param>
        /// <returns>その他ご用命事項</returns>
        DataTable GetSonotaGoyomeList(string kaisyaCd, string tenpoCd, string[] cdSntagymeList);

        /// <summary>
        /// ご用命事項を登録する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjGgoyomei">ご用命内容</param>
        /// <returns></returns>
        int CreateGoyomeiZikou(string kaisyaCd, string tenpoCd, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjGgoyomei);
    }
}
