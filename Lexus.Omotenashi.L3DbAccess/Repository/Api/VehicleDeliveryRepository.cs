using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVehicleDeliveryRepository _vehicleDelivery = null;
        public IVehicleDeliveryRepository vehicleDelivery
        {
            get { return _vehicleDelivery ?? (_vehicleDelivery = new VehicleDeliveryRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    public class VehicleDeliveryRepository : L3BaseRepository, IVehicleDeliveryRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VehicleDeliveryRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region メソッド
        /// <summary>
        /// 納車登録
        /// </summary>
        /// <param name="dto">車両ステータスDTO</param>
        /// <returns>更新件数</returns>
        public int SetNosya(VehicleStatusT_DTO dto)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"--車両ステータステーブルの更新(納車登録)(AC9L30705)
                UPDATE
                  TVWL306T
                SET
                  DT_DELIVERY   = SYSDATE,
                  DT_KOSIN      = SYSTIMESTAMP,
                  CD_KSNSYA     = :CD_KSNSYA,
                  CD_KSNKINO    = :CD_KSNKINO,
                  CD_PAREA      = NULL,
                  CD_PANOUSYA   =
                    (SELECT
                       CD_PAREA
                     FROM
                       TVWL306T
                     WHERE
                           CD_KAISYA = :CD_KAISYA
                       AND CD_VCL    = :CD_VCL)
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_VCL    = :CD_VCL";

            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_VCL", dto.CdVcl);

            int count = ExecuteNonQuery(cmd);

            return count;
        }

        /// <summary>
        /// 納車取消
        /// </summary>
        /// <param name="dto">車両ステータスDTO</param>
        /// <returns>更新件数</returns>
        public int SetCancelNosya(VehicleStatusT_DTO dto)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"--車両ステータステーブルの更新(納車取消)(AC9L30705)
                UPDATE
                  TVWL306T
                SET
                  DT_DELIVERY   = null,
                  DT_KOSIN      = SYSTIMESTAMP,
                  CD_KSNSYA     = :CD_KSNSYA,
                  CD_KSNKINO    = :CD_KSNKINO,
                  CD_PANOUSYA   = NULL,
                  CD_PAREA = " + (string.IsNullOrEmpty(dto.CdPArea) ? "(SELECT CD_PANOUSYA FROM TVWL306T WHERE CD_KAISYA = :CD_KAISYA AND CD_VCL = :CD_VCL)" : ":CD_PAREA") +
             @" WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_VCL    = :CD_VCL";

            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_VCL", dto.CdVcl);
            if (!string.IsNullOrEmpty(dto.CdPArea))
            {
                cmd.Add(":CD_PAREA", dto.CdPArea);
            }

            int count = ExecuteNonQuery(cmd);

            return count;
        }

        /// <summary>
        /// 車両移動履歴へのレコード追加
        /// </summary>
        /// <param name="dto">車両移動履歴DTO</param>
        public void InsertVehicleMoveHistory(VehicleMoveHistoryT_DTO dto)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            cmd.CommandText =
            @"--車両移動履歴へのレコード追加(AC9L30705)
            INSERT INTO TVWL312T (
              NO_SEQ,
              CD_KAISYA,
              CD_TENPO,
              CD_VCL,
              CD_RTT,
              CD_PAREA,
              DT_NYUJYO,
              DT_SAKUSEI,
              DT_KOSIN,
              CD_SKSISYA,
              CD_KSNSYA,
              CD_SKSIKINO,
              CD_KSNKINO
            )
            VALUES(
              TVWL312S.NEXTVAL,
              :CD_KAISYA,
              :CD_TENPO,
              :CD_VCL,
              :CD_RTT,
              :CD_PAREA,
              SYSTIMESTAMP,
              SYSTIMESTAMP,
              SYSTIMESTAMP,
              :CD_SKSISYA,
              :CD_KSNSYA,
              :CD_SKSIKINO,
              :CD_KSNKINO
            )";

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdKaisya);
            cmd.Add(":CD_VCL", dto.CdKaisya);
            cmd.Add(":CD_RTT", dto.CdKaisya);
            cmd.Add(":CD_PAREA", dto.CdKaisya);
            cmd.Add(":CD_SKSISYA", dto.CdKaisya);
            cmd.Add(":CD_KSNSYA", dto.CdKaisya);
            cmd.Add(":CD_SKSIKINO", dto.CdKaisya);
            cmd.Add(":CD_KSNKINO", dto.CdKaisya);

            ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// 車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>車両ステータスDTO</returns>
        public VehicleStatusT_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            cmd.CommandText =
            @"--車両移動履歴へのレコード追加(車両情報取得)(AC9L30705)
            SELECT
              CD_RTT,
              CD_PAREA
            FROM
              TVWL306T
            WHERE
                  CD_KAISYA = :CD_KAISYA
              AND CD_VCL    = :CD_VCL";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vclCd);

            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new VehicleStatusT_DTO("AC9L30705", UserId);
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        #endregion
    }
}
