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
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT ");
            sb.AppendLine("    AND KB_RCHIP  = :KB_RCHIP ");
            sb.AppendLine("    AND KB_DELETE = :KB_DELETE ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("        DT_NTEICYA = NULL,                  ");
            sb.AppendLine("        DD_TAITEN  = NULL                   ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA              ");
            sb.AppendLine("    AND CD_TENPO = :CD_TENPO                ");
            sb.AppendLine("    AND CD_RTT   = :CD_RTT                  ");
            sb.AppendLine("    AND KB_RCHIP = :KB_RCHIP                ");
            sb.AppendLine("    AND KB_DELETE = :KB_DELETE              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("  WHERE L227T.CD_RTT = :CD_RTT                  ");
            sb.AppendLine("    AND L227T.CD_CSTMR                          ");
            sb.AppendLine(" NOT IN (SELECT L301T.CD_CSTMR                  ");
            sb.AppendLine("           FROM TVWL301T L301T                  ");
            sb.AppendLine("      LEFT JOIN TVWL227T L227T                  ");
            sb.AppendLine("             ON L301T.CD_CSTMR = L227T.CD_CSTMR ");
            sb.AppendLine("          WHERE L227T.CD_RTT = :CD_RTT )        ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("     (CD_KAISYA,      ");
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
            sb.AppendLine("     (:CD_KAISYA,     ");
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
            sb.AppendLine("        ON L225T.CD_KAISYA     = L103M.CD_KAISYA ");
            sb.AppendLine("       AND L225T.CD_TENPO      = L103M.CD_TENPO  ");
            sb.AppendLine("       AND L225T.MJ_UMOKUTEKI  = L103M.MJ_MOKUP  ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L225T.CD_RTT    = :CD_RTT                ");
            sb.AppendLine("    AND L225T.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L225T.CD_TENPO  = :CD_TENPO              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
        public string GetOutTAreaCode(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 外出エリアコード(AC9L30312) ");
            sb.AppendLine("    SELECT L301M.CD_TAREA                        ");
            sb.AppendLine("      FROM TVWL301M L301M                        ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L301M.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L301M.CD_TENPO  = :CD_TENPO              ");
            sb.AppendLine("    AND L301M.KB_TAREA  = :KB_TAREA              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":KB_TAREA", L3Constant.DB.KB_TAREA.TENPO_OUT);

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
        /// 来店目的コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public VisitorRaitenInfoDTO GetRaitenInfo(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--来店目的名コードを取得(AC9L30312) ");
            sb.AppendLine("SELECT                              ");
            sb.AppendLine("   L225T.CD_UKEST                   ");
            sb.AppendLine(" , L225T.KB_UMATIGAISYUTU           ");
            sb.AppendLine(" , L225T.CD_UMOKUTEKI               ");
            sb.AppendLine("FROM                                ");
            sb.AppendLine("  TVWL225T L225T                    ");
            sb.AppendLine("WHERE                               ");
            sb.AppendLine("      L225T.CD_RTT    = :CD_RTT     ");
            sb.AppendLine("  AND L225T.CD_KAISYA = :CD_KAISYA  ");
            sb.AppendLine("  AND L225T.CD_TENPO  = :CD_TENPO   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("       ON L310T.CD_RTT    = L225T.CD_RTT    ");
            sb.AppendLine("      AND L310T.CD_KAISYA = L225T.CD_KAISYA ");
            sb.AppendLine("      AND L310T.CD_TENPO  = L225T.CD_TENPO  ");
            sb.AppendLine("    WHERE L310T.CD_CSTMR  = :CD_CSTMR       ");
            sb.AppendLine("      AND L310T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("      AND L310T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("      AND L310T.KB_DELETE = :KB_DELETE      ");
            sb.AppendLine("      AND L310T.KB_RCHIP  = :KB_RCHIP       ");
            sb.AppendLine("      AND L310T.CD_RTT    = :CD_RTT)        ");
            sb.AppendLine("   SET L3CSTMR = L2CSTMR                    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("  WHERE CD_RTT = :CD_RTT          ");
            sb.AppendLine("  ORDER BY KB_ZOKUGARA ,DT_SAKUSEI");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA          ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO           ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT             ");
            sb.AppendLine("    AND KB_RCHIP  = :KB_RCHIP           ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("        ON L310T.CD_RTT    = L225T.CD_RTT    ");
            sb.AppendLine("       AND L310T.CD_KAISYA = L225T.CD_KAISYA ");
            sb.AppendLine("       AND L310T.CD_TENPO  = L225T.CD_TENPO  ");
            sb.AppendLine("     WHERE L310T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("       AND L310T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("       AND L310T.KB_RCHIP  = :KB_RCHIP       ");
            sb.AppendLine("       AND L310T.CD_RTT    = :CD_RTT)        ");
            sb.AppendLine("   SET L3CSTMR = L2CSTMR                     ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                             ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO                              ");
            sb.AppendLine("   AND CD_CSTMR  = :CD_CSTMR                              ");
            sb.AppendLine("   AND DD_RAITEN = :DD_RAITEN                             ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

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
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                   ");
            sb.AppendLine("   AND DT_DELIVERY IS NULL                   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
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
        /// 初期ステータス登録　車両ステータステーブル登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        public int CreateVehicle(string kaisyaCd, string tenpoCd, decimal rttCd, 
            decimal vehicleId, string pAreaCd, string workStatusCd, VehicleWashReservationDTO carWashDTO)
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
            sb.AppendLine("     DT_LASTWASH,                                  ");
            sb.AppendLine("     DT_SERVCEND,                                  ");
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
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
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
                cmd.Add(":CD_PAREA", pAreaCd);
                cmd.Add(":CD_STTSWORK", workStatusCd);
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
                cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan ?? DBNull.Value.ToString());
                cmd.Add(":NO_WASH", carWashDTO.noWash.ToString() ?? DBNull.Value.ToString());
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
        /// <returns></returns>
        public int UpdateVehicleData(string kaisyaCd, decimal rttCd, decimal vehicleId, string pAreaCd, string workStatusCd, VehicleWashReservationDTO carWashDTO)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(AC9L30312) ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                           ");
            sb.AppendLine("   CD_PAREA    = :CD_PAREA,                         ");
            sb.AppendLine("   KB_KAISOST  = :KB_KAISOST,                       ");
            sb.AppendLine("   CD_STTSWORK = :CD_STTSWORK,                      ");
            sb.AppendLine("   DT_DELIVERY = NULL,                              ");
            sb.AppendLine("   DT_KSIJI    = NULL,                              ");
            sb.AppendLine("   CD_KASYAIN  = NULL,                              ");
            sb.AppendLine("   CD_ORGPAREA = NULL,                              ");
            sb.AppendLine("   CD_DSTPAREA = NULL,                              ");
            sb.AppendLine("   KB_SMBLINK  = :KB_SMBLINK,                       ");
            sb.AppendLine("   NO_WORKACT  = :NO_WORKACT,                       ");
            sb.AppendLine("   DD_WASHPLAN = :DD_WASHPLAN,                      ");
            sb.AppendLine("   NO_WASH     = :NO_WASH,                          ");
            sb.AppendLine("   DT_LASTWASH = NULL,                              ");
            sb.AppendLine("   DT_SERVCEND = NULL,                              ");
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
                cmd.Add(":CD_PAREA", pAreaCd);
                cmd.Add(":CD_STTSWORK", workStatusCd.Equals("") == true ? L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT : workStatusCd);
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
                cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan ?? DBNull.Value.ToString());
                cmd.Add(":NO_WASH", carWashDTO.noWash.ToString() ?? DBNull.Value.ToString());
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 初期ステータス登録　車両ステータステーブルの来店通知IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int UpdateVehicleCdRtt(string kaisyaCd, decimal rttCd, decimal vehicleId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(来店通知IDのみ)(AC9L30312) ");
            sb.AppendLine(" UPDATE                                                            ");
            sb.AppendLine("   TVWL306T                                                        ");
            sb.AppendLine(" SET                                                               ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                                          ");
            sb.AppendLine("   DT_KOSIN    = SYSTIMESTAMP,                                     ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                                         ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                                       ");
            sb.AppendLine(" WHERE                                                             ");
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                                      ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                                         ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_RTT", rttCd);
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
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                            ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                               ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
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
        public int InsertVehicleWorkJisseki(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId, VehicleWashReservationDTO carWashDTO)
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
            cmd.Add(":NO_WORKACT", carWashDTO.noWorkact);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_YOYAKU", carWashDTO.cdYoyaku ?? DBNull.Value.ToString());
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":DD_WASHPLAN", carWashDTO.ddWashplan ?? DBNull.Value.ToString());
            cmd.Add(":NO_WASH", carWashDTO.noWash.ToString() ?? DBNull.Value.ToString());
            cmd.Add(":USER_ID", UserId);
            cmd.Add(":PROGRAM_ID", ProgramId);

            return ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// 車両の予約情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public VehicleWashReservationDTO GetCarWashReservation(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vehicleId)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 初期ステータス登録(車両の予約情報取得)(AC9L30312) ");
            sb.AppendLine("SELECT                                             ");
            sb.AppendLine("  L315T.CD_YOYAKU,                                 ");
            sb.AppendLine("  L315T.DD_WASHPLAN,                               ");
            sb.AppendLine("  L315T.NO_WASH                                    ");
            sb.AppendLine("FROM                                               ");
            sb.AppendLine("  TVWL315T L315T                                   ");
            sb.AppendLine("LEFT JOIN TVWL225T L225T                           ");
            sb.AppendLine("       ON L225T.CD_RTT    = :CD_RTT                ");
            sb.AppendLine("      AND L315T.CD_YOYAKU = L225T.CD_YOYAKU        ");
            sb.AppendLine("WHERE                                              ");
            sb.AppendLine("      L315T.CD_KAISYA = :CD_KAISYA                 ");
            sb.AppendLine("  AND L315T.CD_TENPO  = :CD_TENPO                  ");
            sb.AppendLine("  AND L315T.CD_VCL    = :CD_VCL                    ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":CD_VCL", vehicleId);

            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new VehicleWashReservationDTO();

            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 車両ステータスの作業実績Noの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="nextNoWorkAct">作業実績No</param>
        /// <returns></returns>
        public int UpdateNextVehicleWorkJisseki(string kaisyaCd, decimal vehicleId, int nextNoWorkAct)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録(車両ステータスの作業実績Noの更新)");
            sb.AppendLine(" UPDATE                                              ");
            sb.AppendLine("   TVWL306T                                          ");
            sb.AppendLine(" SET                                                 ");
            sb.AppendLine("   NO_WORKACT  = :NO_WORKACT                         ");
            sb.AppendLine(" WHERE                                               ");
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                        ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                           ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":NO_WORKACT", nextNoWorkAct);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 洗車リストの情報を車両ステータスに反映
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        public int UpdateVehicleStatusWashInfo(string kaisyaCd, decimal vehicleId, VehicleWashReservationDTO vehicleWashInfoDTO)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録(洗車リストの情報を車両ステータスに反映)");
            sb.AppendLine(" UPDATE                                                   ");
            sb.AppendLine("   TVWL306T                                               ");
            sb.AppendLine(" SET                                                      ");
            sb.AppendLine("   NO_WASH     = :NO_WASH,                                ");
            sb.AppendLine("   DD_WASHPLAN = :DD_WASHPLAN,                            ");
            sb.AppendLine("   NO_WORKACT  = :NO_WORKACT,                            ");
            sb.AppendLine("   DT_KOSIN    =  SYSTIMESTAMP,                           ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                                ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                              ");
            sb.AppendLine(" WHERE                                                    ");
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                             ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                                ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":NO_WASH", vehicleWashInfoDTO.noWash);
                cmd.Add(":DD_WASHPLAN", vehicleWashInfoDTO.ddWashplan ?? "");
                cmd.Add(":NO_WORKACT", vehicleWashInfoDTO.noWorkact);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }

        }

        /// <summary>
        /// 洗車リストの情報を車両作業実績に反映
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="yoyakuCd"></param>
        /// <returns></returns>
        public int UpdateVehicleWorkJissekiWashInfo(string kaisyaCd, decimal vehicleId, string yoyakuCd, int workActNo, VehicleWashReservationDTO vehicleWashInfoDTO)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録(洗車リストの情報を車両作業実績に反映)");
            sb.AppendLine(" UPDATE                                                 ");
            sb.AppendLine("   TVWL313T                                             ");
            sb.AppendLine(" SET                                                    ");
            sb.AppendLine("   CD_YOYAKU     =  :CD_YOYAKU,                         ");
            sb.AppendLine("   DT_KOSIN      = SYSTIMESTAMP,                        ");
            sb.AppendLine("   CD_KSNSYA     = :USER_ID,                            ");
            sb.AppendLine("   CD_KSNKINO    = :PROGRAM_ID                          ");
            sb.AppendLine(" WHERE                                                  ");
            sb.AppendLine("       CD_KAISYA  = :CD_KAISYA                          ");
            sb.AppendLine("   AND CD_VCL     = :CD_VCL                             ");
            sb.AppendLine("   AND NO_WORKACT = :NO_WORKACT                         ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vehicleId);
                cmd.Add(":CD_YOYAKU", vehicleWashInfoDTO.cdYoyaku ?? "");
                cmd.Add(":NO_WORKACT", vehicleWashInfoDTO.noWorkact);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }

        }

        public VehicleWashReservationDTO GetCurrentCarWashReservation(string kaisyaCd, decimal vehicleId)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 初期ステータス登録(車両の予約情報取得)(AC9L30312) ");
            sb.AppendLine(" SELECT                              ");
            sb.AppendLine("   L313T.NO_WORKACT,                 ");
            sb.AppendLine("   L313T.NO_WASH,                    ");
            sb.AppendLine("   L313T.DD_WASHPLAN,                ");
            sb.AppendLine("   L313T.CD_YOYAKU                   ");
            sb.AppendLine(" FROM                                ");
            sb.AppendLine("   TVWL313T L313T                    ");
            sb.AppendLine(" WHERE                               ");
            sb.AppendLine("       L313T.CD_KAISYA = :CD_KAISYA  ");
            sb.AppendLine("   AND L313T.CD_VCL    = :CD_VCL     ");
            sb.AppendLine(" ORDER BY                            ");
            sb.AppendLine("   L313T.NO_WORKACT DESC             ");
            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vehicleId);

            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new VehicleWashReservationDTO();

            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 洗車予約情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        public VehicleWashReserDTO GetVehileWashInfo(decimal rttCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録(洗車予約情報を取得)(AC9L30312)");
            sb.AppendLine(" SELECT                                           ");
            sb.AppendLine("   CD_YOYAKU   -- 予約ID                  ");
            sb.AppendLine(" FROM                                             ");
            sb.AppendLine("   TVWL225T                                  ");
            sb.AppendLine(" WHERE                                            ");
            sb.AppendLine("       CD_RTT = :CD_RTT                     ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_RTT", rttCd);
                var dt = new DataTable();
                Fill(dt, cmd);

                var dto = new VehicleWashReserDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 洗車予約情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        public VehicleWashReserDTO GetWashPlanInfo(decimal rttCd, decimal? cdYoyaku)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 初期ステータス登録(洗車予約情報を取得)(AC9L30312)");
                sb.AppendLine(" SELECT                                           ");
                sb.AppendLine("   L315T.DD_WASHPLAN,  -- 洗車計画日               ");
                sb.AppendLine("   L315T.NO_WASH       -- 洗車No                  ");
                sb.AppendLine(" FROM                                             ");
                sb.AppendLine("   TVWL315T L315T                                 ");
                sb.AppendLine(" WHERE                                            ");
                sb.AppendLine("      ( L315T.CD_RTT = :CD_RTT                     ");
                if (cdYoyaku != null && cdYoyaku != 0)
                {
                    sb.AppendLine("   OR  L315T.CD_YOYAKU = :CD_YOYAKU )          ");
                    cmd.Add(":CD_YOYAKU", cdYoyaku);
                }
                else 
                {
                    sb.AppendLine("   )          ");
                }
                sb.AppendLine("   AND L315T.KB_DELETE = '0'                     ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_RTT", rttCd);
                var dt = new DataTable();
                Fill(dt, cmd);

                var dto = new VehicleWashReserDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }


        /// <summary>
        /// 車両ステータス内の洗車情報を更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int SetVehicleStatusWashInfo(string kaisyaCd, decimal vclCd, VehicleWashReserDTO dto)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録(車両の予約情報取得)(AC9L30312)  ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   NO_WASH     = :NO_WASH,                          ");
            sb.AppendLine("   DD_WASHPLAN = :DD_WASHPLAN,                      ");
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
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":NO_WASH", dto.noWash);
                cmd.Add(":DD_WASHPLAN", dto.ddWashplan);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 洗車リスト内の予約IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int SetReservID(string kaisyaCd, decimal vclCd, VehicleWashReserDTO dto)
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
            sb.AppendLine("    CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine(" AND CD_VCL     = :CD_VCL");
            sb.AppendLine(" AND DD_WASHPLAN = :DD_WASHPLAN");
            sb.AppendLine(" AND NO_WASH     = :NO_WASH");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                if (dto.cdYoyaku == null || dto.cdYoyaku == 0)
                {
                    cmd.Add(":CD_YOYAKU", DBNull.Value);
                }
                else 
                {
                    cmd.Add(":CD_YOYAKU", dto.cdYoyaku);
                }
                cmd.Add(":CD_RTT", dto.rtid);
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
        /// 車両作業実績内の洗車情報を更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int SetVehicleWorkResultInfo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal vclCd, VehicleWashReserDTO dto, int workactno)
        {
            var sb = new StringBuilder();
            sb.AppendLine("UPDATE TVWL313T                                    ");
            sb.AppendLine("   SET TVWL313T.CD_YOYAKU = :CD_YOYAKU             ");
            sb.AppendLine("   , DD_WASHPLAN = :DD_WASHPLAN");
            sb.AppendLine("  , NO_WASH     = :NO_WASH");
            sb.AppendLine("     , TVWL313T.DT_KOSIN     = :now                ");
            sb.AppendLine("     , TVWL313T.CD_KSNSYA    = :USER_ID            ");
            sb.AppendLine("     , TVWL313T.CD_KSNKINO   = :PROGRAM_ID         ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA                      ");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO                        ");
            sb.AppendLine("   AND CD_VCL = :CD_VCL                        ");
            sb.AppendLine("   AND NO_WORKACT = :NO_WORKACT                        ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                if (dto.cdYoyaku == null || dto.cdYoyaku == 0)
                {
                    cmd.Add(":CD_YOYAKU", DBNull.Value);
                }
                else
                {
                    cmd.Add(":CD_YOYAKU", dto.cdYoyaku);
                }
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":NO_WORKACT", workactno);
                cmd.Add(":DD_WASHPLAN", dto.ddWashplan);
                cmd.Add(":NO_WASH", dto.noWash);
                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);
                return ExecuteNonQuery(cmd);
            }

        }


        /// <summary>
        /// 洗車予約情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        public int GetWorkActNo(string cdKaisya, decimal cdVcl)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT                                           ");
                sb.AppendLine("   NO_WORKACT  -- 洗車計画日               ");
                sb.AppendLine(" FROM                                             ");
                sb.AppendLine("   TVWL306T                                 ");
                sb.AppendLine(" WHERE                                            ");
                sb.AppendLine("   CD_KAISYA = :CD_KAISYA                     ");
                sb.AppendLine("  and  CD_VCL = :CD_VCL                     ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_VCL", cdVcl);
                var dt = new DataTable();
                Fill(dt, cmd);

                //var dto = new VehicleWashReserDTO();
                //CommonUtil.SetDTOValueFromDataTable(dto, dt);

                int ret = 0;

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0] != DBNull.Value) 
                    {
                        ret = int.Parse(dt.Rows[0][0].ToString());
                    }
                }
                return ret;
            }
        }


        #endregion
    }
}
