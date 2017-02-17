using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class VisitorChipRepository : BaseRepository, IVisitorChipRepository
    {
        #region コンストラクタ
        public VisitorChipRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// メインチップのチップ番号を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public decimal GetMainChipNo(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--メインチップのチップ番号を取得(VisitorChip) ");
            sb.AppendLine("SELECT NO_RCHIP ");
            sb.AppendLine("  FROM TVWL310T ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT ");
            sb.AppendLine("   AND KB_RCHIP  = :KB_RCHIP ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            command.Add(":CD_RTT", rttCd);
            command.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal MainChipNo = 1;
            if (dt != null && dt.Rows.Count > 0)
                decimal.TryParse(dt.Rows[0][0].ToString(), out MainChipNo);

            return MainChipNo;
        }


        /// <summary>
        /// 車両IDを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public DataTable GetVclId(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--車両IDが登録されているか確認する");
            sb.AppendLine("SELECT CD_VCL ");
            sb.AppendLine("     , DT_KENTI ");
            sb.AppendLine("     , DD_SGYOED ");
            sb.AppendLine("  FROM TVWL225T ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            command.Add(":CD_RTT", rttCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }


        /// <summary>
        /// 車両ステータスの件数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int GetVclStatusTableCount(string kaisyaCd, string tenpoCd, decimal cdVcl)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--車両IDが登録されているか確認する");
            sb.AppendLine("SELECT CD_VCL ");
            sb.AppendLine("  FROM TVWL306T ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_VCL", cdVcl);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 車両ステータステーブル登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="workNo"></param>
        /// <returns></returns>
        public int CreateVehicleStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, int workactNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス追加(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL306T                              ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     CD_KAISYA,                                    ");
            sb.AppendLine("     CD_VCL,                                       ");
            sb.AppendLine("     CD_TENPO,                                     ");
            sb.AppendLine("     CD_RTT,                                       ");
            sb.AppendLine("     CD_PAREA,                                     ");
            sb.AppendLine("     KB_KAISOST,                                   ");
            sb.AppendLine("     CD_STTSWORK,                                  ");
            sb.AppendLine("     DT_DELIVERY,                                  ");
            sb.AppendLine("     DT_KSIJI,                                     ");
            sb.AppendLine("     CD_ORGPAREA,                                  ");
            sb.AppendLine("     CD_DSTPAREA,                                  ");
            sb.AppendLine("     CD_KASYAIN,                                   ");
            sb.AppendLine("     KB_SMBLINK,                                   ");
            sb.AppendLine("     NO_WORKACT,                                   ");
            sb.AppendLine("     DD_WASHPLAN,                                  ");
            sb.AppendLine("     NO_WASH,                                      ");
            sb.AppendLine("     DT_SAKUSEI,                                   ");
            sb.AppendLine("     DT_KOSIN,                                     ");
            sb.AppendLine("     CD_SKSISYA,                                   ");
            sb.AppendLine("     CD_KSNSYA,                                    ");
            sb.AppendLine("     CD_SKSIKINO,                                  ");
            sb.AppendLine("     CD_KSNKINO                                    ");
            sb.AppendLine("   )                                               ");
            sb.AppendLine(" VALUES                                            ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     :CD_KAISYA,                                   ");
            sb.AppendLine("     :CD_VCL,                                      ");
            sb.AppendLine("     :CD_TENPO,                                    ");
            sb.AppendLine("     :CD_RTT,                                      ");
            sb.AppendLine("     :CD_PAREA,                                    ");
            sb.AppendLine("     :KB_KAISOST,                                  ");
            sb.AppendLine("     :CD_STTSWORK,                                 ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     :KB_SMBLINK,                                  ");
            sb.AppendLine("     :NO_WORKACT,                                  ");
            sb.AppendLine("     :DD_WASHPLAN,                                 ");
            sb.AppendLine("     :NO_WASH,                                     ");
            sb.AppendLine("     SYSTIMESTAMP,                                 ");
            sb.AppendLine("     SYSTIMESTAMP,                                 ");
            sb.AppendLine("     :USER_ID,                                     ");
            sb.AppendLine("     :USER_ID,                                     ");
            sb.AppendLine("     :PROGRAM_ID,                                  ");
            sb.AppendLine("     :PROGRAM_ID                                   ");
            sb.AppendLine("   )                                               ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_PAREA", DBNull.Value);
                cmd.Add(":CD_STTSWORK", L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT);
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", workactNo);
                cmd.Add(":DD_WASHPLAN", DBNull.Value);
                cmd.Add(":NO_WASH", DBNull.Value);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両のステータスを初期化する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        public int UpdateVehicleStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, int workactNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(AC9L30312) ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                           ");
            sb.AppendLine("   CD_PAREA    = NULL,                         ");
            sb.AppendLine("   KB_KAISOST  = :KB_KAISOST,                       ");
            sb.AppendLine("   CD_STTSWORK = :CD_STTSWORK,                      ");
            sb.AppendLine("   DT_DELIVERY = NULL,                              ");
            sb.AppendLine("   DT_KSIJI    = NULL,                              ");
            sb.AppendLine("   CD_KASYAIN  = NULL,                              ");
            sb.AppendLine("   CD_ORGPAREA = NULL,                              ");
            sb.AppendLine("   CD_DSTPAREA = NULL,                              ");
            sb.AppendLine("   KB_SMBLINK  = :KB_SMBLINK,                       ");
            sb.AppendLine("   NO_WORKACT  = :NO_WORKACT,                       ");
            sb.AppendLine("   DD_WASHPLAN = NULL,                      ");
            sb.AppendLine("   NO_WASH     = NULL,                          ");
            sb.AppendLine("   DT_KOSIN    = SYSTIMESTAMP,                      ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                          ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                        ");
            sb.AppendLine(" WHERE                                              ");
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                       ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                          ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":CD_STTSWORK", L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", workactNo);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);
                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両作業実績のレコード追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int InsertVehicleWorkJisseki(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, int workactNo)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 初期ステータス登録(車両作業実績のレコード追加)(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL313T(                                     ");
            sb.AppendLine("   CD_KAISYA,                                              ");
            sb.AppendLine("   CD_VCL,                                                 ");
            sb.AppendLine("   NO_WORKACT,                                             ");
            sb.AppendLine("   CD_TENPO,                                               ");
            sb.AppendLine("   CD_YOYAKU,                                              ");
            sb.AppendLine("   CD_RTT,                                                 ");
            sb.AppendLine("   DT_MAINTST,                                             ");
            sb.AppendLine("   DT_MAINTED,                                             ");
            sb.AppendLine("   CD_MAINTSTAT,                                           ");
            sb.AppendLine("   DD_WASHPLAN,                                            ");
            sb.AppendLine("   NO_WASH,                                                ");
            sb.AppendLine("   DT_WASHST,                                              ");
            sb.AppendLine("   DT_WASHED,                                              ");
            sb.AppendLine("   CD_WASHSTAT,                                            ");
            sb.AppendLine("   CD_WASHSYAIN,                                           ");
            sb.AppendLine("   DT_WIPEST,                                              ");
            sb.AppendLine("   DT_WIPEED,                                              ");
            sb.AppendLine("   CD_WIPESTAT,                                            ");
            sb.AppendLine("   CD_WIPESYAIN,                                           ");
            sb.AppendLine("   DT_SAKUSEI,                                             ");
            sb.AppendLine("   DT_KOSIN,                                               ");
            sb.AppendLine("   CD_SKSISYA,                                             ");
            sb.AppendLine("   CD_KSNSYA,                                              ");
            sb.AppendLine("   CD_SKSIKINO,                                            ");
            sb.AppendLine("   CD_KSNKINO                                              ");
            sb.AppendLine(" ) VALUES(                                                 ");
            sb.AppendLine("   :CD_KAISYA,                                             ");
            sb.AppendLine("   :CD_VCL,                                                ");
            sb.AppendLine("   :NO_WORKACT,                                            ");
            sb.AppendLine("   :CD_TENPO,                                              ");
            sb.AppendLine("   :CD_YOYAKU,                                             ");
            sb.AppendLine("   :CD_RTT,                                                ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   '01',                                                   ");
            sb.AppendLine("   :DD_WASHPLAN,                                           ");
            sb.AppendLine("   :NO_WASH,                                               ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   '01',                                                   ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   '01',                                                   ");
            sb.AppendLine("   NULL,                                                   ");
            sb.AppendLine("   SYSTIMESTAMP,                                           ");
            sb.AppendLine("   SYSTIMESTAMP,                                           ");
            sb.AppendLine("   :USER_ID,                                               ");
            sb.AppendLine("   :USER_ID,                                               ");
            sb.AppendLine("   :PROGRAM_ID,                                            ");
            sb.AppendLine("   :PROGRAM_ID                                             ");
            sb.AppendLine(" )                                                         ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vehicleId);
            cmd.Add(":NO_WORKACT", workactNo);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_YOYAKU",DBNull.Value);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":DD_WASHPLAN",  DBNull.Value);
            cmd.Add(":NO_WASH",  DBNull.Value);
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            return ExecuteNonQuery(cmd);
        }



        /// <summary>
        /// 指定エリアに対象来店通知IDのメインチップが存在チェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="tareaCd"></param>
        /// <returns></returns>
        public bool ContainsMainChip(string kaisyaCd, string tenpoCd, decimal rttCd, string tareaCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine("--指定エリアに対象来店通知IDのメインチップが存在チェック(VisitorChip) ");
            sb.AppendLine("SELECT NO_RCHIP ");
            sb.AppendLine("  FROM TVWL310T ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT");
            sb.AppendLine("   AND KB_RCHIP  = :KB_RCHIP");
            sb.AppendLine("   AND CD_TAREA  = :CD_TAREA");

            DbCommand command = Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            command.Add(":CD_RTT", rttCd);
            command.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
            command.Add(":CD_TAREA", tareaCd);

            DataTable dt = new DataTable();
            Fill(dt, command);

            return dt.Rows.Count > 0;
        }

        /// <summary>
        /// 来店者毎のチップNoの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int GetVisitorMaxChipNo(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者毎のチップNoの最大値を取得(VisitorChip)");
            sb.AppendLine(" SELECT MAX(NO_RCHIP) AS MAX_NOCHIP");
            sb.AppendLine("   FROM TVWL310T");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT");
            sb.AppendLine("  GROUP BY CD_KAISYA, CD_TENPO, CD_RTT");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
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
        public int SetChipDataCopy(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal rttCd, decimal orgChipNo, decimal destChipNo)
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
            sb.AppendLine("     CD_KSNKINO,");
            sb.AppendLine("     DD_TAITEN)");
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
            sb.AppendLine("     DT_NTEICYA,");
            sb.AppendLine("     :KB_DELETE,");
            sb.AppendLine("     SYSTIMESTAMP,");
            sb.AppendLine("     SYSTIMESTAMP,");
            sb.AppendLine("     :USER_ID,");
            sb.AppendLine("     :USER_ID,");
            sb.AppendLine("     :PROGRAM_ID,");
            sb.AppendLine("     :PROGRAM_ID,");
            sb.AppendLine("     NULL");
            sb.AppendLine("   FROM TVWL310T");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT");
            sb.AppendLine("    AND NO_RCHIP  = :ORG_NO_RCHIP");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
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
        /// コピーチップを統合する際に、同一店内エリアにいる来店者のテーブル番号を取得する 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public string GetVistorSameTAreaTableInfo(string kaisyaCd, string tenpoCd, decimal rttCd, string areaCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- コピーチップ:統合 (AC9L30322)");
            sb.AppendLine("SELECT CD_TABLENO              ");
            sb.AppendLine("  FROM TVWL310T L310T          ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA  ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO   ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT     ");
            sb.AppendLine("   AND CD_TAREA  = :CD_TAREA   ");
            sb.AppendLine("   AND CD_TABLENO IS NOT NULL  ");
            sb.AppendLine("   AND DD_TAITEN  IS NULL      ");
            sb.AppendLine("   AND KB_DELETE = :KB_DELETE  ");
            //sb.AppendLine("   AND DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
            //sb.AppendLine("   AND DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
            sb.AppendLine(" ORDER BY CD_TABLENO ASC       ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_TAREA", areaCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                DataTable tbl = new DataTable();
                this.Fill(tbl, cmd);

                string ret = null;
                if (tbl.Rows.Count > 0) 
                    ret = tbl.Rows[0][0].ToString();

                return ret;
            }
        }

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo">nullの場合はすべての子チップを削除</param>
        /// <returns></returns>
        public int SetChipDataMerge(string kaisyaCd, string tenpoCd, string areaCd, decimal rttCd, decimal? chipNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- コピーチップ登録:統合 (AC9L30322)");
            sb.AppendLine("UPDATE TVWL310T");
            sb.AppendLine("   SET KB_DELETE  = :KB_DELETE");
            sb.AppendLine("     , DT_KOSIN   = SYSTIMESTAMP");
            sb.AppendLine("     , CD_KSNSYA  = :CD_KSNSYA");
            sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine(" WHERE CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO   = :CD_TENPO");
            sb.AppendLine("   AND CD_TAREA   = :CD_TAREA");
            sb.AppendLine("   AND CD_RTT     = :CD_RTT");
            sb.AppendLine("   AND KB_RCHIP   = :KB_RCHIP");
            sb.AppendLine("   AND DD_TAITEN IS NULL ");
            //sb.AppendLine("   AND DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
            //sb.AppendLine("   AND DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
            if (chipNo.HasValue)
                sb.AppendLine("   AND NO_RCHIP   = :NO_RCHIP");
            
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.DELETE);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_TAREA", areaCd);
                cmd.Add(":CD_RTT", rttCd);
                if (chipNo.HasValue)
                    cmd.Add(":NO_RCHIP", chipNo);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 指定チップが子チップなら削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public int DeleteChildChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo)
        {
            var sb = new StringBuilder();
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
            sb.AppendLine("   AND KB_RCHIP   = :KB_RCHIP");

            using (DbCommand cmd = Connection.CreateCommand())
            {
            cmd.CommandText = sb.ToString();
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.DELETE);
            cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", chipNo);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
            return count;
        }
        }

        /// <summary>
        /// 来店者_店内情報テーブル 来店通知の存在確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        public bool GetCountChip_L310T(string kaisyaCd, string tenpoCd, decimal RttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- お客様チップ登録:作成 (AC9L30323-1)");
            sb.AppendLine("  SELECT CD_RTT ");
            sb.AppendLine("    FROM TVWL310T ");
            sb.AppendLine("   WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("     AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("     AND CD_RTT    = :CD_RTT ");
            sb.AppendLine("     AND KB_RCHIP  = :KB_RCHIP ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            cmd.Add(":CD_RTT", RttCd);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            bool ret = false;
            if(dt.Rows.Count == 1)
                ret = true;
            
            return ret;
        }

        /// <summary>
        /// 来店者_同伴者ステータステーブル 顧客IDの存在確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        public bool GetCountChip_L301T(string kaisyaCd, string tenpoCd, decimal CstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- お客様チップ登録:作成 (AC9L30323-2)");
            sb.AppendLine("  SELECT CD_CSTMR ");
            sb.AppendLine("    FROM TVWL301T ");
            sb.AppendLine("   WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("     AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("     AND CD_CSTMR  = :CD_CSTMR ");
            sb.AppendLine("     AND DD_RAITEN  = :NOW_DATE");
           
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            cmd.Add(":CD_CSTMR", CstmrCd);
            cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            bool ret = false;
            if (dt.Rows.Count == 1)
                ret = true;

            return ret;
        }

        /// <summary>
        /// お客様チップを作成する 来店者_店内情報テーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        public int SetCreateChip_L310T(string kaisyaCd, string tenpoCd, decimal RttCd, decimal CstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --お客様チップ作成 (AC9L30323-3) ");
            sb.AppendLine("  INSERT INTO TVWL310T ");
            sb.AppendLine("    ( CD_KAISYA, 　　　");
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
            sb.AppendLine("      CD_KSNKINO,      ");
            sb.AppendLine("      DD_TAITEN)       ");
            sb.AppendLine("  SELECT               ");
            sb.AppendLine("      CD_KAISYA,       ");
            sb.AppendLine("      CD_TENPO,        ");
            sb.AppendLine("      :CD_RTT,         ");
            sb.AppendLine("      :CD_CSTMR,       ");
            sb.AppendLine("      :NO_RCHIP,       ");
            sb.AppendLine("      :KB_RCHIP,       ");
            sb.AppendLine("      CD_TAREA,        ");
            sb.AppendLine("      NULL,            ");
            sb.AppendLine("      :KB_TSIJI,       ");
            sb.AppendLine("      NULL,            ");
            sb.AppendLine("      :KB_DELETE,      ");
            sb.AppendLine("      SYSTIMESTAMP,    ");
            sb.AppendLine("      SYSTIMESTAMP,    ");
            sb.AppendLine("      :USER_ID,        ");
            sb.AppendLine("      :USER_ID,        ");
            sb.AppendLine("      :PROGRAM_ID,     ");
            sb.AppendLine("      :PROGRAM_ID,     ");
            sb.AppendLine("      NULL             ");
            sb.AppendLine("  FROM TVWL301M        ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("   AND KB_TAREA  = :KB_TAREA ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            cmd.Add(":CD_RTT", RttCd);
            cmd.Add(":CD_CSTMR", CstmrCd);
            cmd.Add(":NO_RCHIP", 1);
            cmd.Add(":KB_TAREA", L3Constant.DB.KB_TAREA.RAITEN);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
            cmd.Add(":KB_TSIJI", L3Constant.DB.KB_TSIJI.NONE);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// お客様チップを作成する 来店者_同伴者ステータステーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        public int SetCreateChip_L301T(string kaisyaCd, string tenpoCd, decimal CstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --お客様チップ作成 (AC9L30323-4) ");
            sb.AppendLine("  INSERT INTO TVWL301T ");
            sb.AppendLine("   (CD_KAISYA,         ");
            sb.AppendLine("    CD_TENPO,          ");
            sb.AppendLine("    CD_CSTMR,          ");
            sb.AppendLine("    DD_RAITEN,         ");
            sb.AppendLine("    KB_THUYO,          ");
            sb.AppendLine("    DT_TJISSEKI,       ");
            sb.AppendLine("    CD_DRINK,          ");
            sb.AppendLine("    DT_SAKUSEI,        ");
            sb.AppendLine("    DT_KOSIN,          ");
            sb.AppendLine("    CD_SKSISYA,        ");
            sb.AppendLine("    CD_KSNSYA,         ");
            sb.AppendLine("    CD_SKSIKINO,       ");
            sb.AppendLine("    CD_KSNKINO )       ");
            sb.AppendLine("  VALUES               ");
            sb.AppendLine("   (:CD_KAISYA,        ");
            sb.AppendLine("    :CD_TENPO,         ");
            sb.AppendLine("    :CD_CSTMR,         ");
            sb.AppendLine("    TO_CHAR(SYSDATE, :FORMAT),");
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
            cmd.Add(":CD_CSTMR", CstmrCd);
            cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
            cmd.Add(":FORMAT", L3Constant.Format.DD_RAITEN_SQL);
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// お客様チップ削除/復元
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        public int SetUpdateChip(string kaisyaCd, string tenpoCd, decimal RttCd, string deleteKb)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --お客様チップ作成 (AC9L30323-5) ");
            sb.AppendLine(" UPDATE TVWL310T ");
            sb.AppendLine("    SET KB_DELETE = :KB_DELETE ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT    ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            cmd.Add(":CD_RTT", RttCd);
            cmd.Add(":KB_DELETE", deleteKb);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }
        #endregion
    }
}
