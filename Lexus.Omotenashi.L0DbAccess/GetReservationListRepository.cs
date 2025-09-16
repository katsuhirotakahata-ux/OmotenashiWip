using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    class GetReservationListRepository : BaseRepository, IGetReservationListRepository
    {
        #region 定数
        private const string SELECT_RESERVATION = "SELECT CD_KAISYA "
                                                + "     , CD_TENPO "
                                                + "     , CD_OKYAKU "
                                                + "     , DT_YOYAKU "
                                                + "     , CD_YOYAKU "
                                                + "     , CD_SMBYOYAKU "
                                                + "     , TM_YOTEI "
                                                + "     , KN_OKYAKUSE "
                                                + "     , KN_OKYAKUME "
                                                + "     , KJ_OKYAKUM1 "
                                                + "     , KJ_OKYAKUM2 "
                                                + "     , KJ_RIKUSIM "
                                                + "     , KB_NOSYASYU "
                                                + "     , CD_NOGYOTAI "
                                                + "     , CD_NOGYOTAID "
                                                + "     , NO_NOSEIRI "
                                                + "     , MJ_SYAMEI "
                                                + "     , KJ_COLOR "
                                                + "     , CD_COLOR "
                                                + "     , KJ_SYARYOPOINT "
                                                + "     , CD_MOKUTEKI "
                                                + "     , MJ_MOKUA "
                                                + "     , MJ_MOKUP "
                                                + "     , CD_NYUSYUKKO "
                                                + "     , MJ_DAISYAME "
                                                + "     , KJ_HANTENPO "
                                                + "     , KJ_BUNRUI "
                                                + "     , KJ_TANTO "
                                                + "     , KJ_MEKA "
                                                + "     , DD_SYKNMANR "
                                                + "     , DD_SYODOTOR "
                                                + "     , NU_SOUKOUKM "
                                                + "     , MJ_MEM "
                                                + "     , MJ_SIYOSYA "
                                                + "     , CD_STATUS "
                                                + "     , CD_VCL "
                                                + "     , CD_CSTMR "
                                                + "     , CD_RTT "
                                                + "     , CD_TODOID "
                                                + "     , CD_TNTSC "
                                                + "     , NO_TEL "
                                                + "     , DD_HKYOTEI "
                                                + "     , TM_HKYOTEI "
                                                + "     , DD_SGYOED "
                                                + "     , TM_SGYOED "
                                                + "     , KB_EXTBIRTH "
                                                + "     , KB_EXTECARE "
                                                + "     , KB_EXTVIP "
                                                + "     , KB_LYOYAKU "
                                                + "     , MJ_SNTAGYME "
                                                + "     , CD_DNORIKUSI "
                                                + "     , KJ_DRIKUSIM "
                                                + "     , KB_DNOSYASYU "
                                                + "     , CD_DNOGYOTAI "
                                                + "     , CD_DNOGYOTAID "
                                                + "     , NO_DNOSEIRI "
                                                + "     , KB_SENSHA"
                                                + "     , KB_TOROKMOT"
                                                + "  FROM TVWL101T ";
        #endregion

        #region コンストラクタ
        public GetReservationListRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiMe">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            //車両登録番号がすべて空白でない場合は、「会社コード、店舗コード、予約年月日、車両登録番号」で検索する
            if (rikusiMe != "" && syasyuKb != "" && gyotaiCd != "" && seiriNo != "")
            {
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND TRIM(KJ_RIKUSIM) = :KJ_RIKUSIM");
                sb.AppendLine(" AND KB_NOSYASYU = :KB_NOSYASYU");
                sb.AppendLine(" AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sb.AppendLine(" AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",TO_NUMBER(CD_MOKUTEKI)");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":KJ_RIKUSIM", rikusiMe);
                command.Add(":KB_NOSYASYU", syasyuKb);
                command.Add(":CD_NOGYOTAI", gyotaiCd.PadRight(3));
                command.Add(":NO_NOSEIRI", seiriNo);
            }
            else
            {
                //車両登録番号のいずれかが空白の場合は、「会社コード、店舗コード、予約年月日」で検索する
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",TO_NUMBER(CD_MOKUTEKI)");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
            }
            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine(" AND CD_VCL = :CD_VCL");
            sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
            sb.AppendLine(" AND (KB_DELETE IS NULL");
            sb.AppendLine("  OR KB_DELETE = '0')");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" TO_NUMBER(CD_MOKUTEKI)");
            sb.AppendLine(",TM_YOTEI");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);

            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }
        /// <summary>
        /// 予定リストを取得(来店通知時）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine(" AND CD_VCL = :CD_VCL");
            sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
            sb.AppendLine(" AND (KB_DELETE IS NULL");
            sb.AppendLine("  OR KB_DELETE = '0')");
            //来店目的Viewに存在していることを条件とする。
            sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V");
            sb.AppendLine("                WHERE V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
            sb.AppendLine("                  AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" TO_NUMBER(CD_MOKUTEKI)");
            sb.AppendLine(",TM_YOTEI");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);

            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }


        /// <summary>
        /// 予定リストを取得(来店通知時）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiMe">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, bool kohoFlg = false)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            if (kohoFlg)
            {
                //候補検索の場合
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND KB_TEMP = :KB_TEMP");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                //来店目的Viewに存在していることを条件とする。
                sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V");
                sb.AppendLine("                WHERE V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sb.AppendLine("                  AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",TO_NUMBER(CD_MOKUTEKI)");
                sb.AppendLine(",CD_YOYAKU");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":NO_NOSEIRI", seiriNo);
                command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.TEMP);
            }
            else
            {
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND TRIM(KJ_RIKUSIM) = :KJ_RIKUSIM");
                sb.AppendLine(" AND KB_NOSYASYU = :KB_NOSYASYU");
                sb.AppendLine(" AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sb.AppendLine(" AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                sb.AppendLine(" AND KB_TEMP = :KB_TEMP");
                //来店目的Viewに存在していることを条件とする。
                sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V");
                sb.AppendLine("                WHERE V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sb.AppendLine("                  AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",TO_NUMBER(CD_MOKUTEKI)");
                sb.AppendLine(",CD_YOYAKU");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":KJ_RIKUSIM", rikusiMe);
                command.Add(":KB_NOSYASYU", syasyuKb);
                command.Add(":CD_NOGYOTAI", gyotaiCd.PadRight(3));
                command.Add(":NO_NOSEIRI", seiriNo);
                command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.DEFAULT);
            }
            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 候補予定リストを取得(来店通知時）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetOptionReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            //車両登録番号が空白でない場合は、「会社コード、店舗コード、予約年月日、車両登録番号」で検索する
            if (seiriNo != "")
            {
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                //来店目的Viewに存在していることを条件とする。
                sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V");
                sb.AppendLine("                WHERE V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sb.AppendLine("                  AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",TO_NUMBER(CD_MOKUTEKI)");
                sb.AppendLine(",CD_YOYAKU");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":NO_NOSEIRI", seiriNo);
            }
            else
            {
                //車両登録番号のいずれかが空白の場合は、「会社コード、店舗コード、予約年月日」で検索する
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                //来店目的Viewに存在していることを条件とする。
                sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V");
                sb.AppendLine("                WHERE V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sb.AppendLine("                  AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",TO_NUMBER(CD_MOKUTEKI)");
                sb.AppendLine(",CD_YOYAKU");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
            }
            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }


        /// <summary>
        /// 引数で取得した項目で来店予定リストDBを検索し、抽出した来店予定リスト及び件数を返す。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">抽出したい年月日（YYYYMMDD）</param>
        /// <param name="rikusiMe">陸支名称</param>
        /// <param name="syasyuKb">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <returns>抽出した来店予定リスト</returns>
        public List<ReservationDTO> GetReservationListDaisya(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            sb.AppendLine(" INNER JOIN ");
            sb.AppendLine(" (SELECT ");
            sb.AppendLine(" CD_HANBAITEN AS LOANER_CD_HANBAITEN ");
            sb.AppendLine(" ,CD_KAISYA AS LOANER_CD_KAISYA ");
            sb.AppendLine(" ,CD_TENPO AS LOANER_CD_TENPO ");
            sb.AppendLine(" ,DT_YOYAKU AS LOANER_DT_YOYAKU ");
            sb.AppendLine(" ,TM_YOTEI AS LOANER_TM_YOTEI ");
            sb.AppendLine(" ,CD_VCL AS LOANER_CD_VCL ");
            sb.AppendLine(" ,CD_CSTMR AS LOANER_CD_CSTMR ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("  TVWL101T ");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("  AND CD_TENPO = :CD_TENPO ");
            sb.AppendLine("  AND DT_YOYAKU = :DT_YOYAKU ");
            sb.AppendLine("  AND TRIM(KJ_DRIKUSIM) = :KJ_DRIKUSIM ");
            sb.AppendLine("  AND KB_DNOSYASYU = :KB_DNOSYASYU ");
            sb.AppendLine("  AND CD_DNOGYOTAI = :CD_DNOGYOTAI ");
            sb.AppendLine("  AND NO_DNOSEIRI = :NO_DNOSEIRI ");
            sb.AppendLine("  AND CD_NYUSYUKKO LIKE ('2%') ");
            sb.AppendLine("  AND CD_STATUS = '01' ");
            sb.AppendLine("  AND (KB_DELETE IS NULL ");
            sb.AppendLine("  OR KB_DELETE = '0')) T101_LOANER");
            sb.AppendLine(" ON ");
            sb.AppendLine(" TVWL101T.CD_HANBAITEN = T101_LOANER.LOANER_CD_HANBAITEN ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.CD_KAISYA = T101_LOANER.LOANER_CD_KAISYA ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.CD_TENPO = T101_LOANER.LOANER_CD_TENPO ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.DT_YOYAKU = T101_LOANER.LOANER_DT_YOYAKU ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.TM_YOTEI = T101_LOANER.LOANER_TM_YOTEI ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.CD_VCL = T101_LOANER.LOANER_CD_VCL ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.CD_CSTMR = T101_LOANER.LOANER_CD_CSTMR ");
            sb.AppendLine(" AND ");
            sb.AppendLine(" TVWL101T.CD_STATUS = '01' ");
            sb.AppendLine(" AND (TVWL101T.KB_DELETE IS NULL ");
            sb.AppendLine(" OR TVWL101T.KB_DELETE = '0') ");

            sb.AppendLine(" ORDER BY ");
            sb.AppendLine("  TM_YOTEI,TO_NUMBER(CD_MOKUTEKI) ");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":KJ_DRIKUSIM", rikusiMe);
            command.Add(":KB_DNOSYASYU", syasyuKb);
            command.Add(":CD_DNOGYOTAI", gyotaiCd.PadRight(3));
            command.Add(":NO_DNOSEIRI", seiriNo);
            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 予約候補件数取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtYoyaku">予約日</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <returns>件数</returns>
        public int GetOptionReservationCount(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            int count = 0;
            //車両登録番号が空白でない場合は、「会社コード、店舗コード、予約年月日、車両登録番号」で検索する
            if (seiriNo != "")
            {
                sb.Append("SELECT ");
                sb.Append("    COUNT(1) ");
                sb.Append("FROM ");
                sb.Append("    ( ");
                sb.Append("        SELECT DISTINCT ");
                sb.Append("            CD_CSTMR ");
                sb.Append("            , CD_VCL ");
                sb.Append("        FROM ");
                sb.Append("            TVWL101T ");
                sb.Append("        WHERE ");
                sb.Append("            CD_HANBAITEN = :CD_HANBAITEN ");
                sb.Append("            AND CD_KAISYA = :CD_KAISYA ");
                sb.Append("            AND CD_TENPO = :CD_TENPO ");
                sb.Append("            AND DT_YOYAKU = :DT_YOYAKU ");
                sb.Append("            AND NO_NOSEIRI = :NO_NOSEIRI ");
                sb.Append("            AND MJ_MOKUP IS NOT NULL ");
                sb.Append("            AND KB_DELETE <> 1 ");
                sb.Append("            AND KB_TEMP = '1' ");
                //来店目的Viewに存在していることを条件とする。
                sb.Append("            AND EXISTS ( ");
                sb.Append("                SELECT ");
                sb.Append("                    1 ");
                sb.Append("                FROM ");
                sb.Append("                    TVWL107V V ");
                sb.Append("                WHERE ");
                sb.Append("                    V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                sb.Append("                    AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU ");
                sb.Append("            ) ");
                sb.Append("    ) TEMP ");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":NO_NOSEIRI", seiriNo);
            }
            count = Convert.ToInt32(this.ExecuteScalar(command));
            return count;
        }
        #endregion
    }

}
