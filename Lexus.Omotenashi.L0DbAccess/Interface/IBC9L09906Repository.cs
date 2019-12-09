using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IBC9L09906Repository
    {
        /// <summary>
        /// ai21から TBZS001M を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        BC9L09906TBZS001MDTO SelectTBZS001M(string cdKaisya, int year, int month);

        /// <summary>
        /// ai21から TBWP001M リストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        List<BC9L09906TBWP001MDTO> SelectTBWP001M(string cdKaisya);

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
