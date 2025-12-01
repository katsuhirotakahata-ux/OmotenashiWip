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
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class ReservationRepository : BaseRepository, IReservationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// おもてなし_車両基本を取得します。
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        public TVWL011TDTO GetVehicleInfo(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT CD_VCL, CD_CSTMR, CD_KAISYA, CD_NORIKUSI, KJ_RIKUSIM, "
              + "KB_NOSYASYU, CD_NOGYOTAI, CD_NOGYOTAID, NO_NOSEIRI, MJ_SYAMEI, "
              + "MJ_COLOR, DD_SYOTORO, CD_HANKAISY, CD_HANTENPO, MJ_FRAMEKAT, NO_FRAME, KB_SYRYSKBT "
              + "FROM TVWL011T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_VCL = :CD_VCL AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL011TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得します。
        /// </summary>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        public TVWL010TDTO GetCustomerInfo(decimal cdCstmr)
        {
            string sql =
                "SELECT CD_CSTMR, CD_DCSTMR, CD_KAISYA, "
              + "KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM, "
              + "CD_STAFFTEN, CD_STAFF, NO_TEL, NO_KEITAI, KB_SEX, "
              + "KJ_KYYOBIT1, KJ_KYAYOBI1, KJ_KYYOBIT2, KJ_KYAYOBI2, "
              + "CD_KAOTOROKU, MJ_SKAOIMG, MJ_LKAOIMG, MJ_SSKAOIMG, "
              + "MJ_RTMEMO, KB_KYAKUZOKUSEI "
              + "FROM TVWL010T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL010TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 予約情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public TVWL101TDTO GetReservationInfo(decimal cdYoyaku)
        {
            string sql =
                "SELECT CD_YOYAKU, CD_KAISYA, CD_TENPO, CD_OKYAKU, DT_YOYAKU, CD_SMBYOYAKU, "
              + "TM_YOTEI, KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM1, KJ_OKYAKUM2, CD_NORIKUSI, "
              + "KJ_RIKUSIM, KB_NOSYASYU, CD_NOGYOTAI, CD_NOGYOTAID, NO_NOSEIRI, MJ_SYAMEI, "
              + "KJ_COLOR, CD_COLOR, KJ_SYARYOPOINT, CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP AS KJ_MOKUTEKI, "
              + "CD_NYUSYUKKO, MJ_DAISYAME, KJ_BUNRUI, KJ_HANTENPO, KJ_TANTO, KJ_MEKA, "
              + "DD_SYKNMANR, DD_SYODOTOR, NU_SOUKOUKM, MJ_MEM, MJ_SIYOSYA, CD_STATUS, "
              + "CD_VCL, CD_CSTMR, CD_RTT, CD_TODOID, CD_TNTSC, NO_TEL, DD_HKYOTEI, TM_HKYOTEI, "
              + "DD_SGYOED, TM_SGYOED, KB_EXTBIRTH, KB_EXTECARE, KB_EXTVIP, KB_LYOYAKU, "
              + "MJ_SNTAGYME, KB_DELETE, KB_SENSHA, KB_TOROKMOT  "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_YOYAKU = :CD_YOYAKU ";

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

            var dto = new TVWL101TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 予約情報を元に該当の予約の顧客車両に紐づく来店通知を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        public DataTable GetRaitenTuti(decimal yoyakuCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL101T T1  ");
                sql.AppendLine("  INNER JOIN TVWL225T T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("    AND T1.CD_VCL = T2.CD_VCL ");
                sql.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T2.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("    AND T2.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30) ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", yoyakuCd);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 予約情報を元に該当の予約に紐づく来店通知を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        public DataTable GetRaitenTutiToReserv(decimal yoyakuCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225T T1  ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("    AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30)");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", yoyakuCd);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 代表予約IDを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <returns>代表予約ID</returns>
        public DataTable GetRepresentYoyakuId(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtYoyaku, string tmYotei)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                var sql = @"
                            SELECT
                                MIN(TVWL101T.CD_YOYAKU) KEEP( 
                                    DENSE_RANK FIRST 
                                    ORDER BY
                                        TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI, :CD_MOKUTEKI_OTHER))
                                ) CD_YOYAKU 
                            FROM
                                TVWL101T 
                            WHERE
                                CD_HANBAITEN = :CD_HANBAITEN 
                                AND CD_KAISYA = :CD_KAISYA 
                                AND CD_TENPO = :CD_TENPO 
                                AND CD_VCL = :CD_VCL 
                                AND CD_CSTMR = :CD_CSTMR 
                                AND DT_YOYAKU = :DT_YOYAKU 
                                AND TM_YOTEI = :TM_YOTEI 
                                AND CD_STATUS <> :CD_STATUS_DELETE 
                                AND KB_DELETE <> :KB_DELETE_DELETE
                            ";

                command.CommandText = sql;
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_YOYAKU", dtYoyaku);
                command.Add(":TM_YOTEI", tmYotei);
                command.Add(":CD_STATUS_DELETE", L1Constant.TVWL101TConst.CD_STATUS.Delete);
                command.Add(":KB_DELETE_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);
                command.Add(":CD_MOKUTEKI_OTHER", L2Constant.TVWL221MConst.CD_MOKUTEKI.Other);

                this.Fill(dt, command);
            }

            return dt;

        }
        
        /// <summary>
        /// 代表予約IDを取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>代表予約ID</returns>
        public DataTable GetRepresentYoyakuIdFromCdYoyaku(decimal cdYoyaku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                var sql = @"
                            SELECT
                                MIN(T1.CD_YOYAKU) KEEP( 
                                    DENSE_RANK FIRST 
                                    ORDER BY
                                        TO_NUMBER(NVL(T1.CD_MOKUTEKI, :CD_MOKUTEKI_OTHER))
                                ) CD_YOYAKU 
                            FROM
                                TVWL101T T1 
                                INNER JOIN ( 
                                    SELECT
                                        CD_HANBAITEN
                                        , CD_KAISYA
                                        , CD_TENPO
                                        , CD_VCL
                                        , CD_CSTMR
                                        , DT_YOYAKU
                                        , TM_YOTEI 
                                    FROM
                                        TVWL101T 
                                    WHERE
                                        CD_HANBAITEN = :CD_HANBAITEN
                                        AND CD_YOYAKU = :CD_YOYAKU
                                ) T2 
                                    ON T2.CD_HANBAITEN = T1.CD_HANBAITEN
                                    AND T2.CD_KAISYA = T1.CD_KAISYA 
                                    AND T2.CD_TENPO = T1.CD_TENPO 
                                    AND T2.CD_VCL = T1.CD_VCL 
                                    AND T2.CD_CSTMR = T1.CD_CSTMR 
                                    AND T2.DT_YOYAKU = T1.DT_YOYAKU 
                                    AND T2.TM_YOTEI = T1.TM_YOTEI 
                            WHERE
                                T1.CD_HANBAITEN = :CD_HANBAITEN
                                AND T1.CD_STATUS <> :CD_STATUS_DELETE 
                                AND T1.KB_DELETE <> :KB_DELETE_DELETE
                            ";

                command.CommandText = sql;
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);
                command.Add(":CD_STATUS_DELETE", L1Constant.TVWL101TConst.CD_STATUS.Delete);
                command.Add(":KB_DELETE_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);
                command.Add(":CD_MOKUTEKI_OTHER", L2Constant.TVWL221MConst.CD_MOKUTEKI.Other);

                this.Fill(dt, command);
            }

            return dt;

        }

        /// <summary>
        /// 予約に紐づく洗車Noを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        public decimal? GetNoWash(decimal yoyakuCd ,string kaisyaCode, string tenpoCode)
        {
            decimal? Nowash = null;
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT NO_WASH ");
                sql.AppendLine("   FROM TVWL315T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("  AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  AND CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCode);
                command.Add(":CD_TENPO", tenpoCode);
                command.Add(":CD_YOYAKU", yoyakuCd);

                // 実行
                this.Fill(dt, command);

                //実行結果を格納
                var dto = new TVWL315T_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                Nowash = dto.NoWash == 0 ? null : (decimal?)dto.NoWash;
            }
            return Nowash;
        }

        /// <summary>
        /// 予約候補リスト取得
        /// </summary>
        /// <param name="kaisyaCode">会社コード</param>
        /// <param name="tenpoCode">店舗コード</param>
        /// <param name="yoyakuDt">予約日</param>
        /// <param name="noSeiriNo">整理No</param>
        /// <returns></returns>
        public List<OptionReservationDTO> GetOptionReservationList(string kaisyaCode, string tenpoCode, string yoyakuDt, string noSeiriNo)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            sb.AppendLine("SELECT");
            sb.AppendLine("    T1.CD_KAISYA");
            sb.AppendLine("    , T1.CD_TENPO");
            sb.AppendLine("    , T1.DT_YOYAKU");
            sb.AppendLine("    , T1.CD_YOYAKU");
            sb.AppendLine("    , T1.TM_YOTEI");
            sb.AppendLine("    , T1.CD_MOKUTEKI");
            sb.AppendLine("    , T1.MJ_MOKUP");
            sb.AppendLine("    , T1.CD_VCL");
            sb.AppendLine("    , T1.CD_CSTMR");
            sb.AppendLine("    , T1.CD_STATUS");
            sb.AppendLine("    , T2.KN_OKYAKUSE");
            sb.AppendLine("    , T2.KN_OKYAKUME");
            sb.AppendLine("    , T2.KJ_OKYAKUM");
            sb.AppendLine("FROM TVWL101T T1");
            sb.AppendLine("  LEFT JOIN TVWL010T T2");
            sb.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
            sb.AppendLine("     AND T1.CD_CSTMR = T2.CD_CSTMR ");
            sb.AppendLine(" WHERE");
            sb.AppendLine(" T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND T1.CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND T1.DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine(" AND T1.NO_NOSEIRI = :NO_NOSEIRI");
            sb.AppendLine(" AND T1.MJ_MOKUP IS NOT NULL");
            sb.AppendLine(" AND T1.KB_DELETE <> 1");
            sb.AppendLine(" AND T1.KB_TEMP = :KB_TEMP");
            //来店目的Viewに存在していることを条件とする。
            sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V WHERE V.CD_HANBAITEN = T1.CD_HANBAITEN AND V.CD_YOYAKU = T1.CD_YOYAKU)");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" T1.TM_YOTEI");
            sb.AppendLine(",TO_NUMBER(T1.CD_MOKUTEKI)");
            sb.AppendLine(",T1.CD_YOYAKU");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCode);
            command.Add(":CD_TENPO", tenpoCode);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":NO_NOSEIRI", noSeiriNo);
            command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.TEMP);

            this.Fill(dt, command);
            List<OptionReservationDTO> list = new List<OptionReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<OptionReservationDTO>(list, dt);
            
            return list;
        }

        /// <summary>
        /// 来店通知テーブルに既に紐づき済みの予約があるか判定
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        public DataTable CheckRaiten(decimal yoyakuCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT 1 ");
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_YOYAKU = :CD_YOYAKU ");
                sql.AppendLine("    AND CD_UKEST IN ('00', '10', '20', '30', '93') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", yoyakuCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        ///<summary>
        /// 選択した予約候補と来店情報を紐づける
        /// </summary>
        /// <param name="updatelist">更新用来店通知エンティティ</param>
        public int UpdateOptionReservationInfo(TVWL225TDTO updatelist)　
        {
            
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("  CD_CSTMR = :CD_CSTMR");
                    sql.AppendLine("  , KB_ONAJI = :KB_ONAJI");
                    sql.AppendLine("  , KN_OKYAKUSE = :KN_OKYAKUSE");
                    sql.AppendLine("  , KN_OKYAKUME = :KN_OKYAKUME");
                    sql.AppendLine("  , KJ_OKYAKUM = :KJ_OKYAKUM");
                    sql.AppendLine("  , KN_SIYOSEI = :KN_SIYOSEI");
                    sql.AppendLine("  , KN_SIYOMEI = :KN_SIYOMEI");
                    sql.AppendLine("  , KJ_SIYOM = :KJ_SIYOM");
                    sql.AppendLine("  , KJ_TANSCMEI = :KJ_TANSCMEI");
                    sql.AppendLine("  , KJ_TANSCPMEI = :KJ_TANSCPMEI");
                    sql.AppendLine("  , KJ_KYYOBIT1 = :KJ_KYYOBIT1");
                    sql.AppendLine("  , KJ_KYAYOBI1 = :KJ_KYAYOBI1");
                    sql.AppendLine("  , KJ_KYYOBIT2 = :KJ_KYYOBIT2");
                    sql.AppendLine("  , KJ_KYAYOBI2 = :KJ_KYAYOBI2");
                    sql.AppendLine("  , CD_VCL = :CD_VCL");
                    sql.AppendLine("  , MJ_SYASYU = :MJ_SYASYU");
                    sql.AppendLine("  , MJ_COLOR = :MJ_COLOR");
                    sql.AppendLine("  , DT_SHODO = :DT_SHODO");
                    sql.AppendLine("  , MJ_KONYUTENPO = :MJ_KONYUTENPO");
                    sql.AppendLine("  , FG_NEW = :FG_NEW");
                    sql.AppendLine("  , FG_YOTEI = :FG_YOTEI");
                    sql.AppendLine("  , CD_YOYAKU = :CD_YOYAKU");
                    sql.AppendLine("  , FG_YOYAKU = :FG_YOYAKU");
                    sql.AppendLine("  , MJ_RTMOKUTEKI = :MJ_RTMOKUTEKI");
                    sql.AppendLine("  , CD_TODOID = :CD_TODOID");
                    sql.AppendLine("  , FG_RYUUI = :FG_RYUUI");
                    sql.AppendLine("  , FG_TOKUBETU = :FG_TOKUBETU");
                    sql.AppendLine("  , FG_TANJYOBI = :FG_TANJYOBI");
                    sql.AppendLine("  , FG_EKEA = :FG_EKEA");
                    sql.AppendLine("  , CD_UKEST = :CD_UKEST");
                    sql.AppendLine("  , CD_UMOKUTEKI = :CD_UMOKUTEKI");
                    sql.AppendLine("  , MJ_UMOKUTEKI = :MJ_UMOKUTEKI");
                    sql.AppendLine("  , KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU");
                    sql.AppendLine("  , FG_KYUKEIGAISYUTU = :FG_KYUKEIGAISYUTU");
                    sql.AppendLine("  , DD_UMODORI = :DD_UMODORI");
                    sql.AppendLine("  , TM_UMODORI = :TM_UMODORI");
                    sql.AppendLine("  , MJ_SNTAGYME = :MJ_SNTAGYME");
                    sql.AppendLine("  , FG_SRAITEN = :FG_SRAITEN");
                    sql.AppendLine("  , DT_ZRAITEN = :DT_ZRAITEN");
                    sql.AppendLine("  , DT_KOSIN = :DT_KOSIN");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("  , MJ_MEM = :MJ_MEM");
                    sql.AppendLine("  , DD_SGYOED = :DD_SGYOED");
                    sql.AppendLine("  , TM_SGYOED = :TM_SGYOED");
                    sql.AppendLine("  , DD_MIRAIYOTEI = :DD_MIRAIYOTEI");
                    sql.AppendLine("  , TM_MIRAIYOTEI = :TM_MIRAIYOTEI");
                    sql.AppendLine("  , MJ_MIRAIYOTEI = :MJ_MIRAIYOTEI");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", updatelist.CdCstmr);
                    command.Add(":KB_ONAJI", updatelist.KbOnaji ?? "");
                    command.Add(":KN_OKYAKUSE", updatelist.KnOkyakuse ?? "");
                    command.Add(":KN_OKYAKUME", updatelist.KnOkyakume ?? "");
                    command.Add(":KJ_OKYAKUM", updatelist.KjOkyakum ?? "");
                    command.Add(":KN_SIYOSEI", updatelist.KnSiyosei ?? "");
                    command.Add(":KN_SIYOMEI", updatelist.KnSiyomei ?? "");
                    command.Add(":KJ_SIYOM", updatelist.KjSiyom ?? "");
                    command.Add(":KJ_TANSCMEI", updatelist.KjTanscmei ?? "");
                    command.Add(":KJ_TANSCPMEI", updatelist.KjTanscpmei ?? "");
                    command.Add(":KJ_KYYOBIT1", updatelist.KjKyyobit1 ?? "");
                    command.Add(":KJ_KYAYOBI1", updatelist.KjKyayobi1 ?? "");
                    command.Add(":KJ_KYYOBIT2", updatelist.KjKyyobit2 ?? "");
                    command.Add(":KJ_KYAYOBI2", updatelist.KjKyayobi2 ?? "");
                    command.Add(":CD_VCL", updatelist.CdVcl);
                    command.Add(":MJ_SYASYU", updatelist.MjSyasyu ?? "");
                    command.Add(":MJ_COLOR", updatelist.MjColor ?? "");
                    if (updatelist.DtShodo == null)
                    {
                        command.Add(":DT_SHODO", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":DT_SHODO", updatelist.DtShodo);
                    }
                    command.Add(":MJ_KONYUTENPO", updatelist.MjKonyutenpo ?? "");
                    command.Add(":FG_NEW", updatelist.FgNew ?? "");
                    command.Add(":FG_YOTEI", updatelist.FgYotei ?? "");
                    command.Add(":CD_YOYAKU", updatelist.CdYoyaku);
                    command.Add(":FG_YOYAKU", updatelist.FgYoyaku ?? "");
                    command.Add(":MJ_RTMOKUTEKI", updatelist.MjRtmokuteki ?? "");
                    if (string.IsNullOrWhiteSpace(Convert.ToString(updatelist.CdTodoid)))
                    {
                        command.Add(":CD_TODOID", 0);
                    }
                    else
                    {
                        command.Add(":CD_TODOID", updatelist.CdTodoid);
                    }
                    command.Add(":FG_RYUUI", updatelist.FgRyuui ?? "");
                    command.Add(":FG_TOKUBETU", updatelist.FgTokubetu ?? "");
                    command.Add(":FG_TANJYOBI", updatelist.FgTanjyobi ?? "");
                    command.Add(":FG_EKEA", updatelist.FgEkea ?? "");
                    command.Add(":CD_UKEST", updatelist.CdUkest ?? "");
                    command.Add(":CD_UMOKUTEKI", updatelist.CdUmokuteki ?? "");
                    command.Add(":MJ_UMOKUTEKI", updatelist.MjUmokuteki ?? "");
                    command.Add(":KB_UMATIGAISYUTU", updatelist.KbUmatigaisyutu ?? "");
                    command.Add(":FG_KYUKEIGAISYUTU", updatelist.FgKyukeigaisyutu ?? "");
                    command.Add(":DD_UMODORI", updatelist.DdUmodori ?? "");
                    command.Add(":TM_UMODORI", updatelist.TmUmodori ?? "");
                    command.Add(":MJ_SNTAGYME", updatelist.MjSntagyme ?? "");
                    command.Add(":FG_SRAITEN", updatelist.FgSraiten ?? "");
                    if (updatelist.DtZraiten == null)
                    {
                        command.Add(":DT_ZRAITEN", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":DT_ZRAITEN", updatelist.DtZraiten);
                    }
                    command.Add(":DT_KOSIN", updatelist.DtKosin);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":MJ_MEM", updatelist.MjMem ?? "");
                    command.Add(":DD_SGYOED", updatelist.DdSgyoed ?? "");
                    command.Add(":TM_SGYOED", updatelist.TmSgyoed ?? "");
                    command.Add(":DD_MIRAIYOTEI", updatelist.DdMiraiyotei ?? "");
                    command.Add(":TM_MIRAIYOTEI", updatelist.TmMiraiyotei ?? "");
                    command.Add(":MJ_MIRAIYOTEI", updatelist.MjMiraiyotei ?? "");
                    command.Add(":CD_RTT", updatelist.CdRtt);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("UpdateOptionReservationInfo Update Error TVWL225T : CdRtt="+ updatelist.CdRtt, ex);
            }

            return ret;
        }

        /// <summary>
        /// おもてなし_車両基本に車両情報を更新
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="cdNorikusi"></param>
        /// <param name="kbNosyasyu"></param>
        /// <param name="cdNogyotai"></param>
        /// <param name="cdNogyotaiId"></param>
        public int UpdateVehicleInfo(decimal cdVcl, decimal cdCstmr,string cdNorikusi, string kbNosyasyu, string cdNogyotai, string cdNogyotaiId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE ");
                sql.AppendLine(" TVWL011T T ");
                sql.AppendLine(" SET ");
                sql.AppendLine("  T.KJ_RIKUSIM = :KJ_RIKUSIM ");
                sql.AppendLine("  , T.KB_NOSYASYU = :KB_NOSYASYU ");
                sql.AppendLine("  , T.CD_NOGYOTAI = :CD_NOGYOTAI");
                sql.AppendLine("  , T.CD_NOGYOTAID = :CD_NOGYOTAID");
                sql.AppendLine("  , T.CD_NORIKUSI = ");
                sql.AppendLine("  ( ");
                sql.AppendLine("    SELECT ");
                sql.AppendLine("      M.CD_RIKUSI ");
                sql.AppendLine("    FROM ");
                sql.AppendLine("      TBV0213M M ");
                sql.AppendLine("    WHERE ");
                sql.AppendLine("      M.CD_HANBAITEN = T.CD_HANBAITEN ");
                sql.AppendLine("      AND M.CD_KAISYA = T.CD_KAISYA ");
                sql.AppendLine("      AND RTRIM(M.KJ_RIKUSIM, ' 　') = RTRIM(:KJ_RIKUSIM,' 　') ");
                sql.AppendLine("  ) ");
                sql.AppendLine("  , T.DT_KOSIN = SYSDATE ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("  T.CD_VCL = :CD_VCL ");
                sql.AppendLine("  AND T.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("  AND T.CD_HANBAITEN = :CD_HANBAITEN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":KJ_RIKUSIM", cdNorikusi);
                command.Add(":KB_NOSYASYU", kbNosyasyu);
                command.Add(":CD_NOGYOTAI", cdNogyotai);
                command.Add(":CD_NOGYOTAID", cdNogyotaiId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// おもてなし_顧客基本から仮コードを0に変更
        /// </summary>
        /// <param name="cdCstmr"></param>
        public int UpdateCustomerInfo(decimal cdCstmr)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE ");
                sql.AppendLine(" TVWL010T ");
                sql.AppendLine(" SET ");
                sql.AppendLine("  KB_TEMP = :KB_TEMP");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("  CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("  AND CD_HANBAITEN = :CD_HANBAITEN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":KB_TEMP", 0);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// おもてなし_車両基本から仮コードを0に変更
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        public int UpdateVehicleInfoRegist(decimal cdVcl, decimal cdCstmr)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE ");
                sql.AppendLine(" TVWL011T ");
                sql.AppendLine(" SET ");
                sql.AppendLine("  KB_TEMP = :KB_TEMP");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("  CD_VCL = :CD_VCL ");
                sql.AppendLine("  AND CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("  AND CD_HANBAITEN = :CD_HANBAITEN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":KB_TEMP", 0);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 来店予定リストDBから仮コードを0に変更
        /// </summary>
        /// <param name="cdYoyaku"></param>
        public int UpdateReservationKbTemp(decimal cdYoyaku)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE ");
                sql.AppendLine(" TVWL101T ");
                sql.AppendLine(" SET ");
                sql.AppendLine("  KB_TEMP = :KB_TEMP");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("  CD_YOYAKU = :CD_YOYAKU ");
                sql.AppendLine("  AND CD_HANBAITEN = :CD_HANBAITEN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":KB_TEMP", 0);
                command.Add(":CD_YOYAKU", cdYoyaku);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }
    }
}
