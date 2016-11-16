using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    class ChipRepository : BaseRepository, IChipRepository
    {
        #region コンストラクタ
        public ChipRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 来店者毎のチップNoの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int GetVisitorMaxChipNo(string kaisyaCd, string tenpoCd, int rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT MAX(NO_RCHIP) AS MAX_NOCHIP");
            sb.AppendLine("   FROM TVWL310T");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT");
            sb.AppendLine("  GROUP BY CD_KAISYA, CD_TENPO, CD_RTT");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_RTT", rttCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            int MaxChipNo = 0;
            if (dt != null && dt.Rows.Count > 0)
                int.TryParse(dt.Rows[0][0].ToString(), out MaxChipNo);

            return MaxChipNo;
        }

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
        public int SetChipDataCopy(string kaisyaCd, string tenpoCd, int cstmrCd, int rttCd, int orgChipNo, int destChipNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- コピーチップ登録:作成 (AC9L30322)");
            sb.AppendLine(" INSERT INTO TVWL310T");
            sb.AppendLine("   ( CD_KAISYA,");
            sb.AppendLine("     CD_TENPO,");
            sb.AppendLine("     CD_RTT,");
            sb.AppendLine("     NO_RCHIP,");
            sb.AppendLine("     CD_CSTMR,");
            sb.AppendLine("     KB_RCHIP,");
            sb.AppendLine("     CD_TAREA,");
            sb.AppendLine("     CD_TABLENO,");
            sb.AppendLine("     KB_TSIJI,");
            sb.AppendLine("     DT_NTEICYA,");
            sb.AppendLine("     KB_DELETE,");
            sb.AppendLine("     DT_SAKUSEI,");
            sb.AppendLine("     DT_KOSIN,");
            sb.AppendLine("     CD_SKSISYA,");
            sb.AppendLine("     CD_KSNSYA,");
            sb.AppendLine("     CD_SKSIKINO,");
            sb.AppendLine("     CD_KSNKINO)");
            sb.AppendLine(" SELECT");
            sb.AppendLine("     CD_KAISYA,");
            sb.AppendLine("     CD_TENPO,");
            sb.AppendLine("     CD_RTT,");
            sb.AppendLine("     :DEST_NO_RCHIP,");
            sb.AppendLine("     :CD_CSTMR,");
            sb.AppendLine("     :KB_RCHIP,");
            sb.AppendLine("     CD_TAREA,");
            sb.AppendLine("     CD_TABLENO,");
            sb.AppendLine("     :KB_TSIJI,");
            sb.AppendLine("     NULL,");
            sb.AppendLine("     :KB_DELETE,");
            sb.AppendLine("     SYSTIMESTAMP,");
            sb.AppendLine("     SYSTIMESTAMP,");
            sb.AppendLine("     :USER_ID,");
            sb.AppendLine("     :USER_ID,");
            sb.AppendLine("     :PROGRAM_ID,");
            sb.AppendLine("     :PROGRAM_ID");
            sb.AppendLine("   FROM TVWL310T");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT");
            sb.AppendLine("    AND NO_RCHIP  = :ORG_NO_RCHIP");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":CD_CSTMR", cstmrCd);
            cmd.Add(":ORG_NO_RCHIP", orgChipNo);
            cmd.Add(":DEST_NO_RCHIP", destChipNo);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
            cmd.Add(":KB_TSIJI", L3Constant.DB.KB_TSIJI.NONE);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public int SetChipDataMarge(string kaisyaCd, string tenpoCd, int rttCd, int chipNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- コピーチップ登録:統合 (AC9L30322)");
            sb.AppendLine("UPDATE TVWL310T ");
            sb.AppendLine("   SET KB_DELETE  = :KB_DELETE   ");
            sb.AppendLine("     , DT_KOSIN   = SYSTIMESTAMP ");
            sb.AppendLine("     , CD_KSNSYA  = :CD_KSNSYA   ");
            sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO  ");
            sb.AppendLine(" WHERE CD_KAISYA  = :CD_KAISYA   ");
            sb.AppendLine("   AND CD_TENPO   = :CD_TENPO    ");
            sb.AppendLine("   AND CD_RTT     = :CD_RTT      ");
            sb.AppendLine("   AND NO_RCHIP   = :NO_RCHIP    ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.DELETE);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", chipNo);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public int SetChipDataMarge(string kaisyaCd, string tenpoCd, int rttCd, int chipNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- コピーチップ登録:統合 (AC9L30322)");
            sb.AppendLine("UPDATE TVWL310T ");
            sb.AppendLine("   SET KB_DELETE  = :KB_DELETE   ");
            sb.AppendLine("     , DT_KOSIN   = SYSTIMESTAMP ");
            sb.AppendLine("     , CD_KSNSYA  = :CD_KSNSYA   ");
            sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO  ");
            sb.AppendLine(" WHERE CD_KAISYA  = :CD_KAISYA   ");
            sb.AppendLine("   AND CD_TENPO   = :CD_TENPO    ");
            sb.AppendLine("   AND CD_RTT     = :CD_RTT      ");
            sb.AppendLine("   AND NO_RCHIP   = :NO_RCHIP    ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.DELETE);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", chipNo);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// お客様チップを作成する TVWL310T
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        public int SetCreateChip_L310T(string kaisyaCd, string tenpoCd, int RttCd, int CstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --お客様チップ作成 (TVWL310T) ");
            sb.AppendLine("  INSERT INTO TVWL310T ");
            sb.AppendLine("     (CD_KAISYA, 　　　");
            sb.AppendLine("      CD_TENPO,  　　　");
            sb.AppendLine("      CD_RTT,          ");
            sb.AppendLine("      CD_CSTMR,        ");
            sb.AppendLine("      NO_RCHIP,        ");
            sb.AppendLine("      KB_RCHIP,        ");
            sb.AppendLine("      CD_TAREA,        ");
            sb.AppendLine("      CD_TABLENO,      ");
            sb.AppendLine("      KB_TSIJI,        ");
            sb.AppendLine("      DT_NTEICYA,      ");
            sb.AppendLine("      KB_DELETE,       ");
            sb.AppendLine("      DT_SAKUSEI,      ");
            sb.AppendLine("      DT_KOSIN,        ");
            sb.AppendLine("      CD_SKSISYA,      ");
            sb.AppendLine("      CD_KSNSYA,       ");
            sb.AppendLine("      CD_SKSIKINO,     ");
            sb.AppendLine("      CD_KSNKINO)      ");
            sb.AppendLine("  SELECT               ");
            sb.AppendLine("     (CD_KAISYA,      ");
            sb.AppendLine("      CD_TENPO,       ");
            sb.AppendLine("      :CD_RTT,         ");
            sb.AppendLine("      :CD_CSTMR,       ");
            sb.AppendLine("      :NO_RCHIP,       ");
            sb.AppendLine("      :KB_RCHIP,       ");
            sb.AppendLine("      :CD_TAREA,       ");
            sb.AppendLine("      NULL,            ");
            sb.AppendLine("      :KB_TSIJI,       ");
            sb.AppendLine("      NULL,            ");
            sb.AppendLine("      :KB_DELETE,      ");
            sb.AppendLine("      SYSTIMESTAMP,    ");
            sb.AppendLine("      SYSTIMESTAMP,    ");
            sb.AppendLine("      :USER_ID,        ");
            sb.AppendLine("      :USER_ID,        ");
            sb.AppendLine("      :PROGRAM_ID,     ");
            sb.AppendLine("      :PROGRAM_ID)     ");
            sb.AppendLine("  FROM TVWL301M        ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("   AND ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", RttCd);
            cmd.Add(":CD_CSTMR", CstmrCd);
            cmd.Add(":NO_RCHIP", 1);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
            cmd.Add(":KB_TSIJI", L3Constant.DB.KB_TSIJI.NONE);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// お客様チップを作成する TVWL301T
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        public int SetCreateChip_L301T(string kaisyaCd, string tenpoCd, int RttCd, int CstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --お客様チップ作成 (TVWL301T) ");
            sb.AppendLine("  INSERT INTO TVAL301T ");
            sb.AppendLine("   (CD_KAISYA,         ");
            sb.AppendLine("    CD_TENPO,          ");
            sb.AppendLine("    CD_RTT,            ");
            sb.AppendLine("    CD_CSTMR,          ");
            sb.AppendLine("    DD_TAITEN,         ");
            sb.AppendLine("    KB_THUYO,          ");
            sb.AppendLine("    DT_TJISSEKI        ");
            sb.AppendLine("    CD_DRINK,          ");
            sb.AppendLine("    DT_SAKUSEI,        ");
            sb.AppendLine("    DT_KOSIN,          ");
            sb.AppendLine("    CD_SKSISYA,        ");
            sb.AppendLine("    CD_KSNSYA,         ");
            sb.AppendLine("    CD_SKSIKINO,       ");
            sb.AppendLine("    CD_KSNKINO)        ");
            sb.AppendLine("  VALUES               ");
            sb.AppendLine("   (:CD_KAISYA,        ");
            sb.AppendLine("    :CD_TENPO,         ");
            sb.AppendLine("    :CD_RTT,           ");
            sb.AppendLine("    :CD_CSTMR,         ");
            sb.AppendLine("    NULL,              ");
            sb.AppendLine("    :KB_THUYO,         ");
            sb.AppendLine("    NULL,              ");
            sb.AppendLine("    NULL,              ");
            sb.AppendLine("    SYSTIMESTAMP,      ");
            sb.AppendLine("    SYSTIMESTAMP,      ");
            sb.AppendLine("    :USER_ID,          ");
            sb.AppendLine("    :USER_ID,          ");
            sb.AppendLine("    :PROGRAM_ID,       ");
            sb.AppendLine("    :PROGRAM_ID)       ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", RttCd);
            cmd.Add(":CD_CSTMR", CstmrCd);
            cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// お客様チップを削除する TVWL310T
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        public int SetDeleteChip_L310T(string kaisyaCd, string tenpoCd, int RttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --お客様チップの削除 (TVWL310T) ");
            sb.AppendLine("  DELETE FRON TVWL310T ");
            sb.AppendLine("   WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("     AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("     AND CD_RTT    = :CD_RTT    ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", RttCd);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// お客様チップを削除する TVWL301T
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        public int SetDeleteChip_L301T(string kaisyaCd, string tenpoCd, int RttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --お客様チップの削除 (TVWL301T) ");
            sb.AppendLine("  DELETE FROM TVWL301T  ");
            sb.AppendLine("     AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("     AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("     AND CD_RTT    = :CD_RTT    ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", RttCd);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        #endregion
    }
}
