using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 来店目的データアクセス
    /// </summary>
    public class PurposeRepository : BaseRepository, IPurposeRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public PurposeRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 来店目的マスタリストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<MokutekiDTO> GetMokutekiMasterList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT CD_MOKUTEKI, KB_MOKUTEKI, MJ_MOKUTEKI, NO_DISPODR, KB_MEMO "
              + "FROM TVWL221M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND CD_TENPO = :CD_TENPO "
              + "  AND MJ_SRSIYO = '1' "
              + "  AND MJ_SIYO = '1' "
              + "ORDER BY NO_DISPODR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<MokutekiDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 指定された来店目的コードの来店目的情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">検索する来店目的コード</param>
        /// <returns>来店目的コードが一致する来店目的情報</returns>
        public MokutekiDTO GetMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki)
        {
            string sql =
                "SELECT CD_MOKUTEKI, KB_MOKUTEKI, MJ_MOKUTEKI, KB_MEMO "
              + "FROM TVWL221M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND CD_TENPO = :CD_TENPO "
              + "  AND CD_MOKUTEKI = :CD_MOKUTEKI "
              + "  AND MJ_SIYO = '1' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));
            command.Add(":CD_MOKUTEKI", cdMokuteki.PadRight(2));

            var dt = new DataTable();
            this.Fill(dt, command);

            var dto = new MokutekiDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// その他目的入力補助マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<OtherMokutekiMasterDTO> GetOtherMokutekiMasterList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT MJ_TEXT, MJ_VALUE "
              + "FROM TVWL232M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND CD_TENPO = :CD_TENPO "
              + "  AND MJ_SIYOU = '1' "
              + "ORDER BY CD_SORT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<OtherMokutekiMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 来店予約から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public ReservationDTO GetPurposeFromReservation(decimal cdYoyaku)
        {
            string sql =
                "SELECT CD_YOYAKU, CD_KAISYA, CD_TENPO, CD_CSTMR, CD_VCL, "
              + " DT_YOYAKU, TM_YOTEI, CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP, "
              + " DD_HKYOTEI, TM_HKYOTEI, MJ_MEM "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new ReservationDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 来店予約から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>予約DTOリスト</returns>
        public List<ReservationDTO> GetPurposeFromReservationWhereCdRtt(decimal cdRtt)
        {
            string sql =
                "SELECT CD_YOYAKU, CD_KAISYA, CD_TENPO, CD_CSTMR, CD_VCL, "
              + " DT_YOYAKU, TM_YOTEI, CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP, "
              + " DD_HKYOTEI, TM_HKYOTEI, MJ_MEM "
              + ", CD_SMBYOYAKU  "
              + ", KB_TOROKMOT  "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_RTT = :CD_RTT "
              + "  AND (KB_DELETE = :KB_DELETE OR KB_DELETE IS NULL) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);
            command.Add(":KB_DELETE", "0");

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 来店予約から来店目的情報を取得します。(数件目的の場合)
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="DtYoyaku">来店予定年月日</param>
        /// <param name="TmYotei">来店予定時間</param>
        /// <returns></returns>
        public List<ReservationDTO> GetPurposeFromReservation(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei)
        {
            string sql =
                "SELECT CD_YOYAKU, CD_KAISYA, CD_TENPO, CD_CSTMR, CD_VCL, "
              + " DT_YOYAKU, TM_YOTEI, CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP, "
              + " DD_HKYOTEI, TM_HKYOTEI, MJ_MEM, CD_STATUS, CD_RTT"
              + " ,KB_TOROKMOT, CD_SMBYOYAKU "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
            + "AND CD_TENPO = :CD_TENPO "
            + "AND CD_CSTMR = :CD_CSTMR "
            + "AND CD_VCL = :CD_VCL "
            + "AND DT_YOYAKU = :DT_YOYAKU "
            + "AND TM_YOTEI = :TM_YOTEI "
            + "AND (KB_DELETE = :KB_DELETE OR KB_DELETE IS NULL) "
            + "AND CD_STATUS <> :CD_STATUS "
            + "ORDER BY TO_NUMBER(CD_MOKUTEKI),CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CdKaisya ?? string.Empty);
            command.Add(":CD_TENPO", CdTenpo ?? string.Empty);
            command.Add(":CD_CSTMR", CdCstmr);
            command.Add(":CD_VCL", CdVcl);
            command.Add(":DT_YOYAKU", DtYoyaku ?? string.Empty);
            command.Add(":TM_YOTEI", TmYotei ?? string.Empty);
            command.Add(":KB_DELETE", "0");
            command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.Delete);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var dto = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 来店通知から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        public TVWL225TDTO GetPurposeFromRaiten(decimal cdRtt)
        {
            string sql =
                "SELECT * "
              + "FROM TVWL225V "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL225TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// サービスの情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public ReservationDTO GetService(decimal cdYoyaku)
        {
            string sql =
                "SELECT KJ_MEKA, DD_HKYOTEI, TM_HKYOTEI, MJ_DAISYAME "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new ReservationDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 来店予定を新規作成します。
        /// </summary>
        /// <param name="dto"></param>
        public void InsertReservation(ReservationDTO dto, string KbTemp)
        {
            string sql =
                "INSERT INTO TVWL101T ( "
              + "    CD_HANBAITEN, "
              + "    CD_YOYAKU, "
              + "    CD_KAISYA, "
              + "    CD_TENPO, "
              + "    CD_OKYAKU, "
              + "    DT_YOYAKU, "
              + "    TM_YOTEI, "
              + "    KN_OKYAKUSE, "
              + "    KN_OKYAKUME, "
              + "    KJ_OKYAKUM1, "
              + "    CD_NORIKUSI, "
              + "    KJ_RIKUSIM, "
              + "    KB_NOSYASYU, "
              + "    CD_NOGYOTAI, "
              + "    CD_NOGYOTAID, "
              + "    NO_NOSEIRI, "
              + "    MJ_SYAMEI, "
              + "    KJ_COLOR, "
              + "    CD_MOKUTEKI, "
              + "    MJ_MOKUA, "
              + "    MJ_MOKUP, "
              + "    CD_NYUSYUKKO, "
              + "    KJ_HANTENPO, "
              + "    KJ_TANTO, "
              + "    MJ_MEM, "
              + "    MJ_SIYOSYA, "
              + "    CD_STATUS, "
              + "    CD_VCL, "
              + "    CD_CSTMR, "
              + "    CD_RTT, "
              + "    CD_TNTSC, "
              + "    NO_TEL, "
              + "    DD_HKYOTEI, "
              + "    TM_HKYOTEI, "
              + "    KB_EXTBIRTH, "
              + "    KB_EXTECARE, "
              + "    KB_EXTVIP, "
              + "    KB_LYOYAKU, "
              + "    KB_DELETE, "
              + "    DT_SAKUSEI, "
              + "    DT_KOSIN, "
              + "    CD_SKSISYA, "
              + "    CD_KSNSYA, "
              + "    CD_SKSIKINO, "
              + "    CD_KSNKINO, "
              + "    KB_TOROKMOT, "
              + "    KB_TEMP "
              + "  ) "
              + "  SELECT "
              + "    t101.CD_HANBAITEN, "
              + "    t101.CD_YOYAKU, "
              + "    t101.CD_KAISYA, "
              + "    t101.CD_TENPO, "
              + "    t010.CD_DCSTMR, "
              + "    t101.DT_YOYAKU, "
              + "    t101.TM_YOTEI, "
              + "    t010.KN_OKYAKUSE, "
              + "    t010.KN_OKYAKUME, "
              + "    t010.KJ_OKYAKUM, "
              + "    t011.CD_NORIKUSI, "
              + "    t011.KJ_RIKUSIM, "
              + "    t011.KB_NOSYASYU, "
              + "    t011.CD_NOGYOTAI, "
              + "    t011.CD_NOGYOTAID, "
              + "    t011.NO_NOSEIRI, "
              + "    t011.MJ_SYAMEI, "
              + "    t011.MJ_COLOR, "
              + "    t101.CD_MOKUTEKI, "
              + "    t101.MJ_MOKUP, "
              + "    t101.MJ_MOKUP, "
              + "    t101.CD_NYUSYUKKO, "
              + "    RTRIM(TRIM(m201.KJ_TENTANMS), '　'), "
              + "    SUBSTR(v224.KJ_SYAINMEI,0 ,INSTR(TO_MULTI_BYTE(v224.KJ_SYAINMEI), '　')-1), "
              + "    t101.MJ_MEM, "
              + "    SUBSTRB(u010.KJ_OKYAKUM, 1, 60), "
              + "    t101.CD_STATUS, "
              + "    t101.CD_VCL, "
              + "    t101.CD_CSTMR, "
              + "    t101.CD_RTT, "
              + "    t010.CD_STAFF, "
              + "    t010.NO_TEL, "
              + "    t101.DD_HKYOTEI, "
              + "    t101.TM_HKYOTEI, "
              + "    t101.KB_EXTBIRTH, "
              + "    t101.KB_EXTECARE, "
              + "    t101.KB_EXTVIP, "
              + "    t101.KB_LYOYAKU, "
              + "    t101.KB_DELETE, "
              + "    t101.DT_SAKUSEI, "
              + "    t101.DT_SAKUSEI, "
              + "    t101.CD_SKSISYA, "
              + "    t101.CD_SKSISYA, "
              + "    t101.CD_SKSIKINO, "
              + "    t101.CD_SKSIKINO, "
              + "    t101.KB_TOROKMOT, "
              + "    t101.KB_TEMP "
              + "  FROM  "
              + "( "
              + "    SELECT DISTINCT "
              + "    :CD_HANBAITEN CD_HANBAITEN, "
              + "    :CD_YOYAKU CD_YOYAKU, "
              + "    :CD_KAISYA CD_KAISYA, "
              + "    :CD_TENPO CD_TENPO, "
              + "    :DT_YOYAKU DT_YOYAKU, "
              + "    :TM_YOTEI TM_YOTEI, "
              + "    :CD_MOKUTEKI CD_MOKUTEKI, "
              + "    :MJ_MOKUP MJ_MOKUP, "
              + "    :CD_NYUSYUKKO CD_NYUSYUKKO, "
              + "    :MJ_MEM MJ_MEM, "
              + "    :CD_STATUS CD_STATUS, "
              + "    :CD_VCL CD_VCL, "
              + "    :CD_CSTMR CD_CSTMR, "
              + "    :CD_RTT CD_RTT, "
              + "    :CD_USER_CSTMR CD_USER_CSTMR, "
              + "    :DD_HKYOTEI DD_HKYOTEI, "
              + "    :TM_HKYOTEI TM_HKYOTEI, "
              + "    :KB_EXTBIRTH KB_EXTBIRTH, "
              + "    :KB_EXTECARE KB_EXTECARE, "
              + "    :KB_EXTVIP KB_EXTVIP, "
              + "    :KB_LYOYAKU KB_LYOYAKU, "
              + "    '0' KB_DELETE, "
              + "    SYSDATE DT_SAKUSEI, "
              + "    :CD_SKSISYA CD_SKSISYA, "
              + "    :CD_SKSIKINO CD_SKSIKINO, "
              + "    :KB_TOROKMOT KB_TOROKMOT, "
              + "    :KB_TEMP KB_TEMP "
              + "    FROM DUAL ) t101 "
              + "    LEFT JOIN TVWL010T t010 "
              + "        ON t010.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "        AND t010.CD_CSTMR = t101.CD_CSTMR "
              + "    LEFT JOIN TVWL010T u010 "
              + "        ON u010.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "        AND u010.CD_CSTMR = t101.CD_USER_CSTMR "
              + "    LEFT JOIN TVWL011T t011 "
              + "        ON t011.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "        AND t011.CD_VCL = t101.CD_VCL "
              + "        AND t011.CD_CSTMR = t101.CD_CSTMR "
              + "    LEFT JOIN TBV0201M m201 "
              + "        ON m201.CD_HANBAITEN = t011.CD_HANBAITEN "
              + "        AND m201.CD_KAISYA = t011.CD_KAISYA "
              + "        AND m201.CD_TENPO = t011.CD_HANTENPO "
              + "    LEFT JOIN  "
               + " (  SELECT "
              + "    T.CD_HANBAITEN "
              + "    , T.CD_KAISYA "
              + "    , T.CD_TENPO "
              + "    , T.CD_SYAIN "
              + "    , T.KJ_SYAINMEI "
              + "    , CASE M003.MJ_SETVALUE "
              + "        WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '') "
              + "        WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','') "
              + "        ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '') "
              + "      END SYAINSEIYAKU "
              + "    FROM "
              + "    ( "
              + "        SELECT "
              + "        S244.CD_HANBAITEN "
              + "        , S244.CD_KAISYA "
              + "        , S244.CD_SYOZOTEN AS CD_TENPO "
              + "        , S244.CD_SYAIN "
              + "        , S244.KJ_SYAINMEI "
              + "        FROM "
              + "        TBV0214M S244 "
              + "        WHERE "
              + "           S244.CD_HANBAITEN = :CD_HANBAITEN "
              + "        UNION "
              + "        SELECT "
              + "        M222.CD_HANBAITEN "
              + "        , M222.CD_KAISYA "
              + "        , M222.CD_TENPO "
              + "        , M222.CD_SYAIN "
              + "        , M222.KJ_SYAINMEI "
              + "        FROM "
              + "        TVWL222M M222 "
              + "        WHERE M222.CD_HANBAITEN = :CD_HANBAITEN "
              + "          AND NOT EXISTS "
              + "        ( "
              + "            SELECT * "
              + "            FROM "
              + "            TBV0214M S244 "
              + "            WHERE "
              + "            S244.CD_HANBAITEN = M222.CD_HANBAITEN "
              + "            AND S244.CD_KAISYA = M222.CD_KAISYA "
              + "            AND S244.CD_SYAIN = M222.CD_SYAIN "
              + "            AND S244.CD_SYOZOTEN = M222.CD_TENPO  "
              + "        ) "
              + "    ) T "
              + "    LEFT JOIN "
              + "    TVWL223M M223 "
              + "    ON "
              + "    T.CD_HANBAITEN = M223.CD_HANBAITEN "
              + "    AND T.CD_KAISYA = M223.CD_KAISYA "
              + "    AND T.CD_TENPO = M223.CD_TENPO "
              + "    AND T.CD_SYAIN = M223.CD_SYAIN "
              + "    LEFT JOIN "
              + "    TVWL231M M231 "
              + "    ON "
              + "    M223.CD_HANBAITEN = M231.CD_HANBAITEN "
              + "    AND M223.CD_KAISYA = M231.CD_KAISYA "
              + "    AND M223.CD_TENPO  = M231.CD_TENPO "
              + "    AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU "
              + "    LEFT JOIN "
              + "    TVWL003M M003 "
              + "    ON "
              + "    M231.CD_HANBAITEN = M003.CD_HANBAITEN "
              + "    AND M231.CD_KAISYA = M003.CD_KAISYA "
              + "    AND M231.CD_TENPO  = M003.CD_TENPO "
              + "    AND M003.CD_SETTING='0049' "
              + " )v224 "
              + "        ON v224.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "        AND v224.CD_KAISYA = t101.CD_KAISYA "
              + "        AND v224.CD_TENPO = t101.CD_TENPO "
              + "        AND v224.CD_HANBAITEN = t010.CD_HANBAITEN "
              + "        AND v224.CD_SYAIN = t010.CD_STAFF ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", dto.CdYoyaku);
            command.Add(":CD_KAISYA", dto.CdKaisya ?? string.Empty);
            command.Add(":CD_TENPO", dto.CdTenpo ?? string.Empty);
            command.Add(":DT_YOYAKU", dto.DtYoyaku ?? string.Empty);
            command.Add(":TM_YOTEI", dto.TmYotei ?? string.Empty);
            command.Add(":CD_MOKUTEKI", dto.CdMokuteki ?? string.Empty);
            command.Add(":MJ_MOKUP", dto.MjMokup ?? string.Empty);
            command.Add(":CD_NYUSYUKKO", DBNull.Value);
            command.Add(":MJ_MEM", dto.MjMem ?? string.Empty);
            command.Add(":CD_STATUS", dto.CdStatus);
            command.Add(":KB_LYOYAKU", dto.KbLyoyaku);
            command.Add(":CD_VCL", dto.CdVcl ?? string.Empty);
            command.Add(":CD_CSTMR", dto.CdCstmr ?? string.Empty);
            command.Add(":CD_RTT", dto.CdRtt ?? string.Empty);
            command.Add(":CD_USER_CSTMR", 0); // TODO: 要確認
            command.Add(":DD_HKYOTEI", dto.DdHkyotei ?? string.Empty);
            command.Add(":TM_HKYOTEI", dto.TmHkyotei ?? string.Empty);
            command.Add(":KB_EXTBIRTH", dto.KbExtbirth ?? string.Empty);
            command.Add(":KB_EXTECARE", dto.KbExtecare ?? string.Empty);
            command.Add(":KB_EXTVIP", dto.KbExtvip ?? string.Empty);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":KB_TOROKMOT", L1Constant.TVWL101TConst.KB_TOROKMOT.Omotenashi);
            command.Add(":KB_TEMP", KbTemp);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定の来店目的情報を更新します（予約）。
        /// </summary>
        /// <param name="dto"></param>
        public void UpdateReservationPurpose(ReservationDTO dto)
        {
            string sql =
                "UPDATE TVWL101T SET "
              + " DT_YOYAKU = :DT_YOYAKU, "
              + " TM_YOTEI = :TM_YOTEI, "
              + " CD_MOKUTEKI = :CD_MOKUTEKI, "
              + " MJ_MOKUA = :MJ_MOKUA, "
              + " MJ_MOKUP = :MJ_MOKUP, "
              + " DD_HKYOTEI = :DD_HKYOTEI, "
              + " TM_HKYOTEI = :TM_HKYOTEI, "
              + " MJ_MEM = :MJ_MEM, "
              + " KB_EXTBIRTH = :KB_EXTBIRTH, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", dto.DtYoyaku ?? string.Empty);
            command.Add(":TM_YOTEI", dto.TmYotei ?? string.Empty);
            command.Add(":CD_MOKUTEKI", dto.CdMokuteki ?? string.Empty);
            command.Add(":MJ_MOKUA", dto.MjMokua ?? string.Empty);
            command.Add(":MJ_MOKUP", dto.MjMokup ?? string.Empty);
            command.Add(":DD_HKYOTEI", dto.DdHkyotei ?? string.Empty);
            command.Add(":TM_HKYOTEI", dto.TmHkyotei ?? string.Empty);
            command.Add(":MJ_MEM", dto.MjMem ?? string.Empty);
            command.Add(":KB_EXTBIRTH", dto.KbExtbirth ?? string.Empty);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", dto.CdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定の来店目的情報を更新します（受付完了後）。
        /// </summary>
        /// <param name="dto"></param>
        public void UpdateReservationPurposeAfterComstore(ReservationDTO dto)
        {
            string sql =
                "UPDATE TVWL101T SET "
              + " CD_MOKUTEKI = :CD_MOKUTEKI, "
              + " MJ_MOKUA = :MJ_MOKUA, "
              + " MJ_MOKUP = :MJ_MOKUP, "
              + " DD_HKYOTEI = :DD_HKYOTEI, "
              + " TM_HKYOTEI = :TM_HKYOTEI, "
              + " MJ_MEM = :MJ_MEM, "
              + " KB_EXTBIRTH = :KB_EXTBIRTH, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_MOKUTEKI", dto.CdMokuteki ?? string.Empty);
            command.Add(":MJ_MOKUA", dto.MjMokua ?? string.Empty);
            command.Add(":MJ_MOKUP", dto.MjMokup ?? string.Empty);
            command.Add(":DD_HKYOTEI", dto.DdHkyotei ?? string.Empty);
            command.Add(":TM_HKYOTEI", dto.TmHkyotei ?? string.Empty);
            command.Add(":MJ_MEM", dto.MjMem ?? string.Empty);
            command.Add(":KB_EXTBIRTH", dto.KbExtbirth ?? string.Empty);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", dto.CdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定リストを論理削除します。
        /// </summary>
        /// <param name="dto">予約予定リストDTO</param>
        public void DeleteReservation(ReservationDTO dto)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("UPDATE TVWL101T SET ");
                sql.Append(" KB_DELETE = :KB_DELETE, ");
                sql.Append(" DT_KOSIN = SYSDATE, ");
                sql.Append(" CD_KSNSYA = :CD_KSNSYA, ");
                sql.Append(" CD_KSNKINO = :CD_KSNKINO ");
                sql.Append("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.Append("  AND CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":KB_DELETE", dto.KbDelete);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_YOYAKU", dto.CdYoyaku);

                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        /// 来店予定リストを物理削除します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        public void DeleteReservation(decimal cdYoyaku)
        {
            DeleteReservation(cdYoyaku, L1Constant.TVWL101TConst.KB_LYOYAKU.OmotenashiReservation); // おもてなし
        }

        /// <summary>
        /// 来店予定リストを物理削除します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="kbLYoyaku">L予約区分</param>
        public void DeleteReservation(decimal cdYoyaku, string kbLYoyaku)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("DELETE TVWL101T ");
                sql.Append("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.Append("  AND CD_YOYAKU = :CD_YOYAKU ");
                if (!string.IsNullOrEmpty(kbLYoyaku))
                {
                    sql.Append("AND KB_LYOYAKU = :KB_LYOYAKU ");
                    command.Add(":KB_LYOYAKU", kbLYoyaku);
                }

                command.CommandText = sql.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        /// 来店通知の来店目的情報を更新します。
        /// </summary>
        /// <param name="dto"></param>
        public void UpdateRaitenPurpose(TVWL225TDTO dto)
        {
            string sql =
                "UPDATE TVWL225T SET "
              + " CD_UMOKUTEKI = :CD_UMOKUTEKI, "
              + " MJ_UMOKUTEKI = :MJ_UMOKUTEKI, "
              + " KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU, "
              + " DD_UMODORI = :DD_UMODORI, "
              + " TM_UMODORI = :TM_UMODORI, "
              + " MJ_MEM = :MJ_MEM, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_UMOKUTEKI", dto.CdUmokuteki ?? string.Empty);
            command.Add(":MJ_UMOKUTEKI", dto.MjUmokuteki ?? string.Empty);
            command.Add(":KB_UMATIGAISYUTU", dto.KbUmatigaisyutu ?? string.Empty);
            command.Add(":DD_UMODORI", dto.DdUmodori ?? string.Empty);
            command.Add(":TM_UMODORI", dto.TmUmodori ?? string.Empty);
            command.Add(":MJ_MEM", dto.MjMem ?? string.Empty);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", dto.CdRtt);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知の待ち・外出情報を更新します。
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        public void UpdateRaiten(TVWL225TDTO dto)
        {
            string sql =
                "UPDATE TVWL225T SET "
              + " KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU, "
              + " FG_KYUKEIGAISYUTU = :FG_KYUKEIGAISYUTU,"
              + " DD_UMODORI = :DD_UMODORI, "
              + " TM_UMODORI = :TM_UMODORI, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_RTT = :CD_RTT "; ;

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":KB_UMATIGAISYUTU", dto.KbUmatigaisyutu ?? string.Empty);
            command.Add(":FG_KYUKEIGAISYUTU", dto.FgKyukeigaisyutu);
            command.Add(":DD_UMODORI", dto.DdUmodori ?? string.Empty);
            command.Add(":TM_UMODORI", dto.TmUmodori ?? string.Empty);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", dto.CdRtt);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">予約年月日(YYYYMMDD形式)</param>
        /// <returns>来店目的情報リスト</returns>
        public List<ReservationDTO> GetVisitPurposeData(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten)
        {
            DataTable dt = new DataTable();
            List<ReservationDTO> list = new List<ReservationDTO>();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL107V T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND T1.DT_RAITEN = :DT_RAITEN ");
                sql.AppendLine("  ORDER BY TO_NUMBER(T1.CD_MOKUTEKI) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_RAITEN", dtRaiten);

                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;

        }

        /// <summary>
        /// 商談内容を取得
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        public List<TVWL108TDTO> GetSyoudanNaiyou(decimal cdYoyaku)
        {
            List<TVWL108TDTO> list = new List<TVWL108TDTO>();
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL108T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND T1.CD_YOYAKU = :CD_YOYAKU ");
                sql.AppendLine("  ORDER BY T1.NO_SEQ ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }
            return list;
        }

        /// <summary>
        /// 商談内容を新規作成します。
        /// </summary>
        /// <param name="dto">商談内容</param>
        public void InsertSyoudanNaiyou(TVWL108TDTO dto)
        {
            // SQL構築
            string sql =
                "INSERT INTO TVWL108T ( "
              + "CD_HANBAITEN, "
              + "CD_YOYAKU, "
              + "NO_SEQ, "
              + "MJ_SYAMEI, "
              + "KN_MEISYOU, "
              + "KN_HINMEI, "
              + "DT_SAKUSEI, "
              + "DT_KOSIN, "
              + "CD_SKSISYA, "
              + "CD_KSNSYA, "
              + "CD_SKSIKINO, "
              + "CD_KSNKINO "
              + ") "
              + "VALUES ("
              + ":CD_HANBAITEN, "
              + ":CD_YOYAKU, "
              + ":NO_SEQ, "
              + ":MJ_SYAMEI, "
              + ":KN_MEISYOU, "
              + ":KN_HINMEI, "
              + "SYSDATE, "
              + "SYSDATE, "
              + ":CD_SKSISYA, "
              + ":CD_KSNSYA, "
              + ":CD_SKSIKINO, "
              + ":CD_KSNKINO) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", dto.CdYoyaku);
            command.Add(":NO_SEQ", dto.NoSeq);
            command.Add(":MJ_SYAMEI", dto.MjSyamei);
            command.Add(":KN_MEISYOU", dto.KnMeisyou);
            command.Add(":KN_HINMEI", dto.KnHinmei);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 商談内容の削除処理
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns></returns>
        public void DeleteSyoudanNaiyou(decimal cdYoyaku)
        {
            // SQL構築
            string sql = "DELETE  "
            + "   FROM TVWL108T "
            + "  WHERE CD_HANBAITEN = :CD_HANBAITEN "
            + "    AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知に予約IDが紐付られているか確認する
        /// </summary>
        /// <param name="cdYoyakuList">予約IDリスト</param>
        /// <returns>0:来店通知なし 1:来店通知あり</returns>
        public string IsRelatedCdYoyaku(List<string> cdYoyakuList)
        {
            String result = "0";

            StringBuilder sql = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            sql.AppendLine("SELECT");
            sql.AppendLine("  CD_RTT ");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL225T T225 /* 来店通知 */");
            sql.AppendLine("WHERE");
            sql.AppendLine("      T225.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("  AND T225.CD_UKEST IN ( :CD_UKEST1, :CD_UKEST2, :CD_UKEST3) ");
            sql.Append("  AND T225.CD_YOYAKU IN (");

            for (int i = 0; i < cdYoyakuList.Count; i++)
            {
                sql.Append(":CD_YOYAKU").Append(i).Append(" ,");
                command.Add(":CD_YOYAKU" + i, cdYoyakuList[i]);
            }
            sql.Remove(sql.Length - 1, 1);
            sql.AppendLine(") ");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_UKEST1", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
            command.Add(":CD_UKEST2", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
            command.Add(":CD_UKEST3", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);

            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                result = "1";
            }

            return result;
        }

        /// <summary>
        /// 予約IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時刻</param>
        /// <returns>予約IDリスト</returns>
        public List<decimal> GetYoyakuId(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string dtYoyaku, string tmYotei)
        {
            List<decimal> list = new List<decimal>();

            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_YOYAKU ");
            sql.Append("FROM TVWL101T ");
            sql.Append("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("  AND CD_KAISYA = :CD_KAISYA ");
            sql.Append("  AND CD_TENPO = :CD_TENPO ");
            sql.Append("  AND DT_YOYAKU = :DT_YOYAKU ");
            sql.Append("  AND TM_YOTEI = :TM_YOTEI ");
            sql.Append("  AND CD_VCL = :CD_VCL ");
            sql.Append("  AND CD_CSTMR = :CD_CSTMR ");
            sql.Append("  AND KB_DELETE = :KB_DELETE ");
            sql.Append("  AND CD_STATUS <> :CD_STATUS ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":DT_YOYAKU", dtYoyaku);
            command.Add(":TM_YOTEI", tmYotei);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);
            command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.Delete);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(decimal.Parse(row["CD_YOYAKU"].ToString()));
                }
            }

            return list;
        }

        /// <summary>
        /// 予約IDから来店通知IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店通知ID</returns>
        public decimal? GetRaitenTutiIdByYoyakuId(string cdKaisya, string cdTenpo, decimal cdYoyaku)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_RTT ");
            sql.Append("FROM TVWL225T ");
            sql.Append("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("  AND CD_KAISYA = :CD_KAISYA ");
            sql.Append("  AND CD_TENPO = :CD_TENPO ");
            sql.Append("  AND CD_YOYAKU = :CD_YOYAKU ");
            sql.Append("  AND TRUNC(DT_KENTI) = TRUNC(SYSDATE) ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0) return decimal.Parse(dt.Rows[0]["CD_RTT"].ToString());

            return null;
        }

        /// <summary>
        /// 顧客IDから最新の来店通知IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>来店通知ID</returns>
        public decimal? GetRaitenTutiIdByCdCstmr(string cdKaisya, string cdTenpo, decimal cdCstmr)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_RTT ");
            sql.Append("FROM TVWL225T ");
            sql.Append("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("  AND CD_KAISYA = :CD_KAISYA ");
            sql.Append("  AND CD_TENPO = :CD_TENPO ");
            sql.Append("  AND CD_CSTMR = :CD_CSTMR ");
            sql.Append("  AND TRUNC(DT_KENTI) = TRUNC(SYSDATE) ");
            sql.Append("ORDER BY DT_KENTI DESC FETCH FIRST 1 ROW ONLY ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0) return decimal.Parse(dt.Rows[0]["CD_RTT"].ToString());

            return null;
        }

        /// <summary>
        /// 洗車区分を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>洗車区分</returns>
        public string GetSenshaKb(string cdKaisya, string cdTenpo, decimal cdRtt)
        {
            string kbSensha = string.Empty;

            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT KB_SENSHA ");
            sql.Append("FROM TVWL101T ");
            sql.Append("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("  AND CD_KAISYA = :CD_KAISYA ");
            sql.Append("  AND CD_TENPO = :CD_TENPO ");
            sql.Append("  AND CD_RTT = :CD_RTT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_RTT", cdRtt);
            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["KB_SENSHA"] != null)
                {
                    kbSensha = dt.Rows[0]["KB_SENSHA"].ToString();
                }
            }
            return kbSensha;
        }
        /// <summary>
        /// SMB予約であるかを判定する。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True/False</returns>
        public bool IsSmbReservation(decimal cdRtt)
        {

            StringBuilder sql = new StringBuilder();
            DbCommand command = this.Connection.CreateCommand();
            sql.Append("SELECT t101.CD_SMBYOYAKU, t101.KB_TOROKMOT ");
            sql.Append("FROM TVWL225T t225");
            sql.Append("  INNER JOIN TVWL101T t101");
            sql.Append("  ON t225.CD_HANBAITEN = t101.CD_HANBAITEN ");
            sql.Append("    AND t225.CD_YOYAKU = t101.CD_YOYAKU ");
            sql.Append("WHERE t225.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("  AND t225.CD_RTT = :CD_RTT ");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["KB_TOROKMOT"].ToString() == Common.Constant.L1Constant.TVWL101TConst.KB_TOROKMOT.SMB)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
