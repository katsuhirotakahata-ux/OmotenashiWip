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
                                                + "     , CdDnorikusi "
                                                + "     , CD_DNORIKUSI "
                                                + "     , KJ_DRIKUSIM "
                                                + "     , KB_DNOSYASYU "
                                                + "     , CD_DNOGYOTAI "
                                                + "     , CD_DNOGYOTAID "
                                                + "     , NO_DNOSEIRI "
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
                sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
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
                sb.AppendLine(",CD_MOKUTEKI");

                command.CommandText = sb.ToString();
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
                sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",CD_MOKUTEKI");

                command.CommandText = sb.ToString();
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
            sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine(" AND CD_VCL = :CD_VCL");
            sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
            sb.AppendLine(" AND (KB_DELETE IS NULL");
            sb.AppendLine("  OR KB_DELETE = '0')");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" CD_MOKUTEKI");
            sb.AppendLine(",TM_YOTEI");

            command.CommandText = sb.ToString();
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
            sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine(" AND CD_VCL = :CD_VCL");
            sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
            sb.AppendLine(" AND (KB_DELETE IS NULL");
            sb.AppendLine("  OR KB_DELETE = '0')");
            //来店目的Viewに存在していることを条件とする。
            sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V WHERE V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" CD_MOKUTEKI");
            sb.AppendLine(",TM_YOTEI");

            command.CommandText = sb.ToString();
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
        public List<ReservationDTO> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            StringBuilder sb = new StringBuilder(SELECT_RESERVATION);
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            //車両登録番号がすべて空白でない場合は、「会社コード、店舗コード、予約年月日、車両登録番号」で検索する
            if (rikusiMe != "" && syasyuKb != "" && gyotaiCd != "" && seiriNo != "")
            {
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND TRIM(KJ_RIKUSIM) = :KJ_RIKUSIM");
                sb.AppendLine(" AND KB_NOSYASYU = :KB_NOSYASYU");
                sb.AppendLine(" AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sb.AppendLine(" AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                //来店目的Viewに存在していることを条件とする。
                sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V WHERE V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",CD_MOKUTEKI");

                command.CommandText = sb.ToString();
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
                sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");
                sb.AppendLine(" AND (KB_DELETE IS NULL");
                sb.AppendLine("  OR KB_DELETE = '0')");
                //来店目的Viewに存在していることを条件とする。
                sb.AppendLine(" AND EXISTS(SELECT 1 FROM TVWL107V V WHERE V.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sb.AppendLine(" ORDER BY");
                sb.AppendLine(" TM_YOTEI");
                sb.AppendLine(",CD_MOKUTEKI");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
            }
            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }


        #endregion
    }
}
