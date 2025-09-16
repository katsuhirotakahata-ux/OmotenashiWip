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
    class VisitorRepository : BaseRepository, IVisitorRepository
    {
        #region コンストラクタ
        public VisitorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド


        /// <summary>
        /// 車両ステータスを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public TVWL306TDTO GetVehicleStatusInfo(string kaisyaCd, decimal vehicleId)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 汎用車両ステータス情報　 ");
            sb.AppendLine(" SELECT CD_KAISYA              ");
            sb.AppendLine(" 	   , CD_TENPO             ");
            sb.AppendLine("      , CD_VCL                 ");
            sb.AppendLine(" 	   , CD_RTT               ");
            sb.AppendLine(" 	   , CD_PAREA             ");
            //sb.AppendLine(" 	   , CD_STTSWORK          ");
            sb.AppendLine(" 	   , KB_KAISOST           ");
            sb.AppendLine(" 	   , DT_KSIJI             ");
            sb.AppendLine(" 	   , CD_ORGPAREA          ");
            sb.AppendLine(" 	   , CD_DSTPAREA          ");
            sb.AppendLine(" 	   , CD_KASYAIN           ");
            sb.AppendLine(" 	   , DT_SAKUSEI           ");
            sb.AppendLine(" 	   , DT_KOSIN             ");
            sb.AppendLine(" 	   , CD_SKSISYA           ");
            sb.AppendLine(" 	   , CD_KSNSYA            ");
            sb.AppendLine(" 	   , CD_SKSIKINO          ");
            sb.AppendLine(" 	   , CD_KSNKINO           ");
            //sb.AppendLine(" 	   , DT_LASTWASH          ");
            //sb.AppendLine(" 	   , DT_SERVCEND          ");
            //sb.AppendLine(" 	   , KB_SMBLINK           ");
            //sb.AppendLine(" 	   , DT_DELIVERY          ");
            //sb.AppendLine(" 	   , CD_PANOUSYA          ");
            sb.AppendLine(" 	   , DD_WASHPLAN          ");
            sb.AppendLine("      , NO_WASH                ");
            sb.AppendLine("      , NO_WORKACT             ");
            sb.AppendLine("   FROM TVWL306T L306T         ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_VCL    = :CD_VCL    ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vehicleId);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            TVWL306TDTO dto = new TVWL306TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 来店者テーブル確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public bool GetMainChip(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_店内情報テーブルの確認(AC9L30312) ");
            sb.AppendLine(" SELECT CD_RTT ");
            sb.AppendLine("   FROM TVWL310T ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT ");
            sb.AppendLine("    AND KB_RCHIP  = :KB_RCHIP ");
            sb.AppendLine("    AND KB_DELETE = :KB_DELETE ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (dt.Rows.Count != 0)
                        return true;

                    return false;
                }
            }
        }

        /// <summary>
        /// 来店者テーブル確認（エリア）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public string GetMainChipArea(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_店内情報テーブルの確認(AC9L30312) ");
            sb.AppendLine(" SELECT CD_TAREA ");
            sb.AppendLine("   FROM TVWL310T ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT ");
            sb.AppendLine("    AND KB_RCHIP  = :KB_RCHIP ");
            sb.AppendLine("    AND KB_DELETE = :KB_DELETE ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (dt.Rows.Count == 0)
                        return null;

                    return dt.Rows[0][0].ToString();
                }
            }
        }

        /// <summary>
        /// 来店者テーブル更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="tareaCd"></param>
        /// <returns></returns>
        public int UpdateMainChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string tareaCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_店内情報テーブルの更新(AC9L30312) ");
            sb.AppendLine(" UPDATE TVWL310T                            ");
            sb.AppendLine("    SET CD_CSTMR = :CD_CSTMR,               ");
            if (!string.IsNullOrEmpty(tareaCd))
                sb.AppendLine("        CD_TAREA = :CD_TAREA,           ");
            sb.AppendLine("        KB_RCHIP = :KB_RCHIP,               ");
            sb.AppendLine("        DD_TAITEN  = NULL,                  ");
            sb.AppendLine("        DT_KOSIN = :DT_KOSIN,               ");
            sb.AppendLine("        CD_KSNSYA = :CD_KSNSYA,             ");
            sb.AppendLine("        CD_KSNKINO = :CD_KSNKINO            ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN        ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA              ");
            sb.AppendLine("    AND CD_TENPO = :CD_TENPO                ");
            sb.AppendLine("    AND CD_RTT   = :CD_RTT                  ");
            sb.AppendLine("    AND KB_RCHIP = :KB_RCHIP                ");
            sb.AppendLine("    AND KB_DELETE = :KB_DELETE              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                if (!string.IsNullOrEmpty(tareaCd))
                {
                    cmd.Add(":CD_TAREA", tareaCd);
                }
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":DT_KOSIN", DateTime.Now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 未登録の顧客IDを取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public List<VisitorCustomerInfoDTO> GetCustomersList(decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --未登録の顧客IDを取得(AC9L30312)              ");
            sb.AppendLine(" SELECT L227T.CD_CSTMR                          ");
            sb.AppendLine("   FROM TVWL227T L227T                          ");
            sb.AppendLine("  WHERE L227T.CD_HANBAITEN = :CD_HANBAITEN      ");
            sb.AppendLine("    AND L227T.CD_RTT = :CD_RTT                  ");
            sb.AppendLine("    AND L227T.CD_CSTMR                          ");
            sb.AppendLine(" NOT IN (SELECT L301T.CD_CSTMR                  ");
            sb.AppendLine("           FROM TVWL301T L301T                  ");
            sb.AppendLine("      LEFT JOIN TVWL227T L227T                  ");
            sb.AppendLine("             ON L301T.CD_HANBAITEN = L227T.CD_HANBAITEN ");
            sb.AppendLine("            AND L301T.CD_CSTMR = L227T.CD_CSTMR ");
            sb.AppendLine("          WHERE L227T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("            AND L227T.CD_RTT = :CD_RTT )        ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_RTT", rttCd);

                List<VisitorCustomerInfoDTO> list = new List<VisitorCustomerInfoDTO>();
                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    CommonUtil.SetDTOListValueFromDataTable(list, dt);

                    return list;
                }
            }
        }

        /// <summary>
        /// 同伴者テーブルに未登録の顧客情報を追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int CreateVisitor(string kaisyaCd, string tenpoCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_同伴者ステータスに未登録の顧客IDを追加(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL301T ");
            sb.AppendLine("     (CD_HANBAITEN,   ");
            sb.AppendLine("      CD_KAISYA,      ");
            sb.AppendLine("      CD_TENPO,       ");
            sb.AppendLine("      CD_CSTMR,       ");
            sb.AppendLine("      DD_RAITEN,       ");
            sb.AppendLine("      KB_THUYO,       ");
            sb.AppendLine("      DT_TJISSEKI,    ");
            sb.AppendLine("      CD_DRINK,       ");
            sb.AppendLine("      DT_SAKUSEI,     ");
            sb.AppendLine("      DT_KOSIN,       ");
            sb.AppendLine("      CD_SKSISYA,     ");
            sb.AppendLine("      CD_KSNSYA,      ");
            sb.AppendLine("      CD_SKSIKINO,    ");
            sb.AppendLine("      CD_KSNKINO )    ");
            sb.AppendLine(" VALUES               ");
            sb.AppendLine("     (:CD_HANBAITEN,   ");
            sb.AppendLine("      :CD_KAISYA,     ");
            sb.AppendLine("      :CD_TENPO,      ");
            sb.AppendLine("      :CD_CSTMR,      ");
            sb.AppendLine("      TO_CHAR(SYSDATE, :DD_RAITEN),");
            sb.AppendLine("      :KB_THUYO,      ");
            sb.AppendLine("      NULL ,          ");
            sb.AppendLine("      NULL ,          ");
            sb.AppendLine("      SYSTIMESTAMP,   ");
            sb.AppendLine("      SYSTIMESTAMP,   ");
            sb.AppendLine("      :USER_ID,       ");
            sb.AppendLine("      :USER_ID,       ");
            sb.AppendLine("      :PROGRAM_ID,    ");
            sb.AppendLine("      :PROGRAM_ID )   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
                cmd.Add(":DD_RAITEN", L3Constant.Format.DD_RAITEN_SQL);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 来店目的名称変換マスタから店内エリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public string GetTAreaCode(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店目的名称変換マスタから初期店内エリアコードを取得(AC9L30312) ");
            sb.AppendLine("    SELECT L103M.CD_TAREA                        ");
            sb.AppendLine("      FROM TVWL225T L225T                        ");
            sb.AppendLine(" LEFT JOIN TVWL103M L103M                        ");
            sb.AppendLine("        ON L225T.CD_HANBAITEN = L103M.CD_HANBAITEN ");
            sb.AppendLine("       AND L225T.CD_KAISYA     = L103M.CD_KAISYA ");
            sb.AppendLine("       AND L225T.CD_TENPO      = L103M.CD_TENPO  ");
            sb.AppendLine("       AND L225T.MJ_UMOKUTEKI  = L103M.MJ_MOKUP  ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L225T.CD_HANBAITEN    = :CD_HANBAITEN    ");
            sb.AppendLine("    AND L225T.CD_RTT    = :CD_RTT                ");
            sb.AppendLine("    AND L225T.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L225T.CD_TENPO  = :CD_TENPO              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_RTT", rttCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    return dt.Rows[0][0].ToString();
                }
            }
        }

        /// <summary>
        /// 外出のエリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public TAreaDTO GetOutTAreaCode(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 外出エリアコード(AC9L30312) ");
            sb.AppendLine("    SELECT L301M.CD_TAREA,                       ");
            sb.AppendLine("           L301M.CD_TFLOOR                       ");
            sb.AppendLine("      FROM TVWL301M L301M                        ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L301M.CD_HANBAITEN = :CD_HANBAITEN       ");
            sb.AppendLine("    AND L301M.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L301M.CD_TENPO  = :CD_TENPO              ");
            sb.AppendLine("    AND L301M.KB_TAREA  = :KB_TAREA              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":KB_TAREA", L3Constant.DB.KB_TAREA.TENPO_OUT);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    TAreaDTO data = new TAreaDTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// 入口のエリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="tAreaCd"></param>
        /// <returns></returns>
        public TAreaDTO GetEntranceTAreaCode(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 入口エリアコード(AC9L30312)                               ");
            sb.AppendLine("SELECT L301M.CD_TAREA,                                        ");
            sb.AppendLine("       L301M.CD_TFLOOR                                        ");
            sb.AppendLine("  FROM TVWL301M L301M                                         ");
            sb.AppendLine(" WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN                     ");
            sb.AppendLine("   AND L301M.CD_KAISYA = :CD_KAISYA                           ");
            sb.AppendLine("   AND L301M.CD_TENPO  = :CD_TENPO                            ");
            sb.AppendLine("   AND L301M.KB_TAREA  = :ENTRANCE                            ");
            sb.AppendLine("   AND L301M.CD_TFLOOR = (SELECT L301M.CD_TFLOOR              ");
            sb.AppendLine("                            FROM TVWL301M L301M               ");
            sb.AppendLine("                           WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("                             AND L301M.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("                             AND L301M.CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("                             AND L301M.CD_TAREA  = :CD_TAREA) ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":ENTRANCE", L3Constant.DB.KB_TAREA.ENTRANCE);
                cmd.Add(":CD_TAREA", tAreaCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count) 
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    TAreaDTO data = new TAreaDTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                    // return dt.Rows[0][0].ToString();
                }
            }
        }

        /// <summary>
        /// 来店者の現在のエリアコードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public TAreaDTO GetCurrentTAreaCode(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine("");
            sb.AppendLine(" -- 来店者の現在のエリアコードを取得(AC9L30312) ");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("   L310T.CD_TAREA, ");
            sb.AppendLine("   CD_TFLOOR ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("   TVWL310T L310T ");
            sb.AppendLine(" LEFT JOIN TVWL301M L301M ");
            sb.AppendLine("        ON L310T.CD_HANBAITEN = L301M.CD_HANBAITEN ");
            sb.AppendLine("       AND L310T.CD_KAISYA = L301M.CD_KAISYA ");
            sb.AppendLine("       AND L310T.CD_TENPO  = L301M.CD_TENPO ");
            sb.AppendLine("       AND L310T.CD_TAREA  = L301M.CD_TAREA ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("       L310T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND L310T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND L310T.CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("   AND L310T.CD_RTT    = :CD_RTT ");
            sb.AppendLine("   AND L310T.NO_RCHIP  = :NO_RCHIP ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":NO_RCHIP", chipNo);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    TAreaDTO data = new TAreaDTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// フロアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public TAreaDTO GetFloorCode(string kaisyaCd, string tenpoCd, string areaCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- フロアコード(AC9L30312) ");
            sb.AppendLine("    SELECT L301M.CD_TAREA,                       ");
            sb.AppendLine("           L301M.CD_TFLOOR                       ");
            sb.AppendLine("      FROM TVWL301M L301M                        ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L301M.CD_HANBAITEN = :CD_HANBAITEN       ");
            sb.AppendLine("    AND L301M.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L301M.CD_TENPO  = :CD_TENPO              ");
            sb.AppendLine("    AND L301M.CD_TAREA  = :CD_TAREA              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_TAREA", areaCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    TAreaDTO data = new TAreaDTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// 来店情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public VisitorRaitenInfoDTO GetRaitenInfo(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--来店目的名コードを取得(AC9L30312) ");
            sb.AppendLine(" SELECT                              ");
            sb.AppendLine("    L225T.CD_UKEST                   ");
            sb.AppendLine("  , L225T.KB_UMATIGAISYUTU           ");
            sb.AppendLine("  , L225T.CD_UMOKUTEKI               ");
            sb.AppendLine("  , L101T.CD_NYUSYUKKO               ");
            sb.AppendLine(" FROM                                ");
            sb.AppendLine("   TVWL225T L225T                    ");
            sb.AppendLine(" LEFT JOIN TVWL101T L101T            ");
            sb.AppendLine("   ON L225T.CD_HANBAITEN  = L101T.CD_HANBAITEN ");
            sb.AppendLine("  AND L225T.CD_YOYAKU  = L101T.CD_YOYAKU ");
            sb.AppendLine(" WHERE                               ");
            sb.AppendLine("       L225T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND L225T.CD_RTT    = :CD_RTT     ");
            sb.AppendLine("   AND L225T.CD_KAISYA = :CD_KAISYA  ");
            sb.AppendLine("   AND L225T.CD_TENPO  = :CD_TENPO   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_RTT", rttCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    VisitorRaitenInfoDTO data = new VisitorRaitenInfoDTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// 来店者情報 削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int UpdateVisitorDel(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --来店者情報_削除(AC9L30312)              ");
            sb.AppendLine("  UPDATE                                    ");
            sb.AppendLine("  (SELECT L310T.CD_CSTMR L3CSTMR,           ");
            sb.AppendLine("          L225T.CD_CSTMR L2CSTMR            ");
            sb.AppendLine("     FROM TVWL310T L310T                    ");
            sb.AppendLine("LEFT JOIN TVWL225T L225T                    ");
            sb.AppendLine("       ON L310T.CD_HANBAITEN = L225T.CD_HANBAITEN ");
            sb.AppendLine("      AND L310T.CD_RTT    = L225T.CD_RTT    ");
            sb.AppendLine("      AND L310T.CD_KAISYA = L225T.CD_KAISYA ");
            sb.AppendLine("      AND L310T.CD_TENPO  = L225T.CD_TENPO  ");
            sb.AppendLine("    WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("      AND L310T.CD_CSTMR  = :CD_CSTMR       ");
            sb.AppendLine("      AND L310T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("      AND L310T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("      AND L310T.KB_DELETE = :KB_DELETE      ");
            sb.AppendLine("      AND L310T.KB_RCHIP  = :KB_RCHIP       ");
            sb.AppendLine("      AND L310T.CD_RTT    = :CD_RTT)        ");
            sb.AppendLine("   SET L3CSTMR = L2CSTMR                    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public List<VisitorCustomerInfoDTO> GetCustomerData(decimal rttCd)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --顧客情報取得(AC9L30312)        ");
            sb.AppendLine(" SELECT CD_RTT                    ");
            sb.AppendLine("       ,CD_CSTMR                  ");
            sb.AppendLine("       ,KB_ZOKUGARA               ");
            sb.AppendLine("       ,DT_SAKUSEI                ");
            sb.AppendLine("   FROM TVWL227T                  ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND CD_RTT = :CD_RTT          ");
            sb.AppendLine("  ORDER BY KB_ZOKUGARA ,DT_SAKUSEI");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_RTT", rttCd);

                List<VisitorCustomerInfoDTO> data = new List<VisitorCustomerInfoDTO>();
                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    CommonUtil.SetDTOListValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// 来店者情報更新 最少の続柄の顧客IDで更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int UpdateNearCustomer(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者情報_最少顧客ID更新(AC9L30312) ");
            sb.AppendLine(" UPDATE TVWL310T                        ");
            sb.AppendLine("    SET CD_CSTMR  = :CD_CSTMR           ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN    ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA          ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO           ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT             ");
            sb.AppendLine("    AND KB_RCHIP  = :KB_RCHIP           ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 来店者情報 メインチップ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int UpdateMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --来店者情報_メインチップ更新(AC9L30312)   ");
            sb.AppendLine("  UPDATE                                     ");
            sb.AppendLine("  ( SELECT L310T.CD_CSTMR L3CSTMR,           ");
            sb.AppendLine("           L225T.CD_CSTMR L2CSTMR            ");
            sb.AppendLine("      FROM TVWL310T L310T                    ");
            sb.AppendLine(" LEFT JOIN TVWL225T L225T                    ");
            sb.AppendLine("        ON L310T.CD_HANBAITEN = L225T.CD_HANBAITEN ");
            sb.AppendLine("       AND L310T.CD_RTT    = L225T.CD_RTT    ");
            sb.AppendLine("       AND L310T.CD_KAISYA = L225T.CD_KAISYA ");
            sb.AppendLine("       AND L310T.CD_TENPO  = L225T.CD_TENPO  ");
            sb.AppendLine("     WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("       AND L310T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("       AND L310T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("       AND L310T.KB_RCHIP  = :KB_RCHIP       ");
            sb.AppendLine("       AND L310T.CD_RTT    = :CD_RTT)        ");
            sb.AppendLine("   SET L3CSTMR = L2CSTMR                     ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 来店者作成　顧客件数取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrd"></param>
        /// <returns></returns>
        public int CountCustomer(string kaisyaCd, string tenpoCd, decimal cstmrd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --来店者/同伴者ステータステーブル　顧客件数取得(AC9L30312) ");
            sb.AppendLine(" SELECT                                                   ");
            sb.AppendLine("   COUNT(1)                                               ");
            sb.AppendLine(" FROM                                                     ");
            sb.AppendLine("   TVWL301T                                               ");
            sb.AppendLine(" WHERE                                                    ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN                       ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                             ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO                              ");
            sb.AppendLine("   AND CD_CSTMR  = :CD_CSTMR                              ");
            sb.AppendLine("   AND DD_RAITEN = :DD_RAITEN                             ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_CSTMR", cstmrd);
                cmd.Add(":DD_RAITEN", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    int cnt = 0;
                    if ((dt != null) && (dt.Rows.Count > 0))
                    {
                        int.TryParse(dt.Rows[0][0].ToString(), out cnt);
                    }

                    return cnt;
                }
            }
        }

        /// <summary>
        /// 初期ステータス登録　駐車エリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int IsPAreaCd(string kaisyaCd, decimal vehicleId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --車両ステータステーブル　駐車エリアコード取得 ");
            sb.AppendLine(" SELECT                                      ");
            sb.AppendLine("   CD_PAREA                                  ");
            sb.AppendLine(" FROM                                        ");
            sb.AppendLine("   TVWL306T                                  ");
            sb.AppendLine(" WHERE                                       ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN          ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);

                // 取得結果に応じて、返り値を返す
                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    // レコードが存在しない場合
                    if (dt.Rows.Count == 0)
                        return L3Constant.API_CONST.KB_ISPAREA.NO_RECORD;

                    // レコードが存在し、レコード内の駐車エリアコードがNullの場合
                    if (dt.Rows[0][0] == DBNull.Value)
                        return L3Constant.API_CONST.KB_ISPAREA.RECORD_ONLY;

                    // レコードが存在し、レコード内の駐車エリアコードがNullでない場合
                    return L3Constant.API_CONST.KB_ISPAREA.RECORD;
                }
            }
        }

        /// <summary>
        /// 初期ステータス登録　来店通知ID取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public decimal IsRttCd(string kaisyaCd, decimal vehicleId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --車両ステータステーブル　来店通知ID取得 ");
            sb.AppendLine(" SELECT                                      ");
            sb.AppendLine("   CD_RTT                                    ");
            sb.AppendLine(" FROM                                        ");
            sb.AppendLine("   TVWL306T                                  ");
            sb.AppendLine(" WHERE                                       ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN          ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);

                // 取得結果に応じて、返り値を返す
                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    // レコードが存在しない場合
                    if (dt.Rows.Count == 0)
                        return L3Constant.API_CONST.KB_ISPAREA.NO_RECORD;

                    // レコードが存在し、レコード内の来店通知IDがNullの場合
                    if (dt.Rows[0][0] == DBNull.Value)
                        return L3Constant.API_CONST.KB_ISPAREA.RECORD_ONLY;

                    // レコードが存在し、レコード内の来店通知IDがNullでない場合
                    return decimal.Parse(dt.Rows[0][0].ToString());
                }
            }
        }

        /// <summary>
        /// 初期ステータス登録　車両ステータステーブル登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <param name="carWashDTO"></param>
        /// <returns></returns>
        public int CreateVehicle(string kaisyaCd, string tenpoCd, decimal rttCd, 
            decimal vehicleId, string pAreaCd, VehicleWashReservationDTO carWashDTO)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス追加(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL306T                              ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     CD_HANBAITEN,                                 ");
            sb.AppendLine("     CD_KAISYA,                                    ");
            sb.AppendLine("     CD_VCL,                                       ");
            sb.AppendLine("     CD_TENPO,                                     ");
            sb.AppendLine("     CD_RTT,                                       ");
            sb.AppendLine("     CD_PAREA,                                     ");
            sb.AppendLine("     KB_KAISOST,                                   ");
            sb.AppendLine("     DT_DELIVERY,                                  ");
            sb.AppendLine("     DT_KSIJI,                                     ");
            sb.AppendLine("     CD_ORGPAREA,                                  ");
            sb.AppendLine("     CD_DSTPAREA,                                  ");
            sb.AppendLine("     CD_KASYAIN,                                   ");
            sb.AppendLine("     KB_SMBLINK,                                   ");
            sb.AppendLine("     NO_WORKACT,                                   ");
            sb.AppendLine("     DD_WASHPLAN,                                  ");
            sb.AppendLine("     NO_WASH,                                      ");
            sb.AppendLine("     KB_VEKEY,                                     ");
            sb.AppendLine("     DT_SAKUSEI,                                   ");
            sb.AppendLine("     DT_KOSIN,                                     ");
            sb.AppendLine("     CD_SKSISYA,                                   ");
            sb.AppendLine("     CD_KSNSYA,                                    ");
            sb.AppendLine("     CD_SKSIKINO,                                  ");
            sb.AppendLine("     CD_KSNKINO                                    ");
            sb.AppendLine("   )                                               ");
            sb.AppendLine(" VALUES                                            ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     :CD_HANBAITEN,                                ");
            sb.AppendLine("     :CD_KAISYA,                                   ");
            sb.AppendLine("     :CD_VCL,                                      ");
            sb.AppendLine("     :CD_TENPO,                                    ");
            sb.AppendLine("     :CD_RTT,                                      ");
            sb.AppendLine("     :CD_PAREA,                                    ");
            sb.AppendLine("     :KB_KAISOST,                                  ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     :KB_SMBLINK,                                  ");
            sb.AppendLine("     :NO_WORKACT,                                  ");
            sb.AppendLine("     :DD_WASHPLAN,                                 ");
            sb.AppendLine("     :NO_WASH,                                     ");
            sb.AppendLine("     :KB_VEKEY,                                    ");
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
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_PAREA", pAreaCd ?? DBNull.Value.ToString());
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
                cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan ?? DBNull.Value.ToString());
                cmd.Add(":NO_WASH", carWashDTO.noWash.ToString() ?? DBNull.Value.ToString());
                cmd.Add(":KB_VEKEY", L3Constant.DB.KB_VEKEY.NONE);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 初期ステータス登録　車両ステータステーブルを初期値で更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <param name="carWashDTO"></param>
        /// <returns></returns>
        public int UpdateVehicleData(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string pAreaCd, VehicleWashReservationDTO carWashDTO)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(AC9L30312) ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   CD_TENPO    = :CD_TENPO,                         ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                           ");
            sb.AppendLine("   CD_PAREA    = :CD_PAREA,                         ");
            sb.AppendLine("   KB_KAISOST  = :KB_KAISOST,                       ");
            sb.AppendLine("   DT_DELIVERY = NULL,                              ");
            sb.AppendLine("   DT_KSIJI    = NULL,                              ");
            sb.AppendLine("   CD_KASYAIN  = NULL,                              ");
            sb.AppendLine("   CD_ORGPAREA = NULL,                              ");
            sb.AppendLine("   CD_DSTPAREA = NULL,                              ");
            sb.AppendLine("   KB_SMBLINK  = :KB_SMBLINK,                       ");
            sb.AppendLine("   NO_WORKACT  = :NO_WORKACT,                       ");
            sb.AppendLine("   DD_WASHPLAN = :DD_WASHPLAN,                      ");
            sb.AppendLine("   NO_WASH     = :NO_WASH,                          ");
            sb.AppendLine("   KB_VEKEY    = :KB_VEKEY,                         ");
            sb.AppendLine("   DT_KOSIN    = SYSTIMESTAMP,                      ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                          ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                        ");
            sb.AppendLine(" WHERE                                              ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN                 ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                       ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                          ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_PAREA", pAreaCd ?? DBNull.Value.ToString());
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
                if (carWashDTO.ddWashplan != null)
                {
                    cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan);
                    cmd.Add(":NO_WASH", carWashDTO.noWash.ToString());
                }
                else
                {
                    cmd.Add(":DD_WASHPLAN", DBNull.Value.ToString());
                    cmd.Add(":NO_WASH", DBNull.Value.ToString());
                }
                cmd.Add(":KB_VEKEY", L3Constant.DB.KB_VEKEY.NONE);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 初期ステータス登録　車両ステータステーブルを初期値で部分更新
        /// （ロケーション・カギ情報引継ぎ）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <param name="carWashDTO"></param>
        /// <returns></returns>
        public int UpdateVehicleDataPart(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string pAreaCd, VehicleWashReservationDTO carWashDTO)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(AC9L30312) ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   CD_TENPO    = :CD_TENPO,                         ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                           ");
            //sb.AppendLine("   CD_PAREA    = :CD_PAREA,                         ");
            sb.AppendLine("   KB_KAISOST  = :KB_KAISOST,                       ");
            sb.AppendLine("   DT_DELIVERY = NULL,                              ");
            sb.AppendLine("   DT_KSIJI    = NULL,                              ");
            sb.AppendLine("   CD_KASYAIN  = NULL,                              ");
            sb.AppendLine("   CD_ORGPAREA = NULL,                              ");
            sb.AppendLine("   CD_DSTPAREA = NULL,                              ");
            sb.AppendLine("   KB_SMBLINK  = :KB_SMBLINK,                       ");
            sb.AppendLine("   NO_WORKACT  = :NO_WORKACT,                       ");
            sb.AppendLine("   DD_WASHPLAN = :DD_WASHPLAN,                      ");
            sb.AppendLine("   NO_WASH     = :NO_WASH,                          ");
            //sb.AppendLine("   KB_VEKEY    = :KB_VEKEY,                         ");
            sb.AppendLine("   DT_KOSIN    = SYSTIMESTAMP,                      ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                          ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                        ");
            sb.AppendLine(" WHERE                                              ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN                 ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                       ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                          ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_RTT", rttCd);
                //cmd.Add(":CD_PAREA", pAreaCd ?? DBNull.Value.ToString());
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
                if (carWashDTO.ddWashplan != null)
                {
                    cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan);
                    cmd.Add(":NO_WASH", carWashDTO.noWash.ToString());
                }
                else
                {
                    cmd.Add(":DD_WASHPLAN", DBNull.Value.ToString());
                    cmd.Add(":NO_WASH", DBNull.Value.ToString());
                }
                //cmd.Add(":KB_VEKEY", L3Constant.DB.KB_VEKEY.NONE);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }
        
        /// <summary>
        /// 車両作業実績の作業実績Noの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int CountMaxVehicleWorkJisseki(string kaisyaCd, decimal vehicleId)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 初期ステータス登録(作業実績Noの最大値を取得)(AC9L30312) ");
            sb.AppendLine(" SELECT                                                  ");
            sb.AppendLine("   NVL(MAX(NO_WORKACT), 0)                               ");
            sb.AppendLine(" FROM                                                    ");
            sb.AppendLine("   TVWL313T                                              ");
            sb.AppendLine(" WHERE                                                   ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN                      ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                            ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                               ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vehicleId);

            var dt = new DataTable();
            Fill(dt, cmd);

            if (dt.Rows.Count > 0)
            {
                return int.Parse(dt.Rows[0][0].ToString());
            }

            return 0;
        }

        /// <summary>
        /// 車両作業実績のレコード追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int InsertVehicleWorkJisseki(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, string workStatusCd, VehicleWashReservationDTO carWashDTO)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 初期ステータス登録(車両作業実績のレコード追加)(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL313T(                                     ");
            sb.AppendLine("   CD_HANBAITEN,                                           ");
            sb.AppendLine("   CD_KAISYA,                                              ");
            sb.AppendLine("   CD_VCL,                                                 ");
            sb.AppendLine("   NO_WORKACT,                                             ");
            sb.AppendLine("   CD_TENPO,                                               ");
            sb.AppendLine("   CD_YOYAKU,                                              ");
            sb.AppendLine("   CD_RTT,                                                 ");
            sb.AppendLine("   CD_STTSWORK,                                            ");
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
            sb.AppendLine("   :CD_HANBAITEN,                                          ");
            sb.AppendLine("   :CD_KAISYA,                                             ");
            sb.AppendLine("   :CD_VCL,                                                ");
            sb.AppendLine("   :NO_WORKACT,                                            ");
            sb.AppendLine("   :CD_TENPO,                                              ");
            sb.AppendLine("   :CD_YOYAKU,                                             ");
            sb.AppendLine("   :CD_RTT,                                                ");
            sb.AppendLine("   :CD_STTSWORK,                                           ");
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

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vehicleId);
            cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_YOYAKU", carWashDTO.cdYoyaku ?? DBNull.Value.ToString());
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":CD_STTSWORK", workStatusCd);
            if (carWashDTO.ddWashplan != null)
            {
                cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan);
                cmd.Add(":NO_WASH", carWashDTO.noWash.ToString());
            }
            else
            {
                cmd.Add(":DD_WASHPLAN", DBNull.Value.ToString());
                cmd.Add(":NO_WASH", DBNull.Value.ToString());
            }
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            return ExecuteNonQuery(cmd);
        }
                                        
        /// <summary>
        /// 洗車予約情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        public decimal? GetRaitenYoyakuInfo(string kaisyaCd, decimal rttCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録(洗車予約情報を取得)(AC9L30312)");
            sb.AppendLine(" SELECT                  ");
            sb.AppendLine("   CD_YOYAKU   -- 予約ID ");
            sb.AppendLine(" FROM                    ");
            sb.AppendLine("   TVWL225T              ");
            sb.AppendLine(" WHERE                   ");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("  AND CD_RTT = :CD_RTT      ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_RTT", rttCd);
                var dt = new DataTable();
                Fill(dt, cmd);

                decimal? cdyoyaku = null;
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        cdyoyaku = decimal.Parse(dt.Rows[0][0].ToString());
                    }
                }
                return cdyoyaku;
            }
        }

        /// <summary>
        /// 予約IDから洗車予約を探す
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        public VehicleWashReservDTO GetWashPlanForYoyaku(string kaisyaCd, decimal cdVcl, decimal cdYoyaku)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 初期ステータス登録(洗車予約情報を取得)(AC9L30312)");
                sb.AppendLine(" SELECT                                  ");
                sb.AppendLine("   L315T.DD_WASHPLAN,  -- 洗車計画日     ");
                sb.AppendLine("   L315T.NO_WASH       -- 洗車No         ");
                sb.AppendLine(" FROM                                    ");
                sb.AppendLine("   TVWL315T L315T                        ");
                sb.AppendLine(" WHERE L315T.CD_HANBAITEN = :CD_HANBAITEN ");
                sb.AppendLine("   AND L315T.CD_KAISYA   = :CD_KAISYA    ");
                sb.AppendLine("   AND L315T.CD_VCL      = :CD_VCL  ");
                sb.AppendLine("   AND L315T.CD_YOYAKU   = :CD_YOYAKU    ");
                sb.AppendLine("   AND L315T.KB_DELETE   = :KB_DELETE    ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":CD_YOYAKU", cdYoyaku);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                var dt = new DataTable();
                Fill(dt, cmd);

                var dto = new VehicleWashReservDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 洗車リスト内の予約IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int SetReservID(string kaisyaCd, decimal vclCd, VehicleWashReservDTO dto)
        {
            var sb = new StringBuilder();
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL315T");
            sb.AppendLine("SET");
            sb.AppendLine("    CD_YOYAKU    = :CD_YOYAKU");
            sb.AppendLine("  , CD_RTT       = :CD_RTT");
            sb.AppendLine("  , DT_KOSIN     = :now");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID");
            sb.AppendLine("WHERE");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL");
            sb.AppendLine(" AND DD_WASHPLAN = :DD_WASHPLAN");
            sb.AppendLine(" AND NO_WASH     = :NO_WASH");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                if (dto.cdYoyaku == null || dto.cdYoyaku == 0)
                {
                    cmd.Add(":CD_YOYAKU", DBNull.Value);
                }
                else 
                {
                    cmd.Add(":CD_YOYAKU", dto.cdYoyaku);
                }
                cmd.Add(":CD_RTT", dto.rttId);
                cmd.Add(":DD_WASHPLAN", dto.ddWashplan);
                cmd.Add(":NO_WASH", dto.noWash);
                cmd.Add(":DD_WASHPLAN", dto.ddWashplan);

                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両ステータスの来店通知IDを取り換える
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int SetVehicleStatusRttId(string kaisyaCd, decimal vclCd, decimal befRttId, decimal aftrRttId)
        {
            var sb = new StringBuilder();
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL306T");
            sb.AppendLine("SET");
            sb.AppendLine("    CD_RTT       = :AFTER_CD_RTT");
            sb.AppendLine("  , DT_KOSIN     = :now");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID");
            sb.AppendLine("WHERE");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL");
            sb.AppendLine(" AND CD_RTT      = :BEFORE_CD_RTT");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);

                cmd.Add(":BEFORE_CD_RTT", befRttId);
                cmd.Add(":AFTER_CD_RTT", aftrRttId);

                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両実績の来店通知IDを取り換える
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int SetVehicleWorkActualRttId(string kaisyaCd, decimal vclCd,int workActNo, decimal befRttId, decimal aftrRttId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("   TVWL313T                       ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    CD_RTT       = :AFTER_CD_RTT  ");
            sb.AppendLine("  , CD_RTTOLD    = :BEFORE_CD_RTT ");
            sb.AppendLine("  , DT_KOSIN     = :now           ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL        ");
            sb.AppendLine(" AND NO_WORKACT  = :NO_WORKACT    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":NO_WORKACT", workActNo);
    
                cmd.Add(":BEFORE_CD_RTT", befRttId);
                cmd.Add(":AFTER_CD_RTT", aftrRttId);

                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 洗車リストの来店通知IDを取り換える
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int SetVehicleWashPlanRttId(string kaisyaCd, decimal vclCd, string washPlan, int noWash, decimal aftrRttId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("   TVWL315T                       ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    CD_RTT       = :AFTER_CD_RTT  ");
            sb.AppendLine("  , DT_KOSIN     = :now           ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL        ");
            sb.AppendLine(" AND DD_WASHPLAN = :DD_WASHPLAN   ");
            sb.AppendLine(" AND NO_WASH     = :NO_WASH       ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);

                cmd.Add(":AFTER_CD_RTT", aftrRttId);
                cmd.Add(":DD_WASHPLAN", washPlan);
                cmd.Add(":NO_WASH", noWash);

                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }


        /// <summary>
        /// 来店通知IDよりゲートカメラ毎のチップ作成先エリアの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知コード</param>
        /// <returns>チップ作成先エリアコード</returns>
        public string GetChipCreateTArea(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- ゲートカメラ毎のチップ作成先エリアの取得 ");
            sb.AppendLine("  SELECT L322M.CD_TAREA                      ");
            sb.AppendLine("  FROM TVWL225T L225T                        ");
            sb.AppendLine("  LEFT JOIN TVWL322M L322M ON                ");
            sb.AppendLine("        L225T.CD_HANBAITEN  = L322M.CD_HANBAITEN ");
            sb.AppendLine("    AND L225T.CD_KAISYA  = L322M.CD_KAISYA   ");
            sb.AppendLine("    AND L225T.CD_TENPO   = L322M.CD_TENPO    ");
            sb.AppendLine("    AND L225T.CD_GCAMERA = L322M.CD_GCAMERA  ");
            sb.AppendLine("  WHERE                                      ");
            sb.AppendLine("        L225T.CD_HANBAITEN = :CD_HANBAITEN   ");
            sb.AppendLine("    AND L225T.CD_KAISYA = :CD_KAISYA         ");
            sb.AppendLine("    AND L225T.CD_TENPO  = :CD_TENPO          ");
            sb.AppendLine("    AND L225T.CD_RTT    = :CD_RTT            ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO" , tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_RTT"   , rttCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    return dt.Rows[0][0].ToString();
                }
            }
        }


        #endregion
    }
}
