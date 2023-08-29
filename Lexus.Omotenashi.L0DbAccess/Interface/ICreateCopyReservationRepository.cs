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
        /// <param name="tx"></param>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        List<TVWL101TDTO> GetOrigTVWL101T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 来店予定リストDBの複製先取得
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT101"></param>
        /// <returns></returns>
        int GetCopyTVWL101T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL101TDTO origT101);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT101"></param>
        /// <returns></returns>
        int UpdateCopyTVWL101T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL101TDTO origT101, string mjMokuPrefix);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT101"></param>
        /// <returns></returns>
        int CreateCopyTVWL101T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL101TDTO origT101);


        /// <summary>
        /// 商談_検討車種の複製元取得
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        List<TVWL108TDTO> GetOrigTVWL108T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// 商談_検討車種の複製先取得
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT108"></param>
        /// <returns></returns>
        int GetCopyTVWL108T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL108TDTO origT108);

        /// <summary>
        /// 商談_検討車種の複製先更新
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT108"></param>
        /// <returns></returns>
        int UpdateCopyTVWL108T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL108TDTO origT108);

        /// <summary>
        /// 商談_検討車種の複製先作成
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT012"></param>
        /// <returns></returns>
        int CreateCopyTVWL108T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL108TDTO origT108);



        /// <summary>
        /// 施設予約の予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        int CreateCopyTVWL111T(string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// おもてなし_留意事項の複製元取得
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        List<TVWL012TDTO> GetOrigTVWL012T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate);

        /// <summary>
        /// おもてなし_留意事項の複製先取得
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        int GetCopyTVWL012T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL012TDTO origT012);

        /// <summary>
        /// おもてなし_留意事項の複製先更新
        /// </summary>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT012"></param>
        /// <returns></returns>
        int UpdateCopyTVWL012T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL012TDTO origT012);

        /// <summary>
        /// おもてなし_留意事項の複製先作成
        /// </summary>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT012"></param>
        /// <returns></returns>
        int CreateCopyTVWL012T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL012TDTO origT012);

        /// <summary>
        /// おもてなし_留意事項の複製先削除
        /// </summary>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        int DeleteCopyTVWL012T(DbTransaction tx);

        /// <summary>
        /// 申し送りリストの予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        int CreateCopyTVWL022T(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);


        /// <summary>
        /// ご用命リストの予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        int CreateCopyTVWL021T(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);


        /// <summary>
        /// ご用命リスト_予約時の予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        int CreateCopyTVWL042T(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate);

    }
}
