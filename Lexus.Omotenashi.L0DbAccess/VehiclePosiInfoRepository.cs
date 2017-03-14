using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 車両位置情報取得API
    /// </summary>
    public class VehiclePosiInfoRepository : BaseRepository, IVehiclePosiInfoRepository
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
                var sb = new StringBuilder();
                sb.AppendLine("-- 車両位置情報取得(AC9L30409)        ");
                sb.AppendLine("SELECT                               ");
                sb.AppendLine("  L306T.CD_PAREA,                    ");
                sb.AppendLine("  L306T.CD_VCL                       ");
                sb.AppendLine("FROM                                 ");
                sb.AppendLine("  TVWL306T L306T                     ");
                sb.AppendLine("WHERE                                ");
                sb.AppendLine("      L306T.CD_KAISYA = :CD_KAISYA   ");
                sb.AppendLine("  AND L306T.CD_TENPO  = :CD_TENPO    ");
                sb.AppendLine("  AND ( L306T.CD_VCL IN (            ");
                command.CommandText = sb.ToString();

                // 車両分条件を設定する
                for (int i = 0; i < vehicleId.Length; i++)
                {
                    if (i != 0) command.CommandText = command.CommandText + ",";
                    command.CommandText = command.CommandText + ":CD_VCL" + i;
                    command.Add(":CD_VCL" + i, vehicleId[i]);
                }
                command.CommandText = command.CommandText + ") )";

                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTempo);

                this.Fill(dt, command);
            }
            List<VehiclePosiInfoT_DTO> list = new List<VehiclePosiInfoT_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<VehiclePosiInfoT_DTO>(list, dt);

            return list;
        }
    }
}
