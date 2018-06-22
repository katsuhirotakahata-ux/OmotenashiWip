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
        /// 車両ステータスを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        TVWL306TDTO GetVehicleStatusInfo(string kaisyaCd, decimal vehicleId);

        /// <summary>
        /// 来店者_店内情報テーブルを確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        bool GetMainChip(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店者_店内情報テーブルを確認（エリア）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        string GetMainChipArea(string kaisyaCd, string tenpoCd, decimal rttCd);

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
        TAreaDTO GetOutTAreaCode(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 入口エリアコードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="tAreaCd"></param>
        /// <returns></returns>
        TAreaDTO GetEntranceTAreaCode(string kaisyaCd, string tenpoCd, string tAreaCd);

        /// <summary>
        /// 現在のエリアコードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        TAreaDTO GetCurrentTAreaCode(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo);

        /// <summary>
        /// フロアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        TAreaDTO GetFloorCode(string kaisyaCd, string tenpoCd, string areaCd);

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
        /// 初期ステータス登録　来店通知ID取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        decimal IsRttCd(string kaisyaCd, decimal vehicleId);

        /// <summary>
        /// 初期ステータス登録　車両情報登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        int CreateVehicle(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string pAreaCd, VehicleWashReservationDTO carWashDTO);

        /// <summary>
        /// 初期ステータス登録　車両情報更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <param name="carWashDTO"></param>
        /// <returns></returns>
        int UpdateVehicleData(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string pAreaCd, VehicleWashReservationDTO carWashDTO);

        /// <summary>
        /// 初期ステータス登録　車両情報部分更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <param name="carWashDTO"></param>
        /// <returns></returns>
        int UpdateVehicleDataPart(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string pAreaCd, VehicleWashReservationDTO carWashDTO);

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
        int InsertVehicleWorkJisseki(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string workStatusCd, VehicleWashReservationDTO carWashDTO);

        /// <summary>
        /// 洗車予約情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        decimal? GetRaitenYoyakuInfo(string kaisyaCd, decimal rttCd);

        /// <summary>
        /// 予約IDから予約を探す
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        VehicleWashReservDTO GetWashPlanForYoyaku(string kaisyaCd, decimal cdVcl, decimal cdYoyaku);

        /// <summary>
        /// 洗車リスト内の予約IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        int SetReservID(string kaisyaCd, decimal vclCd, VehicleWashReservDTO dto);

        /// <summary>
        /// 車両ステータスの来店通知IDを紐づけ直す
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="washPlan"></param>
        /// <param name="noWash"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        int SetVehicleStatusRttId(string kaisyaCd, decimal vclCd, decimal befRttId, decimal aftrRttId);

        /// <summary>
        /// 作業実績の来店通知IDを紐づけ直す
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="washPlan"></param>
        /// <param name="noWash"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        int SetVehicleWorkActualRttId(string kaisyaCd, decimal vclCd,int workActNo, decimal befRttId, decimal aftrRttId);

        /// <summary>
        /// 洗車計画の来店通知IDを紐づけ直す
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="washPlan"></param>
        /// <param name="noWash"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        int SetVehicleWashPlanRttId(string kaisyaCd, decimal vclCd, string washPlan, int noWash, decimal aftrRttId);


        /// <summary>
        /// 来店通知IDよりゲートカメラ毎のチップ作成先エリアの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知コード</param>
        /// <returns>チップ作成先エリアコード</returns>
        string GetChipCreateTArea(string kaisyaCd, string tenpoCd, decimal rttCd);
    }
}
