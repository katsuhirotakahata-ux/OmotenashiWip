using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30305Repository : IL3BaseRepository
    {
        /// <summary>
        /// 退店客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<SC9L30305_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 退店客リストの顔写真の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得結果</returns>
        List<SC9L30305_VisitorImg_DTO> GetAllCustomerImgList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        SC9L30305_vehicleDeliveryInfo_DTO GetVehicleNousyaStatus(string kaisyaCd, decimal rttId, decimal vclId);
    }
}
