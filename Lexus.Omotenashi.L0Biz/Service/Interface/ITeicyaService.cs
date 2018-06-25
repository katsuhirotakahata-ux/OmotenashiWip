using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITeicyaService
    {
        //int Set(CommonKey cmnKey, ServingInstructInfo[] sevInfo, DbTransaction txn);
        
        /// <summary>
        /// 呈茶指示
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="TeicyaHuyoClear">呈茶指示と同時に呈茶不要を取消フラグ</param>
        /// <returns></returns>
        int SetSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo, bool TeicyaHuyoClear = false);


        /// <summary>
        /// 呈茶指示Cancel
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="sevInfo">呈茶指示データクラス</param>
        /// <returns></returns>
        int SetSijiCancel(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo);

        /// <summary>
        /// 呈茶実績登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        int SetJisseki(CommonParameter cp, ServingResultInfo arg);

        /// <summary>
        /// 呈茶実績登録(変更前)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        int SetJisseki(string kaisyaCd, string tenpoCd, ServingResultInfo arg);


        /// <summary>
        /// 呈茶実績取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="getCnt"></param>
        /// <returns></returns>
        //TeicyaActual[] GetTeicyaActual(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo, int getCnt);
        List<TeicyaActual> GetTeicyaActual(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo, int getCnt);

        /// <summary>
        /// 呈茶実績削除
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        int DeleteJisseki(CommonParameter cp, decimal RttCd);


        /// <summary>
        /// 呈茶・再呈茶アラート設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="dtNTeicya"></param>
        /// <param name="tsijiKb"></param>
        /// <param name="flFTeicya"></param>
        /// <param name="flNTeicya"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        bool SetTeicyaAlert(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime? dtNTeicya, string tsijiKb, string flFTeicya, string flNTeicya);

    }
}
