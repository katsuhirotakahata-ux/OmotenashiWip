using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IOC9L00215Repository
    {

        /// <summary>
        /// 店内テーブル情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<OC9L00215TableInfoDTO> GetTableInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店者情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        OC9L00215VisitorInfoDTO GetVisitorInfo(string cdKaisya, string cdTenpo, decimal cstmrId);

        /// <summary>
        /// チップ情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        OC9L00215ChipInfoDTO GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo);

        /// <summary>
        /// 来店者情報を登録
        /// </summary>
        /// <param name="cstmrId"></param>
        /// <param name="memo"></param>
        /// <returns></returns>
        int SetVisitorMemo(decimal cstmrId, string memo);

        /// <summary>
        /// 指定店内エリア内に同じ来店通知IDのチップの数
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="cdTare"></param>
        /// <returns></returns>
        int GetSameTenpoAreaChipCnt(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo, string cdTare);
    }
}
