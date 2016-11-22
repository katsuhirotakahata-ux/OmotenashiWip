using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorChipRepository
    {
        /// <summary>
        /// 来店者毎のチップNoの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        int GetVisitorMaxChipNo(string kaisyaCd, string tenpoCd, int rttCd);

        /// <summary>
        /// コピーチップを作成する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="orgChipNo"></param>
        /// <param name="destChipNo"></param>
        /// <returns></returns>
        int SetChipDataCopy(string kaisyaCd, string tenpoCd, int cstmrCd, int rttCd, int orgChipNo, int destChipNo);

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        int SetChipDataMerge(string kaisyaCd, string tenpoCd, int rttCd, int chipNo);




        /// <summary>
        /// 新規登録か確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        bool GetCountChip_L310T(string kaisyaCd, string tenpoCd, int RttCd);

        /// <summary>
        /// 顧客IDが存在するか確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        bool GetCountChip_L301T(string kaisyaCd, string tenpoCd, int CstmrCd);

        /// <summary>
        /// お客様チップを登録 (TVWL310T)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        int SetCreateChip_L310T(string kaisyaCd, string tenpoCd, int RttCd, int CstmrCd);

        /// <summary>
        /// お客様チップを登録 (TVWL301T)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        int SetCreateChip_L301T(string kaisyaCd, string tenpoCd, int CstmrCd);

        /// <summary>
        /// お客様チップの削除/復元
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        int SetUpdateChip(string kaisyaCd, string tenpoCd, int RttCd, string deleteKb);
    }
}
