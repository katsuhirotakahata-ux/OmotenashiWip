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
              + "WHERE CD_VCL = :CD_VCL AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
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
              + "WHERE CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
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
              + "WHERE CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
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
                sql.AppendLine("     ON T1.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("    AND T1.CD_VCL = T2.CD_VCL ");
                sql.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T2.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("    AND T2.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30) ");
                sql.AppendLine("  WHERE T1.CD_YOYAKU = :CD_YOYAKU "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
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
                sql.AppendLine("  WHERE T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("    AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30)");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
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
                                        NVL(TVWL101T.CD_MOKUTEKI, :CD_MOKUTEKI_OTHER)
                                ) CD_YOYAKU 
                            FROM
                                TVWL101T 
                            WHERE
                                CD_KAISYA = :CD_KAISYA 
                                AND CD_TENPO = :CD_TENPO 
                                AND CD_VCL = :CD_VCL 
                                AND CD_CSTMR = :CD_CSTMR 
                                AND DT_YOYAKU = :DT_YOYAKU 
                                AND TM_YOTEI = :TM_YOTEI 
                                AND CD_STATUS <> :CD_STATUS_DELETE 
                                AND KB_DELETE <> :KB_DELETE_DELETE
                            ";

                command.CommandText = sql;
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
                                        NVL(T1.CD_MOKUTEKI, :CD_MOKUTEKI_OTHER)
                                ) CD_YOYAKU 
                            FROM
                                TVWL101T T1 
                                INNER JOIN ( 
                                    SELECT
                                        CD_KAISYA
                                        , CD_TENPO
                                        , CD_VCL
                                        , CD_CSTMR
                                        , DT_YOYAKU
                                        , TM_YOTEI 
                                    FROM
                                        TVWL101T 
                                    WHERE
                                        CD_YOYAKU = :CD_YOYAKU
                                ) T2 
                                    ON T2.CD_KAISYA = T1.CD_KAISYA 
                                    AND T2.CD_TENPO = T1.CD_TENPO 
                                    AND T2.CD_VCL = T1.CD_VCL 
                                    AND T2.CD_CSTMR = T1.CD_CSTMR 
                                    AND T2.DT_YOYAKU = T1.DT_YOYAKU 
                                    AND T2.TM_YOTEI = T1.TM_YOTEI 
                            WHERE
                                T1.CD_STATUS <> :CD_STATUS_DELETE 
                                AND T1.KB_DELETE <> :KB_DELETE_DELETE
                            ";

                command.CommandText = sql;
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
        public decimal? GetNoWash(decimal yoyakuCd)
        {
            decimal? Nowash = null;
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT NO_WASH ");
                sql.AppendLine("   FROM TVWL315T ");
                sql.AppendLine("  WHERE CD_YOYAKU = :CD_YOYAKU ");   

                command.CommandText = sql.ToString();

                // パラメータ構築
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
    }
}
