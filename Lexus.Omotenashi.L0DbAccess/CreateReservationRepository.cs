using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class CreateReservationRepository : BaseRepository, ICreateReservationRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public CreateReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 来店予定リストの登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時間</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="nyusyukkoCd">入出庫区分</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>登録した数</returns>
        public int CreateReservation(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd, string extecareKb)
        {
            int count = 0;
            DateTime yoyakuDate = DateTime.Parse(yoyakuDt.Substring(0, 4) + "/" + yoyakuDt.Substring(4, 2) + "/" + yoyakuDt.Substring(6, 2));

            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql = "INSERT INTO TVWL101T "
                           + "     ( CD_HANBAITEN "
                           + "     , CD_YOYAKU "
                           + "     , CD_KAISYA "
                           + "     , CD_TENPO "
                           + "     , CD_OKYAKU "
                           + "     , DT_YOYAKU "
                           + "     , TM_YOTEI "
                           + "     , KN_OKYAKUSE "
                           + "     , KN_OKYAKUME "
                           + "     , KJ_OKYAKUM1 "
                           + "     , CD_NORIKUSI "
                           + "     , KJ_RIKUSIM "
                           + "     , KB_NOSYASYU "
                           + "     , CD_NOGYOTAI "
                           + "     , CD_NOGYOTAID "
                           + "     , NO_NOSEIRI "
                           + "     , MJ_SYAMEI "
                           + "     , KJ_COLOR "
                           + "     , CD_MOKUTEKI "
                           + "     , MJ_MOKUA "
                           + "     , MJ_MOKUP "
                           + "     , CD_NYUSYUKKO "
                           + "     , KJ_HANTENPO "
                           + "     , KJ_TANTO "
                           + "     , MJ_SIYOSYA "
                           + "     , CD_STATUS "
                           + "     , CD_VCL "
                           + "     , CD_CSTMR "
                           + "     , CD_TNTSC "
                           + "     , NO_TEL "
                           + "     , KB_EXTBIRTH "
                           + "     , KB_EXTECARE "
                           + "     , KB_EXTVIP "
                           + "     , KB_LYOYAKU "
                           + "     , DT_SAKUSEI "
                           + "     , DT_KOSIN "
                           + "     , CD_SKSISYA "
                           + "     , CD_KSNSYA "
                           + "     , CD_SKSIKINO "
                           + "     , CD_KSNKINO) "
                           + "SELECT "
                           + "       t101.CD_HANBAITEN "
                           + "     , TVWL101S.NEXTVAL "
                           + "     , t101.CD_KAISYA "
                           + "     , t101.CD_TENPO "
                           + "     , t010.CD_DCSTMR "
                           + "     , t101.DT_YOYAKU "
                           + "     , t101.TM_YOTEI "
                           + "     , t010.KN_OKYAKUSE "
                           + "     , t010.KN_OKYAKUME "
                           + "     , t010.KJ_OKYAKUM "
                           + "     , t011.CD_NORIKUSI "
                           + "     , t011.KJ_RIKUSIM "
                           + "     , t011.KB_NOSYASYU "
                           + "     , t011.CD_NOGYOTAI "
                           + "     , t011.CD_NOGYOTAID "
                           + "     , t011.NO_NOSEIRI "
                           + "     , t011.MJ_SYAMEI "
                           + "     , t011.MJ_COLOR "
                           + "     , t101.CD_MOKUTEKI "
                           + "     , m221.MJ_MOKUTEKI "
                           + "     , m221.MJ_MOKUTEKI "
                           + "     , t101.CD_NYUSYUKKO "
                           + "     , RTRIM(TRIM(m201.KJ_TENTANMS), '　') "
                           + "     , SUBSTR(v224.KJ_SYAINMEI,0 ,INSTR(TO_MULTI_BYTE(v224.KJ_SYAINMEI), '　')) "
                           + "     , SUBSTRB(t010.KJ_OKYAKUM, 1, 60) "
                           + "     , t101.CD_STATUS "
                           + "     , t101.CD_VCL "
                           + "     , t101.CD_CSTMR "
                           + "     , t010.CD_STAFF "
                           + "     , t010.NO_TEL "
                           + "     , (SELECT DECODE(COUNT(*), 0, 0, 1) "
                           + "          FROM TBAZ016M m016 "
                           + "          LEFT JOIN TBV0231M m231 "
                           + "            ON m231.CD_HANBAITEN = m016.CD_HANBAITEN "
                           + "           AND m231.CD_KAISYA = m016.CD_KAISYA "
                           + "           AND m231.MJ_BLOCKID = '02' "
                           + "           AND m231.MJ_KUBUNID = '0031' "
                           + "           AND m231.CD_KUBUN = m016.CD_ZOKUGARA "
                           + "         WHERE m016.CD_HANBAITEN = t101.CD_HANBAITEN "
                           + "           AND m016.CD_KAISYA = t101.CD_KAISYA "
                           + "           AND m016.CD_OKYAKU = t010.CD_DCSTMR "
                           + "           AND SUBSTR(m016.DD_SEINEN, -4) >= SUBSTR(t101.DT_STABIRTH, -4) "
                           + "           AND SUBSTR(m016.DD_SEINEN, -4) <= SUBSTR(t101.DT_ENDBIRTH, -4)) "
                           + "     , t101.KB_EXTECARE "
                           + "     , DECODE(t010.KJ_KYAYOBI1 || t010.KJ_KYAYOBI1, NULL, '0', '1') "
                           + "     , t101.KB_LYOYAKU "
                           + "     , t101.DT_SAKUSEI "
                           + "     , t101.DT_SAKUSEI "
                           + "     , t101.CD_SKSISYA "
                           + "     , t101.CD_SKSISYA "
                           + "     , t101.CD_SKSIKINO "
                           + "     , t101.CD_SKSIKINO "
                           + "  FROM "
                           + "(SELECT DISTINCT "
                           + "        :CD_HANBAITEN CD_HANBAITEN "
                           + "      , :CD_KAISYA CD_KAISYA "
                           + "      , :CD_TENPO CD_TENPO "
                           + "      , :DT_YOYAKU DT_YOYAKU "
                           + "      , :TM_YOTEI TM_YOTEI "
                           + "      , :CD_MOKUTEKI CD_MOKUTEKI "
                           + "      , :CD_NYUSYUKKO CD_NYUSYUKKO "
                           + "      , '01' CD_STATUS "
                           + "      , :CD_VCL CD_VCL "
                           + "      , :CD_CSTMR CD_CSTMR "
                           + "      , :KB_EXTECARE KB_EXTECARE "
                           + "      , '1' KB_LYOYAKU "
                           + "      , SYSDATE DT_SAKUSEI "
                           + "      , :DT_STABIRTH DT_STABIRTH "
                           + "      , :DT_ENDBIRTH DT_ENDBIRTH "
                           + "      , :CD_SKSISYA CD_SKSISYA "
                           + "      , :CD_SKSIKINO CD_SKSIKINO "
                           + "   FROM DUAL ) t101 "
                           + "LEFT JOIN TVWL010T t010 "
                           + "ON t010.CD_HANBAITEN = t101.CD_HANBAITEN "
                           + "AND t010.CD_CSTMR = t101.CD_CSTMR "
                           + "LEFT JOIN TVWL011T t011 "
                           + "ON t011.CD_HANBAITEN = t101.CD_HANBAITEN "
                           + "AND t011.CD_VCL = t101.CD_VCL "
                           + "AND t011.CD_CSTMR = t101.CD_CSTMR "
                           + "LEFT JOIN TBV0200M m200 "
                           + "ON m200.CD_HANBAITEN = t011.CD_HANKAISY "
                           + "LEFT JOIN TBV0201M m201 "
                           + "ON m201.CD_HANBAITEN = m200.CD_HANBAITEN "
                           + "AND m201.CD_KAISYA = m200.CD_KAISYA "
                           + "AND m201.CD_TENPO = t011.CD_HANTENPO "
                           + "LEFT JOIN TVWL221M m221 "
                           + "ON m221.CD_HANBAITEN = t101.CD_HANBAITEN "
                           + "AND m221.CD_KAISYA = t101.CD_KAISYA "
                           + "AND m221.CD_TENPO = t101.CD_TENPO "
                           + "AND m221.CD_MOKUTEKI = t101.CD_MOKUTEKI "
                           + "LEFT JOIN TVWL224V v224 "
                           + "ON v224.CD_HANBAITEN = t101.CD_HANBAITEN "
                           + "AND v224.CD_KAISYA = t101.CD_KAISYA "
                           + "AND v224.CD_SYAIN = t010.CD_STAFF ";

                command.CommandText = sql;

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":TM_YOTEI", yoteiTm);
                command.Add(":CD_MOKUTEKI", mokutekiCd);
                command.Add(":CD_NYUSYUKKO", nyusyukkoCd);
                command.Add(":CD_VCL", vclCd);
                command.Add(":CD_CSTMR", cstmrCd);
                command.Add(":KB_EXTECARE", extecareKb);
                command.Add(":DT_STABIRTH", yoyakuDate.AddDays(-7).ToString("yyyyMMdd"));
                command.Add(":DT_ENDBIRTH", yoyakuDate.AddDays(7).ToString("yyyyMMdd"));
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);

                // 実行
                count = this.ExecuteNonQuery(command);
            }
            return count;
        }

        /// <summary>
        /// 来店予定リストの確認
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時間</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="nyusyukkoCd">入出庫区分</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>一致したデータの数</returns>
        public int CheckReservation(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd)
        {
            int count = -1;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql = "SELECT COUNT(*) "
                           + "FROM TVWL101T "
                           + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                           + "AND CD_KAISYA = :CD_KAISYA "
                           + "AND CD_TENPO = :CD_TENPO "
                           + "AND DT_YOYAKU = :DT_YOYAKU "
                           + "AND TM_YOTEI = :TM_YOTEI "
                           + "AND CD_MOKUTEKI = :CD_MOKUTEKI "
                           + "AND CD_VCL = :CD_VCL "
                           + "AND CD_CSTMR = :CD_CSTMR ";
                if (nyusyukkoCd.Length != 0)
                {
                    sql += "AND CD_NYUSYUKKO = :CD_NYUSYUKKO ";
                }
                else
                {
                    sql += "AND CD_NYUSYUKKO IS NULL ";
                }

                command.CommandText = sql;

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":TM_YOTEI", yoteiTm);
                command.Add(":CD_MOKUTEKI", mokutekiCd);
                command.Add(":CD_VCL", vclCd);
                command.Add(":CD_CSTMR", cstmrCd);
                if (nyusyukkoCd.Length != 0)
                {
                    command.Add(":CD_NYUSYUKKO", nyusyukkoCd);
                }

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }

        /// <summary>
        /// 顧客基本の確認
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>一致したデータの数</returns>
        public int CheckClient(decimal cstmrCd)
        {
            int count = -1;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql = "SELECT COUNT(*) "
                           + "FROM TVWL010T "
                           + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                           + "  AND CD_CSTMR = :CD_CSTMR ";

                command.CommandText = sql;

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", cstmrCd);

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }
    }
}