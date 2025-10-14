using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IOC9L00215Service
    {

        /// <summary>
        /// チップ/来店者/情報を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        OC9L00215Model GetVisitorChipInfo(string CdKaisya, string CdTenpo, decimal CstmrId, decimal rttId, decimal chipNo);

        /// <summary>
        /// 来店者情報を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <returns></returns>
        OC9L00215VisitorInfo GetVisitorInfo(string CdKaisya, string CdTenpo, decimal CstmrId);

        /// <summary>
        /// チップ情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        OC9L00215ChipInfo GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo);

        /// <summary>
        /// 来店者メモ情報を登録
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="visitorMemo"></param>
        /// <returns></returns>
        int SetVisitorMemoInfo(string cdKaisya, string cdTenpo, List<OC9L00215VisitorInfo> visitorMemo);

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
