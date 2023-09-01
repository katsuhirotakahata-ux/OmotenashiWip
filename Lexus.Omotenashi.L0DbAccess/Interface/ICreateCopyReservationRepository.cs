using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data.Common;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICreateCopyReservationRepository
    {

        /// <summary>
        /// 来店予定リストDBの複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL101TDTO> GetOrigTVWL101T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 来店予定リストDBのマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="mjMokuPrefix">来店目的プレフィックス</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL101T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, string mjMokuPrefix, DateTime dtLastUpdate);

        /// <summary>
        /// 商談_検討車種の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL108TDTO> GetOrigTVWL108T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 商談_検討車種のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL108T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 商談_検討車種の複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        int DeleteCopyTVWL108T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo);

        /// <summary>
        /// 施設予約の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL111TDTO> GetOrigTVWL111T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 施設予約のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL111T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 施設予約の複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        int DeleteCopyTVWL111T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo);

        /// <summary>
        /// 申し送りリストDBの複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL022TDTO> GetOrigTVWL022T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 申し送りリストDBのマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL022T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 申し送りリストDBの複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        int DeleteCopyTVWL022T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo);

        /// <summary>
        /// おもてなし_留意事項の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL012TDTO> GetOrigTVWL012T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// おもてなし_留意事項のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL012T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// おもてなし_留意事項の複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        int DeleteCopyTVWL012T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo);

        /// <summary>
        /// ご用命リストの複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL021TDTO> GetOrigTVWL021T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// ご用命リストのマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL021T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// ご用命リスト_予約時の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        List<TVWL042TDTO> GetOrigTVWL042T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// ご用命リスト_予約時のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        int ReservationMergeTVWL042T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// ご用命リスト_予約時DB複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        int DeleteCopyTVWL042T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo);

        /// <summary>
        /// 予約複製バッチ(BC9L10112)最終動作時刻を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="newDtLastUpdate">今回バッチ起動時刻</param>
        /// <returns>処理件数</returns>
        int UpdateDtLastUpdateTVWL120M(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime newDtLastUpdate);
    }
}
