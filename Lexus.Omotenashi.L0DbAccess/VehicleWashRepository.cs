using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleWashRepository : BaseRepository, IVehicleWashRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleWashRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        public enum ResevCancelDiv 
        {
            WashNo,
            cdYoyaku,
            rttId
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 洗車番号採番
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="ddWashPlan"></param>
        /// <returns></returns>
        public int GetMaxWashNoAssign(string kaisyaCd, string tenpoCd, string ddWashPlan)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --洗車番号採番(AC9L30914)         ");
            sb.AppendLine(" SELECT MAX(NO_WASH) AS NO_WASH    ");
            sb.AppendLine("   FROM TVWL315T                   ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA     ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO      ");
            sb.AppendLine("    AND DD_WASHPLAN = :DD_WASHPLAN ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);

                using (DataTable dt = new DataTable())
                {
                    this.Fill(dt, cmd);
                    if (dt.Rows[0][0] == DBNull.Value)
                    {
                        return 1;
                    }
                    else 
                    {
                        return int.Parse(dt.Rows[0][0].ToString());
                    }
                }
            }
        }

        /// <summary>
        /// 洗車予約を登録する
        /// </summary>
        /// <returns></returns>
        public int SetReserv(TVWL315T_DTO data)
        {
            int ret = 0;
            try
            {
                using (DbCommand cmd = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT ");
                    sql.AppendLine("   INTO TVWL315T (   ");
                    sql.AppendLine("        CD_KAISYA    ");
                    sql.AppendLine("      , CD_TENPO     ");
                    sql.AppendLine("      , DD_WASHPLAN  ");
                    sql.AppendLine("      , NO_WASH      ");
                    sql.AppendLine("      , CD_VCL       ");
                    sql.AppendLine("      , CD_YOYAKU    ");
                    sql.AppendLine("      , CD_RTT       ");
                    sql.AppendLine("      , KB_RESERV    ");
                    sql.AppendLine("      , KB_LINK      ");
                    sql.AppendLine("      , KB_SCSUPPORT ");
                    sql.AppendLine("      , DT_WORKCOMP  ");
                    sql.AppendLine("      , KB_DELETE    ");
                    sql.AppendLine("      , DT_SAKUSEI   ");
                    sql.AppendLine("      , DT_KOSIN     ");
                    sql.AppendLine("      , CD_SKSISYA   ");
                    sql.AppendLine("      , CD_KSNSYA    ");
                    sql.AppendLine("      , CD_SKSIKINO  ");
                    sql.AppendLine("      , CD_KSNKINO   ");
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("        :CD_KAISYA    ");
                    sql.AppendLine("      , :CD_TENPO     ");
                    sql.AppendLine("      , :DD_WASHPLAN  ");
                    sql.AppendLine("      , :NO_WASH      ");
                    sql.AppendLine("      , :CD_VCL       ");
                    sql.AppendLine("      , :CD_YOYAKU    ");
                    sql.AppendLine("      , :CD_RTT       ");
                    sql.AppendLine("      , :KB_RESERV    ");
                    sql.AppendLine("      , :KB_LINK      ");
                    sql.AppendLine("      , :KB_SCSUPPORT ");
                    sql.AppendLine("      , :DT_WORKCOMP  ");
                    sql.AppendLine("      , :KB_DELETE    ");
                    sql.AppendLine("      , SYSDATE       ");
                    sql.AppendLine("      , SYSDATE       ");
                    sql.AppendLine("      , :CD_SKSISYA   ");
                    sql.AppendLine("      , :CD_KSNSYA    ");
                    sql.AppendLine("      , :CD_SKSIKINO  ");
                    sql.AppendLine("      , :CD_KSNKINO   ");
                    sql.AppendLine("      , :KB_SYUTOKU ) ");

                    cmd.CommandText = sql.ToString();

                    // パラメータ構築
                    cmd.Add(":CD_KAISYA", data.CD_KAISYA);
                    cmd.Add(":CD_TENPO", data.CD_TENPO);
                    cmd.Add(":DD_WASHPLAN", data.DD_WASHPLAN);
                    cmd.Add(":NO_WASH", data.NO_WASH);
                    cmd.Add(":CD_VCL", data.CD_VCL);
                    cmd.Add(":KB_RESERV", data.KB_RESERV);
                    cmd.Add(":KB_LINK", data.KB_LINK);
                    cmd.Add(":KB_SCSUPPORT", data.KB_SCSUPPORT);
                    cmd.Add(":DT_WORKCOMP", data.DT_WORKCOMP);
                    cmd.Add(":KB_DELETE", data.KB_DELETE);
                    if (data.CD_YOYAKU != null)
                    {
                        cmd.Add(":CD_YOYAKU", data.CD_YOYAKU);
                    }
                    else
                    {
                        cmd.Add(":CD_YOYAKU", DBNull.Value);
                    }
                    if (data.CD_RTT != null)
                    {
                        cmd.Add(":CD_RTT", data.CD_RTT);
                    }
                    else
                    {
                        cmd.Add(":CD_RTT", DBNull.Value);
                    }



                    cmd.Add(":CD_SKSISYA", this.UserId);
                    cmd.Add(":CD_KSNSYA", this.UserId);
                    cmd.Add(":CD_SKSIKINO", this.ProgramId);
                    cmd.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(cmd);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL315T Insert Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 予約をキャンセルする
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateReservCancel(string kaisyaCd, string tenpoCd, ResevCancelDiv div, string washPlan ,int? no_wash, decimal? cdYoyaku, decimal? rttId)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 予約をキャンセルする(AC9L30914) --");
            sb.AppendLine(" UPDATE TVWL315T");
            sb.AppendLine("   SET KB_DELETE   = :KB_DELETE");
            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            switch (div)
            { 
                case ResevCancelDiv.WashNo:
                    sb.AppendLine("   AND DD_WASHPLAN = :DD_WASHPLAN");
                    sb.AppendLine("   AND NO_WASH     = :NO_WASH");
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", no_wash);
                    break;
                case ResevCancelDiv.cdYoyaku:
                    sb.AppendLine("   AND CD_YOYAKU   = :CD_YOYAKU");
                    cmd.Add(":CD_YOYAKU", cdYoyaku);
                    break;
                case ResevCancelDiv.rttId:
                    sb.AppendLine("   AND CD_RTT      = :CD_RTT");
                    cmd.Add(":CD_RTT", rttId);
                    break;
            }

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_DELETE", "1");
            cmd.Add(":DT_KOSIN", DateTime.Now);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 洗車拭上実績を登録する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdStatus">ステータスコード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="statusFlg">ステータスフラグ</param>
        /// <returns></returns>
        public int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain, string statusFlg)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 洗車拭上実績を登録する(AC9L30909) --");
            sb.AppendLine(" UPDATE TVWL313T");
            sb.AppendLine("   SET");
            switch (statusFlg)
            {
                case "1":
                    sb.AppendLine("    CD_MAINTSTAT   = :CD_STATUS,");
                    break;
                case "2":
                    sb.AppendLine("    CD_WASHSTAT   = :CD_STATUS,");
                    break;
                case "3":
                    sb.AppendLine("    CD_WIPESTAT   = :CD_STATUS,");
                    break;
            }
            sb.AppendLine("    DT_KOSIN = SYSDATE,");
            sb.AppendLine("    CD_KSNSYA = 'AC9L30909',");
            sb.AppendLine("    CD_KSNKINO = 'AC9L30909'");

            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_VCL      = :CD_VCL");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND CD_RTT      = :CD_RTT");
            switch (statusFlg)
            {
                case "2":
                    sb.AppendLine("   AND (CD_WASHSYAIN IS NULL OR CD_WASHSYAIN = :CD_SYAIN)");
                    break;
                case "3":
                    sb.AppendLine("   AND (CD_WIPESYAIN IS NULL OR CD_WIPESYAIN = :CD_SYAIN)");
                    break;
            }

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_VCL", cdVcl);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":CD_RTT", rttId);
            cmd.Add(":CD_STATUS", cdStatus);
            if (statusFlg == "2" || statusFlg == "3")
            {
                cmd.Add(":CD_SYAIN", cdSyain);
            }

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        #endregion

    }
}
