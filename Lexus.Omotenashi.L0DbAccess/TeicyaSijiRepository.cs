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
    class TeicyaSijiRepository : BaseRepository, ITeicyaSijiRepository
    {
        #region コンストラクタ
        public TeicyaSijiRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド


        /// <summary>
        /// 呈茶指示登録 (来店者_店内情報テーブル:作成)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, int rttCd, int chipNo, string tsiji, DateTime now)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者_店内情報テーブル:更新 (AC9L30310) --");
            sb.AppendLine("UPDATE TVWL310T ");
            sb.AppendLine("   SET KB_TSIJI  = :KB_TSIJI, ");
            sb.AppendLine("       DT_KOSIN  = TO_DATE(:DT_KOSIN) ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT    ");
            sb.AppendLine("   AND NO_RCHIP  = :NO_RCHIP  ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":KB_TSIJI", tsiji);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", chipNo);
            cmd.Add(":DT_KOSIN", now);

            int count = this.ExecuteNonQuery(cmd);

            return count;
        }

        /// <summary>
        /// 呈茶指示登録 (呈茶指示履歴テーブル:登録)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="instructKbn"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int InsertTeicyaSiji1(string kaisyaCd, string tenpoCd, int rttCd, int chipNo, string instructKbn, DateTime now)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 呈茶指示履歴:登録 (AC9L30310) --");
            sb.AppendLine(" INSERT INTO TVWL302T (");
            sb.AppendLine("   CD_KAISYA, ");
            sb.AppendLine("   CD_TENPO, ");
            sb.AppendLine("   CD_RTT, ");
            sb.AppendLine("   NO_RCHIP, ");
            sb.AppendLine("   KB_TSIJIOPR, ");
            sb.AppendLine("   DT_TSIJI, ");
            sb.AppendLine("   DT_KOSIN, ");
            sb.AppendLine("   CD_SKSISYA, ");
            sb.AppendLine("   CD_KSNSYA, ");
            sb.AppendLine("   CD_SKSIKINO, ");
            sb.AppendLine("   CD_KSNKINO, ");
            sb.AppendLine("   NO_SEQ");
            sb.AppendLine("   )  VALUES (");
            sb.AppendLine("   :CD_KAISYA, ");
            sb.AppendLine("   :CD_TENPO, ");
            sb.AppendLine("   :CD_RTT, ");
            sb.AppendLine("   :NO_RCHIP, ");
            sb.AppendLine("   :KB_TSIJIOPR, ");
            sb.AppendLine("   TO_DATE(:DT_TSIJI), ");
            sb.AppendLine("   TO_DATE(:DT_KOSIN), ");
            sb.AppendLine("   :CD_SKSISYA, ");
            sb.AppendLine("   :CD_KSNSYA, ");
            sb.AppendLine("   :CD_SKSIKINO, ");
            sb.AppendLine("   :CD_KSNKINO, ");
            sb.AppendLine("   TVWL302T_SEQ.NEXTVAL)");
            #region コメント
            //sb.AppendLine("   ( CD_KAISYA,");
            //sb.AppendLine("     CD_TENPO,");
            //sb.AppendLine("     CD_RTT,");
            //sb.AppendLine("     NO_RCHIP,");
            //sb.AppendLine("     CD_CSTMR,");
            //sb.AppendLine("     KB_RCHIP,");
            //sb.AppendLine("     CD_TAREA,");
            //sb.AppendLine("     CD_TABLENO,");
            //sb.AppendLine("     KB_TSIJI,");
            //sb.AppendLine("     KB_DELETE,");
            //sb.AppendLine("     DT_SAKUSEI");
            //sb.AppendLine("     DT_KOSIN");
            //sb.AppendLine("     CD_SKSISYA");
            //sb.AppendLine("     CD_KSNSYA");
            //sb.AppendLine("     CD_SKSIKINO");
            //sb.AppendLine("     CD_KSNKINO)");
            //sb.AppendLine(" SELECT");
            //sb.AppendLine("     CD_KAISYA,");
            //sb.AppendLine("     CD_TENPO,");
            //sb.AppendLine("     CD_RTT,");
            //sb.AppendLine("     NO_RCHIP,");
            //sb.AppendLine("     CD_CSTMR,");
            //sb.AppendLine("     :DEST_NO_RCHIP,");
            //sb.AppendLine("     CD_TAREA,");
            //sb.AppendLine("     CD_TABLENO,");
            //sb.AppendLine("     :KB_TSIJI,");
            //sb.AppendLine("     :KB_DELETE");
            //sb.AppendLine("     SYSTIMESTAMP,");
            //sb.AppendLine("     SYSTIMESTAMP,");
            //sb.AppendLine("     USER_ID,");
            //sb.AppendLine("     USER_ID,");
            //sb.AppendLine("     PROGRAM_ID,");
            //sb.AppendLine("     PROGRAM_ID)");
            //sb.AppendLine("   FROM TVWL310T");
            //sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
            //sb.AppendLine("    AND CD_TENPO  = :CD_TENPO");
            //sb.AppendLine("    AND CD_RTT    = :CD_RTT");
            //sb.AppendLine("    AND NO_RCHIP  = :ORG_NO_RCHIP");
            #endregion
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", chipNo);
            cmd.Add(":KB_TSIJIOPR", instructKbn);
            cmd.Add(":DT_TSIJI", now);
            cmd.Add(":DT_KOSIN", now);
            cmd.Add(":CD_SKSISYA", UserId);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_SKSIKINO", ProgramId);
            cmd.Add(":CD_KSNKINO", ProgramId);
            
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }




        #endregion

    }
}
