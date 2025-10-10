using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Lexus.Omotenashi.L0DbAccess.DTO.VehicleWashMaster;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleWashMasterRepository : BaseRepository, IVehicleWashMasterRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleWashMasterRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region 取得処理
        /// <summary>
        /// 作業人数取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetTime"></param>
        /// <returns></returns>
        public List<TVWL321M_DTO> GetVehicleWashWorkerCount(string kaisyaCd, string tenpoCd, string targetTime)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 作業人数取得(AC9L00250)                      ");
                sb.AppendLine(" SELECT                                         ");
                sb.AppendLine("     L321M.FL_WDEFAULT                          ");
                sb.AppendLine("   , L321M.NO_WPEOPLE                           ");
                sb.AppendLine("   FROM TVWL321M L321M                          ");
                sb.AppendLine("  WHERE L321M.CD_HANBAITEN  = :CD_HANBAITEN  ");
                sb.AppendLine("    AND L321M.CD_KAISYA     = :CD_KAISYA        ");
                sb.AppendLine("    AND L321M.CD_TENPO      = :CD_TENPO         ");
                sb.AppendLine("    AND :DT_WSPEC          >= L321M.TM_WSPECST  ");
                sb.AppendLine("    AND :DT_WSPEC           < L321M.TM_WSPECED  ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DT_WSPEC", targetTime);
                Fill(dt, cmd);

                List<TVWL321M_DTO> dto = new List<TVWL321M_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);
                return dto;
            }
        }

        /// <summary>
        /// 洗車枠情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public List<TVWL321M_DTO> GetWashTimeMasterList(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 洗車枠情報取得(AC9L00250)                  ");
                sb.AppendLine(" SELECT                                       ");
                sb.AppendLine("     L321M.NO_WSETTING                        ");
                sb.AppendLine("   , L321M.FL_WDEFAULT                        ");
                sb.AppendLine("   , L321M.TM_WSPECST                         ");
                sb.AppendLine("   , L321M.TM_WSPECED                         ");
                sb.AppendLine("   , L321M.NO_WPEOPLE                         ");
                sb.AppendLine("   , L321M.DT_KOSIN                           ");
                sb.AppendLine("   FROM TVWL321M L321M                        ");
                sb.AppendLine("  WHERE L321M.CD_HANBAITEN = :CD_HANBAITEN    ");
                sb.AppendLine("    AND L321M.CD_KAISYA    = :CD_KAISYA       ");
                sb.AppendLine("    AND L321M.CD_TENPO     = :CD_TENPO        ");
                sb.AppendLine("  ORDER BY L321M.NO_WSETTING                  ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                Fill(dt, cmd);

                List<TVWL321M_DTO> dto = new List<TVWL321M_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);
                return dto;
            }
        }
        #endregion

        #region 更新処理
        ///// <summary>
        ///// 洗車時間枠マスタ削除
        ///// </summary>
        ///// <param name="kaisyaCd"></param>
        ///// <param name="tenpoCd"></param>
        ///// <returns></returns>
        //public void DeleteWashHourMaster(string kaisyaCd, string tenpoCd)
        //{
        //    using (DbCommand cmd = this.Connection.CreateCommand())
        //    using (var dt = new DataTable())
        //    {
        //        var sb = new StringBuilder();

        //        sb.AppendLine("-- 洗車時間枠マスタ削除(AC9L00250)              ");
        //        sb.AppendLine(" DELETE                                         ");
        //        sb.AppendLine("   FROM TVWL314M L314M                          ");
        //        sb.AppendLine("  WHERE L314M.CD_KAISYA          = :CD_KAISYA   ");
        //        sb.AppendLine("    AND L314M.CD_TENPO           = :CD_TENPO    ");

        //        cmd.CommandText = sb.ToString();
        //        cmd.Add(":CD_KAISYA", kaisyaCd);
        //        cmd.Add(":CD_TENPO", tenpoCd);
        //        Fill(dt, cmd);

        //        this.ExecuteNonQuery(cmd);
        //    }
        //}

        ///// <summary>
        ///// 洗車時間枠マスタ登録
        ///// </summary>
        ///// <param name="dto"></param>
        ///// <returns></returns>
        //public void InsertWashHourMaster(TVWL314M_DTO dto)
        //{
        //    using (DbCommand cmd = this.Connection.CreateCommand())
        //    using (var dt = new DataTable())
        //    {
        //        var sql = new StringBuilder();

        //        sql.AppendLine("-- 洗車時間枠マスタ登録(AC9L00250)              ");
        //        sql.AppendLine(" INSERT ");
        //        sql.AppendLine("   INTO TVWL314M (   ");
        //        sql.AppendLine("        CD_KAISYA    ");
        //        sql.AppendLine("      , CD_TENPO     ");
        //        sql.AppendLine("      , DD_WASHPLAN  ");
        //        sql.AppendLine("      , TM_WASHHOUR  ");
        //        sql.AppendLine("      , NO_HOURSPEC  ");
        //        sql.AppendLine("      , NO_WPEOPLE   ");
        //        sql.AppendLine("      , DT_SAKUSEI   ");
        //        sql.AppendLine("      , DT_KOSIN     ");
        //        sql.AppendLine("      , CD_SKSISYA   ");
        //        sql.AppendLine("      , CD_KSNSYA    ");
        //        sql.AppendLine("      , CD_SKSIKINO  ");
        //        sql.AppendLine("      , CD_KSNKINO   ");
        //        sql.AppendLine(" ) ");
        //        sql.AppendLine(" VALUES ( ");
        //        sql.AppendLine("        :CD_KAISYA    ");
        //        sql.AppendLine("      , :CD_TENPO     ");
        //        sql.AppendLine("      , :DD_WASHPLAN  ");
        //        sql.AppendLine("      , :TM_WASHHOUR  ");
        //        sql.AppendLine("      , :NO_HOURSPEC  ");
        //        sql.AppendLine("      , :NO_WPEOPLE   ");
        //        sql.AppendLine("      , SYSDATE       ");
        //        sql.AppendLine("      , SYSDATE       ");
        //        sql.AppendLine("      , :CD_SKSISYA   ");
        //        sql.AppendLine("      , :CD_KSNSYA    ");
        //        sql.AppendLine("      , :CD_SKSIKINO  ");
        //        sql.AppendLine("      , :CD_KSNKINO   ");
        //        sql.AppendLine("      )               ");

        //        cmd.CommandText = sql.ToString();
        //        cmd.Add(":CD_KAISYA", dto.CdKaisya);
        //        cmd.Add(":CD_TENPO", dto.CdTenpo);
        //        cmd.Add(":DD_WASHPLAN", dto.CdTenpo);
        //        cmd.Add(":TM_WASHHOUR", dto.CdTenpo);
        //        cmd.Add(":NO_HOURSPEC", dto.CdTenpo);
        //        cmd.Add(":NO_WPEOPLE", dto.CdTenpo);
        //        cmd.Add(":CD_SKSISYA", this.UserId);
        //        cmd.Add(":CD_KSNSYA", this.UserId);
        //        cmd.Add(":CD_SKSIKINO", this.ProgramId);
        //        cmd.Add(":CD_KSNKINO", this.ProgramId);
        //        Fill(dt, cmd);

        //        this.ExecuteNonQuery(cmd);
        //    }
        //}

        #endregion
    }
}
