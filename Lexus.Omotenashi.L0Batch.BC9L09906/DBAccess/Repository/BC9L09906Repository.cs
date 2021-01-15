using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09906Common.Constant;
using Lexus.Omotenashi.BC9L09906Common.DbUtil;
using Lexus.Omotenashi.BC9L09906DBAccess.DTO;
using Lexus.Omotenashi.BC9L09906DBAccess.Interface;
using Lexus.Omotenashi.BC9L09906DBAccess.Repository;
using Lexus.Omotenashi.BC9L09906Common.Util;

namespace Lexus.Omotenashi.BC9L09906DBAccess
{
    public partial class BC9L09906DbAccessContext : BaseDbAccessContext
    {
        private IBC9L09906Repository _BC9L09906Repository = null;
        public IBC9L09906Repository BC9L09906Repository
        {
            get { return _BC9L09906Repository ?? (_BC9L09906Repository = new BC9L09906Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09906DBAccess.Repository
{
    public class BC9L09906Repository : BC9L09906BaseRepository, IBC9L09906Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public BC9L09906Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// システムの終了コード(リトライオーバー)
        /// </summary>
        private static readonly Int32 EXIT_CODE_RETRY_OVER = 5000;

        /// <summary>
        /// ai21から TBZS001M を取得する。TNS リスナーエラーの場合、リトライする。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="tnsLstnrErrCode"></param>
        /// <param name="retryCnt"></param>
        /// <returns></returns>
        public BC9L09906TBZS001MDTO SelectTBZS001M(string cdKaisya, int year, int month, string tnsLstnrErrCode, ref int retryCnt)
        {
            Boolean retryFlg = true;
            BC9L09906TBZS001MDTO result = new BC9L09906TBZS001MDTO();

            while (retryFlg)
            {
                retryFlg = false;

                try
                {
                    result = ExecuteSelectTBZS001M(cdKaisya, year, month);
                }
                catch (System.Data.OracleClient.OracleException ex)
                {
                    // ai21への接続エラーの場合は、再度SQLを実行する。 
                    if (tnsLstnrErrCode.Contains(ex.Code.ToString()))
                    {
                        if (0 < retryCnt)
                        {
                            retryFlg = true;
                            retryCnt = retryCnt - 1;
                            // 10分停止する
                            System.Threading.Thread.Sleep(1000 * 60 * 10);
                            Log.Info("リトライ処理開始");
                        }
                        else
                        {
                            Exception e = new Exception(string.Format("ai21接続のリトライ回数が上限を超えました。"));
                            e.Data.Add("ExitCode", EXIT_CODE_RETRY_OVER);
                            throw e;
                        }
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// ai21から TBZS001M を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public BC9L09906TBZS001MDTO ExecuteSelectTBZS001M(string cdKaisya, int year, int month)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_KAISYA                        ");
            sql.AppendLine("    ,NU_SEIREKI                         ");
            sql.AppendLine("    ,NU_TUKI                            ");
            sql.AppendLine("    ,SU_HIZUKE                          ");
            sql.AppendLine("    ,MJ_NITIPT1                         ");
            sql.AppendLine("    ,MJ_YORUPT1                         ");
            sql.AppendLine("    ,KB_POWJTA1                         ");
            sql.AppendLine("    ,MJ_NITIPT2                         ");
            sql.AppendLine("    ,MJ_YORUPT2                         ");
            sql.AppendLine("    ,KB_POWJTA2                         ");
            sql.AppendLine("    ,MJ_NITIPT3                         ");
            sql.AppendLine("    ,MJ_YORUPT3                         ");
            sql.AppendLine("    ,KB_POWJTA3                         ");
            sql.AppendLine("    ,MJ_NITIPT4                         ");
            sql.AppendLine("    ,MJ_YORUPT4                         ");
            sql.AppendLine("    ,KB_POWJTA4                         ");
            sql.AppendLine("    ,MJ_NITIPT5                         ");
            sql.AppendLine("    ,MJ_YORUPT5                         ");
            sql.AppendLine("    ,KB_POWJTA5                         ");
            sql.AppendLine("    ,MJ_NITIPT6                         ");
            sql.AppendLine("    ,MJ_YORUPT6                         ");
            sql.AppendLine("    ,KB_POWJTA6                         ");
            sql.AppendLine("    ,MJ_NITIPT7                         ");
            sql.AppendLine("    ,MJ_YORUPT7                         ");
            sql.AppendLine("    ,KB_POWJTA7                         ");
            sql.AppendLine("    ,MJ_NITIPT8                         ");
            sql.AppendLine("    ,MJ_YORUPT8                         ");
            sql.AppendLine("    ,KB_POWJTA8                         ");
            sql.AppendLine("    ,MJ_NITIPT9                         ");
            sql.AppendLine("    ,MJ_YORUPT9                         ");
            sql.AppendLine("    ,KB_POWJTA9                         ");
            sql.AppendLine("    ,MJ_NITIPT10                        ");
            sql.AppendLine("    ,MJ_YORUPT10                        ");
            sql.AppendLine("    ,KB_POWJTA10                        ");
            sql.AppendLine("    ,MJ_NITIPT11                        ");
            sql.AppendLine("    ,MJ_YORUPT11                        ");
            sql.AppendLine("    ,KB_POWJTA11                        ");
            sql.AppendLine("    ,MJ_NITIPT12                        ");
            sql.AppendLine("    ,MJ_YORUPT12                        ");
            sql.AppendLine("    ,KB_POWJTA12                        ");
            sql.AppendLine("    ,MJ_NITIPT13                        ");
            sql.AppendLine("    ,MJ_YORUPT13                        ");
            sql.AppendLine("    ,KB_POWJTA13                        ");
            sql.AppendLine("    ,MJ_NITIPT14                        ");
            sql.AppendLine("    ,MJ_YORUPT14                        ");
            sql.AppendLine("    ,KB_POWJTA14                        ");
            sql.AppendLine("    ,MJ_NITIPT15                        ");
            sql.AppendLine("    ,MJ_YORUPT15                        ");
            sql.AppendLine("    ,KB_POWJTA15                        ");
            sql.AppendLine("    ,MJ_NITIPT16                        ");
            sql.AppendLine("    ,MJ_YORUPT16                        ");
            sql.AppendLine("    ,KB_POWJTA16                        ");
            sql.AppendLine("    ,MJ_NITIPT17                        ");
            sql.AppendLine("    ,MJ_YORUPT17                        ");
            sql.AppendLine("    ,KB_POWJTA17                        ");
            sql.AppendLine("    ,MJ_NITIPT18                        ");
            sql.AppendLine("    ,MJ_YORUPT18                        ");
            sql.AppendLine("    ,KB_POWJTA18                        ");
            sql.AppendLine("    ,MJ_NITIPT19                        ");
            sql.AppendLine("    ,MJ_YORUPT19                        ");
            sql.AppendLine("    ,KB_POWJTA19                        ");
            sql.AppendLine("    ,MJ_NITIPT20                        ");
            sql.AppendLine("    ,MJ_YORUPT20                        ");
            sql.AppendLine("    ,KB_POWJTA20                        ");
            sql.AppendLine("    ,MJ_NITIPT21                        ");
            sql.AppendLine("    ,MJ_YORUPT21                        ");
            sql.AppendLine("    ,KB_POWJTA21                        ");
            sql.AppendLine("    ,MJ_NITIPT22                        ");
            sql.AppendLine("    ,MJ_YORUPT22                        ");
            sql.AppendLine("    ,KB_POWJTA22                        ");
            sql.AppendLine("    ,MJ_NITIPT23                        ");
            sql.AppendLine("    ,MJ_YORUPT23                        ");
            sql.AppendLine("    ,KB_POWJTA23                        ");
            sql.AppendLine("    ,MJ_NITIPT24                        ");
            sql.AppendLine("    ,MJ_YORUPT24                        ");
            sql.AppendLine("    ,KB_POWJTA24                        ");
            sql.AppendLine("    ,MJ_NITIPT25                        ");
            sql.AppendLine("    ,MJ_YORUPT25                        ");
            sql.AppendLine("    ,KB_POWJTA25                        ");
            sql.AppendLine("    ,MJ_NITIPT26                        ");
            sql.AppendLine("    ,MJ_YORUPT26                        ");
            sql.AppendLine("    ,KB_POWJTA26                        ");
            sql.AppendLine("    ,MJ_NITIPT27                        ");
            sql.AppendLine("    ,MJ_YORUPT27                        ");
            sql.AppendLine("    ,KB_POWJTA27                        ");
            sql.AppendLine("    ,MJ_NITIPT28                        ");
            sql.AppendLine("    ,MJ_YORUPT28                        ");
            sql.AppendLine("    ,KB_POWJTA28                        ");
            sql.AppendLine("    ,MJ_NITIPT29                        ");
            sql.AppendLine("    ,MJ_YORUPT29                        ");
            sql.AppendLine("    ,KB_POWJTA29                        ");
            sql.AppendLine("    ,MJ_NITIPT30                        ");
            sql.AppendLine("    ,MJ_YORUPT30                        ");
            sql.AppendLine("    ,KB_POWJTA30                        ");
            sql.AppendLine("    ,MJ_NITIPT31                        ");
            sql.AppendLine("    ,MJ_YORUPT31                        ");
            sql.AppendLine("    ,KB_POWJTA31                        ");
            sql.AppendLine("FROM TBZS001M@ai21j                     ");
            sql.AppendLine("WHERE CD_KAISYA = :CD_KAISYA            ");
            sql.AppendLine("    AND NU_SEIREKI = :NU_SEIREKI        ");
            sql.AppendLine("    AND NU_TUKI = :NU_TUKI              ");

            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":NU_SEIREKI", year);
            cmd.Add(":NU_TUKI", month);

            this.Fill(dt, cmd);


            if (dt.Rows.Count != 1)
            {
                return null;
            }
            BC9L09906TBZS001MDTO dto = new BC9L09906TBZS001MDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// ai21から TBWP001M を取得する。TNS リスナーエラーの場合、リトライする。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="tnsLstnrErrCode"></param>
        /// <param name="retryCnt"></param>
        /// <returns></returns>
        public List<BC9L09906TBWP001MDTO> SelectTBWP001M(string cdKaisya, string tnsLstnrErrCode, ref int retryCnt)
        {
            Boolean retryFlg = true;
            List<BC9L09906TBWP001MDTO> result = new List<BC9L09906TBWP001MDTO>();

            while (retryFlg)
            {
                retryFlg = false;

                try
                {
                    result = ExecuteSelectTBWP001M(cdKaisya);
                }
                catch (System.Data.OracleClient.OracleException ex)
                {
                    // ai21への接続エラーの場合は、再度SQLを実行する。 
                    if (tnsLstnrErrCode.Contains(ex.Code.ToString()))
                    {
                        if (0 < retryCnt)
                        {
                            retryFlg = true;
                            retryCnt = retryCnt - 1;
                            // 10分停止する
                            System.Threading.Thread.Sleep(1000 * 60 * 10);
                            Log.Info("リトライ処理開始");
                        }
                        else
                        {
                            Exception e = new Exception(string.Format("ai21接続のリトライ回数が上限を超えました。"));
                            e.Data.Add("ExitCode", EXIT_CODE_RETRY_OVER);
                            throw e;
                        }
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// ai21から TBWP001M リストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        public List<BC9L09906TBWP001MDTO> ExecuteSelectTBWP001M(string cdKaisya)
        {

            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_KAISYA                ");
            sql.AppendLine("    ,MJ_PATTREN                 ");
            sql.AppendLine("    ,TM_POWON                   ");
            sql.AppendLine("    ,KB_POWOFFUM                ");
            sql.AppendLine("    ,TM_ONLINEEN                ");
            sql.AppendLine("    ,TM_JIDUNTNK                ");
            sql.AppendLine("    ,TM_JIDUNTNS                ");
            sql.AppendLine("    ,TM_REBUTO                  ");
            sql.AppendLine("    ,KB_REBUTOUM                ");
            sql.AppendLine("    ,KB_KOSIUM                  ");
            sql.AppendLine("    ,TM_TENONEND                ");
            sql.AppendLine("FROM TBWP001M@ai21j             ");
            sql.AppendLine("WHERE CD_KAISYA = :CD_KAISYA    ");

            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_KAISYA", cdKaisya);

            this.Fill(dt, cmd);

            List<BC9L09906TBWP001MDTO> list = new List<BC9L09906TBWP001MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// TVWL041T リストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        public List<BC9L09906TVWL041TDTO> SelectTVWL041T(string cdKaisya, List<string> dtOnlnEd)
        {
            StringBuilder sql = new StringBuilder();

            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_KAISYA                    ");
            sql.AppendLine("    ,DT_ONLN_ED                     ");
            sql.AppendLine("    ,TM_ONLN_ED                     ");
            sql.AppendLine("    ,FL_ONLN_FAIL                   ");
            sql.AppendLine("    ,FL_ONLN_STOP                   ");
            sql.AppendLine("    ,DT_SAKUSEI                     ");
            sql.AppendLine("    ,DT_KOSIN                       ");
            sql.AppendLine("    ,CD_SKSISYA                     ");
            sql.AppendLine("    ,CD_KSNSYA                      ");
            sql.AppendLine("    ,CD_SKSIKINO                    ");
            sql.AppendLine("    ,CD_KSNKINO                     ");
            sql.AppendLine("FROM TVWL041T                       ");
            sql.AppendLine("WHERE CD_KAISYA = :CD_KAISYA        ");
            sql.AppendLine("    AND DT_ONLN_ED IN (");
            for (int i = 0; i < dtOnlnEd.Count; i++)
            {
                if (i != 0) sql.Append(" ,");
                sql.Append(" :DT_ONLN_ED_" + i);
                cmd.Add(":DT_ONLN_ED_" + i, dtOnlnEd[i].ToString());
            }
            sql.AppendLine(")");

            cmd.CommandText = sql.ToString();
            cmd.Add(":CD_KAISYA", cdKaisya);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<BC9L09906TVWL041TDTO> list = new List<BC9L09906TVWL041TDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// TVWL041T を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        public BC9L09906TVWL041TDTO SelectTVWL041T(string cdKaisya, string dtOnlnEd)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_KAISYA                    ");
            sql.AppendLine("    ,DT_ONLN_ED                     ");
            sql.AppendLine("    ,TM_ONLN_ED                     ");
            sql.AppendLine("    ,FL_ONLN_FAIL                   ");
            sql.AppendLine("    ,FL_ONLN_STOP                   ");
            sql.AppendLine("    ,DT_SAKUSEI                     ");
            sql.AppendLine("    ,DT_KOSIN                       ");
            sql.AppendLine("    ,CD_SKSISYA                     ");
            sql.AppendLine("    ,CD_KSNSYA                      ");
            sql.AppendLine("    ,CD_SKSIKINO                    ");
            sql.AppendLine("    ,CD_KSNKINO                     ");
            sql.AppendLine("FROM TVWL041T                       ");
            sql.AppendLine("WHERE CD_KAISYA = :CD_KAISYA        ");
            sql.AppendLine("    AND DT_ONLN_ED = :DT_ONLN_ED    ");

            cmd.CommandText = sql.ToString();
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":DT_ONLN_ED", dtOnlnEd);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            if (dt.Rows.Count != 1)
            {
                return null;
            }
            BC9L09906TVWL041TDTO dto = new BC9L09906TVWL041TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// TVWL041T オンライン終了時間の最小値を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        public int? SelectTVWL041TMinTmOnlnEd(string[] cdKaisya, string dtOnlnEd)
        {
            DbCommand command = this.Connection.CreateCommand();

            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT MIN(TO_NUMBER(TM_ONLN_ED))");
            sql.AppendLine("FROM TVWL041T                       ");
            sql.AppendLine("WHERE CD_KAISYA IN (");
            for (int i = 0; i < cdKaisya.Length; i++)
            {
                if (i != 0) sql.Append(" ,");
                sql.Append(" :CD_KAISYA_" + i);
                command.Add(":CD_KAISYA_" + i, cdKaisya[i]);
            }
            sql.AppendLine(")");
            sql.AppendLine("    AND DT_ONLN_ED   = :DT_ONLN_ED      ");
            sql.AppendLine("    AND FL_ONLN_FAIL = :FL_ONLN_FAIL    ");
            sql.AppendLine("    AND FL_ONLN_STOP = :FL_ONLN_STOP    ");

            command.CommandText = sql.ToString();
            command.Add(":DT_ONLN_ED", dtOnlnEd);
            command.Add(":FL_ONLN_FAIL", L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off);
            command.Add(":FL_ONLN_STOP", L0Constant.TVWL041TConst.FL_ONLN_STOP.Off);


            DataTable dt = new DataTable();
            this.Fill(dt, command);

            int result = 0;
            if ((dt != null) && (0 < dt.Rows.Count))
            {
                if (!int.TryParse(dt.Rows[0][0].ToString(), out result))
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            return result;
        }

        /// <summary>
        /// TVWL041T の件数を調べる(会社コード指定)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        public int CountTVWL041T(string[] cdKaisya, string dtOnlnEd)
        {
            DbCommand command = this.Connection.CreateCommand();

            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT COUNT(CD_KAISYA)             ");
            sql.AppendLine("FROM TVWL041T                       ");
            sql.AppendLine("WHERE CD_KAISYA IN (");
            for (int i = 0; i < cdKaisya.Length; i++)
            {
                if (i != 0) sql.Append(" ,");
                sql.Append(" :CD_KAISYA_" + i);
                command.Add(":CD_KAISYA_" + i, cdKaisya[i]);
            }
            sql.AppendLine(")");
            sql.AppendLine("    AND DT_ONLN_ED = :DT_ONLN_ED    ");

            command.CommandText = sql.ToString();
            command.Add(":DT_ONLN_ED", dtOnlnEd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            int count = 0;
            if ((dt != null) && (dt.Rows.Count > 0))
            {
                int.TryParse(dt.Rows[0][0].ToString(), out count);
            }

            return count;
        }

        /// <summary>
        /// TVWL041T へ挿入する
        /// </summary>
        /// <param name="TVWL041TDTO"></param>
        /// <returns></returns>
        public int InsertTVWL041T(BC9L09906TVWL041TDTO TVWL041TDTO)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" INSERT INTO TVWL041T(  ");
            sb.AppendLine("   CD_KAISYA     ,      ");
            sb.AppendLine("   DT_ONLN_ED    ,      ");
            sb.AppendLine("   TM_ONLN_ED    ,      ");
            sb.AppendLine("   FL_ONLN_FAIL  ,      ");
            sb.AppendLine("   FL_ONLN_STOP  ,      ");
            sb.AppendLine("   DT_SAKUSEI    ,      ");
            sb.AppendLine("   DT_KOSIN      ,      ");
            sb.AppendLine("   CD_SKSISYA    ,      ");
            sb.AppendLine("   CD_KSNSYA     ,      ");
            sb.AppendLine("   CD_SKSIKINO   ,      ");
            sb.AppendLine("   CD_KSNKINO           ");
            sb.AppendLine(" ) VALUES(              ");
            sb.AppendLine("   :CD_KAISYA    ,      ");
            sb.AppendLine("   :DT_ONLN_ED   ,      ");
            sb.AppendLine("   :TM_ONLN_ED   ,      ");
            sb.AppendLine("   :FL_ONLN_FAIL ,      ");
            sb.AppendLine("   :FL_ONLN_STOP ,      ");
            sb.AppendLine("    SYSTIMESTAMP ,      ");
            sb.AppendLine("    SYSTIMESTAMP ,      ");
            sb.AppendLine("   :CD_SKSISYA   ,      ");
            sb.AppendLine("   :CD_KSNSYA    ,      ");
            sb.AppendLine("   :CD_SKSIKINO  ,      ");
            sb.AppendLine("   :CD_KSNKINO          ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                cmd.Add(":CD_KAISYA", TVWL041TDTO.CdKaisya);
                cmd.Add(":DT_ONLN_ED", TVWL041TDTO.DtOnlnEd);
                cmd.Add(":TM_ONLN_ED", TVWL041TDTO.TmOnlnEd != null ? TVWL041TDTO.TmOnlnEd : "");
                cmd.Add(":FL_ONLN_FAIL", TVWL041TDTO.FlOnlnFail);
                cmd.Add(":FL_ONLN_STOP", TVWL041TDTO.FlOnlnStop);
                cmd.Add(":CD_SKSISYA", TVWL041TDTO.CdSksisya = UserId);
                cmd.Add(":CD_SKSIKINO", TVWL041TDTO.CdSksikino = ProgramId);
                cmd.Add(":CD_KSNSYA", TVWL041TDTO.CdKsnsya = UserId);
                cmd.Add(":CD_KSNKINO", TVWL041TDTO.CdKsnkino = ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// TVWL041T を更新する
        /// </summary>
        /// <param name="TVWL041TDTO"></param>
        /// <returns></returns>
        public int UpdateTVWL041T(BC9L09906TVWL041TDTO TVWL041TDTO)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("UPDATE                            ");
            sb.AppendLine("  TVWL041T                        ");
            sb.AppendLine("SET                               ");
            sb.AppendLine("  TM_ONLN_ED   = :TM_ONLN_ED,     ");
            sb.AppendLine("  FL_ONLN_FAIL = :FL_ONLN_FAIL,   ");
            sb.AppendLine("  FL_ONLN_STOP = :FL_ONLN_STOP,   ");
            sb.AppendLine("  DT_KOSIN     = SYSTIMESTAMP,    ");
            sb.AppendLine("  CD_KSNSYA    = :CD_KSNSYA,      ");
            sb.AppendLine("  CD_KSNKINO   = :CD_KSNKINO      ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("      CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("  AND DT_ONLN_ED = :DT_ONLN_ED    ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", TVWL041TDTO.CdKaisya);
                cmd.Add(":DT_ONLN_ED", TVWL041TDTO.DtOnlnEd);
                cmd.Add(":TM_ONLN_ED", TVWL041TDTO.TmOnlnEd != null ? TVWL041TDTO.TmOnlnEd : "");
                cmd.Add(":FL_ONLN_FAIL", TVWL041TDTO.FlOnlnFail);
                cmd.Add(":FL_ONLN_STOP", TVWL041TDTO.FlOnlnStop);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return this.ExecuteNonQuery(cmd);
            }
        }
    }
}
