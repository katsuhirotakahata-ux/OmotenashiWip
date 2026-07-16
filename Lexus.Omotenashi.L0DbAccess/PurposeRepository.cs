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

        /// <summary>
        /// 基幹顧客IDの有無を判定し、判定結果と基幹顧客IDを返却する。 <br />
        /// データ取得先：おもてなし_顧客基本テーブル（TVWL010T）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>
        /// res：True/False               <br />
        /// cdDcstmr：基幹顧客ID/空文字列
        /// </returns>
        public (bool res, string cdDcstmr) IsDcstmr(string cdKaisya, decimal cdCstmr)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand command = this.Connection.CreateCommand();
            sql.Append("SELECT CD_DCSTMR ");
            sql.Append("  FROM TVWL010T ");
            sql.Append(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("   AND CD_CSTMR = :CD_CSTMR ");
            sql.Append("   AND CD_DCSTMR IS NOT NULL ");
            sql.Append("   AND CD_KAISYA = :CD_KAISYA ");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_KAISYA", cdKaisya);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                return (true, dt.Rows[0]["CD_DCSTMR"].ToString());
            }

            return (false, string.Empty);
        }

        /// <summary>
        /// ai客判定用SQLを生成する。                           <br />
        /// データ取得先：ai21レプリカDB_顧客基本DB（TBAZ000M）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>ai客判定用SQL</returns>
        public string CreateSqlForIsAiKyaku(string cdKaisya, string cdDcstmr)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_OKYAKU ");
            sql.Append("  FROM TBAZ000M ");
            sql.Append(" WHERE CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");

            // SQLパラメータ置換
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            sql.Replace(":CD_OKYAKU", $"'{cdDcstmr}'");

            return sql.ToString();
        }

        /// <summary>
        /// J客判定用SQLを生成する。                            <br />
        /// データ取得先：ai21レプリカDB_顧客管理DB（TBTEC04G）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>J客判定用SQL</returns>
        public string CreateSqlForIsJKyaku(string cdKaisya, string cdDcstmr)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_OKYAKU ");
            sql.Append("  FROM TBTEC04G ");
            sql.Append(" WHERE CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");

            // SQLパラメータ置換
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            sql.Replace(":CD_OKYAKU", $"'{cdDcstmr}'");

            return sql.ToString();
        }

        /// <summary>
        /// 陸支名称から陸支コードを取得するSQLを生成する。         <br />
        /// データ取得先：陸支マスタ（TBV0213M）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <returns>陸支コード取得用SQL</returns>
        public string CreateSqlForGetCdNorikusiByRikusimKj(string cdKaisya, string rikusimKj)
        {
            // IC9L20101Service.GetCdNorikusiByRikusimKj と同様に全角SP右埋め4桁に整形
            string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_RIKUSI ");
            sql.Append("  FROM TBV0213M ");
            sql.Append(" WHERE CD_KAISYA  = :CD_KAISYA ");
            sql.Append("   AND KJ_RIKUSIM = :KJ_RIKUSIM ");

            // SQLパラメータ置換
            sql.Replace(":CD_KAISYA",  $"'{cdKaisya}'");
            sql.Replace(":KJ_RIKUSIM", $"'{keyRikusimKj}'");

            return sql.ToString();
        }

        /// <summary>
        /// 車両基本判定用SQLを生成する。                       <br />
        /// データ取得先：ai21レプリカDB_車両基本DB（TBAZ017M）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>車両基本判定用SQL</returns>
        public string CreateSqlForIsExistVehicleInfo(string cdKaisya, string cdDcstmr)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CD_OKYAKU ");
            sql.Append("  FROM TBAZ017M ");
            sql.Append(" WHERE CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");

            // SQLパラメータ置換
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            sql.Replace(":CD_OKYAKU", $"'{cdDcstmr}'");

            return sql.ToString();
        }

        /// <summary>
		/// ai21レプリカDB更新日時取得用SQLを生成する。          <br />
        /// データ取得先：ai21レプリカDB_「C##GGADMIN.TBLAGMON」
		/// </summary>
        /// <returns>ai21レプリカDB更新日時取得用SQL</returns>
        public string CreateSqlForGetMjDtTarget()
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT MJ_DTTARGET ");
            sql.Append("  FROM C##GGADMIN.TBLAGMON ");
            sql.Append(" WHERE CD_ID = ");
            sql.Append("               ( ");
            sql.Append("                 SELECT MAX(CD_ID) ");
            sql.Append("                 FROM C##GGADMIN.TBLAGMON ");
            sql.Append("               ) ");

            return sql.ToString();
        }

        /// <summary>
        /// 顧客IDに紐づくおもてなし_車両基本データを返却する。 <br />
        /// データ取得先：おもてなし_車両基本テーブル（TVWL011T）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>顧客IDに紐づくおもてなし_車両基本データ</returns>
        public List<TVWL011TDTO> GetVehicleInfo(string cdKaisya, decimal cdCstmr)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand command = this.Connection.CreateCommand();
            sql.Append("SELECT * ");
            sql.Append("  FROM TVWL011T ");
            sql.Append(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("   AND CD_CSTMR = :CD_CSTMR ");
            sql.Append("   AND CD_KAISYA = :CD_KAISYA ");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_KAISYA", cdKaisya);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            List<TVWL011TDTO> list = new List<TVWL011TDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// テーブルデータ抽出SQLを生成する。        <br />
        /// データ取得先：ai21レプリカDBの各テーブル
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="tVWL011Ts">顧客IDに紐づくおもてなし_車両基本データ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns>テーブルデータ抽出SQL</returns>
        public string CreateSqlForGetTableData(string tableId, string cdKaisya, string cdDcstmr, List<TVWL011TDTO> tVWL011Ts, string mjDtTarget)
        {
            StringBuilder sql = new StringBuilder();

            // お客様コードの有無でテーブル毎のSELECT文を構築
            string[] no_CD_OKYAKU_TableId = { "TBFJ001G", "TBFJ002G", "TBFY205M", "TBTLC41G" };
            if (no_CD_OKYAKU_TableId.Contains(tableId))
            {
                switch (tableId)
                {
                    case "TBFJ001G": // リコールメインDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , NO_SEIRI ");
                        sql.Append("  , MJ_FRAMEKAT ");
                        sql.Append("  , NO_FRAME ");
                        sql.Append("  , NO_KANRI ");
                        sql.Append("  , CD_FLWTENP ");
                        sql.Append("  , CD_EIGYUSTA ");
                        sql.Append("  , CD_VICSEIST ");
                        sql.Append("  , KB_HOJYOUMU ");
                        sql.Append("  , DD_TOURSINS ");
                        sql.Append("  , KB_SINCYU ");
                        sql.Append("  , CD_YOUTO ");
                        sql.Append("  , KJ_ATUHANME ");
                        sql.Append("  , KB_KOSIN ");
                        sql.Append("  , KB_MASSYO ");
                        sql.Append("  , KB_JISSI ");
                        sql.Append("  , CD_JISIHANT ");
                        sql.Append("  , CD_JISITENP ");
                        sql.Append("  , DD_JISIDATE ");
                        sql.Append("  , NO_RENRAKU ");
                        sql.Append("  , MJ_JISIHANT ");
                        sql.Append("  , KB_DMHENKYA ");
                        sql.Append("  , CD_SVTENPO ");
                        sql.Append("  , CD_STAFFTEN ");
                        sql.Append("  , CD_VICSSARV ");
                        sql.Append("  , CD_VICSSTAF ");
                        sql.Append("  , MJ_FUKENKET ");
                        sql.Append("  , MJ_SIKUGKET ");
                        sql.Append("  , MJ_TYUSONKT ");
                        sql.Append("  , MJ_TYUSAZKT ");
                        sql.Append("  , MJ_KOAZAKET ");
                        sql.Append("  , MJ_TEIMBNKT ");
                        sql.Append("  , NO_VICSJYU ");
                        sql.Append("  , NO_VICSTOU ");
                        sql.Append("  , CD_VICSJYU ");
                        sql.Append("  , KJ_VICSNA1 ");
                        sql.Append("  , KJ_VICSNA2 ");
                        sql.Append("  , KJ_VICSJYU1 ");
                        sql.Append("  , KJ_VICSJYU2 ");
                        sql.Append("  , CD_SYADBJYS ");
                        sql.Append("  , NO_SYADBPST ");
                        sql.Append("  , NO_SYADBTEL ");
                        sql.Append("  , KJ_SYADBJY1 ");
                        sql.Append("  , KJ_SYADBJY2 ");
                        sql.Append("  , KJ_SYADBJY3 ");
                        sql.Append("  , KJ_SYADBOK1 ");
                        sql.Append("  , KJ_SYADBOK2 ");
                        sql.Append("  , DD_SYAKOSIN ");
                        sql.Append("  , KB_HONKJYOT ");
                        sql.Append("  , CD_SIHONJYU ");
                        sql.Append("  , NO_SIHONPST ");
                        sql.Append("  , NU_SIHONHUK ");
                        sql.Append("  , NU_SIHONSKG ");
                        sql.Append("  , NU_SIHONTYS ");
                        sql.Append("  , NU_SIHONAZA ");
                        sql.Append("  , NU_SIHONKOA ");
                        sql.Append("  , NU_SIHONTYM ");
                        sql.Append("  , KJ_SIHONJY1 ");
                        sql.Append("  , KJ_SIHONJY2 ");
                        sql.Append("  , KJ_TANSTAFF ");
                        sql.Append("  , KB_SAISIN ");
                        sql.Append("  , MJ_TORONOHF ");
                        sql.Append("  , MJ_MASSYKBF ");
                        sql.Append("  , MJ_SYADBJYF ");
                        sql.Append("  , MJ_SYADBOKF ");
                        sql.Append("  , MJ_SYADBTEF ");
                        sql.Append("  , MJ_RISMJSYF ");
                        sql.Append("  , MJ_RISMSIMF ");
                        sql.Append("  , MJ_HONKJYF ");
                        sql.Append("  , MJ_OKAYKOFL ");
                        sql.Append("  , MJ_TTPJIPRF ");
                        sql.Append("  , KB_DMPRINT ");
                        sql.Append("  , KB_DMSOUFU ");
                        sql.Append("  , CD_DMSOUTEN ");
                        sql.Append("  , KB_LPRYOUHI ");
                        sql.Append("  , SU_TOTALANK ");
                        sql.Append("  , NO_SSEIRI1 ");
                        sql.Append("  , KB_SJISSI1 ");
                        sql.Append("  , NO_SSEIRI2 ");
                        sql.Append("  , KB_SJISSI2 ");
                        sql.Append("  , NO_SSEIRI3 ");
                        sql.Append("  , KB_SJISSI3 ");
                        sql.Append("  , NO_SSEIRI4 ");
                        sql.Append("  , KB_SJISSI4 ");
                        sql.Append("  , NO_SSEIRI5 ");
                        sql.Append("  , KB_SJISSI5 ");
                        sql.Append("  , NO_SSEIRI6 ");
                        sql.Append("  , KB_SJISSI6 ");
                        sql.Append("  , NO_SSEIRI7 ");
                        sql.Append("  , KB_SJISSI7 ");
                        sql.Append("  , NO_SSEIRI8 ");
                        sql.Append("  , KB_SJISSI8 ");
                        sql.Append("  , NO_SSEIRI9 ");
                        sql.Append("  , KB_SJISSI9 ");
                        sql.Append("  , NO_SSEIRI10 ");
                        sql.Append("  , KB_SJISSI10 ");
                        sql.Append("  , DD_SYSKOSIN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBFJ001G ");
                        sql.Append(" WHERE ");
                        sql.Append("     ( ");
                        sql.Append("       CD_KAISYA = :CD_KAISYA ");
                        // 顧客IDに紐づくおもてなし_車両基本データ分だけフレーム型式とフレームＮＯを追加
                        for (int i = 0; i < tVWL011Ts.Count; i++)
                        {
                            if (i == 0)
                            {
                                sql.Append("       AND ");
                                sql.Append("         ( ");
                            }
                            sql.Append("           ( ");
                            sql.Append($"                 MJ_FRAMEKAT = '{tVWL011Ts[i].MjFramekat}' ");
                            sql.Append($"             AND NO_FRAME = '{tVWL011Ts[i].NoFrame}' ");
                            sql.Append("           ) ");
                            if (i < tVWL011Ts.Count - 1)
                            {
                                sql.Append("           OR ");
                            }
                            if (i == tVWL011Ts.Count - 1)
                            {
                                sql.Append("         ) ");
                            }
                        }
                        sql.Append("     ) ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , NO_SEIRI ");
                        sql.Append("        , MJ_FRAMEKAT ");
                        sql.Append("        , NO_FRAME ");
                        break;
                    case "TBFJ002G": // リコール管理DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , J002G.CD_KAISYA ");
                        sql.Append("  , J002G.NO_SEIRI ");
                        sql.Append("  , J002G.NO_TOGOSEI ");
                        sql.Append("  , J002G.KJ_RECALLME ");
                        sql.Append("  , J002G.DD_RECALLST ");
                        sql.Append("  , J002G.KB_SASIDASI ");
                        sql.Append("  , J002G.KB_FLWTENP ");
                        sql.Append("  , J002G.NO_HONBUPST ");
                        sql.Append("  , J002G.KJ_HONBUJYU ");
                        sql.Append("  , J002G.KJ_KAISYA ");
                        sql.Append("  , J002G.NO_HONBUTEL ");
                        sql.Append("  , J002G.NO_KARISEI ");
                        sql.Append("  , J002G.DD_RECALLDT ");
                        sql.Append("  , J002G.KB_SISAUMU ");
                        sql.Append("  , J002G.MJ_YUSENJYU ");
                        sql.Append("  , J002G.KB_KOUKAI ");
                        sql.Append("  , J002G.KB_MSGSYUTU ");
                        sql.Append("  , J002G.KB_LISTOUT ");
                        sql.Append("  , J002G.KB_REKUSASU ");
                        sql.Append("  , J002G.DD_WARNINGS ");
                        sql.Append("  , J002G.DD_MLSOYUKO ");
                        sql.Append("  , J002G.DD_SYSKOSIN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBFJ002G J002G ");
                        sql.Append(" INNER JOIN TBFJ001G J001G ");
                        sql.Append("        ON J002G.CD_KAISYA = J001G.CD_KAISYA ");
                        sql.Append("        AND J002G.NO_SEIRI = J001G.NO_SEIRI ");
                        sql.Append(" WHERE ");
                        sql.Append("     ( ");
                        sql.Append("       J001G.CD_KAISYA = :CD_KAISYA ");
                        // 顧客IDに紐づくおもてなし_車両基本データ分だけフレーム型式とフレームＮＯを追加
                        for (int i = 0; i < tVWL011Ts.Count; i++)
                        {
                            if (i == 0)
                            {
                                sql.Append("       AND ");
                                sql.Append("         ( ");
                            }
                            sql.Append("           ( ");
                            sql.Append($"                 J001G.MJ_FRAMEKAT = '{tVWL011Ts[i].MjFramekat}' ");
                            sql.Append($"             AND J001G.NO_FRAME = '{tVWL011Ts[i].NoFrame}' ");
                            sql.Append("           ) ");
                            if (i < tVWL011Ts.Count - 1)
                            {
                                sql.Append("           OR ");
                            }
                            if (i == tVWL011Ts.Count - 1)
                            {
                                sql.Append("         ) ");
                            }
                        }
                        sql.Append("     ) ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , J002G.CD_KAISYA ");
                        sql.Append("        , J002G.NO_SEIRI ");
                        break;
                    case "TBFY205M": // リコール展開名称DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , Y205M.CD_KAISYA ");
                        sql.Append("  , Y205M.NO_SEIRI ");
                        sql.Append("  , Y205M.KB_SIHARAI ");
                        sql.Append("  , Y205M.MJ_FRAMEKAT ");
                        sql.Append("  , Y205M.KJ_RECALLME ");
                        sql.Append("  , Y205M.DD_TEKKIKST ");
                        sql.Append("  , Y205M.DD_TEKKIKED ");
                        sql.Append("  , Y205M.NU_HOSJIKIN ");
                        sql.Append("  , Y205M.SU_TUKIKR1 ");
                        sql.Append("  , Y205M.SU_TUKIMD1 ");
                        sql.Append("  , Y205M.NU_SOKOKKR1 ");
                        sql.Append("  , Y205M.NU_SOKOKMD1 ");
                        sql.Append("  , Y205M.DD_TEKKIKS2 ");
                        sql.Append("  , Y205M.DD_TEKKIKE2 ");
                        sql.Append("  , Y205M.NU_HOSJIKIG ");
                        sql.Append("  , Y205M.SU_TUKIKR2 ");
                        sql.Append("  , Y205M.SU_TUKIMD2 ");
                        sql.Append("  , Y205M.NU_SOKOKKR2 ");
                        sql.Append("  , Y205M.NU_SOKOKMD2 ");
                        sql.Append("  , Y205M.DD_TEKKIKS3 ");
                        sql.Append("  , Y205M.DD_TEKKIKE3 ");
                        sql.Append("  , Y205M.KI_GIJYUTU3 ");
                        sql.Append("  , Y205M.SU_TUKIKR3 ");
                        sql.Append("  , Y205M.SU_TUKIMD3 ");
                        sql.Append("  , Y205M.NU_SOKOKKR3 ");
                        sql.Append("  , Y205M.NU_SOKOKMD3 ");
                        sql.Append("  , Y205M.KB_KOUKAI ");
                        sql.Append("  , Y205M.KJ_GENSYO ");
                        sql.Append("  , Y205M.TM_MINSAGYO ");
                        sql.Append("  , Y205M.TM_MAXSAGYO ");
                        sql.Append("  , Y205M.NO_KARISEI ");
                        sql.Append("  , Y205M.KJ_SAGYNAI1 ");
                        sql.Append("  , Y205M.KJ_SAGYNAI2 ");
                        sql.Append("  , Y205M.KJ_SAGYNAI3 ");
                        sql.Append("  , Y205M.DD_WARNINGS ");
                        sql.Append("  , Y205M.DD_PRINTSTR ");
                        sql.Append("  , Y205M.DD_SAISINUP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBFY205M Y205M ");
                        sql.Append(" INNER JOIN TBFJ001G J001G ");
                        sql.Append("        ON Y205M.CD_KAISYA = J001G.CD_KAISYA ");
                        sql.Append("        AND Y205M.NO_SEIRI = J001G.NO_SEIRI ");
                        sql.Append("        AND Y205M.MJ_FRAMEKAT = J001G.MJ_FRAMEKAT ");
                        sql.Append(" WHERE ");
                        sql.Append("     ( ");
                        sql.Append("       J001G.CD_KAISYA = :CD_KAISYA ");
                        // 顧客IDに紐づくおもてなし_車両基本データ分だけフレーム型式とフレームＮＯを追加
                        for (int i = 0; i < tVWL011Ts.Count; i++)
                        {
                            if (i == 0)
                            {
                                sql.Append("       AND ");
                                sql.Append("         ( ");
                            }
                            sql.Append("           ( ");
                            sql.Append($"                 J001G.MJ_FRAMEKAT = '{tVWL011Ts[i].MjFramekat}' ");
                            sql.Append($"             AND J001G.NO_FRAME = '{tVWL011Ts[i].NoFrame}' ");
                            sql.Append("           ) ");
                            if (i < tVWL011Ts.Count - 1)
                            {
                                sql.Append("           OR ");
                            }
                            if (i == tVWL011Ts.Count - 1)
                            {
                                sql.Append("         ) ");
                            }
                        }
                        sql.Append("     ) ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , Y205M.CD_KAISYA ");
                        sql.Append("        , Y205M.NO_SEIRI ");
                        sql.Append("        , Y205M.KB_SIHARAI ");
                        sql.Append("        , Y205M.MJ_FRAMEKAT ");
                        break;
                    case "TBTLC41G": // 登録ＮＯのみ客重要メモDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , CD_ZYUYOMEM ");
                        sql.Append("  , MJ_ZYUYOMEM ");
                        sql.Append("  , DD_JYMTKYMD ");
                        sql.Append("  , TM_SAKUSEI ");
                        sql.Append("  , CD_WRITESTF ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTLC41G ");
                        sql.Append(" WHERE ");
                        sql.Append("     ( ");
                        sql.Append("       CD_KAISYA = :CD_KAISYA ");
                        // 顧客IDに紐づくおもてなし_車両基本データ分だけ登録ＮＯ陸支コード、登録ＮＯ車種区分、登録ＮＯ業態コード、登録ＮＯ整理番号を追加
                        for (int i = 0; i < tVWL011Ts.Count; i++)
                        {
                            if (i == 0)
                            {
                                sql.Append("       AND ");
                                sql.Append("         ( ");
                            }
                            sql.Append("           ( ");
                            sql.Append($"                 CD_NORIKUSI = '{tVWL011Ts[i].CdNorikusi}' ");
                            sql.Append($"             AND KB_NOSYASYU = '{tVWL011Ts[i].KbNosyasyu}' ");
                            sql.Append($"             AND CD_NOGYOTAI = '{tVWL011Ts[i].CdNogyotai}' ");
                            sql.Append($"             AND NO_NOSEIRI = '{tVWL011Ts[i].NoNoseiri}' ");
                            sql.Append("           ) ");
                            if (i < tVWL011Ts.Count - 1)
                            {
                                sql.Append("           OR ");
                            }
                            if (i == tVWL011Ts.Count - 1)
                            {
                                sql.Append("         ) ");
                            }
                        }
                        sql.Append("     ) ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        sql.Append("        , CD_ZYUYOMEM ");
                        break;
                    default:
                        // 対象テーブルID以外の場合は空のSQLを返却
                        sql.Clear();
                        return sql.ToString();
                }

                // SQLパラメータ置換
                sql.Replace(":CD_HANBAITEN", $"'{this.HanbaitenCd}'");
                sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
                sql.Replace(":TM_TORIKOMI", $"TO_DATE('{mjDtTarget}', 'YYYY/MM/DD HH24:MI:SS')");
            }
            else
            {
                switch (tableId)
                {
                    case "TBAZ000M": // 顧客基本DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_SETAI ");
                        sql.Append("  , KN_ASYUKUME ");
                        sql.Append("  , NO_KEYTEL2 ");
                        sql.Append("  , NO_KEYTEL1 ");
                        sql.Append("  , KN_OKYAKUSE ");
                        sql.Append("  , KN_OKYAKUME ");
                        sql.Append("  , KJ_OKYAKUM1 ");
                        sql.Append("  , KJ_OKYAKUM2 ");
                        sql.Append("  , MJ_TANSYUKU ");
                        sql.Append("  , CD_JTODOFUK ");
                        sql.Append("  , CD_JSIKUGUN ");
                        sql.Append("  , CD_JTYOUSNA ");
                        sql.Append("  , CD_JKOAZA ");
                        sql.Append("  , CD_JEDABAN ");
                        sql.Append("  , NO_POST ");
                        sql.Append("  , KJ_JUSYOKJ1 ");
                        sql.Append("  , KJ_JUSYOKJ2 ");
                        sql.Append("  , KJ_JUSYOKJ3 ");
                        sql.Append("  , NO_TEL ");
                        sql.Append("  , CD_NAYOSESA ");
                        sql.Append("  , DD_MASENCYO ");
                        sql.Append("  , KB_KYAMASYO ");
                        sql.Append("  , KB_KYAMRIYU ");
                        sql.Append("  , KB_KYASOBET ");
                        sql.Append("  , MJ_KYAKMEMF ");
                        sql.Append("  , MJ_KYAKMEM2 ");
                        sql.Append("  , KB_KYAMLIST ");
                        sql.Append("  , DT_JOHOSAKU ");
                        sql.Append("  , CD_JOHOSAKU ");
                        sql.Append("  , CD_KOSINKAI ");
                        sql.Append("  , CD_KOSINSYA ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ000M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        break;
                    case "TBAZ001M": // 顧客付加DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , KB_SEIBETU ");
                        sql.Append("  , NO_HOYUDAIS ");
                        sql.Append("  , CD_GYOUSYU ");
                        sql.Append("  , CD_OGUTIGRP ");
                        sql.Append("  , CD_OGUTIKAI ");
                        sql.Append("  , CD_OGUTITEN ");
                        sql.Append("  , NO_KEITAI ");
                        sql.Append("  , NO_FAX ");
                        sql.Append("  , MJ_EMAIL ");
                        sql.Append("  , DD_SEINEN ");
                        sql.Append("  , DD_TANJYTUK ");
                        sql.Append("  , CD_SYOKUGYO ");
                        sql.Append("  , KI_YOSINWAK ");
                        sql.Append("  , KB_KOTEIKYA ");
                        sql.Append("  , DD_KYASAISI ");
                        sql.Append("  , NO_TEL2 ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , NO_GAZOO ");
                        sql.Append("  , CD_KYASAISI ");
                        sql.Append("  , MJ_TAHEMAIL ");
                        sql.Append("  , KB_RKYAKU ");
                        sql.Append("  , CD_RTEN ");
                        sql.Append("  , CD_RTENKYAK ");
                        sql.Append("  , KB_KYJISHAN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ001M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        break;
                    case "TBAZ006M": // 顧客担当DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , KB_TANTOBUN ");
                        sql.Append("  , CD_STAFFTEN ");
                        sql.Append("  , CD_STAFF ");
                        sql.Append("  , CD_SVTENPO ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ006M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , KB_TANTOBUN ");
                        break;
                    case "TBAZ015M": // 顧客メモDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_SIRIAIKY ");
                        sql.Append("  , CD_KYAKANKE ");
                        sql.Append("  , CD_SIRIAISY ");
                        sql.Append("  , CD_SYAINKAN ");
                        sql.Append("  , MJ_KYAMEMO1 ");
                        sql.Append("  , MJ_KYAMEMO2 ");
                        sql.Append("  , CD_SYUMI1 ");
                        sql.Append("  , CD_SYUMI2 ");
                        sql.Append("  , KB_KYAYOBI1 ");
                        sql.Append("  , KB_KYAYOBI2 ");
                        sql.Append("  , KB_KYAYOBI3 ");
                        sql.Append("  , KB_KYAYOBI4 ");
                        sql.Append("  , KB_KYAYOBI5 ");
                        sql.Append("  , KB_KYAYOBI6 ");
                        sql.Append("  , KB_KYAYOBI7 ");
                        sql.Append("  , KB_KYAYOBI8 ");
                        sql.Append("  , KB_KYAYOBI9 ");
                        sql.Append("  , KB_KYAYOB10 ");
                        sql.Append("  , DD_JAFMANRY ");
                        sql.Append("  , DD_MENKYOKO ");
                        sql.Append("  , DD_KEKKON ");
                        sql.Append("  , DD_KYAYOBI1 ");
                        sql.Append("  , DD_KYAYOBI2 ");
                        sql.Append("  , DD_KYAYOBI3 ");
                        sql.Append("  , DD_KYAYOBI4 ");
                        sql.Append("  , DD_KYAYOBI5 ");
                        sql.Append("  , KB_FREEST1 ");
                        sql.Append("  , KB_FREEST2 ");
                        sql.Append("  , KB_FREEST3 ");
                        sql.Append("  , KB_FREEST4 ");
                        sql.Append("  , KB_FREEST5 ");
                        sql.Append("  , SU_SYKAISAK ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ015M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        break;
                    case "TBAZ016M": // 家族DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , NO_TABLE ");
                        sql.Append("  , KJ_SEIMEI ");
                        sql.Append("  , DD_SEINEN ");
                        sql.Append("  , CD_ZOKUGARA ");
                        sql.Append("  , KB_MENKYOUM ");
                        sql.Append("  , KB_SYOKUUMU ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ016M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , NO_TABLE ");
                        break;
                    case "TBAZ017M": // 車両基本DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , KB_KEI ");
                        sql.Append("  , KB_SYASYU ");
                        sql.Append("  , CD_MAKER ");
                        sql.Append("  , MJ_HAIGASU ");
                        sql.Append("  , MJ_KATASIKI ");
                        sql.Append("  , MJ_DUOSEIKI ");
                        sql.Append("  , MJ_ENGINKAT ");
                        sql.Append("  , NO_KATARUIB ");
                        sql.Append("  , CD_21SYAMEI ");
                        sql.Append("  , MJ_SYAMEI ");
                        sql.Append("  , CD_COLOR ");
                        sql.Append("  , CD_TRIM ");
                        sql.Append("  , KB_SINCYU ");
                        sql.Append("  , KB_GYOCYOK ");
                        sql.Append("  , KB_JYOUTORA ");
                        sql.Append("  , KB_YOTO ");
                        sql.Append("  , KB_OEM ");
                        sql.Append("  , KB_JURYO ");
                        sql.Append("  , DD_SEISANTU ");
                        sql.Append("  , DD_SYODOTOR ");
                        sql.Append("  , DD_SYKNMANR ");
                        sql.Append("  , DD_SYKNTUKI ");
                        sql.Append("  , NO_SYKNKIKA ");
                        sql.Append("  , MJ_FRAMEKAT ");
                        sql.Append("  , NO_FRAME ");
                        sql.Append("  , NO_DUOSYADA ");
                        sql.Append("  , KB_TOKUSO ");
                        sql.Append("  , KB_TEITEN ");
                        sql.Append("  , KB_NENRYO ");
                        sql.Append("  , KB_MISSION ");
                        sql.Append("  , NO_SYAKEY ");
                        sql.Append("  , KB_MNTKEIYA ");
                        sql.Append("  , NO_EDABAN ");
                        sql.Append("  , NU_SOTEZERT ");
                        sql.Append("  , DD_MNTKIJUN ");
                        sql.Append("  , KB_LEASEKT ");
                        sql.Append("  , KB_MNTLSKEI ");
                        sql.Append("  , KB_JISYASAK ");
                        sql.Append("  , KB_JISYAMOT ");
                        sql.Append("  , NO_HOSYOKM ");
                        sql.Append("  , CD_KANRIKAI ");
                        sql.Append("  , DD_MASENCYO ");
                        sql.Append("  , KB_SYAMASSY ");
                        sql.Append("  , KB_SYAMASYO ");
                        sql.Append("  , KB_SYAMLIST ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , DT_JOHOSAKU ");
                        sql.Append("  , CD_JOHOSAKU ");
                        sql.Append("  , CD_KOSINSYA ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SYASYU ");
                        sql.Append("  , CD_SIYO1 ");
                        sql.Append("  , CD_SIYO2 ");
                        sql.Append("  , CD_SIYO3 ");
                        sql.Append("  , CD_SIYO4 ");
                        sql.Append("  , CD_SIYO5 ");
                        sql.Append("  , CD_SIYO6 ");
                        sql.Append("  , CD_SIYO7 ");
                        sql.Append("  , CD_SIYO8 ");
                        sql.Append("  , CD_SIYO9 ");
                        sql.Append("  , CD_SIYO10 ");
                        sql.Append("  , NO_SYOSYKNK ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ017M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        break;
                    case "TBAZ018M": // 車両付加DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , KJ_MEIGIME1 ");
                        sql.Append("  , KJ_MEIGIME2 ");
                        sql.Append("  , CD_MEIGIJU1 ");
                        sql.Append("  , CD_MEIGIJU2 ");
                        sql.Append("  , CD_MEIGIJU3 ");
                        sql.Append("  , CD_MEIGIJU4 ");
                        sql.Append("  , NO_MEIGIPOS ");
                        sql.Append("  , KJ_MEIGIJU1 ");
                        sql.Append("  , KJ_MEIGIJU2 ");
                        sql.Append("  , KJ_MEIGIJU3 ");
                        sql.Append("  , CD_SYOYUSYA ");
                        sql.Append("  , CD_KAINUSI ");
                        sql.Append("  , MJ_SIYOSYA ");
                        sql.Append("  , NO_CYUMON ");
                        sql.Append("  , CD_HANKAISY ");
                        sql.Append("  , CD_HANTENPO ");
                        sql.Append("  , CD_HANSTAFF ");
                        sql.Append("  , KB_CYUHOSYO ");
                        sql.Append("  , NO_CYUHOSYO ");
                        sql.Append("  , DD_CYUHOSYO ");
                        sql.Append("  , DD_CYUTOROK ");
                        sql.Append("  , KB_TATENIRA ");
                        sql.Append("  , KB_SYADM ");
                        sql.Append("  , KB_SYALIST ");
                        sql.Append("  , KB_SYATEL ");
                        sql.Append("  , KB_SYAEMAIL ");
                        sql.Append("  , MJ_SYASRIYU ");
                        sql.Append("  , KB_KAPKANSA ");
                        sql.Append("  , DD_KANSAIYO ");
                        sql.Append("  , KB_SJOKYO ");
                        sql.Append("  , DD_KANSAI ");
                        sql.Append("  , DD_SYASAISI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , KJ_KAINUSI ");
                        sql.Append("  , CD_MEIGIJU5 ");
                        sql.Append("  , DD_SAISINNK ");
                        sql.Append("  , NU_SAISINKM ");
                        sql.Append("  , CD_HOKGAISY ");
                        sql.Append("  , NO_SYOUKEN ");
                        sql.Append("  , NO_EDABAN ");
                        sql.Append("  , DD_HOKMANKI ");
                        sql.Append("  , KB_HUHO ");
                        sql.Append("  , NO_CYUHONO ");
                        sql.Append("  , DD_NOUSYA ");
                        sql.Append("  , CD_SYASAISI ");
                        sql.Append("  , KB_SYAKOTEI ");
                        sql.Append("  , NU_TIREZMFL ");
                        sql.Append("  , NU_TIREZMFR ");
                        sql.Append("  , NU_TIREZMRL ");
                        sql.Append("  , NU_TIREZMRR ");
                        sql.Append("  , NU_TIREZMSP ");
                        sql.Append("  , NU_BRAKZAFL ");
                        sql.Append("  , NU_BRAKZAFR ");
                        sql.Append("  , NU_BRAKZARL ");
                        sql.Append("  , NU_BRAKZARR ");
                        sql.Append("  , CD_IKANMHAN ");
                        sql.Append("  , CD_IKANSHAN ");
                        sql.Append("  , CD_IKANSTEN ");
                        sql.Append("  , DD_IKAN ");
                        sql.Append("  , CD_IKANSYRY ");
                        sql.Append("  , KB_IKANMUTE ");
                        sql.Append("  , KB_SYRYSKBT ");
                        sql.Append("  , DD_TIRENYU ");
                        sql.Append("  , NU_WINTIRFL ");
                        sql.Append("  , NU_WINTIRFR ");
                        sql.Append("  , NU_WINTIRRL ");
                        sql.Append("  , NU_WINTIRRR ");
                        sql.Append("  , DD_WINTIRNY ");
                        sql.Append("  , DD_BRAKZANY ");
                        sql.Append("  , KB_8NO ");
                        sql.Append("  , KB_TBFUTAUM ");
                        sql.Append("  , DD_TVHVHOSY ");
                        sql.Append("  , CD_UMISYRID ");
                        sql.Append("  , CD_RTEN ");
                        sql.Append("  , KB_RTENSYAR ");
                        sql.Append("  , CD_RSYRTOID ");
                        sql.Append("  , MJ_FMSEND ");
                        sql.Append("  , CD_OLDFMS ");
                        sql.Append("  , KB_SINITKYK ");
                        sql.Append("  , KB_KINTO ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ018M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        break;
                    case "TBAZ020M": // 車両メモDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , MJ_SYAMEMO1 ");
                        sql.Append("  , MJ_SYAMEMO2 ");
                        sql.Append("  , KB_SYAYOBI1 ");
                        sql.Append("  , KB_SYAYOBI2 ");
                        sql.Append("  , KB_SYAYOBI3 ");
                        sql.Append("  , KB_SYAYOBI4 ");
                        sql.Append("  , KB_SYAYOBI5 ");
                        sql.Append("  , KB_SYAYOBI6 ");
                        sql.Append("  , KB_SYAYOBI7 ");
                        sql.Append("  , KB_SYAYOBI8 ");
                        sql.Append("  , KB_SYAYOBI9 ");
                        sql.Append("  , KB_SYAYOB10 ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , KB_FREEST1 ");
                        sql.Append("  , KB_FREEST2 ");
                        sql.Append("  , KB_FREEST3 ");
                        sql.Append("  , KB_FREEST4 ");
                        sql.Append("  , KB_FREEST5 ");
                        sql.Append("  , KB_FREEST6 ");
                        sql.Append("  , KB_FREEST7 ");
                        sql.Append("  , KB_FREEST8 ");
                        sql.Append("  , KB_FREEST9 ");
                        sql.Append("  , KB_FREEST10 ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ020M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        break;
                    case "TBAZ086M": // CPO情報DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , NO_CYUMON ");
                        sql.Append("  , DD_CPOKISAN ");
                        sql.Append("  , CD_URITENPO ");
                        sql.Append("  , CD_21SYAMEI ");
                        sql.Append("  , MJ_FRAMEKAT ");
                        sql.Append("  , NO_FRAME ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , DD_CPOMPCYU ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBAZ086M ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        sql.Append("        , NO_CYUMON ");
                        break;
                    case "TBTEC00G": // 重要メモDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_ZYUYOMEM ");
                        sql.Append("  , MJ_ZYUYOMEM ");
                        sql.Append("  , DD_JYMTKYMD ");
                        sql.Append("  , TM_SAKUSEI ");
                        sql.Append("  , CD_WRITESTF ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC00G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_ZYUYOMEM ");
                        break;
                    case "TBTEC04G": // 顧客管理DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , KB_JITASYA ");
                        sql.Append("  , KN_ASYUKUME ");
                        sql.Append("  , NO_KEYTEL2 ");
                        sql.Append("  , NO_KEYTEL1 ");
                        sql.Append("  , NO_KEYTEL4 ");
                        sql.Append("  , KN_OKYAKUSE ");
                        sql.Append("  , KN_OKYAKUME ");
                        sql.Append("  , KJ_OKYAKUM1 ");
                        sql.Append("  , KJ_OKYAKUM2 ");
                        sql.Append("  , MJ_TANSYUKU ");
                        sql.Append("  , CD_JTODOFUK ");
                        sql.Append("  , CD_JSIKUGUN ");
                        sql.Append("  , CD_JTYOUSNA ");
                        sql.Append("  , CD_JKOAZA ");
                        sql.Append("  , CD_JEDABAN ");
                        sql.Append("  , NO_POST ");
                        sql.Append("  , KJ_JUSYOKJ1 ");
                        sql.Append("  , KJ_JUSYOKJ2 ");
                        sql.Append("  , KJ_JUSYOKJ3 ");
                        sql.Append("  , NO_TEL ");
                        sql.Append("  , CD_NAYOSESA ");
                        sql.Append("  , KB_KOTEIKYA ");
                        sql.Append("  , KB_KYASOBET ");
                        sql.Append("  , MJ_EMAIL1 ");
                        sql.Append("  , MJ_EMAIL2 ");
                        sql.Append("  , MJ_GAZOOML ");
                        sql.Append("  , NO_GAZOO ");
                        sql.Append("  , KB_KYAJYOSY ");
                        sql.Append("  , KB_KYAMASSY ");
                        sql.Append("  , KB_KYAMASYO ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC04G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        break;
                    case "TBTEC05G": // 車両管理DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , KB_JITASYA ");
                        sql.Append("  , MJ_KATASIKI ");
                        sql.Append("  , MJ_ENGINKAT ");
                        sql.Append("  , NO_SYADAI ");
                        sql.Append("  , MJ_FRAMEKAT ");
                        sql.Append("  , NO_FRAME ");
                        sql.Append("  , MJ_DUOSEIKI ");
                        sql.Append("  , NO_DUOSYADA ");
                        sql.Append("  , DD_SEISANTU ");
                        sql.Append("  , CD_COLOR ");
                        sql.Append("  , CD_TRIM ");
                        sql.Append("  , KB_MISSION ");
                        sql.Append("  , KB_OEM ");
                        sql.Append("  , KB_KYAJYOSY ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , KB_SINCYU ");
                        sql.Append("  , CD_MAKER ");
                        sql.Append("  , CD_21SYAMEI ");
                        sql.Append("  , MJ_SYAMEI ");
                        sql.Append("  , KB_GYOCYOK ");
                        sql.Append("  , DD_SYOTORO ");
                        sql.Append("  , DD_SYAKENMN ");
                        sql.Append("  , DD_CHUKOTRK ");
                        sql.Append("  , NU_CHUKOKM ");
                        sql.Append("  , DD_SAISINNK ");
                        sql.Append("  , NU_SINYKOKM ");
                        sql.Append("  , KB_SAISINNK ");
                        sql.Append("  , CD_SAISINNT ");
                        sql.Append("  , CD_HOKGAISY ");
                        sql.Append("  , NO_SYOUKEN ");
                        sql.Append("  , NO_EDABAN ");
                        sql.Append("  , DD_HOKMANKI ");
                        sql.Append("  , KB_SYAKOTEI ");
                        sql.Append("  , KB_SYASOBET ");
                        sql.Append("  , KB_CARDHAKO ");
                        sql.Append("  , KB_SYAMASSY ");
                        sql.Append("  , KB_SYAMASYO ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , KB_NYUKOKAT ");
                        sql.Append("  , CD_KONYKTAI ");
                        sql.Append("  , CD_SIYOBASH ");
                        sql.Append("  , CD_CALLFUKA ");
                        sql.Append("  , DD_CALLFUKT ");
                        sql.Append("  , DD_SYAZYOSK ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC05G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        break;
                    case "TBTEC08G": // J顧客付加DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , KB_SEIBETU ");
                        sql.Append("  , CD_GYOUSYU ");
                        sql.Append("  , CD_OGUTIGRP ");
                        sql.Append("  , CD_OGUTIKAI ");
                        sql.Append("  , CD_OGUTITEN ");
                        sql.Append("  , NO_KEITAI ");
                        sql.Append("  , NO_FAX ");
                        sql.Append("  , DD_SEINEN ");
                        sql.Append("  , DD_TANJYTUK ");
                        sql.Append("  , CD_SYOKUGYO ");
                        sql.Append("  , NO_TEL2 ");
                        sql.Append("  , CD_JTTENPO ");
                        sql.Append("  , CD_JTSTAFF ");
                        sql.Append("  , KJ_KINMUMEI ");
                        sql.Append("  , CD_KINOKYAK ");
                        sql.Append("  , NO_KINMUTEL ");
                        sql.Append("  , KJ_KINJUSY1 ");
                        sql.Append("  , KJ_KINJUSY2 ");
                        sql.Append("  , KJ_KINJUSY3 ");
                        sql.Append("  , KN_KINMUMEI ");
                        sql.Append("  , NO_KINMUFAX ");
                        sql.Append("  , CD_KINGYOSY ");
                        sql.Append("  , CD_KINJUSY1 ");
                        sql.Append("  , CD_KINJUSY2 ");
                        sql.Append("  , CD_KINJUSY3 ");
                        sql.Append("  , CD_KINJUSY4 ");
                        sql.Append("  , CD_KINJUSY5 ");
                        sql.Append("  , NO_KINMUPOS ");
                        sql.Append("  , CD_KINTERIT ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , KB_KYAHASEI ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC08G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        break;
                    case "TBTEC10G": // J家族DB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , NO_TABLE ");
                        sql.Append("  , KJ_SEIMEI ");
                        sql.Append("  , DD_SEINEN ");
                        sql.Append("  , CD_ZOKUGARA ");
                        sql.Append("  , KB_MENKYOUM ");
                        sql.Append("  , KB_SYOKUUMU ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC10G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , NO_TABLE ");
                        break;
                    case "TBTEC12G": // J車両メモDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_NORIKUSI ");
                        sql.Append("  , KB_NOSYASYU ");
                        sql.Append("  , CD_NOGYOTAI ");
                        sql.Append("  , NO_NOSEIRI ");
                        sql.Append("  , MJ_SYAMEMO1 ");
                        sql.Append("  , MJ_SYAMEMO2 ");
                        sql.Append("  , KB_SYAYOBI1 ");
                        sql.Append("  , KB_SYAYOBI2 ");
                        sql.Append("  , KB_SYAYOBI3 ");
                        sql.Append("  , KB_SYAYOBI4 ");
                        sql.Append("  , KB_SYAYOBI5 ");
                        sql.Append("  , KB_SYAYOBI6 ");
                        sql.Append("  , KB_SYAYOBI7 ");
                        sql.Append("  , KB_SYAYOBI8 ");
                        sql.Append("  , KB_SYAYOBI9 ");
                        sql.Append("  , KB_SYAYOB10 ");
                        sql.Append("  , KB_SFREEST1 ");
                        sql.Append("  , KB_SFREEST2 ");
                        sql.Append("  , KB_SFREEST3 ");
                        sql.Append("  , KB_SFREEST4 ");
                        sql.Append("  , KB_SFREEST5 ");
                        sql.Append("  , KB_SFREEST6 ");
                        sql.Append("  , KB_SFREEST7 ");
                        sql.Append("  , KB_SFREEST8 ");
                        sql.Append("  , KB_SFREEST9 ");
                        sql.Append("  , KB_SFREES10 ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC12G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        sql.Append("        , CD_NORIKUSI ");
                        sql.Append("        , KB_NOSYASYU ");
                        sql.Append("        , CD_NOGYOTAI ");
                        sql.Append("        , NO_NOSEIRI ");
                        break;
                    case "TBTEC13G": // J顧客メモDB
                        sql.Append("SELECT ");
                        sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                        sql.Append("  , CD_KAISYA ");
                        sql.Append("  , CD_OKYAKU ");
                        sql.Append("  , CD_SIRIAIKY ");
                        sql.Append("  , CD_KYAKANKE ");
                        sql.Append("  , CD_SIRIAISY ");
                        sql.Append("  , CD_SYAINKAN ");
                        sql.Append("  , MJ_KYAMEMO1 ");
                        sql.Append("  , MJ_KYAMEMO2 ");
                        sql.Append("  , CD_SYUMI1 ");
                        sql.Append("  , CD_SYUMI2 ");
                        sql.Append("  , KB_KYAYOBI1 ");
                        sql.Append("  , KB_KYAYOBI2 ");
                        sql.Append("  , KB_KYAYOBI3 ");
                        sql.Append("  , KB_KYAYOBI4 ");
                        sql.Append("  , KB_KYAYOBI5 ");
                        sql.Append("  , KB_KYAYOBI6 ");
                        sql.Append("  , KB_KYAYOBI7 ");
                        sql.Append("  , KB_KYAYOBI8 ");
                        sql.Append("  , KB_KYAYOBI9 ");
                        sql.Append("  , KB_KYAYOB10 ");
                        sql.Append("  , DD_JAFMANRY ");
                        sql.Append("  , DD_MENKYOKO ");
                        sql.Append("  , DD_KEKKON ");
                        sql.Append("  , DD_KYAYOBI1 ");
                        sql.Append("  , DD_KYAYOBI2 ");
                        sql.Append("  , DD_KYAYOBI3 ");
                        sql.Append("  , DD_KYAYOBI4 ");
                        sql.Append("  , DD_KYAYOBI5 ");
                        sql.Append("  , KB_KFREEST1 ");
                        sql.Append("  , KB_KFREEST2 ");
                        sql.Append("  , KB_KFREEST3 ");
                        sql.Append("  , KB_KFREEST4 ");
                        sql.Append("  , KB_KFREEST5 ");
                        sql.Append("  , SU_SYKAISAK ");
                        sql.Append("  , MJ_KYAKMEMF ");
                        sql.Append("  , MJ_KYAKMEM2 ");
                        sql.Append("  , KB_TOKKI ");
                        sql.Append("  , CD_TOKKIRIY ");
                        sql.Append("  , CD_KYUOKYAK ");
                        sql.Append("  , MJ_NAYOMASY ");
                        sql.Append("  , DT_SAKUSEI ");
                        sql.Append("  , DT_KOSIN ");
                        sql.Append("  , CD_SKSISYA ");
                        sql.Append("  , CD_KSNSYA ");
                        sql.Append("  , CD_SKSIAPP ");
                        sql.Append("  , CD_KSNAPP ");
                        sql.Append("  , SYSDATE AS TM_JIKKOU ");
                        sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                        sql.Append("  FROM TBTEC13G ");
                        sql.Append(" WHERE ");
                        sql.Append("   CD_KAISYA = :CD_KAISYA ");
                        sql.Append("   AND CD_OKYAKU = :CD_OKYAKU ");
                        sql.Append(" ORDER BY CD_HANBAITEN ");
                        sql.Append("        , CD_KAISYA ");
                        sql.Append("        , CD_OKYAKU ");
                        break;
                    default:
                        // 対象テーブルID以外の場合は空のSQLを返却
                        sql.Clear();
                        return sql.ToString();
                }

                // SQLパラメータ置換
                sql.Replace(":CD_HANBAITEN", $"'{this.HanbaitenCd}'");
                sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
                sql.Replace(":CD_OKYAKU", $"'{cdDcstmr}'");
                sql.Replace(":TM_TORIKOMI", $"TO_DATE('{mjDtTarget}', 'YYYY/MM/DD HH24:MI:SS')");
            }

            return sql.ToString();
        }

        /// <summary>
		/// 腹持ちテーブルの更新
		/// </summary>
        /// <param name="mergeSql">SQLテキスト</param>
		public void mergeWorkTable(string mergeSql)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.CommandText = mergeSql;
                // 実行
                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        /// 車両情報取得用SQLを生成する
        /// データ取得先：ai21レプリカDB_車両基本DB（TBAZ017M）／車両管理DB（TBTEC05G）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="cdNorikusi">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報取得用SQL</returns>
        public string CreateSqlForGetVehicleInfoForRefresh(
    string cdKaisya,
    string cdDcstmr,
    string cdNorikusi,
    string noSyasyuKb,
    string noGyotaiCd,
    string noSeiriNo)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT ");
            sql.Append("    CD_KAISYA ");
            sql.Append("  , CD_OKYAKU ");
            sql.Append("  , CD_NORIKUSI ");
            sql.Append("  , KB_NOSYASYU ");
            sql.Append("  , CD_NOGYOTAI ");
            sql.Append("  , NO_NOSEIRI ");
            sql.Append("  , MJ_FRAMEKAT ");
            sql.Append("  , NO_FRAME ");
            sql.Append("  FROM TBAZ017M ");
            sql.Append(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sql.Append("   AND CD_OKYAKU   = :CD_OKYAKU ");
            sql.Append("   AND CD_NORIKUSI = :CD_NORIKUSI ");
            sql.Append("   AND KB_NOSYASYU = :KB_NOSYASYU ");
            sql.Append("   AND CD_NOGYOTAI = :CD_NOGYOTAI ");
            sql.Append("   AND NO_NOSEIRI  = :NO_NOSEIRI ");
            sql.Append("UNION ");
            sql.Append("SELECT ");
            sql.Append("    CD_KAISYA ");
            sql.Append("  , CD_OKYAKU ");
            sql.Append("  , CD_NORIKUSI ");
            sql.Append("  , KB_NOSYASYU ");
            sql.Append("  , CD_NOGYOTAI ");
            sql.Append("  , NO_NOSEIRI ");
            sql.Append("  , MJ_FRAMEKAT ");
            sql.Append("  , NO_FRAME ");
            sql.Append("  FROM TBTEC05G ");
            sql.Append(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sql.Append("   AND CD_OKYAKU   = :CD_OKYAKU ");
            sql.Append("   AND CD_NORIKUSI = :CD_NORIKUSI ");
            sql.Append("   AND KB_NOSYASYU = :KB_NOSYASYU ");
            sql.Append("   AND CD_NOGYOTAI = :CD_NOGYOTAI ");
            sql.Append("   AND NO_NOSEIRI  = :NO_NOSEIRI ");

            // SQLパラメータ置換（ふりわけくんAPI用にリテラル化）
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
            string keyNoSeiriNo = string.IsNullOrEmpty(noSeiriNo) ? "" : noSeiriNo.PadLeft(4, '0');

            sql.Replace(":CD_OKYAKU", $"'{cdDcstmr}'");
            sql.Replace(":CD_NORIKUSI", $"'{cdNorikusi}'");
            sql.Replace(":KB_NOSYASYU", $"'{noSyasyuKb}'");
            sql.Replace(":CD_NOGYOTAI", $"'{keyNoGyotaiCd}'");  // 半角カナ変換
            sql.Replace(":NO_NOSEIRI", $"'{keyNoSeiriNo}'");   // 左0埋め

            return sql.ToString();
        }

        #region 来店通知用 腹持ち更新SQL生成(SQL(1)～(10))

        /// <summary>SQLリテラル用エスケープ（シングルクォート）</summary>
        private static string EscapeSqlLiteral(string value)
        {
            return value == null ? string.Empty : value.Replace("'", "''");
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(1)：1:1系統合取得SQLを生成する。<br/>
        /// TBTEC05G(車両管理ＤＢ)を駆動表とし、陸支コード変換(TBV0213M)・
        /// 顧客一覧取得・I/J判定(TBAZ000MのNULL判定)・抹消除外を内包する。<br/>
        /// 取得列は「テーブルID_列名」の別名。CD_HANBAITEN/TM_JIKKOUは制御列として付与し、
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="kjRikusim">登録NO陸支名称（生値。内部で全角SP右埋め4文字に編集）</param>
        /// <param name="noSyasyuKb">登録NO車種区分（半角SP右埋め3桁）</param>
        /// <param name="noGyotaiCd">登録NO業態コード（半角カナ変換済）</param>
        /// <param name="noSeiriNo">登録NO整理番号（0埋め4桁）</param>
        /// <param name="hanbaitenCd">販売店コード</param>
        /// <returns>SQL(1)テキスト</returns>
        public string CreateSqlForRaitenTutiSql01(
            string cdKaisya,
            string kjRikusim,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd)
        {
            // 陸支名称は全角スペース右埋め4文字（既存GetCdNorikusiByRikusimKjの編集仕様を踏襲）
            string keyRikusimKj = (kjRikusim + "　　　").Substring(0, 4);

            string esKai = EscapeSqlLiteral(cdKaisya);
            string esRik = EscapeSqlLiteral(keyRikusimKj);
            string esSya = EscapeSqlLiteral(noSyasyuKb);
            string esGyo = EscapeSqlLiteral(noGyotaiCd);
            string esSei = EscapeSqlLiteral(noSeiriNo);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("    /* 制御用列 */");
            sql.AppendLine("    CASE WHEN AZ0.CD_OKYAKU IS NOT NULL THEN 'I' ELSE 'J' END AS KBN_KYAKU");
            sql.AppendLine("  , TC05.CD_OKYAKU   AS KEY_CD_OKYAKU");
            sql.AppendLine("  , TC05.CD_NORIKUSI AS KEY_CD_NORIKUSI");
            sql.AppendLine($"  , '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("    /* ---- TBTEC05G（車両管理ＤＢ(駆動表)） ---- */");
            sql.AppendLine("  , TC05.CD_KAISYA AS TBTEC05G_CD_KAISYA");
            sql.AppendLine("  , TC05.CD_OKYAKU AS TBTEC05G_CD_OKYAKU");
            sql.AppendLine("  , TC05.CD_NORIKUSI AS TBTEC05G_CD_NORIKUSI");
            sql.AppendLine("  , TC05.KB_NOSYASYU AS TBTEC05G_KB_NOSYASYU");
            sql.AppendLine("  , TC05.CD_NOGYOTAI AS TBTEC05G_CD_NOGYOTAI");
            sql.AppendLine("  , TC05.NO_NOSEIRI AS TBTEC05G_NO_NOSEIRI");
            sql.AppendLine("  , TC05.KB_JITASYA AS TBTEC05G_KB_JITASYA");
            sql.AppendLine("  , TC05.MJ_KATASIKI AS TBTEC05G_MJ_KATASIKI");
            sql.AppendLine("  , TC05.MJ_ENGINKAT AS TBTEC05G_MJ_ENGINKAT");
            sql.AppendLine("  , TC05.NO_SYADAI AS TBTEC05G_NO_SYADAI");
            sql.AppendLine("  , TC05.MJ_FRAMEKAT AS TBTEC05G_MJ_FRAMEKAT");
            sql.AppendLine("  , TC05.NO_FRAME AS TBTEC05G_NO_FRAME");
            sql.AppendLine("  , TC05.MJ_DUOSEIKI AS TBTEC05G_MJ_DUOSEIKI");
            sql.AppendLine("  , TC05.NO_DUOSYADA AS TBTEC05G_NO_DUOSYADA");
            sql.AppendLine("  , TC05.DD_SEISANTU AS TBTEC05G_DD_SEISANTU");
            sql.AppendLine("  , TC05.CD_COLOR AS TBTEC05G_CD_COLOR");
            sql.AppendLine("  , TC05.CD_TRIM AS TBTEC05G_CD_TRIM");
            sql.AppendLine("  , TC05.KB_MISSION AS TBTEC05G_KB_MISSION");
            sql.AppendLine("  , TC05.KB_OEM AS TBTEC05G_KB_OEM");
            sql.AppendLine("  , TC05.KB_KYAJYOSY AS TBTEC05G_KB_KYAJYOSY");
            sql.AppendLine("  , TC05.CD_KYUOKYAK AS TBTEC05G_CD_KYUOKYAK");
            sql.AppendLine("  , TC05.KB_SINCYU AS TBTEC05G_KB_SINCYU");
            sql.AppendLine("  , TC05.CD_MAKER AS TBTEC05G_CD_MAKER");
            sql.AppendLine("  , TC05.CD_21SYAMEI AS TBTEC05G_CD_21SYAMEI");
            sql.AppendLine("  , TC05.MJ_SYAMEI AS TBTEC05G_MJ_SYAMEI");
            sql.AppendLine("  , TC05.KB_GYOCYOK AS TBTEC05G_KB_GYOCYOK");
            sql.AppendLine("  , TC05.DD_SYOTORO AS TBTEC05G_DD_SYOTORO");
            sql.AppendLine("  , TC05.DD_SYAKENMN AS TBTEC05G_DD_SYAKENMN");
            sql.AppendLine("  , TC05.DD_CHUKOTRK AS TBTEC05G_DD_CHUKOTRK");
            sql.AppendLine("  , TC05.NU_CHUKOKM AS TBTEC05G_NU_CHUKOKM");
            sql.AppendLine("  , TC05.DD_SAISINNK AS TBTEC05G_DD_SAISINNK");
            sql.AppendLine("  , TC05.NU_SINYKOKM AS TBTEC05G_NU_SINYKOKM");
            sql.AppendLine("  , TC05.KB_SAISINNK AS TBTEC05G_KB_SAISINNK");
            sql.AppendLine("  , TC05.CD_SAISINNT AS TBTEC05G_CD_SAISINNT");
            sql.AppendLine("  , TC05.CD_HOKGAISY AS TBTEC05G_CD_HOKGAISY");
            sql.AppendLine("  , TC05.NO_SYOUKEN AS TBTEC05G_NO_SYOUKEN");
            sql.AppendLine("  , TC05.NO_EDABAN AS TBTEC05G_NO_EDABAN");
            sql.AppendLine("  , TC05.DD_HOKMANKI AS TBTEC05G_DD_HOKMANKI");
            sql.AppendLine("  , TC05.KB_SYAKOTEI AS TBTEC05G_KB_SYAKOTEI");
            sql.AppendLine("  , TC05.KB_SYASOBET AS TBTEC05G_KB_SYASOBET");
            sql.AppendLine("  , TC05.KB_CARDHAKO AS TBTEC05G_KB_CARDHAKO");
            sql.AppendLine("  , TC05.KB_SYAMASSY AS TBTEC05G_KB_SYAMASSY");
            sql.AppendLine("  , TC05.KB_SYAMASYO AS TBTEC05G_KB_SYAMASYO");
            sql.AppendLine("  , TC05.MJ_NAYOMASY AS TBTEC05G_MJ_NAYOMASY");
            sql.AppendLine("  , TC05.KB_NYUKOKAT AS TBTEC05G_KB_NYUKOKAT");
            sql.AppendLine("  , TC05.CD_KONYKTAI AS TBTEC05G_CD_KONYKTAI");
            sql.AppendLine("  , TC05.CD_SIYOBASH AS TBTEC05G_CD_SIYOBASH");
            sql.AppendLine("  , TC05.CD_CALLFUKA AS TBTEC05G_CD_CALLFUKA");
            sql.AppendLine("  , TC05.DD_CALLFUKT AS TBTEC05G_DD_CALLFUKT");
            sql.AppendLine("  , TC05.DD_SYAZYOSK AS TBTEC05G_DD_SYAZYOSK");
            sql.AppendLine("  , TC05.DT_SAKUSEI AS TBTEC05G_DT_SAKUSEI");
            sql.AppendLine("  , TC05.DT_KOSIN AS TBTEC05G_DT_KOSIN");
            sql.AppendLine("  , TC05.CD_SKSISYA AS TBTEC05G_CD_SKSISYA");
            sql.AppendLine("  , TC05.CD_KSNSYA AS TBTEC05G_CD_KSNSYA");
            sql.AppendLine("  , TC05.CD_SKSIAPP AS TBTEC05G_CD_SKSIAPP");
            sql.AppendLine("  , TC05.CD_KSNAPP AS TBTEC05G_CD_KSNAPP");
            sql.AppendLine("    /* ---- TBTEC04G（顧客管理ＤＢ） ---- */");
            sql.AppendLine("  , TC04.CD_KAISYA AS TBTEC04G_CD_KAISYA");
            sql.AppendLine("  , TC04.CD_OKYAKU AS TBTEC04G_CD_OKYAKU");
            sql.AppendLine("  , TC04.KB_JITASYA AS TBTEC04G_KB_JITASYA");
            sql.AppendLine("  , TC04.KN_ASYUKUME AS TBTEC04G_KN_ASYUKUME");
            sql.AppendLine("  , TC04.NO_KEYTEL2 AS TBTEC04G_NO_KEYTEL2");
            sql.AppendLine("  , TC04.NO_KEYTEL1 AS TBTEC04G_NO_KEYTEL1");
            sql.AppendLine("  , TC04.NO_KEYTEL4 AS TBTEC04G_NO_KEYTEL4");
            sql.AppendLine("  , TC04.KN_OKYAKUSE AS TBTEC04G_KN_OKYAKUSE");
            sql.AppendLine("  , TC04.KN_OKYAKUME AS TBTEC04G_KN_OKYAKUME");
            sql.AppendLine("  , TC04.KJ_OKYAKUM1 AS TBTEC04G_KJ_OKYAKUM1");
            sql.AppendLine("  , TC04.KJ_OKYAKUM2 AS TBTEC04G_KJ_OKYAKUM2");
            sql.AppendLine("  , TC04.MJ_TANSYUKU AS TBTEC04G_MJ_TANSYUKU");
            sql.AppendLine("  , TC04.CD_JTODOFUK AS TBTEC04G_CD_JTODOFUK");
            sql.AppendLine("  , TC04.CD_JSIKUGUN AS TBTEC04G_CD_JSIKUGUN");
            sql.AppendLine("  , TC04.CD_JTYOUSNA AS TBTEC04G_CD_JTYOUSNA");
            sql.AppendLine("  , TC04.CD_JKOAZA AS TBTEC04G_CD_JKOAZA");
            sql.AppendLine("  , TC04.CD_JEDABAN AS TBTEC04G_CD_JEDABAN");
            sql.AppendLine("  , TC04.NO_POST AS TBTEC04G_NO_POST");
            sql.AppendLine("  , TC04.KJ_JUSYOKJ1 AS TBTEC04G_KJ_JUSYOKJ1");
            sql.AppendLine("  , TC04.KJ_JUSYOKJ2 AS TBTEC04G_KJ_JUSYOKJ2");
            sql.AppendLine("  , TC04.KJ_JUSYOKJ3 AS TBTEC04G_KJ_JUSYOKJ3");
            sql.AppendLine("  , TC04.NO_TEL AS TBTEC04G_NO_TEL");
            sql.AppendLine("  , TC04.CD_NAYOSESA AS TBTEC04G_CD_NAYOSESA");
            sql.AppendLine("  , TC04.KB_KOTEIKYA AS TBTEC04G_KB_KOTEIKYA");
            sql.AppendLine("  , TC04.KB_KYASOBET AS TBTEC04G_KB_KYASOBET");
            sql.AppendLine("  , TC04.MJ_EMAIL1 AS TBTEC04G_MJ_EMAIL1");
            sql.AppendLine("  , TC04.MJ_EMAIL2 AS TBTEC04G_MJ_EMAIL2");
            sql.AppendLine("  , TC04.MJ_GAZOOML AS TBTEC04G_MJ_GAZOOML");
            sql.AppendLine("  , TC04.NO_GAZOO AS TBTEC04G_NO_GAZOO");
            sql.AppendLine("  , TC04.KB_KYAJYOSY AS TBTEC04G_KB_KYAJYOSY");
            sql.AppendLine("  , TC04.KB_KYAMASSY AS TBTEC04G_KB_KYAMASSY");
            sql.AppendLine("  , TC04.KB_KYAMASYO AS TBTEC04G_KB_KYAMASYO");
            sql.AppendLine("  , TC04.MJ_NAYOMASY AS TBTEC04G_MJ_NAYOMASY");
            sql.AppendLine("  , TC04.DT_SAKUSEI AS TBTEC04G_DT_SAKUSEI");
            sql.AppendLine("  , TC04.DT_KOSIN AS TBTEC04G_DT_KOSIN");
            sql.AppendLine("  , TC04.CD_SKSISYA AS TBTEC04G_CD_SKSISYA");
            sql.AppendLine("  , TC04.CD_KSNSYA AS TBTEC04G_CD_KSNSYA");
            sql.AppendLine("  , TC04.CD_SKSIAPP AS TBTEC04G_CD_SKSIAPP");
            sql.AppendLine("  , TC04.CD_KSNAPP AS TBTEC04G_CD_KSNAPP");
            sql.AppendLine("    /* ---- TBTEC08G（J顧客付加ＤＢ） ---- */");
            sql.AppendLine("  , TC08.CD_KAISYA AS TBTEC08G_CD_KAISYA");
            sql.AppendLine("  , TC08.CD_OKYAKU AS TBTEC08G_CD_OKYAKU");
            sql.AppendLine("  , TC08.KB_SEIBETU AS TBTEC08G_KB_SEIBETU");
            sql.AppendLine("  , TC08.CD_GYOUSYU AS TBTEC08G_CD_GYOUSYU");
            sql.AppendLine("  , TC08.CD_OGUTIGRP AS TBTEC08G_CD_OGUTIGRP");
            sql.AppendLine("  , TC08.CD_OGUTIKAI AS TBTEC08G_CD_OGUTIKAI");
            sql.AppendLine("  , TC08.CD_OGUTITEN AS TBTEC08G_CD_OGUTITEN");
            sql.AppendLine("  , TC08.NO_KEITAI AS TBTEC08G_NO_KEITAI");
            sql.AppendLine("  , TC08.NO_FAX AS TBTEC08G_NO_FAX");
            sql.AppendLine("  , TC08.DD_SEINEN AS TBTEC08G_DD_SEINEN");
            sql.AppendLine("  , TC08.DD_TANJYTUK AS TBTEC08G_DD_TANJYTUK");
            sql.AppendLine("  , TC08.CD_SYOKUGYO AS TBTEC08G_CD_SYOKUGYO");
            sql.AppendLine("  , TC08.NO_TEL2 AS TBTEC08G_NO_TEL2");
            sql.AppendLine("  , TC08.CD_JTTENPO AS TBTEC08G_CD_JTTENPO");
            sql.AppendLine("  , TC08.CD_JTSTAFF AS TBTEC08G_CD_JTSTAFF");
            sql.AppendLine("  , TC08.KJ_KINMUMEI AS TBTEC08G_KJ_KINMUMEI");
            sql.AppendLine("  , TC08.CD_KINOKYAK AS TBTEC08G_CD_KINOKYAK");
            sql.AppendLine("  , TC08.NO_KINMUTEL AS TBTEC08G_NO_KINMUTEL");
            sql.AppendLine("  , TC08.KJ_KINJUSY1 AS TBTEC08G_KJ_KINJUSY1");
            sql.AppendLine("  , TC08.KJ_KINJUSY2 AS TBTEC08G_KJ_KINJUSY2");
            sql.AppendLine("  , TC08.KJ_KINJUSY3 AS TBTEC08G_KJ_KINJUSY3");
            sql.AppendLine("  , TC08.KN_KINMUMEI AS TBTEC08G_KN_KINMUMEI");
            sql.AppendLine("  , TC08.NO_KINMUFAX AS TBTEC08G_NO_KINMUFAX");
            sql.AppendLine("  , TC08.CD_KINGYOSY AS TBTEC08G_CD_KINGYOSY");
            sql.AppendLine("  , TC08.CD_KINJUSY1 AS TBTEC08G_CD_KINJUSY1");
            sql.AppendLine("  , TC08.CD_KINJUSY2 AS TBTEC08G_CD_KINJUSY2");
            sql.AppendLine("  , TC08.CD_KINJUSY3 AS TBTEC08G_CD_KINJUSY3");
            sql.AppendLine("  , TC08.CD_KINJUSY4 AS TBTEC08G_CD_KINJUSY4");
            sql.AppendLine("  , TC08.CD_KINJUSY5 AS TBTEC08G_CD_KINJUSY5");
            sql.AppendLine("  , TC08.NO_KINMUPOS AS TBTEC08G_NO_KINMUPOS");
            sql.AppendLine("  , TC08.CD_KINTERIT AS TBTEC08G_CD_KINTERIT");
            sql.AppendLine("  , TC08.CD_KYUOKYAK AS TBTEC08G_CD_KYUOKYAK");
            sql.AppendLine("  , TC08.MJ_NAYOMASY AS TBTEC08G_MJ_NAYOMASY");
            sql.AppendLine("  , TC08.KB_KYAHASEI AS TBTEC08G_KB_KYAHASEI");
            sql.AppendLine("  , TC08.DT_SAKUSEI AS TBTEC08G_DT_SAKUSEI");
            sql.AppendLine("  , TC08.DT_KOSIN AS TBTEC08G_DT_KOSIN");
            sql.AppendLine("  , TC08.CD_SKSISYA AS TBTEC08G_CD_SKSISYA");
            sql.AppendLine("  , TC08.CD_KSNSYA AS TBTEC08G_CD_KSNSYA");
            sql.AppendLine("  , TC08.CD_SKSIAPP AS TBTEC08G_CD_SKSIAPP");
            sql.AppendLine("  , TC08.CD_KSNAPP AS TBTEC08G_CD_KSNAPP");
            sql.AppendLine("    /* ---- TBTEC13G（Ｊ顧客メモＤＢ） ---- */");
            sql.AppendLine("  , TC13.CD_KAISYA AS TBTEC13G_CD_KAISYA");
            sql.AppendLine("  , TC13.CD_OKYAKU AS TBTEC13G_CD_OKYAKU");
            sql.AppendLine("  , TC13.CD_SIRIAIKY AS TBTEC13G_CD_SIRIAIKY");
            sql.AppendLine("  , TC13.CD_KYAKANKE AS TBTEC13G_CD_KYAKANKE");
            sql.AppendLine("  , TC13.CD_SIRIAISY AS TBTEC13G_CD_SIRIAISY");
            sql.AppendLine("  , TC13.CD_SYAINKAN AS TBTEC13G_CD_SYAINKAN");
            sql.AppendLine("  , TC13.MJ_KYAMEMO1 AS TBTEC13G_MJ_KYAMEMO1");
            sql.AppendLine("  , TC13.MJ_KYAMEMO2 AS TBTEC13G_MJ_KYAMEMO2");
            sql.AppendLine("  , TC13.CD_SYUMI1 AS TBTEC13G_CD_SYUMI1");
            sql.AppendLine("  , TC13.CD_SYUMI2 AS TBTEC13G_CD_SYUMI2");
            sql.AppendLine("  , TC13.KB_KYAYOBI1 AS TBTEC13G_KB_KYAYOBI1");
            sql.AppendLine("  , TC13.KB_KYAYOBI2 AS TBTEC13G_KB_KYAYOBI2");
            sql.AppendLine("  , TC13.KB_KYAYOBI3 AS TBTEC13G_KB_KYAYOBI3");
            sql.AppendLine("  , TC13.KB_KYAYOBI4 AS TBTEC13G_KB_KYAYOBI4");
            sql.AppendLine("  , TC13.KB_KYAYOBI5 AS TBTEC13G_KB_KYAYOBI5");
            sql.AppendLine("  , TC13.KB_KYAYOBI6 AS TBTEC13G_KB_KYAYOBI6");
            sql.AppendLine("  , TC13.KB_KYAYOBI7 AS TBTEC13G_KB_KYAYOBI7");
            sql.AppendLine("  , TC13.KB_KYAYOBI8 AS TBTEC13G_KB_KYAYOBI8");
            sql.AppendLine("  , TC13.KB_KYAYOBI9 AS TBTEC13G_KB_KYAYOBI9");
            sql.AppendLine("  , TC13.KB_KYAYOB10 AS TBTEC13G_KB_KYAYOB10");
            sql.AppendLine("  , TC13.DD_JAFMANRY AS TBTEC13G_DD_JAFMANRY");
            sql.AppendLine("  , TC13.DD_MENKYOKO AS TBTEC13G_DD_MENKYOKO");
            sql.AppendLine("  , TC13.DD_KEKKON AS TBTEC13G_DD_KEKKON");
            sql.AppendLine("  , TC13.DD_KYAYOBI1 AS TBTEC13G_DD_KYAYOBI1");
            sql.AppendLine("  , TC13.DD_KYAYOBI2 AS TBTEC13G_DD_KYAYOBI2");
            sql.AppendLine("  , TC13.DD_KYAYOBI3 AS TBTEC13G_DD_KYAYOBI3");
            sql.AppendLine("  , TC13.DD_KYAYOBI4 AS TBTEC13G_DD_KYAYOBI4");
            sql.AppendLine("  , TC13.DD_KYAYOBI5 AS TBTEC13G_DD_KYAYOBI5");
            sql.AppendLine("  , TC13.KB_KFREEST1 AS TBTEC13G_KB_KFREEST1");
            sql.AppendLine("  , TC13.KB_KFREEST2 AS TBTEC13G_KB_KFREEST2");
            sql.AppendLine("  , TC13.KB_KFREEST3 AS TBTEC13G_KB_KFREEST3");
            sql.AppendLine("  , TC13.KB_KFREEST4 AS TBTEC13G_KB_KFREEST4");
            sql.AppendLine("  , TC13.KB_KFREEST5 AS TBTEC13G_KB_KFREEST5");
            sql.AppendLine("  , TC13.SU_SYKAISAK AS TBTEC13G_SU_SYKAISAK");
            sql.AppendLine("  , TC13.MJ_KYAKMEMF AS TBTEC13G_MJ_KYAKMEMF");
            sql.AppendLine("  , TC13.MJ_KYAKMEM2 AS TBTEC13G_MJ_KYAKMEM2");
            sql.AppendLine("  , TC13.KB_TOKKI AS TBTEC13G_KB_TOKKI");
            sql.AppendLine("  , TC13.CD_TOKKIRIY AS TBTEC13G_CD_TOKKIRIY");
            sql.AppendLine("  , TC13.CD_KYUOKYAK AS TBTEC13G_CD_KYUOKYAK");
            sql.AppendLine("  , TC13.MJ_NAYOMASY AS TBTEC13G_MJ_NAYOMASY");
            sql.AppendLine("  , TC13.DT_SAKUSEI AS TBTEC13G_DT_SAKUSEI");
            sql.AppendLine("  , TC13.DT_KOSIN AS TBTEC13G_DT_KOSIN");
            sql.AppendLine("  , TC13.CD_SKSISYA AS TBTEC13G_CD_SKSISYA");
            sql.AppendLine("  , TC13.CD_KSNSYA AS TBTEC13G_CD_KSNSYA");
            sql.AppendLine("  , TC13.CD_SKSIAPP AS TBTEC13G_CD_SKSIAPP");
            sql.AppendLine("  , TC13.CD_KSNAPP AS TBTEC13G_CD_KSNAPP");
            sql.AppendLine("    /* ---- TBTEC12G（Ｊ車両メモＤＢ） ---- */");
            sql.AppendLine("  , TC12.CD_KAISYA AS TBTEC12G_CD_KAISYA");
            sql.AppendLine("  , TC12.CD_OKYAKU AS TBTEC12G_CD_OKYAKU");
            sql.AppendLine("  , TC12.CD_NORIKUSI AS TBTEC12G_CD_NORIKUSI");
            sql.AppendLine("  , TC12.KB_NOSYASYU AS TBTEC12G_KB_NOSYASYU");
            sql.AppendLine("  , TC12.CD_NOGYOTAI AS TBTEC12G_CD_NOGYOTAI");
            sql.AppendLine("  , TC12.NO_NOSEIRI AS TBTEC12G_NO_NOSEIRI");
            sql.AppendLine("  , TC12.MJ_SYAMEMO1 AS TBTEC12G_MJ_SYAMEMO1");
            sql.AppendLine("  , TC12.MJ_SYAMEMO2 AS TBTEC12G_MJ_SYAMEMO2");
            sql.AppendLine("  , TC12.KB_SYAYOBI1 AS TBTEC12G_KB_SYAYOBI1");
            sql.AppendLine("  , TC12.KB_SYAYOBI2 AS TBTEC12G_KB_SYAYOBI2");
            sql.AppendLine("  , TC12.KB_SYAYOBI3 AS TBTEC12G_KB_SYAYOBI3");
            sql.AppendLine("  , TC12.KB_SYAYOBI4 AS TBTEC12G_KB_SYAYOBI4");
            sql.AppendLine("  , TC12.KB_SYAYOBI5 AS TBTEC12G_KB_SYAYOBI5");
            sql.AppendLine("  , TC12.KB_SYAYOBI6 AS TBTEC12G_KB_SYAYOBI6");
            sql.AppendLine("  , TC12.KB_SYAYOBI7 AS TBTEC12G_KB_SYAYOBI7");
            sql.AppendLine("  , TC12.KB_SYAYOBI8 AS TBTEC12G_KB_SYAYOBI8");
            sql.AppendLine("  , TC12.KB_SYAYOBI9 AS TBTEC12G_KB_SYAYOBI9");
            sql.AppendLine("  , TC12.KB_SYAYOB10 AS TBTEC12G_KB_SYAYOB10");
            sql.AppendLine("  , TC12.KB_SFREEST1 AS TBTEC12G_KB_SFREEST1");
            sql.AppendLine("  , TC12.KB_SFREEST2 AS TBTEC12G_KB_SFREEST2");
            sql.AppendLine("  , TC12.KB_SFREEST3 AS TBTEC12G_KB_SFREEST3");
            sql.AppendLine("  , TC12.KB_SFREEST4 AS TBTEC12G_KB_SFREEST4");
            sql.AppendLine("  , TC12.KB_SFREEST5 AS TBTEC12G_KB_SFREEST5");
            sql.AppendLine("  , TC12.KB_SFREEST6 AS TBTEC12G_KB_SFREEST6");
            sql.AppendLine("  , TC12.KB_SFREEST7 AS TBTEC12G_KB_SFREEST7");
            sql.AppendLine("  , TC12.KB_SFREEST8 AS TBTEC12G_KB_SFREEST8");
            sql.AppendLine("  , TC12.KB_SFREEST9 AS TBTEC12G_KB_SFREEST9");
            sql.AppendLine("  , TC12.KB_SFREES10 AS TBTEC12G_KB_SFREES10");
            sql.AppendLine("  , TC12.CD_KYUOKYAK AS TBTEC12G_CD_KYUOKYAK");
            sql.AppendLine("  , TC12.MJ_NAYOMASY AS TBTEC12G_MJ_NAYOMASY");
            sql.AppendLine("  , TC12.DT_SAKUSEI AS TBTEC12G_DT_SAKUSEI");
            sql.AppendLine("  , TC12.DT_KOSIN AS TBTEC12G_DT_KOSIN");
            sql.AppendLine("  , TC12.CD_SKSISYA AS TBTEC12G_CD_SKSISYA");
            sql.AppendLine("  , TC12.CD_KSNSYA AS TBTEC12G_CD_KSNSYA");
            sql.AppendLine("  , TC12.CD_SKSIAPP AS TBTEC12G_CD_SKSIAPP");
            sql.AppendLine("  , TC12.CD_KSNAPP AS TBTEC12G_CD_KSNAPP");
            sql.AppendLine("    /* ---- TBAZ017M（車両基本ＤＢ） ---- */");
            sql.AppendLine("  , AZ17.CD_KAISYA AS TBAZ017M_CD_KAISYA");
            sql.AppendLine("  , AZ17.CD_OKYAKU AS TBAZ017M_CD_OKYAKU");
            sql.AppendLine("  , AZ17.CD_NORIKUSI AS TBAZ017M_CD_NORIKUSI");
            sql.AppendLine("  , AZ17.KB_NOSYASYU AS TBAZ017M_KB_NOSYASYU");
            sql.AppendLine("  , AZ17.CD_NOGYOTAI AS TBAZ017M_CD_NOGYOTAI");
            sql.AppendLine("  , AZ17.NO_NOSEIRI AS TBAZ017M_NO_NOSEIRI");
            sql.AppendLine("  , AZ17.KB_KEI AS TBAZ017M_KB_KEI");
            sql.AppendLine("  , AZ17.KB_SYASYU AS TBAZ017M_KB_SYASYU");
            sql.AppendLine("  , AZ17.CD_MAKER AS TBAZ017M_CD_MAKER");
            sql.AppendLine("  , AZ17.MJ_HAIGASU AS TBAZ017M_MJ_HAIGASU");
            sql.AppendLine("  , AZ17.MJ_KATASIKI AS TBAZ017M_MJ_KATASIKI");
            sql.AppendLine("  , AZ17.MJ_DUOSEIKI AS TBAZ017M_MJ_DUOSEIKI");
            sql.AppendLine("  , AZ17.MJ_ENGINKAT AS TBAZ017M_MJ_ENGINKAT");
            sql.AppendLine("  , AZ17.NO_KATARUIB AS TBAZ017M_NO_KATARUIB");
            sql.AppendLine("  , AZ17.CD_21SYAMEI AS TBAZ017M_CD_21SYAMEI");
            sql.AppendLine("  , AZ17.MJ_SYAMEI AS TBAZ017M_MJ_SYAMEI");
            sql.AppendLine("  , AZ17.CD_COLOR AS TBAZ017M_CD_COLOR");
            sql.AppendLine("  , AZ17.CD_TRIM AS TBAZ017M_CD_TRIM");
            sql.AppendLine("  , AZ17.KB_SINCYU AS TBAZ017M_KB_SINCYU");
            sql.AppendLine("  , AZ17.KB_GYOCYOK AS TBAZ017M_KB_GYOCYOK");
            sql.AppendLine("  , AZ17.KB_JYOUTORA AS TBAZ017M_KB_JYOUTORA");
            sql.AppendLine("  , AZ17.KB_YOTO AS TBAZ017M_KB_YOTO");
            sql.AppendLine("  , AZ17.KB_OEM AS TBAZ017M_KB_OEM");
            sql.AppendLine("  , AZ17.KB_JURYO AS TBAZ017M_KB_JURYO");
            sql.AppendLine("  , AZ17.DD_SEISANTU AS TBAZ017M_DD_SEISANTU");
            sql.AppendLine("  , AZ17.DD_SYODOTOR AS TBAZ017M_DD_SYODOTOR");
            sql.AppendLine("  , AZ17.DD_SYKNMANR AS TBAZ017M_DD_SYKNMANR");
            sql.AppendLine("  , AZ17.DD_SYKNTUKI AS TBAZ017M_DD_SYKNTUKI");
            sql.AppendLine("  , AZ17.NO_SYKNKIKA AS TBAZ017M_NO_SYKNKIKA");
            sql.AppendLine("  , AZ17.MJ_FRAMEKAT AS TBAZ017M_MJ_FRAMEKAT");
            sql.AppendLine("  , AZ17.NO_FRAME AS TBAZ017M_NO_FRAME");
            sql.AppendLine("  , AZ17.NO_DUOSYADA AS TBAZ017M_NO_DUOSYADA");
            sql.AppendLine("  , AZ17.KB_TOKUSO AS TBAZ017M_KB_TOKUSO");
            sql.AppendLine("  , AZ17.KB_TEITEN AS TBAZ017M_KB_TEITEN");
            sql.AppendLine("  , AZ17.KB_NENRYO AS TBAZ017M_KB_NENRYO");
            sql.AppendLine("  , AZ17.KB_MISSION AS TBAZ017M_KB_MISSION");
            sql.AppendLine("  , AZ17.NO_SYAKEY AS TBAZ017M_NO_SYAKEY");
            sql.AppendLine("  , AZ17.KB_MNTKEIYA AS TBAZ017M_KB_MNTKEIYA");
            sql.AppendLine("  , AZ17.NO_EDABAN AS TBAZ017M_NO_EDABAN");
            sql.AppendLine("  , AZ17.NU_SOTEZERT AS TBAZ017M_NU_SOTEZERT");
            sql.AppendLine("  , AZ17.DD_MNTKIJUN AS TBAZ017M_DD_MNTKIJUN");
            sql.AppendLine("  , AZ17.KB_LEASEKT AS TBAZ017M_KB_LEASEKT");
            sql.AppendLine("  , AZ17.KB_MNTLSKEI AS TBAZ017M_KB_MNTLSKEI");
            sql.AppendLine("  , AZ17.KB_JISYASAK AS TBAZ017M_KB_JISYASAK");
            sql.AppendLine("  , AZ17.KB_JISYAMOT AS TBAZ017M_KB_JISYAMOT");
            sql.AppendLine("  , AZ17.NO_HOSYOKM AS TBAZ017M_NO_HOSYOKM");
            sql.AppendLine("  , AZ17.CD_KANRIKAI AS TBAZ017M_CD_KANRIKAI");
            sql.AppendLine("  , AZ17.DD_MASENCYO AS TBAZ017M_DD_MASENCYO");
            sql.AppendLine("  , AZ17.KB_SYAMASSY AS TBAZ017M_KB_SYAMASSY");
            sql.AppendLine("  , AZ17.KB_SYAMASYO AS TBAZ017M_KB_SYAMASYO");
            sql.AppendLine("  , AZ17.KB_SYAMLIST AS TBAZ017M_KB_SYAMLIST");
            sql.AppendLine("  , AZ17.CD_KYUOKYAK AS TBAZ017M_CD_KYUOKYAK");
            sql.AppendLine("  , AZ17.DT_JOHOSAKU AS TBAZ017M_DT_JOHOSAKU");
            sql.AppendLine("  , AZ17.CD_JOHOSAKU AS TBAZ017M_CD_JOHOSAKU");
            sql.AppendLine("  , AZ17.CD_KOSINSYA AS TBAZ017M_CD_KOSINSYA");
            sql.AppendLine("  , AZ17.DT_KOSIN AS TBAZ017M_DT_KOSIN");
            sql.AppendLine("  , AZ17.CD_SYASYU AS TBAZ017M_CD_SYASYU");
            sql.AppendLine("  , AZ17.CD_SIYO1 AS TBAZ017M_CD_SIYO1");
            sql.AppendLine("  , AZ17.CD_SIYO2 AS TBAZ017M_CD_SIYO2");
            sql.AppendLine("  , AZ17.CD_SIYO3 AS TBAZ017M_CD_SIYO3");
            sql.AppendLine("  , AZ17.CD_SIYO4 AS TBAZ017M_CD_SIYO4");
            sql.AppendLine("  , AZ17.CD_SIYO5 AS TBAZ017M_CD_SIYO5");
            sql.AppendLine("  , AZ17.CD_SIYO6 AS TBAZ017M_CD_SIYO6");
            sql.AppendLine("  , AZ17.CD_SIYO7 AS TBAZ017M_CD_SIYO7");
            sql.AppendLine("  , AZ17.CD_SIYO8 AS TBAZ017M_CD_SIYO8");
            sql.AppendLine("  , AZ17.CD_SIYO9 AS TBAZ017M_CD_SIYO9");
            sql.AppendLine("  , AZ17.CD_SIYO10 AS TBAZ017M_CD_SIYO10");
            sql.AppendLine("  , AZ17.NO_SYOSYKNK AS TBAZ017M_NO_SYOSYKNK");
            sql.AppendLine("    /* ---- TBAZ018M（車両付加ＤＢ） ---- */");
            sql.AppendLine("  , AZ18.CD_KAISYA AS TBAZ018M_CD_KAISYA");
            sql.AppendLine("  , AZ18.CD_OKYAKU AS TBAZ018M_CD_OKYAKU");
            sql.AppendLine("  , AZ18.CD_NORIKUSI AS TBAZ018M_CD_NORIKUSI");
            sql.AppendLine("  , AZ18.KB_NOSYASYU AS TBAZ018M_KB_NOSYASYU");
            sql.AppendLine("  , AZ18.CD_NOGYOTAI AS TBAZ018M_CD_NOGYOTAI");
            sql.AppendLine("  , AZ18.NO_NOSEIRI AS TBAZ018M_NO_NOSEIRI");
            sql.AppendLine("  , AZ18.KJ_MEIGIME1 AS TBAZ018M_KJ_MEIGIME1");
            sql.AppendLine("  , AZ18.KJ_MEIGIME2 AS TBAZ018M_KJ_MEIGIME2");
            sql.AppendLine("  , AZ18.CD_MEIGIJU1 AS TBAZ018M_CD_MEIGIJU1");
            sql.AppendLine("  , AZ18.CD_MEIGIJU2 AS TBAZ018M_CD_MEIGIJU2");
            sql.AppendLine("  , AZ18.CD_MEIGIJU3 AS TBAZ018M_CD_MEIGIJU3");
            sql.AppendLine("  , AZ18.CD_MEIGIJU4 AS TBAZ018M_CD_MEIGIJU4");
            sql.AppendLine("  , AZ18.NO_MEIGIPOS AS TBAZ018M_NO_MEIGIPOS");
            sql.AppendLine("  , AZ18.KJ_MEIGIJU1 AS TBAZ018M_KJ_MEIGIJU1");
            sql.AppendLine("  , AZ18.KJ_MEIGIJU2 AS TBAZ018M_KJ_MEIGIJU2");
            sql.AppendLine("  , AZ18.KJ_MEIGIJU3 AS TBAZ018M_KJ_MEIGIJU3");
            sql.AppendLine("  , AZ18.CD_SYOYUSYA AS TBAZ018M_CD_SYOYUSYA");
            sql.AppendLine("  , AZ18.CD_KAINUSI AS TBAZ018M_CD_KAINUSI");
            sql.AppendLine("  , AZ18.MJ_SIYOSYA AS TBAZ018M_MJ_SIYOSYA");
            sql.AppendLine("  , AZ18.NO_CYUMON AS TBAZ018M_NO_CYUMON");
            sql.AppendLine("  , AZ18.CD_HANKAISY AS TBAZ018M_CD_HANKAISY");
            sql.AppendLine("  , AZ18.CD_HANTENPO AS TBAZ018M_CD_HANTENPO");
            sql.AppendLine("  , AZ18.CD_HANSTAFF AS TBAZ018M_CD_HANSTAFF");
            sql.AppendLine("  , AZ18.KB_CYUHOSYO AS TBAZ018M_KB_CYUHOSYO");
            sql.AppendLine("  , AZ18.NO_CYUHOSYO AS TBAZ018M_NO_CYUHOSYO");
            sql.AppendLine("  , AZ18.DD_CYUHOSYO AS TBAZ018M_DD_CYUHOSYO");
            sql.AppendLine("  , AZ18.DD_CYUTOROK AS TBAZ018M_DD_CYUTOROK");
            sql.AppendLine("  , AZ18.KB_TATENIRA AS TBAZ018M_KB_TATENIRA");
            sql.AppendLine("  , AZ18.KB_SYADM AS TBAZ018M_KB_SYADM");
            sql.AppendLine("  , AZ18.KB_SYALIST AS TBAZ018M_KB_SYALIST");
            sql.AppendLine("  , AZ18.KB_SYATEL AS TBAZ018M_KB_SYATEL");
            sql.AppendLine("  , AZ18.KB_SYAEMAIL AS TBAZ018M_KB_SYAEMAIL");
            sql.AppendLine("  , AZ18.MJ_SYASRIYU AS TBAZ018M_MJ_SYASRIYU");
            sql.AppendLine("  , AZ18.KB_KAPKANSA AS TBAZ018M_KB_KAPKANSA");
            sql.AppendLine("  , AZ18.DD_KANSAIYO AS TBAZ018M_DD_KANSAIYO");
            sql.AppendLine("  , AZ18.KB_SJOKYO AS TBAZ018M_KB_SJOKYO");
            sql.AppendLine("  , AZ18.DD_KANSAI AS TBAZ018M_DD_KANSAI");
            sql.AppendLine("  , AZ18.DD_SYASAISI AS TBAZ018M_DD_SYASAISI");
            sql.AppendLine("  , AZ18.DT_KOSIN AS TBAZ018M_DT_KOSIN");
            sql.AppendLine("  , AZ18.KJ_KAINUSI AS TBAZ018M_KJ_KAINUSI");
            sql.AppendLine("  , AZ18.CD_MEIGIJU5 AS TBAZ018M_CD_MEIGIJU5");
            sql.AppendLine("  , AZ18.DD_SAISINNK AS TBAZ018M_DD_SAISINNK");
            sql.AppendLine("  , AZ18.NU_SAISINKM AS TBAZ018M_NU_SAISINKM");
            sql.AppendLine("  , AZ18.CD_HOKGAISY AS TBAZ018M_CD_HOKGAISY");
            sql.AppendLine("  , AZ18.NO_SYOUKEN AS TBAZ018M_NO_SYOUKEN");
            sql.AppendLine("  , AZ18.NO_EDABAN AS TBAZ018M_NO_EDABAN");
            sql.AppendLine("  , AZ18.DD_HOKMANKI AS TBAZ018M_DD_HOKMANKI");
            sql.AppendLine("  , AZ18.KB_HUHO AS TBAZ018M_KB_HUHO");
            sql.AppendLine("  , AZ18.NO_CYUHONO AS TBAZ018M_NO_CYUHONO");
            sql.AppendLine("  , AZ18.DD_NOUSYA AS TBAZ018M_DD_NOUSYA");
            sql.AppendLine("  , AZ18.CD_SYASAISI AS TBAZ018M_CD_SYASAISI");
            sql.AppendLine("  , AZ18.KB_SYAKOTEI AS TBAZ018M_KB_SYAKOTEI");
            sql.AppendLine("  , AZ18.NU_TIREZMFL AS TBAZ018M_NU_TIREZMFL");
            sql.AppendLine("  , AZ18.NU_TIREZMFR AS TBAZ018M_NU_TIREZMFR");
            sql.AppendLine("  , AZ18.NU_TIREZMRL AS TBAZ018M_NU_TIREZMRL");
            sql.AppendLine("  , AZ18.NU_TIREZMRR AS TBAZ018M_NU_TIREZMRR");
            sql.AppendLine("  , AZ18.NU_TIREZMSP AS TBAZ018M_NU_TIREZMSP");
            sql.AppendLine("  , AZ18.NU_BRAKZAFL AS TBAZ018M_NU_BRAKZAFL");
            sql.AppendLine("  , AZ18.NU_BRAKZAFR AS TBAZ018M_NU_BRAKZAFR");
            sql.AppendLine("  , AZ18.NU_BRAKZARL AS TBAZ018M_NU_BRAKZARL");
            sql.AppendLine("  , AZ18.NU_BRAKZARR AS TBAZ018M_NU_BRAKZARR");
            sql.AppendLine("  , AZ18.CD_IKANMHAN AS TBAZ018M_CD_IKANMHAN");
            sql.AppendLine("  , AZ18.CD_IKANSHAN AS TBAZ018M_CD_IKANSHAN");
            sql.AppendLine("  , AZ18.CD_IKANSTEN AS TBAZ018M_CD_IKANSTEN");
            sql.AppendLine("  , AZ18.DD_IKAN AS TBAZ018M_DD_IKAN");
            sql.AppendLine("  , AZ18.CD_IKANSYRY AS TBAZ018M_CD_IKANSYRY");
            sql.AppendLine("  , AZ18.KB_IKANMUTE AS TBAZ018M_KB_IKANMUTE");
            sql.AppendLine("  , AZ18.KB_SYRYSKBT AS TBAZ018M_KB_SYRYSKBT");
            sql.AppendLine("  , AZ18.DD_TIRENYU AS TBAZ018M_DD_TIRENYU");
            sql.AppendLine("  , AZ18.NU_WINTIRFL AS TBAZ018M_NU_WINTIRFL");
            sql.AppendLine("  , AZ18.NU_WINTIRFR AS TBAZ018M_NU_WINTIRFR");
            sql.AppendLine("  , AZ18.NU_WINTIRRL AS TBAZ018M_NU_WINTIRRL");
            sql.AppendLine("  , AZ18.NU_WINTIRRR AS TBAZ018M_NU_WINTIRRR");
            sql.AppendLine("  , AZ18.DD_WINTIRNY AS TBAZ018M_DD_WINTIRNY");
            sql.AppendLine("  , AZ18.DD_BRAKZANY AS TBAZ018M_DD_BRAKZANY");
            sql.AppendLine("  , AZ18.KB_8NO AS TBAZ018M_KB_8NO");
            sql.AppendLine("  , AZ18.KB_TBFUTAUM AS TBAZ018M_KB_TBFUTAUM");
            sql.AppendLine("  , AZ18.DD_TVHVHOSY AS TBAZ018M_DD_TVHVHOSY");
            sql.AppendLine("  , AZ18.CD_UMISYRID AS TBAZ018M_CD_UMISYRID");
            sql.AppendLine("  , AZ18.CD_RTEN AS TBAZ018M_CD_RTEN");
            sql.AppendLine("  , AZ18.KB_RTENSYAR AS TBAZ018M_KB_RTENSYAR");
            sql.AppendLine("  , AZ18.CD_RSYRTOID AS TBAZ018M_CD_RSYRTOID");
            sql.AppendLine("  , AZ18.MJ_FMSEND AS TBAZ018M_MJ_FMSEND");
            sql.AppendLine("  , AZ18.CD_OLDFMS AS TBAZ018M_CD_OLDFMS");
            sql.AppendLine("  , AZ18.KB_SINITKYK AS TBAZ018M_KB_SINITKYK");
            sql.AppendLine("  , AZ18.KB_KINTO AS TBAZ018M_KB_KINTO");
            sql.AppendLine("    /* ---- TBAZ020M（車両メモＤＢ） ---- */");
            sql.AppendLine("  , AZ20.CD_KAISYA AS TBAZ020M_CD_KAISYA");
            sql.AppendLine("  , AZ20.CD_OKYAKU AS TBAZ020M_CD_OKYAKU");
            sql.AppendLine("  , AZ20.CD_NORIKUSI AS TBAZ020M_CD_NORIKUSI");
            sql.AppendLine("  , AZ20.KB_NOSYASYU AS TBAZ020M_KB_NOSYASYU");
            sql.AppendLine("  , AZ20.CD_NOGYOTAI AS TBAZ020M_CD_NOGYOTAI");
            sql.AppendLine("  , AZ20.NO_NOSEIRI AS TBAZ020M_NO_NOSEIRI");
            sql.AppendLine("  , AZ20.MJ_SYAMEMO1 AS TBAZ020M_MJ_SYAMEMO1");
            sql.AppendLine("  , AZ20.MJ_SYAMEMO2 AS TBAZ020M_MJ_SYAMEMO2");
            sql.AppendLine("  , AZ20.KB_SYAYOBI1 AS TBAZ020M_KB_SYAYOBI1");
            sql.AppendLine("  , AZ20.KB_SYAYOBI2 AS TBAZ020M_KB_SYAYOBI2");
            sql.AppendLine("  , AZ20.KB_SYAYOBI3 AS TBAZ020M_KB_SYAYOBI3");
            sql.AppendLine("  , AZ20.KB_SYAYOBI4 AS TBAZ020M_KB_SYAYOBI4");
            sql.AppendLine("  , AZ20.KB_SYAYOBI5 AS TBAZ020M_KB_SYAYOBI5");
            sql.AppendLine("  , AZ20.KB_SYAYOBI6 AS TBAZ020M_KB_SYAYOBI6");
            sql.AppendLine("  , AZ20.KB_SYAYOBI7 AS TBAZ020M_KB_SYAYOBI7");
            sql.AppendLine("  , AZ20.KB_SYAYOBI8 AS TBAZ020M_KB_SYAYOBI8");
            sql.AppendLine("  , AZ20.KB_SYAYOBI9 AS TBAZ020M_KB_SYAYOBI9");
            sql.AppendLine("  , AZ20.KB_SYAYOB10 AS TBAZ020M_KB_SYAYOB10");
            sql.AppendLine("  , AZ20.DT_KOSIN AS TBAZ020M_DT_KOSIN");
            sql.AppendLine("  , AZ20.KB_FREEST1 AS TBAZ020M_KB_FREEST1");
            sql.AppendLine("  , AZ20.KB_FREEST2 AS TBAZ020M_KB_FREEST2");
            sql.AppendLine("  , AZ20.KB_FREEST3 AS TBAZ020M_KB_FREEST3");
            sql.AppendLine("  , AZ20.KB_FREEST4 AS TBAZ020M_KB_FREEST4");
            sql.AppendLine("  , AZ20.KB_FREEST5 AS TBAZ020M_KB_FREEST5");
            sql.AppendLine("  , AZ20.KB_FREEST6 AS TBAZ020M_KB_FREEST6");
            sql.AppendLine("  , AZ20.KB_FREEST7 AS TBAZ020M_KB_FREEST7");
            sql.AppendLine("  , AZ20.KB_FREEST8 AS TBAZ020M_KB_FREEST8");
            sql.AppendLine("  , AZ20.KB_FREEST9 AS TBAZ020M_KB_FREEST9");
            sql.AppendLine("  , AZ20.KB_FREEST10 AS TBAZ020M_KB_FREEST10");
            sql.AppendLine("    /* ---- TBAZ000M（顧客基本ＤＢ） ---- */");
            sql.AppendLine("  , AZ0.CD_KAISYA AS TBAZ000M_CD_KAISYA");
            sql.AppendLine("  , AZ0.CD_OKYAKU AS TBAZ000M_CD_OKYAKU");
            sql.AppendLine("  , AZ0.CD_SETAI AS TBAZ000M_CD_SETAI");
            sql.AppendLine("  , AZ0.KN_ASYUKUME AS TBAZ000M_KN_ASYUKUME");
            sql.AppendLine("  , AZ0.NO_KEYTEL2 AS TBAZ000M_NO_KEYTEL2");
            sql.AppendLine("  , AZ0.NO_KEYTEL1 AS TBAZ000M_NO_KEYTEL1");
            sql.AppendLine("  , AZ0.KN_OKYAKUSE AS TBAZ000M_KN_OKYAKUSE");
            sql.AppendLine("  , AZ0.KN_OKYAKUME AS TBAZ000M_KN_OKYAKUME");
            sql.AppendLine("  , AZ0.KJ_OKYAKUM1 AS TBAZ000M_KJ_OKYAKUM1");
            sql.AppendLine("  , AZ0.KJ_OKYAKUM2 AS TBAZ000M_KJ_OKYAKUM2");
            sql.AppendLine("  , AZ0.MJ_TANSYUKU AS TBAZ000M_MJ_TANSYUKU");
            sql.AppendLine("  , AZ0.CD_JTODOFUK AS TBAZ000M_CD_JTODOFUK");
            sql.AppendLine("  , AZ0.CD_JSIKUGUN AS TBAZ000M_CD_JSIKUGUN");
            sql.AppendLine("  , AZ0.CD_JTYOUSNA AS TBAZ000M_CD_JTYOUSNA");
            sql.AppendLine("  , AZ0.CD_JKOAZA AS TBAZ000M_CD_JKOAZA");
            sql.AppendLine("  , AZ0.CD_JEDABAN AS TBAZ000M_CD_JEDABAN");
            sql.AppendLine("  , AZ0.NO_POST AS TBAZ000M_NO_POST");
            sql.AppendLine("  , AZ0.KJ_JUSYOKJ1 AS TBAZ000M_KJ_JUSYOKJ1");
            sql.AppendLine("  , AZ0.KJ_JUSYOKJ2 AS TBAZ000M_KJ_JUSYOKJ2");
            sql.AppendLine("  , AZ0.KJ_JUSYOKJ3 AS TBAZ000M_KJ_JUSYOKJ3");
            sql.AppendLine("  , AZ0.NO_TEL AS TBAZ000M_NO_TEL");
            sql.AppendLine("  , AZ0.CD_NAYOSESA AS TBAZ000M_CD_NAYOSESA");
            sql.AppendLine("  , AZ0.DD_MASENCYO AS TBAZ000M_DD_MASENCYO");
            sql.AppendLine("  , AZ0.KB_KYAMASYO AS TBAZ000M_KB_KYAMASYO");
            sql.AppendLine("  , AZ0.KB_KYAMRIYU AS TBAZ000M_KB_KYAMRIYU");
            sql.AppendLine("  , AZ0.KB_KYASOBET AS TBAZ000M_KB_KYASOBET");
            sql.AppendLine("  , AZ0.MJ_KYAKMEMF AS TBAZ000M_MJ_KYAKMEMF");
            sql.AppendLine("  , AZ0.MJ_KYAKMEM2 AS TBAZ000M_MJ_KYAKMEM2");
            sql.AppendLine("  , AZ0.KB_KYAMLIST AS TBAZ000M_KB_KYAMLIST");
            sql.AppendLine("  , AZ0.DT_JOHOSAKU AS TBAZ000M_DT_JOHOSAKU");
            sql.AppendLine("  , AZ0.CD_JOHOSAKU AS TBAZ000M_CD_JOHOSAKU");
            sql.AppendLine("  , AZ0.CD_KOSINKAI AS TBAZ000M_CD_KOSINKAI");
            sql.AppendLine("  , AZ0.CD_KOSINSYA AS TBAZ000M_CD_KOSINSYA");
            sql.AppendLine("  , AZ0.DT_KOSIN AS TBAZ000M_DT_KOSIN");
            sql.AppendLine("    /* ---- TBAZ001M（顧客付加ＤＢ） ---- */");
            sql.AppendLine("  , AZ1.CD_KAISYA AS TBAZ001M_CD_KAISYA");
            sql.AppendLine("  , AZ1.CD_OKYAKU AS TBAZ001M_CD_OKYAKU");
            sql.AppendLine("  , AZ1.KB_SEIBETU AS TBAZ001M_KB_SEIBETU");
            sql.AppendLine("  , AZ1.NO_HOYUDAIS AS TBAZ001M_NO_HOYUDAIS");
            sql.AppendLine("  , AZ1.CD_GYOUSYU AS TBAZ001M_CD_GYOUSYU");
            sql.AppendLine("  , AZ1.CD_OGUTIGRP AS TBAZ001M_CD_OGUTIGRP");
            sql.AppendLine("  , AZ1.CD_OGUTIKAI AS TBAZ001M_CD_OGUTIKAI");
            sql.AppendLine("  , AZ1.CD_OGUTITEN AS TBAZ001M_CD_OGUTITEN");
            sql.AppendLine("  , AZ1.NO_KEITAI AS TBAZ001M_NO_KEITAI");
            sql.AppendLine("  , AZ1.NO_FAX AS TBAZ001M_NO_FAX");
            sql.AppendLine("  , AZ1.MJ_EMAIL AS TBAZ001M_MJ_EMAIL");
            sql.AppendLine("  , AZ1.DD_SEINEN AS TBAZ001M_DD_SEINEN");
            sql.AppendLine("  , AZ1.DD_TANJYTUK AS TBAZ001M_DD_TANJYTUK");
            sql.AppendLine("  , AZ1.CD_SYOKUGYO AS TBAZ001M_CD_SYOKUGYO");
            sql.AppendLine("  , AZ1.KI_YOSINWAK AS TBAZ001M_KI_YOSINWAK");
            sql.AppendLine("  , AZ1.KB_KOTEIKYA AS TBAZ001M_KB_KOTEIKYA");
            sql.AppendLine("  , AZ1.DD_KYASAISI AS TBAZ001M_DD_KYASAISI");
            sql.AppendLine("  , AZ1.NO_TEL2 AS TBAZ001M_NO_TEL2");
            sql.AppendLine("  , AZ1.DT_KOSIN AS TBAZ001M_DT_KOSIN");
            sql.AppendLine("  , AZ1.NO_GAZOO AS TBAZ001M_NO_GAZOO");
            sql.AppendLine("  , AZ1.CD_KYASAISI AS TBAZ001M_CD_KYASAISI");
            sql.AppendLine("  , AZ1.MJ_TAHEMAIL AS TBAZ001M_MJ_TAHEMAIL");
            sql.AppendLine("  , AZ1.KB_RKYAKU AS TBAZ001M_KB_RKYAKU");
            sql.AppendLine("  , AZ1.CD_RTEN AS TBAZ001M_CD_RTEN");
            sql.AppendLine("  , AZ1.CD_RTENKYAK AS TBAZ001M_CD_RTENKYAK");
            sql.AppendLine("  , AZ1.KB_KYJISHAN AS TBAZ001M_KB_KYJISHAN");
            sql.AppendLine("    /* ---- TBAZ015M（顧客メモＤＢ） ---- */");
            sql.AppendLine("  , AZ15.CD_KAISYA AS TBAZ015M_CD_KAISYA");
            sql.AppendLine("  , AZ15.CD_OKYAKU AS TBAZ015M_CD_OKYAKU");
            sql.AppendLine("  , AZ15.CD_SIRIAIKY AS TBAZ015M_CD_SIRIAIKY");
            sql.AppendLine("  , AZ15.CD_KYAKANKE AS TBAZ015M_CD_KYAKANKE");
            sql.AppendLine("  , AZ15.CD_SIRIAISY AS TBAZ015M_CD_SIRIAISY");
            sql.AppendLine("  , AZ15.CD_SYAINKAN AS TBAZ015M_CD_SYAINKAN");
            sql.AppendLine("  , AZ15.MJ_KYAMEMO1 AS TBAZ015M_MJ_KYAMEMO1");
            sql.AppendLine("  , AZ15.MJ_KYAMEMO2 AS TBAZ015M_MJ_KYAMEMO2");
            sql.AppendLine("  , AZ15.CD_SYUMI1 AS TBAZ015M_CD_SYUMI1");
            sql.AppendLine("  , AZ15.CD_SYUMI2 AS TBAZ015M_CD_SYUMI2");
            sql.AppendLine("  , AZ15.KB_KYAYOBI1 AS TBAZ015M_KB_KYAYOBI1");
            sql.AppendLine("  , AZ15.KB_KYAYOBI2 AS TBAZ015M_KB_KYAYOBI2");
            sql.AppendLine("  , AZ15.KB_KYAYOBI3 AS TBAZ015M_KB_KYAYOBI3");
            sql.AppendLine("  , AZ15.KB_KYAYOBI4 AS TBAZ015M_KB_KYAYOBI4");
            sql.AppendLine("  , AZ15.KB_KYAYOBI5 AS TBAZ015M_KB_KYAYOBI5");
            sql.AppendLine("  , AZ15.KB_KYAYOBI6 AS TBAZ015M_KB_KYAYOBI6");
            sql.AppendLine("  , AZ15.KB_KYAYOBI7 AS TBAZ015M_KB_KYAYOBI7");
            sql.AppendLine("  , AZ15.KB_KYAYOBI8 AS TBAZ015M_KB_KYAYOBI8");
            sql.AppendLine("  , AZ15.KB_KYAYOBI9 AS TBAZ015M_KB_KYAYOBI9");
            sql.AppendLine("  , AZ15.KB_KYAYOB10 AS TBAZ015M_KB_KYAYOB10");
            sql.AppendLine("  , AZ15.DD_JAFMANRY AS TBAZ015M_DD_JAFMANRY");
            sql.AppendLine("  , AZ15.DD_MENKYOKO AS TBAZ015M_DD_MENKYOKO");
            sql.AppendLine("  , AZ15.DD_KEKKON AS TBAZ015M_DD_KEKKON");
            sql.AppendLine("  , AZ15.DD_KYAYOBI1 AS TBAZ015M_DD_KYAYOBI1");
            sql.AppendLine("  , AZ15.DD_KYAYOBI2 AS TBAZ015M_DD_KYAYOBI2");
            sql.AppendLine("  , AZ15.DD_KYAYOBI3 AS TBAZ015M_DD_KYAYOBI3");
            sql.AppendLine("  , AZ15.DD_KYAYOBI4 AS TBAZ015M_DD_KYAYOBI4");
            sql.AppendLine("  , AZ15.DD_KYAYOBI5 AS TBAZ015M_DD_KYAYOBI5");
            sql.AppendLine("  , AZ15.KB_FREEST1 AS TBAZ015M_KB_FREEST1");
            sql.AppendLine("  , AZ15.KB_FREEST2 AS TBAZ015M_KB_FREEST2");
            sql.AppendLine("  , AZ15.KB_FREEST3 AS TBAZ015M_KB_FREEST3");
            sql.AppendLine("  , AZ15.KB_FREEST4 AS TBAZ015M_KB_FREEST4");
            sql.AppendLine("  , AZ15.KB_FREEST5 AS TBAZ015M_KB_FREEST5");
            sql.AppendLine("  , AZ15.SU_SYKAISAK AS TBAZ015M_SU_SYKAISAK");
            sql.AppendLine("  , AZ15.DT_KOSIN AS TBAZ015M_DT_KOSIN");
            sql.AppendLine("FROM TBTEC05G TC05                                   /* 駆動表：車両管理ＤＢ */");
            sql.AppendLine("/* ── ai系：顧客キー結合 ── */");
            sql.AppendLine("LEFT JOIN TBAZ000M AZ0                               /* 顧客基本ＤＢ ※I/J判定 */");
            sql.AppendLine("       ON AZ0.CD_KAISYA   = TC05.CD_KAISYA");
            sql.AppendLine("      AND AZ0.CD_OKYAKU   = TC05.CD_OKYAKU");
            sql.AppendLine("      AND NVL(AZ0.KB_KYAMASYO, '0') <> '1'           /* 顧客抹消除外(NULL許容) */");
            sql.AppendLine("LEFT JOIN TBAZ001M AZ1                               /* 顧客付加ＤＢ */");
            sql.AppendLine("       ON AZ1.CD_KAISYA   = TC05.CD_KAISYA");
            sql.AppendLine("      AND AZ1.CD_OKYAKU   = TC05.CD_OKYAKU");
            sql.AppendLine("LEFT JOIN TBAZ015M AZ15                              /* 顧客メモＤＢ */");
            sql.AppendLine("       ON AZ15.CD_KAISYA  = TC05.CD_KAISYA");
            sql.AppendLine("      AND AZ15.CD_OKYAKU  = TC05.CD_OKYAKU");
            sql.AppendLine("/* ── ai系：顧客＋車両キー結合 ── */");
            sql.AppendLine("LEFT JOIN TBAZ017M AZ17               /* 車両基本ＤＢ */");
            sql.AppendLine("       ON AZ17.CD_KAISYA   = TC05.CD_KAISYA");
            sql.AppendLine("      AND AZ17.CD_OKYAKU   = TC05.CD_OKYAKU");
            sql.AppendLine("      AND AZ17.CD_NORIKUSI = TC05.CD_NORIKUSI");
            sql.AppendLine("      AND AZ17.KB_NOSYASYU = TC05.KB_NOSYASYU");
            sql.AppendLine("      AND AZ17.CD_NOGYOTAI = TC05.CD_NOGYOTAI");
            sql.AppendLine("      AND AZ17.NO_NOSEIRI  = TC05.NO_NOSEIRI");
            sql.AppendLine("      AND NVL(AZ17.KB_SYAMASSY, '0') <> '1'          /* 車両抹消除外(NULL許容) */");
            sql.AppendLine("LEFT JOIN TBAZ018M AZ18               /* 車両付加ＤＢ */");
            sql.AppendLine("       ON AZ18.CD_KAISYA   = TC05.CD_KAISYA");
            sql.AppendLine("      AND AZ18.CD_OKYAKU   = TC05.CD_OKYAKU");
            sql.AppendLine("      AND AZ18.CD_NORIKUSI = TC05.CD_NORIKUSI");
            sql.AppendLine("      AND AZ18.KB_NOSYASYU = TC05.KB_NOSYASYU");
            sql.AppendLine("      AND AZ18.CD_NOGYOTAI = TC05.CD_NOGYOTAI");
            sql.AppendLine("      AND AZ18.NO_NOSEIRI  = TC05.NO_NOSEIRI");
            sql.AppendLine("LEFT JOIN TBAZ020M AZ20               /* 車両メモＤＢ */");
            sql.AppendLine("       ON AZ20.CD_KAISYA   = TC05.CD_KAISYA");
            sql.AppendLine("      AND AZ20.CD_OKYAKU   = TC05.CD_OKYAKU");
            sql.AppendLine("      AND AZ20.CD_NORIKUSI = TC05.CD_NORIKUSI");
            sql.AppendLine("      AND AZ20.KB_NOSYASYU = TC05.KB_NOSYASYU");
            sql.AppendLine("      AND AZ20.CD_NOGYOTAI = TC05.CD_NOGYOTAI");
            sql.AppendLine("      AND AZ20.NO_NOSEIRI  = TC05.NO_NOSEIRI");
            sql.AppendLine("/* ── J系：顧客キー結合 ── */");
            sql.AppendLine("LEFT JOIN TBTEC04G TC04                              /* 顧客管理ＤＢ */");
            sql.AppendLine("       ON TC04.CD_KAISYA  = TC05.CD_KAISYA");
            sql.AppendLine("      AND TC04.CD_OKYAKU  = TC05.CD_OKYAKU");
            sql.AppendLine("      AND NVL(TC04.KB_KYAMASSY, '0') <> '1'          /* 顧客抹消除外(ブランク考慮でNVL) */");
            sql.AppendLine("      AND NVL(TC04.MJ_NAYOMASY, '0') <> '1'                    /* 名寄せ抹消除外('1'=抹消。ブランク考慮でNVL) */");
            sql.AppendLine("LEFT JOIN TBTEC08G TC08                              /* J顧客付加ＤＢ */");
            sql.AppendLine("       ON TC08.CD_KAISYA  = TC05.CD_KAISYA");
            sql.AppendLine("      AND TC08.CD_OKYAKU  = TC05.CD_OKYAKU");
            sql.AppendLine("      AND NVL(TC08.MJ_NAYOMASY, '0') <> '1'                    /* 名寄せ抹消除外('1'=抹消。ブランク考慮でNVL) */");
            sql.AppendLine("LEFT JOIN TBTEC13G TC13                              /* Ｊ顧客メモＤＢ */");
            sql.AppendLine("       ON TC13.CD_KAISYA  = TC05.CD_KAISYA");
            sql.AppendLine("      AND TC13.CD_OKYAKU  = TC05.CD_OKYAKU");
            sql.AppendLine("      AND NVL(TC13.MJ_NAYOMASY, '0') <> '1'                    /* 名寄せ抹消除外('1'=抹消。ブランク考慮でNVL) */");
            sql.AppendLine("/* ── J系：顧客＋車両キー結合 ── */");
            sql.AppendLine("LEFT JOIN TBTEC12G TC12                              /* Ｊ車両メモＤＢ */");
            sql.AppendLine("       ON TC12.CD_KAISYA   = TC05.CD_KAISYA");
            sql.AppendLine("      AND TC12.CD_OKYAKU   = TC05.CD_OKYAKU");
            sql.AppendLine("      AND TC12.CD_NORIKUSI = TC05.CD_NORIKUSI");
            sql.AppendLine("      AND TC12.KB_NOSYASYU = TC05.KB_NOSYASYU");
            sql.AppendLine("      AND TC12.CD_NOGYOTAI = TC05.CD_NOGYOTAI");
            sql.AppendLine("      AND TC12.NO_NOSEIRI  = TC05.NO_NOSEIRI");
            sql.AppendLine("      AND NVL(TC12.MJ_NAYOMASY, '0') <> '1'                    /* 名寄せ抹消除外('1'=抹消。ブランク考慮でNVL) */");
            sql.AppendLine($"WHERE TC05.CD_KAISYA   = '{esKai}'");
            sql.AppendLine("  AND TC05.CD_NORIKUSI = ( SELECT CD_RIKUSI          /* 陸支コード取得を内包 */");
            sql.AppendLine("                             FROM ( SELECT CD_RIKUSI");
            sql.AppendLine("                                      FROM TBV0213M");
            sql.AppendLine($"                                     WHERE CD_KAISYA  = '{esKai}'");
            sql.AppendLine($"                                       AND KJ_RIKUSIM = '{esRik}'");
            sql.AppendLine("                                     ORDER BY DD_SAISINUP )   /* 複数ヒット時：昇順先頭 */");
            sql.AppendLine("                            WHERE ROWNUM = 1 )");
            sql.AppendLine($"  AND TC05.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"  AND TC05.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"  AND TC05.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("  AND NVL(TC05.KB_SYAMASSY, '0') <> '1'                        /* 駆動表：車両抹消除外(ブランク考慮でNVL) */");
            sql.AppendLine("  AND NVL(TC05.MJ_NAYOMASY, '0') <> '1'                        /* 駆動表：名寄せ抹消除外('1'=抹消。ブランク考慮でNVL) */");
            sql.AppendLine("ORDER BY TC05.DT_KOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(2)：顧客担当ＤＢ（TBAZ006M）取得SQLを生成する。<br/>
        /// ai客のみ実行。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(2)テキスト</returns>
        public string CreateSqlForRaitenTutiSql02(
            string cdKaisya,
            string cdOkyaku,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_OKYAKU");
            sql.AppendLine("  , KB_TANTOBUN");
            sql.AppendLine("  , CD_STAFFTEN");
            sql.AppendLine("  , CD_STAFF");
            sql.AppendLine("  , CD_SVTENPO");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBAZ006M");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine($"   AND CD_OKYAKU = '{esOky}'");
            sql.AppendLine(" ORDER BY DT_KOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(3)：重要メモＤＢ（TBTEC00G）取得SQLを生成する。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(3)テキスト</returns>
        public string CreateSqlForRaitenTutiSql03(
            string cdKaisya,
            string cdOkyaku,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_OKYAKU");
            sql.AppendLine("  , CD_ZYUYOMEM");
            sql.AppendLine("  , MJ_ZYUYOMEM");
            sql.AppendLine("  , DD_JYMTKYMD");
            sql.AppendLine("  , TM_SAKUSEI");
            sql.AppendLine("  , CD_WRITESTF");
            sql.AppendLine("  , CD_KYUOKYAK");
            sql.AppendLine("  , MJ_NAYOMASY");
            sql.AppendLine("  , DT_SAKUSEI");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , CD_SKSISYA");
            sql.AppendLine("  , CD_KSNSYA");
            sql.AppendLine("  , CD_SKSIAPP");
            sql.AppendLine("  , CD_KSNAPP");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBTEC00G");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine($"   AND CD_OKYAKU = '{esOky}'");
            sql.AppendLine(" ORDER BY DT_KOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(4)：登録ＮＯのみ客重要メモＤＢ（TBTLC41G）取得SQLを生成する。<br/>
        /// PKにCD_OKYAKUを含まないため車両キーのみで抽出（リクエスト単位1回）。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(4)テキスト</returns>
        public string CreateSqlForRaitenTutiSql04(
            string cdKaisya,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esRik = EscapeSqlLiteral(cdNorikusi);
            string esSya = EscapeSqlLiteral(noSyasyuKb);
            string esGyo = EscapeSqlLiteral(noGyotaiCd);
            string esSei = EscapeSqlLiteral(noSeiriNo);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_NORIKUSI");
            sql.AppendLine("  , KB_NOSYASYU");
            sql.AppendLine("  , CD_NOGYOTAI");
            sql.AppendLine("  , NO_NOSEIRI");
            sql.AppendLine("  , CD_ZYUYOMEM");
            sql.AppendLine("  , MJ_ZYUYOMEM");
            sql.AppendLine("  , DD_JYMTKYMD");
            sql.AppendLine("  , TM_SAKUSEI");
            sql.AppendLine("  , CD_WRITESTF");
            sql.AppendLine("  , DT_SAKUSEI");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , CD_SKSISYA");
            sql.AppendLine("  , CD_KSNSYA");
            sql.AppendLine("  , CD_SKSIAPP");
            sql.AppendLine("  , CD_KSNAPP");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBTLC41G");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine($"   AND CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"   AND KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"   AND CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"   AND NO_NOSEIRI = '{esSei}'");
            sql.AppendLine(" ORDER BY DT_KOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(5)：リコールメインＤＢ（TBFJ001G）取得SQLを生成する。<br/>
        /// フレームはTBAZ017M/TBTEC05GからSQL内で解決（SUBSTR編集は既存実装準拠）。<br/>
        /// 抹消車両のリコールは取得対象外（サブクエリ側で除外）。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(5)テキスト</returns>
        public string CreateSqlForRaitenTutiSql05(
            string cdKaisya,
            string cdOkyaku,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esRik = EscapeSqlLiteral(cdNorikusi);
            string esSya = EscapeSqlLiteral(noSyasyuKb);
            string esGyo = EscapeSqlLiteral(noGyotaiCd);
            string esSei = EscapeSqlLiteral(noSeiriNo);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , NO_SEIRI");
            sql.AppendLine("  , MJ_FRAMEKAT");
            sql.AppendLine("  , NO_FRAME");
            sql.AppendLine("  , NO_KANRI");
            sql.AppendLine("  , CD_FLWTENP");
            sql.AppendLine("  , CD_EIGYUSTA");
            sql.AppendLine("  , CD_VICSEIST");
            sql.AppendLine("  , KB_HOJYOUMU");
            sql.AppendLine("  , DD_TOURSINS");
            sql.AppendLine("  , KB_SINCYU");
            sql.AppendLine("  , CD_YOUTO");
            sql.AppendLine("  , KJ_ATUHANME");
            sql.AppendLine("  , KB_KOSIN");
            sql.AppendLine("  , KB_MASSYO");
            sql.AppendLine("  , KB_JISSI");
            sql.AppendLine("  , CD_JISIHANT");
            sql.AppendLine("  , CD_JISITENP");
            sql.AppendLine("  , DD_JISIDATE");
            sql.AppendLine("  , NO_RENRAKU");
            sql.AppendLine("  , MJ_JISIHANT");
            sql.AppendLine("  , KB_DMHENKYA");
            sql.AppendLine("  , CD_SVTENPO");
            sql.AppendLine("  , CD_STAFFTEN");
            sql.AppendLine("  , CD_VICSSARV");
            sql.AppendLine("  , CD_VICSSTAF");
            sql.AppendLine("  , MJ_FUKENKET");
            sql.AppendLine("  , MJ_SIKUGKET");
            sql.AppendLine("  , MJ_TYUSONKT");
            sql.AppendLine("  , MJ_TYUSAZKT");
            sql.AppendLine("  , MJ_KOAZAKET");
            sql.AppendLine("  , MJ_TEIMBNKT");
            sql.AppendLine("  , NO_VICSJYU");
            sql.AppendLine("  , NO_VICSTOU");
            sql.AppendLine("  , CD_VICSJYU");
            sql.AppendLine("  , KJ_VICSNA1");
            sql.AppendLine("  , KJ_VICSNA2");
            sql.AppendLine("  , KJ_VICSJYU1");
            sql.AppendLine("  , KJ_VICSJYU2");
            sql.AppendLine("  , CD_SYADBJYS");
            sql.AppendLine("  , NO_SYADBPST");
            sql.AppendLine("  , NO_SYADBTEL");
            sql.AppendLine("  , KJ_SYADBJY1");
            sql.AppendLine("  , KJ_SYADBJY2");
            sql.AppendLine("  , KJ_SYADBJY3");
            sql.AppendLine("  , KJ_SYADBOK1");
            sql.AppendLine("  , KJ_SYADBOK2");
            sql.AppendLine("  , DD_SYAKOSIN");
            sql.AppendLine("  , KB_HONKJYOT");
            sql.AppendLine("  , CD_SIHONJYU");
            sql.AppendLine("  , NO_SIHONPST");
            sql.AppendLine("  , NU_SIHONHUK");
            sql.AppendLine("  , NU_SIHONSKG");
            sql.AppendLine("  , NU_SIHONTYS");
            sql.AppendLine("  , NU_SIHONAZA");
            sql.AppendLine("  , NU_SIHONKOA");
            sql.AppendLine("  , NU_SIHONTYM");
            sql.AppendLine("  , KJ_SIHONJY1");
            sql.AppendLine("  , KJ_SIHONJY2");
            sql.AppendLine("  , KJ_TANSTAFF");
            sql.AppendLine("  , KB_SAISIN");
            sql.AppendLine("  , MJ_TORONOHF");
            sql.AppendLine("  , MJ_MASSYKBF");
            sql.AppendLine("  , MJ_SYADBJYF");
            sql.AppendLine("  , MJ_SYADBOKF");
            sql.AppendLine("  , MJ_SYADBTEF");
            sql.AppendLine("  , MJ_RISMJSYF");
            sql.AppendLine("  , MJ_RISMSIMF");
            sql.AppendLine("  , MJ_HONKJYF");
            sql.AppendLine("  , MJ_OKAYKOFL");
            sql.AppendLine("  , MJ_TTPJIPRF");
            sql.AppendLine("  , KB_DMPRINT");
            sql.AppendLine("  , KB_DMSOUFU");
            sql.AppendLine("  , CD_DMSOUTEN");
            sql.AppendLine("  , KB_LPRYOUHI");
            sql.AppendLine("  , SU_TOTALANK");
            sql.AppendLine("  , NO_SSEIRI1");
            sql.AppendLine("  , KB_SJISSI1");
            sql.AppendLine("  , NO_SSEIRI2");
            sql.AppendLine("  , KB_SJISSI2");
            sql.AppendLine("  , NO_SSEIRI3");
            sql.AppendLine("  , KB_SJISSI3");
            sql.AppendLine("  , NO_SSEIRI4");
            sql.AppendLine("  , KB_SJISSI4");
            sql.AppendLine("  , NO_SSEIRI5");
            sql.AppendLine("  , KB_SJISSI5");
            sql.AppendLine("  , NO_SSEIRI6");
            sql.AppendLine("  , KB_SJISSI6");
            sql.AppendLine("  , NO_SSEIRI7");
            sql.AppendLine("  , KB_SJISSI7");
            sql.AppendLine("  , NO_SSEIRI8");
            sql.AppendLine("  , KB_SJISSI8");
            sql.AppendLine("  , NO_SSEIRI9");
            sql.AppendLine("  , KB_SJISSI9");
            sql.AppendLine("  , NO_SSEIRI10");
            sql.AppendLine("  , KB_SJISSI10");
            sql.AppendLine("  , DD_SYSKOSIN");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBFJ001G");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine("   AND (MJ_FRAMEKAT, NO_FRAME) IN");
            sql.AppendLine("                 ( SELECT SUBSTR(AZ17.MJ_FRAMEKAT, 1, 6), SUBSTR(AZ17.NO_FRAME, 3)");
            sql.AppendLine("                     FROM TBAZ017M AZ17");
            sql.AppendLine($"                    WHERE AZ17.CD_KAISYA   = '{esKai}'");
            sql.AppendLine($"                      AND AZ17.CD_OKYAKU   = '{esOky}'");
            sql.AppendLine($"                      AND AZ17.CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"                      AND AZ17.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"                      AND AZ17.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"                      AND AZ17.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("                      AND NVL(AZ17.KB_SYAMASSY, '0') <> '1'");
            sql.AppendLine("                    UNION");
            sql.AppendLine("                   SELECT SUBSTR(TC05.MJ_FRAMEKAT, 1, 6), SUBSTR(TC05.NO_FRAME, 3)");
            sql.AppendLine("                     FROM TBTEC05G TC05");
            sql.AppendLine($"                    WHERE TC05.CD_KAISYA   = '{esKai}'");
            sql.AppendLine($"                      AND TC05.CD_OKYAKU   = '{esOky}'");
            sql.AppendLine($"                      AND TC05.CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"                      AND TC05.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"                      AND TC05.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"                      AND TC05.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("                      AND NVL(TC05.KB_SYAMASSY, '0') <> '1'");
            sql.AppendLine("                      AND NVL(TC05.MJ_NAYOMASY, '0') <> '1' )");
            sql.AppendLine(" ORDER BY DD_SYSKOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(6)：リコール展開名称ＤＢ（TBFY205M）取得SQLを生成する。<br/>
        /// TBFJ001G経由で整理NO・フレームを解決（NO_SEIRIまで含めて結合）。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(6)テキスト</returns>
        public string CreateSqlForRaitenTutiSql06(
            string cdKaisya,
            string cdOkyaku,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esRik = EscapeSqlLiteral(cdNorikusi);
            string esSya = EscapeSqlLiteral(noSyasyuKb);
            string esGyo = EscapeSqlLiteral(noGyotaiCd);
            string esSei = EscapeSqlLiteral(noSeiriNo);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , NO_SEIRI");
            sql.AppendLine("  , KB_SIHARAI");
            sql.AppendLine("  , MJ_FRAMEKAT");
            sql.AppendLine("  , KJ_RECALLME");
            sql.AppendLine("  , DD_TEKKIKST");
            sql.AppendLine("  , DD_TEKKIKED");
            sql.AppendLine("  , NU_HOSJIKIN");
            sql.AppendLine("  , SU_TUKIKR1");
            sql.AppendLine("  , SU_TUKIMD1");
            sql.AppendLine("  , NU_SOKOKKR1");
            sql.AppendLine("  , NU_SOKOKMD1");
            sql.AppendLine("  , DD_TEKKIKS2");
            sql.AppendLine("  , DD_TEKKIKE2");
            sql.AppendLine("  , NU_HOSJIKIG");
            sql.AppendLine("  , SU_TUKIKR2");
            sql.AppendLine("  , SU_TUKIMD2");
            sql.AppendLine("  , NU_SOKOKKR2");
            sql.AppendLine("  , NU_SOKOKMD2");
            sql.AppendLine("  , DD_TEKKIKS3");
            sql.AppendLine("  , DD_TEKKIKE3");
            sql.AppendLine("  , KI_GIJYUTU3");
            sql.AppendLine("  , SU_TUKIKR3");
            sql.AppendLine("  , SU_TUKIMD3");
            sql.AppendLine("  , NU_SOKOKKR3");
            sql.AppendLine("  , NU_SOKOKMD3");
            sql.AppendLine("  , KB_KOUKAI");
            sql.AppendLine("  , KJ_GENSYO");
            sql.AppendLine("  , TM_MINSAGYO");
            sql.AppendLine("  , TM_MAXSAGYO");
            sql.AppendLine("  , NO_KARISEI");
            sql.AppendLine("  , KJ_SAGYNAI1");
            sql.AppendLine("  , KJ_SAGYNAI2");
            sql.AppendLine("  , KJ_SAGYNAI3");
            sql.AppendLine("  , DD_WARNINGS");
            sql.AppendLine("  , DD_PRINTSTR");
            sql.AppendLine("  , DD_SAISINUP");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBFY205M");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine("   AND (NO_SEIRI, MJ_FRAMEKAT) IN");
            sql.AppendLine("    ( SELECT FJ1.NO_SEIRI, FJ1.MJ_FRAMEKAT");
            sql.AppendLine("        FROM TBFJ001G FJ1");
            sql.AppendLine($"       WHERE FJ1.CD_KAISYA = '{esKai}'");
            sql.AppendLine("         AND (FJ1.MJ_FRAMEKAT, FJ1.NO_FRAME) IN");
            sql.AppendLine("                   ( SELECT SUBSTR(AZ17.MJ_FRAMEKAT, 1, 6), SUBSTR(AZ17.NO_FRAME, 3)");
            sql.AppendLine("                       FROM TBAZ017M AZ17");
            sql.AppendLine($"                      WHERE AZ17.CD_KAISYA   = '{esKai}'");
            sql.AppendLine($"                        AND AZ17.CD_OKYAKU   = '{esOky}'");
            sql.AppendLine($"                        AND AZ17.CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"                        AND AZ17.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"                        AND AZ17.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"                        AND AZ17.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("                        AND NVL(AZ17.KB_SYAMASSY, '0') <> '1'");
            sql.AppendLine("                      UNION");
            sql.AppendLine("                     SELECT SUBSTR(TC05.MJ_FRAMEKAT, 1, 6), SUBSTR(TC05.NO_FRAME, 3)");
            sql.AppendLine("                       FROM TBTEC05G TC05");
            sql.AppendLine($"                      WHERE TC05.CD_KAISYA   = '{esKai}'");
            sql.AppendLine($"                        AND TC05.CD_OKYAKU   = '{esOky}'");
            sql.AppendLine($"                        AND TC05.CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"                        AND TC05.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"                        AND TC05.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"                        AND TC05.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("                        AND NVL(TC05.KB_SYAMASSY, '0') <> '1'");
            sql.AppendLine("                        AND NVL(TC05.MJ_NAYOMASY, '0') <> '1' )");
            sql.AppendLine("    )");
            sql.AppendLine(" ORDER BY DD_SAISINUP");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(7)：リコール管理ＤＢ（TBFJ002G）取得SQLを生成する。<br/>
        /// 腹持ち更新2回目（通知後）。TBFJ001G経由で整理NOを解決。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(7)テキスト</returns>
        public string CreateSqlForRaitenTutiSql07(
            string cdKaisya,
            string cdOkyaku,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esRik = EscapeSqlLiteral(cdNorikusi);
            string esSya = EscapeSqlLiteral(noSyasyuKb);
            string esGyo = EscapeSqlLiteral(noGyotaiCd);
            string esSei = EscapeSqlLiteral(noSeiriNo);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , NO_SEIRI");
            sql.AppendLine("  , NO_TOGOSEI");
            sql.AppendLine("  , KJ_RECALLME");
            sql.AppendLine("  , DD_RECALLST");
            sql.AppendLine("  , KB_SASIDASI");
            sql.AppendLine("  , KB_FLWTENP");
            sql.AppendLine("  , NO_HONBUPST");
            sql.AppendLine("  , KJ_HONBUJYU");
            sql.AppendLine("  , KJ_KAISYA");
            sql.AppendLine("  , NO_HONBUTEL");
            sql.AppendLine("  , NO_KARISEI");
            sql.AppendLine("  , DD_RECALLDT");
            sql.AppendLine("  , KB_SISAUMU");
            sql.AppendLine("  , MJ_YUSENJYU");
            sql.AppendLine("  , KB_KOUKAI");
            sql.AppendLine("  , KB_MSGSYUTU");
            sql.AppendLine("  , KB_LISTOUT");
            sql.AppendLine("  , KB_REKUSASU");
            sql.AppendLine("  , DD_WARNINGS");
            sql.AppendLine("  , DD_MLSOYUKO");
            sql.AppendLine("  , DD_SYSKOSIN");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBFJ002G");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine("   AND NO_SEIRI IN");
            sql.AppendLine("    ( SELECT FJ1.NO_SEIRI");
            sql.AppendLine("        FROM TBFJ001G FJ1");
            sql.AppendLine($"       WHERE FJ1.CD_KAISYA = '{esKai}'");
            sql.AppendLine("         AND (FJ1.MJ_FRAMEKAT, FJ1.NO_FRAME) IN");
            sql.AppendLine("                   ( SELECT SUBSTR(AZ17.MJ_FRAMEKAT, 1, 6), SUBSTR(AZ17.NO_FRAME, 3)");
            sql.AppendLine("                       FROM TBAZ017M AZ17");
            sql.AppendLine($"                      WHERE AZ17.CD_KAISYA   = '{esKai}'");
            sql.AppendLine($"                        AND AZ17.CD_OKYAKU   = '{esOky}'");
            sql.AppendLine($"                        AND AZ17.CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"                        AND AZ17.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"                        AND AZ17.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"                        AND AZ17.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("                        AND NVL(AZ17.KB_SYAMASSY, '0') <> '1'");
            sql.AppendLine("                      UNION");
            sql.AppendLine("                     SELECT SUBSTR(TC05.MJ_FRAMEKAT, 1, 6), SUBSTR(TC05.NO_FRAME, 3)");
            sql.AppendLine("                       FROM TBTEC05G TC05");
            sql.AppendLine($"                      WHERE TC05.CD_KAISYA   = '{esKai}'");
            sql.AppendLine($"                        AND TC05.CD_OKYAKU   = '{esOky}'");
            sql.AppendLine($"                        AND TC05.CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"                        AND TC05.KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"                        AND TC05.CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"                        AND TC05.NO_NOSEIRI  = '{esSei}'");
            sql.AppendLine("                        AND NVL(TC05.KB_SYAMASSY, '0') <> '1'");
            sql.AppendLine("                        AND NVL(TC05.MJ_NAYOMASY, '0') <> '1' )");
            sql.AppendLine("    )");
            sql.AppendLine(" ORDER BY DD_SYSKOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(8)：家族ＤＢ（TBAZ016M）取得SQLを生成する。<br/>
        /// 腹持ち更新2回目（通知後）。ai客のみ実行。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(8)テキスト</returns>
        public string CreateSqlForRaitenTutiSql08(
            string cdKaisya,
            string cdOkyaku,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_OKYAKU");
            sql.AppendLine("  , NO_TABLE");
            sql.AppendLine("  , KJ_SEIMEI");
            sql.AppendLine("  , DD_SEINEN");
            sql.AppendLine("  , CD_ZOKUGARA");
            sql.AppendLine("  , KB_MENKYOUM");
            sql.AppendLine("  , KB_SYOKUUMU");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBAZ016M");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine($"   AND CD_OKYAKU = '{esOky}'");
            sql.AppendLine(" ORDER BY DT_KOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(9)：ＣＰＯ情報ＤＢ（TBAZ086M）取得SQLを生成する。<br/>
        /// 腹持ち更新2回目（通知後）。ai客のみ実行。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(9)テキスト</returns>
        public string CreateSqlForRaitenTutiSql09(
            string cdKaisya,
            string cdOkyaku,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esRik = EscapeSqlLiteral(cdNorikusi);
            string esSya = EscapeSqlLiteral(noSyasyuKb);
            string esGyo = EscapeSqlLiteral(noGyotaiCd);
            string esSei = EscapeSqlLiteral(noSeiriNo);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_OKYAKU");
            sql.AppendLine("  , CD_NORIKUSI");
            sql.AppendLine("  , KB_NOSYASYU");
            sql.AppendLine("  , CD_NOGYOTAI");
            sql.AppendLine("  , NO_NOSEIRI");
            sql.AppendLine("  , NO_CYUMON");
            sql.AppendLine("  , DD_CPOKISAN");
            sql.AppendLine("  , CD_URITENPO");
            sql.AppendLine("  , CD_21SYAMEI");
            sql.AppendLine("  , MJ_FRAMEKAT");
            sql.AppendLine("  , NO_FRAME");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , DD_CPOMPCYU");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBAZ086M");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine($"   AND CD_OKYAKU = '{esOky}'");
            sql.AppendLine($"   AND CD_NORIKUSI = '{esRik}'");
            sql.AppendLine($"   AND KB_NOSYASYU = '{esSya}'");
            sql.AppendLine($"   AND CD_NOGYOTAI = '{esGyo}'");
            sql.AppendLine($"   AND NO_NOSEIRI = '{esSei}'");
            sql.AppendLine(" ORDER BY DT_KOSIN");

            return sql.ToString();
        }

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(10)：Ｊ家族ＤＢ（TBTEC10G）取得SQLを生成する。<br/>
        /// 腹持ち更新2回目（通知後）。<br/>
        /// TM_TORIKOMIはMERGE生成(CreateSql)時にmjDtTargetから付与するため取得しない。
        /// </summary>
        /// <returns>SQL(10)テキスト</returns>
        public string CreateSqlForRaitenTutiSql10(
            string cdKaisya,
            string cdOkyaku,
            string hanbaitenCd)
        {
            string esKai = EscapeSqlLiteral(cdKaisya);
            string esOky = EscapeSqlLiteral(cdOkyaku);
            string esHan = EscapeSqlLiteral(hanbaitenCd);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine($"    '{esHan}' AS CD_HANBAITEN");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_OKYAKU");
            sql.AppendLine("  , NO_TABLE");
            sql.AppendLine("  , KJ_SEIMEI");
            sql.AppendLine("  , DD_SEINEN");
            sql.AppendLine("  , CD_ZOKUGARA");
            sql.AppendLine("  , KB_MENKYOUM");
            sql.AppendLine("  , KB_SYOKUUMU");
            sql.AppendLine("  , CD_KYUOKYAK");
            sql.AppendLine("  , MJ_NAYOMASY");
            sql.AppendLine("  , DT_SAKUSEI");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , CD_SKSISYA");
            sql.AppendLine("  , CD_KSNSYA");
            sql.AppendLine("  , CD_SKSIAPP");
            sql.AppendLine("  , CD_KSNAPP");
            sql.AppendLine("  , SYSDATE AS TM_JIKKOU");
            sql.AppendLine("  FROM TBTEC10G");
            sql.AppendLine($" WHERE CD_KAISYA = '{esKai}'");
            sql.AppendLine($"   AND CD_OKYAKU = '{esOky}'");
            sql.AppendLine(" ORDER BY DT_KOSIN");

            return sql.ToString();
        }

        #endregion

    }
}
