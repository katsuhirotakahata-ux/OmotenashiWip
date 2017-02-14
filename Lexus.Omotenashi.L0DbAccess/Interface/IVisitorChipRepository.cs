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
        /// メインチップのチップ番号を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        decimal GetMainChipNo(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 対象エリアに指定来店通知IDのメインチップが存在するか
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="tareaCd"></param>
        /// <returns></returns>
        bool ContainsMainChip(string kaisyaCd, string tenpoCd, decimal rttCd, string tareaCd);

        /// <summary>
        /// 来店者毎のチップNoの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        int GetVisitorMaxChipNo(string kaisyaCd, string tenpoCd, decimal rttCd);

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
        int SetChipDataCopy(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal rttCd, decimal orgChipNo, decimal destChipNo);

        /// <summary>
        /// コピーチップを統合する際に、同一店内エリアにいる来店者のテーブル番号を取得する 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        string GetVistorSameTAreaTableInfo(string kaisyaCd, string tenpoCd, decimal rttCd, string areaCd);

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        int SetChipDataMerge(string kaisyaCd, string tenpoCd, string areaCd, decimal rttCd, decimal? chipNo);

        /// <summary>
        /// 指定チップ削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        int DeleteChildChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo);

        /// <summary>
        /// 新規登録か確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        bool GetCountChip_L310T(string kaisyaCd, string tenpoCd, decimal RttCd);

        /// <summary>
        /// 顧客IDが存在するか確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        bool GetCountChip_L301T(string kaisyaCd, string tenpoCd, decimal CstmrCd);

        /// <summary>
        /// お客様チップを登録 (TVWL310T)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        int SetCreateChip_L310T(string kaisyaCd, string tenpoCd, decimal RttCd, decimal CstmrCd);

        /// <summary>
        /// お客様チップを登録 (TVWL301T)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        int SetCreateChip_L301T(string kaisyaCd, string tenpoCd, decimal CstmrCd);

        /// <summary>
        /// お客様チップの削除/復元
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        int SetUpdateChip(string kaisyaCd, string tenpoCd, decimal RttCd, string deleteKb);

        /// <summary>
        /// 車両IDを確認する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        DataTable GetVclId(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 車両ステータスがあるか確認する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        int GetVclStatusTableCount(string kaisyaCd, string tenpoCd, decimal cdVcl);

        /// <summary>
        /// 車両ステータスを新規登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="workNo"></param>
        /// <returns></returns>
        int CreateVehicleStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, int workactNo);

        /// <summary>
        /// 車両ステータスを初期化する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="workactNo"></param>
        /// <returns></returns>
        int UpdateVehicleStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, int workactNo);

        /// <summary>
        /// 車両作業実績を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="workactNo"></param>
        /// <returns></returns>
        int InsertVehicleWorkJisseki(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, int workactNo);
    }
}
