using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.VehicleWashMaster;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Lexus.Omotenashi.L0DbAccess.Interface;


namespace Lexus.Omotenashi.L0DbAccess
{
    public partial class L0DbAccessContext : BaseDbAccessContext
    {
        /* 来店者/同伴者ステータス  */
        private IVehicleWashMasterRepository _VehicleWashMaster;
        public IVehicleWashMasterRepository VehicleWashMaster
        {
            get { return _VehicleWashMaster ?? (_VehicleWashMaster = new VehicleWashMasterRepository(this)); }
        }
    }
}
namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashMasterRepository
    {
        /// <summary>
        /// 洗車作業時間マスタを検索し、対象時間の作業人数を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetTime">対象時間</param>
        /// <returns></returns>
        List<TVWL321M_DTO> GetVehicleWashWorkerCount(string kaisyaCd, string tenpoCd, string targetTime);

        /// <summary>
        /// 洗車作業時間マスタを検索し、時間毎の作業人数を取得する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetDate">対象日</param>
        /// <returns></returns>
        List<TVWL321M_DTO> GetNumberofWashWorkList(string kaisyaCd, string tenpoCd, string targetDate);

        //int SetNumberofWashWork(List<NumberofWashWorkInfo> washWorkInfo);

            /// <summary>
        /// 洗車時間枠マスタ削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        void DeleteWashHourMaster(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 洗車時間枠マスタ登録
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        void InsertWashHourMaster(TVWL314M_DTO dto);
    }
}
