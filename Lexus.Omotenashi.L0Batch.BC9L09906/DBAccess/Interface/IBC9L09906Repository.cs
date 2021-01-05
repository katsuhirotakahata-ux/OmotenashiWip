using System.Collections.Generic;
using Lexus.Omotenashi.BC9L09906DBAccess.DTO;

namespace Lexus.Omotenashi.BC9L09906DBAccess.Interface
{
    public interface IBC9L09906Repository
    {
        /// <summary>
        /// ai21から TBZS001M を取得する。TNS リスナーエラーの場合、リトライする。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="tnsLstnrErrCode"></param>
        /// <param name="retryCnt"></param>
        /// <returns></returns>
        BC9L09906TBZS001MDTO SelectTBZS001M(string cdKaisya, int year, int month, string tnsLstnrErrCode, ref int retryCnt);

        /// <summary>
        /// ai21から TBZS001M を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        BC9L09906TBZS001MDTO ExecuteSelectTBZS001M(string cdKaisya, int year, int month);

        /// <summary>
        /// ai21から TBWP001M を取得する。TNS リスナーエラーの場合、リトライする。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="tnsLstnrErrCode"></param>
        /// <param name="retryCnt"></param>
        /// <returns></returns>
        List<BC9L09906TBWP001MDTO> SelectTBWP001M(string cdKaisya, string tnsLstnrErrCode, ref int retryCnt);

        /// <summary>
        /// ai21から TBWP001M リストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        List<BC9L09906TBWP001MDTO> ExecuteSelectTBWP001M(string cdKaisya);

        /// <summary>
        /// TVWL041T リストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        BC9L09906TVWL041TDTO SelectTVWL041T(string cdKaisya, string dtOnlnEd);

        /// <summary>
        /// TVWL041T を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        List<BC9L09906TVWL041TDTO> SelectTVWL041T(string cdKaisya, List<string> dtOnlnEd);

        /// <summary>
        /// TVWL041T オンライン終了時間の最小値を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        int? SelectTVWL041TMinTmOnlnEd(string[] cdKaisya, string dtOnlnEd);

        /// <summary>
        /// TVWL041T の件数を調べる(会社コード指定)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        int CountTVWL041T(string[] cdKaisya, string dtOnlnEd);

        /// <summary>
        /// TVWL041T へ挿入する
        /// </summary>
        /// <param name="TVWL041TDTO"></param>
        /// <returns></returns>
        int InsertTVWL041T(BC9L09906TVWL041TDTO TVWL041TDTO);

        /// <summary>
        /// TVWL041T を更新する
        /// </summary>
        /// <param name="TVWL041TDTO"></param>
        /// <returns></returns>
        int UpdateTVWL041T(BC9L09906TVWL041TDTO TVWL041TDTO);

    }
}
