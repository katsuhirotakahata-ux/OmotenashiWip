using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public class ChipKey
    {
        public decimal CdRtt { get; set; }
        public decimal ChipNo { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="rtt"></param>
        /// <param name="no"></param>
        public ChipKey(decimal rtt, decimal no)
        {
            CdRtt = rtt;
            ChipNo = no;
        }

        public override bool Equals(object obj)
        {
            if (obj is ChipKey)
            {
                var other = (ChipKey)obj;
                if (other.CdRtt == CdRtt &&
                    other.ChipNo == ChipNo)
                    return true;
                else
                {
                    return false;
                }
            }
            else
            {
                throw new ArgumentException("");
            }
        }

        public override int GetHashCode()
        {
            return (CdRtt.GetHashCode() + ChipNo.GetHashCode()).GetHashCode();
        }
    }

    public interface ISC9L30302Repository
    {
        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        IEnumerable<SC9L30302Repository.Visitor_DTO> GetAllVisitors(string kaisyaCd, string tenpoCd);
        /// <summary>
        /// 全エリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        IEnumerable<SC9L30302Repository.Area_DTO> GetAllAreas(string kaisyaCd, string tenpoCd, string layoutId = "0");
        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        IEnumerable<SC9L30302Repository.Area_DTO> GetAreaData(string kaisyaCd, string tenpoCd, string layoutId = "0", string areaCd = null);
        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<SC9L30302_DTO> GetVisitorInfo(string kaisyaCd, string tenpoCd, IEnumerable<ChipKey> keys);
        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        IEnumerable<SC9L30302Repository.Staff_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scCode);
        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <param name="kbManseki"></param>
        /// <returns></returns>
        int SetMansekiFlag(string kaisyaCd, string tenpoCd, string areaCd, string kbManseki);
        /// <summary>
        /// 同伴者顔写真取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<SC9L30302Repository.Image_DTO> GetCompanionImages(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId);
        /// <summary>
        /// 留意事項取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        IDictionary<decimal, string> GetNotes(string kaisyaCd, string tenpoCd, IEnumerable<decimal> cstmrCd);
        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="includeOut">退店済を結果に含めるかのフラグ</param>
        /// <returns></returns>
        IEnumerable<string> GetAreaCode(string kaisyaCd, string tenpoCd, int rttId, bool includeOut);
        /// <summary>
        /// 呈茶不要区分をチップ単位で取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="chipType"></param>
        /// <returns></returns>
        IDictionary<ChipKey, bool> IsTeicyaHuyo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// レイアウト設定IDを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        string GetLayoutId(string kaisyaCd, string tenpoCd, string syainCd);

        /// <summary>
        /// 応対中客をカウント
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        int CountOutaiVisitor(string kaisyaCd, string tenpoCd, string syainCd);

        /// <summary>
        /// 来店に紐づけられた応対社員コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        string GetOutaiSyainCode(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        SC9L30302Repository.WashReserv_DTO GetFreeWash(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int CancelWash(string kaisyaCd, string tenpoCd, int noWash);

        /// 車両の納車ステータス
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        SC9L30302_vehicleDeliveryInfo_DTO GetVehicleNousyaStatus(string kaisyaCd, decimal rttId, decimal vclId);

        /// <summary>
        /// 車両の作業ステータスを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vehicleInfo"></param>
        /// <returns></returns>
        List<SC9L30302_VehicleStatus_DTO> GetVehicleStatus(string kaisyaCd, string tenpoCd, List<SC9L30302_VehicleInfo_DTO> vehicleInfo);
    }
}
