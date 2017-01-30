using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    public interface ISC9L30402Service
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerable<SC9L30402Model.AreaInfo> GetAreaInfo(CommonKey ck);

        /// <summary>
        /// エリアに紐づく車両データを取得
        /// </summary>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        IDictionary<string, IList<SC9L30402Model.CarInfo>> GetAreaData(CommonKey ck, IList<string> areaCds);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        IEnumerable<SC9L30402Model.CarInfo> GetDeliveredData(CommonKey ck);

        /// <summary>
        /// 回送車リスト取得
        /// </summary>
        /// <returns></returns>
        IEnumerable<SC9L30402Model.RedirectInfo> GetKaisoList(CommonKey ck);

        /// <summary>
        /// 車両検索
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        IEnumerable<SC9L30402Model.CarInfo> SearchVehicle(CommonKey ck, string noSeiri);

        /// <summary>
        /// 退店/退店キャンセル
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="kbn"></param>
        /// <returns></returns>
        int EnterExit(CommonKey ck, decimal rttId, string kbn);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        int Delivery(CommonKey ck, decimal vclId);

        /// <summary>
        /// 納車キャンセル
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        int CancelDelivery(CommonKey ck, decimal vclId, string parea);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int GetVisitorPosition(CommonKey ck, decimal rttId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        string GetOutsideAreaCode(CommonKey ck);
    }
}
