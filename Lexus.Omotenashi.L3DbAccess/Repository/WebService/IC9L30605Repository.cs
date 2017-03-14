using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.WebService;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30605Repository _IC9L30605 = null;
        public IC9L30605Repository IC9L30605
        {
            get { return _IC9L30605 ?? (_IC9L30605 = new IC9L30605Repository(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30605 回送応対受信IF
    /// </summary>
    public class IC9L30605Repository : BaseRepository, IIC9L30605Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public IC9L30605Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30605";
        #endregion


        /// <summary>
        /// 車両の回送情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclId">車両ID</param>
        /// <returns>車両ステータステーブル(TVWL306T)</returns>
        public VehicleStatusT_DTO GetKaisoVehicleInfo(string kaisyaCd, decimal vclId)
        {
            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText =
                @"-- 回送応対受信IF(車両回送情報取得:IC9L30605)
                SELECT
                    CD_DSTPAREA
                FROM
                    TVWL306T
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_VCL    = :CD_VCL";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vclId);

            var dt = new DataTable();
            Fill(dt, cmd);
            var dto = new VehicleStatusT_DTO(FUNC_ID, UserId);
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
    }
}
