using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorRepository
    {
        /// <summary>
        /// 来店者_店内情報テーブルを確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        bool GetMainChip(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店者情報を更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="tareaCd"></param>
        /// <returns></returns>
        int UpdateMainChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string tareaCd);

        /// <summary>
        /// 顧客IDを取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        List<VisitorCustomerInfoDTO> GetCustomersList(decimal rttCd);

        /// <summary>
        /// 来店者情報作成
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int CreateVisitor(string kaisyaCd, string tenpoCd, decimal cstmrCd);

        /// <summary>
        /// 来店目的名称変換マスタから店内エリアコードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        string GetTAreaCode(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 外出のエリアコードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        string GetOutTAreaCode(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店目的コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        VisitorRaitenInfoDTO GetRaitenInfo(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店者削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int UpdateVisitorDel(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        List<VisitorCustomerInfoDTO> GetCustomerData(decimal rttCd);

        /// <summary>
        /// 来店者情報_最少の続柄で顧客IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int UpdateNearCustomer(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd);

        /// <summary>
        /// 来店者情報_メインチップ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        int UpdateMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店者作成　顧客件数取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrd"></param>
        /// <returns></returns>
        int CountCustomer(string kaisyaCd, string tenpoCd, decimal cstmrd);

        /// <summary>
        /// 初期ステータス登録　駐車エリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int IsPAreaCd(string kaisyaCd, decimal vehicleId);

        /// <summary>
        /// 初期ステータス登録　車両情報登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        int CreateVehicle(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string pAreaCd, string workStatusCd, VehicleWashReservationDTO carWashDTO);

        /// <summary>
        /// 初期ステータス登録　車両情報更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        int UpdateVehicleData(string kaisyaCd, decimal rttCd, decimal vehicleId, string pAreaCd, string workStatusCd, VehicleWashReservationDTO carWashDTO);

        /// <summary>
        /// 初期ステータス登録　車両ステータスの来店通知ID更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int UpdateVehicleCdRtt(string kaisyaCd, decimal rttCd, decimal vehicleId);

        /// <summary>
        /// 車両作業実績の作業実績Noの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int CountMaxVehicleWorkJisseki(string kaisyaCd, decimal vehicleId);

        /// <summary>
        /// 車両作業実績の初回登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int InsertVehicleWorkJisseki(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, VehicleWashReservationDTO carWashDTO);

        /// <summary>
        /// 車両の予約情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        VehicleWashReservationDTO GetCarWashReservation(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId);

        /// <summary>
        /// 車両ステータスの作業実績Noの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="nextNoWorkAct">作業実績No</param>
        /// <returns></returns>
        int UpdateNextVehicleWorkJisseki(string kaisyaCd, decimal vehicleId, int nextNoWorkAct);

        /// <summary>
        /// 洗車リストの情報を車両作業実績に反映
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="yoyakuCd"></param>
        /// <returns></returns>
        int UpdateVehicleWorkJissekiWashInfo(string kaisyaCd, decimal vehicleId, string yoyakuCd, int workActNo, VehicleWashReservationDTO vehicleWashInfoDTO);

        /// <summary>
        /// 洗車リストの情報を車両ステータスに反映
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        int UpdateVehicleStatusWashInfo(string kaisyaCd, decimal vehicleId, VehicleWashReservationDTO vehicleWashInfoDTO);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        VehicleWashReservationDTO GetCurrentCarWashReservation(string kaisyaCd, decimal vehicleId);

        /// <summary>
        /// 洗車予約情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        VehicleWashReserDTO GetVehileWashInfo(decimal rttCd);

        /// <summary>
        /// 来店通知IDまたは予約IDから洗車計画を取得する
        /// </summary>
        /// <param name="rttCd"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        VehicleWashReserDTO GetWashPlanInfo(decimal rttCd, decimal? cdYoyaku);


        /// <summary>
        /// 作業実績番号を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        int GetWorkActNo(string cdKaisya, decimal cdVcl);

        /// <summary>
        /// 車両ステータス内の洗車情報を更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        int SetVehicleStatusWashInfo(string kaisyaCd, decimal vclCd, VehicleWashReserDTO dto);

        /// <summary>
        /// 洗車リスト内の予約IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        int SetReservID(string kaisyaCd, decimal vclCd, VehicleWashReserDTO dto);

        /// <summary>
        /// 車両作業実績内の洗車情報を更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        int SetVehicleWorkResultInfo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vclCd, VehicleWashReserDTO dto, int workactno);

    }
}
