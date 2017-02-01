using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using Lexus.Omotenashi.L3DbAccess.DTO;


namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVehiclePosiInfoRepository _vehiclePosiInfo = null;
        public IVehiclePosiInfoRepository vehiclePosiInfo
        {
            get { return _vehiclePosiInfo ?? (_vehiclePosiInfo = new VehiclePosiInfoRepository(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    public class VehiclePosiInfoRepository : L3BaseRepository, IVehiclePosiInfoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VehiclePosiInfoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }


        /// <summary>
        /// 車両位置情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTempo">店舗コード</param>
        /// <param name="vehicleId">車両ID配列</param>
        /// <returns>データテーブル</returns>
        public List<VehiclePosiInfoT_DTO> GetVehicleArea(string cdKaisya, string cdTempo, decimal[] vehicleId)
        {

            //306M 駐車エリアマスタ
            //306T 車両ステータス
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {

                //DbCommand command = this.Connection.CreateCommand();
                command.CommandText = @"
                -- 車両位置情報取得(AC9L30409)
                SELECT
                  --L306M.MJ_PANAME,
                  L306M.CD_PAREA,
                  --L306M.MJ_PANAMEA,
                  L306T.CD_VCL
                FROM 
                  TVWL306T L306T 
                  LEFT JOIN TVWL306M L306M
                    ON  L306M.CD_KAISYA = L306T.CD_KAISYA
                    AND L306M.CD_TENPO  = L306T.CD_TENPO
                    AND L306M.CD_PAREA  = L306T.CD_PAREA
                WHERE 
                      L306T.CD_KAISYA = :CD_KAISYA 
                  AND L306T.CD_TENPO  = :CD_TENPO 
                  AND ( L306T.CD_VCL IN ( ";

                // 車両分条件を設定する
                for (int i = 0; i < vehicleId.Length; i++)
                {
                    if (i != 0) command.CommandText = command.CommandText + ",";
                    command.CommandText = command.CommandText + ":CD_VCL" + i;
                    command.Parameters.Add(new OracleParameter(":CD_VCL" + i, vehicleId[i]));
                }
                command.CommandText = command.CommandText + ") )";

                command.Parameters.Add(new OracleParameter(":CD_KAISYA", cdKaisya));
                command.Parameters.Add(new OracleParameter(":CD_TENPO", cdTempo));

                this.Fill(dt, command);
            }
            List<VehiclePosiInfoT_DTO> list = new List<VehiclePosiInfoT_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<VehiclePosiInfoT_DTO>(list, dt);
            
            return list;
        }
    }
}
