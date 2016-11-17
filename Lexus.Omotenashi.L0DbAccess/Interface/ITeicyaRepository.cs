using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ITeicyaRepository
    {

        #region 呈茶指示登録
        /// <summary>
        /// 呈茶指示登録 (来店者_店内情報テーブル:作成)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, int rttCd, int chipNo, string tsiji, DateTime now);


        /// <summary>
        /// 呈茶指示登録 (呈茶指示履歴テーブル:登録)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="instructKbn"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        int InsertTeicyaSiji(string kaisyaCd, string tenpoCd, int rttCd, int chipNo, string instructKbn, DateTime now);

        #endregion


        #region 呈茶実績登録
        #endregion

    }
}
