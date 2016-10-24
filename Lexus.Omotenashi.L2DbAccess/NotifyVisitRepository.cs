using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    class NotifyVisitRepository : BaseRepository, INotifyVisitRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public NotifyVisitRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL201T(TVWL201TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL201T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , FG_TOHO");
            sb.AppendLine("  , DT_KENTI");
            sb.AppendLine("  , KJ_RIKUSIM");
            sb.AppendLine("  , KB_NOSYASYU");
            sb.AppendLine("  , CD_NOGYOTAI");
            sb.AppendLine("  , NO_NOSEIRI");
            sb.AppendLine("  , CD_GKAMERA");
            sb.AppendLine("  , KB_SYASYU");
            sb.AppendLine("  , MJ_VCLPICNM");
            sb.AppendLine("  , KB_RTT");
            sb.AppendLine("  , CD_UKEST");
            sb.AppendLine("  , CD_UKESYA");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :FG_TOHO");
            sb.AppendLine("  , :DT_KENTI");
            sb.AppendLine("  , :KJ_RIKUSIM");
            sb.AppendLine("  , :KB_NOSYASYU");
            sb.AppendLine("  , :CD_NOGYOTAI");
            sb.AppendLine("  , :NO_NOSEIRI");
            sb.AppendLine("  , :CD_GKAMERA");
            sb.AppendLine("  , :KB_SYASYU");
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjVclpicnm) ? "null" : "'" + dto.MjVclpicnm + "'"));
            sb.AppendLine("  , :KB_RTT");
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.CdUkest) ? "null" : "'" + dto.CdUkest + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.CdUkesya) ? "null" : "'" + dto.CdUkesya + "'"));
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":FG_TOHO", dto.FgToho);
            command.Add(":DT_KENTI", dto.DtKenti);
            command.Add(":KJ_RIKUSIM", dto.KjRikusim);
            command.Add(":KB_NOSYASYU", dto.KbNosyasyu);
            command.Add(":CD_NOGYOTAI", dto.CdNogyotai);
            command.Add(":NO_NOSEIRI", dto.NoNoseiri);
            command.Add(":CD_GKAMERA", dto.CdGkamera);
            command.Add(":KB_SYASYU", dto.KbSyasyu);
            //command.Add(":MJ_VCLPICNM", dto.MjVclpicnm);
            command.Add(":KB_RTT", dto.KbRtt);
            //command.Add(":CD_UKEST", dto.CdUkest);
            //command.Add(":CD_UKESYA", dto.CdUkesya);
            command.Add(":DT_SAKUSEI", dto.DtSakusei);
            command.Add(":DT_KOSIN", dto.DtKosin);
            command.Add(":CD_SKSISYA", dto.CdSksisya);
            command.Add(":CD_KSNSYA", dto.CdKsnsya);
            command.Add(":CD_SKSIKINO", dto.CdSksikino);
            command.Add(":CD_KSNKINO", dto.CdKsnkino);

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知_車両テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_車両テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL202T(TVWL202TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL202T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , ID_VHC");
            sb.AppendLine("  , MJ_SYASYU");
            sb.AppendLine("  , CD_COLOR");
            sb.AppendLine("  , MJ_COLOR");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :ID_VHC");
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjSyasyu) ? "null" : "'" + dto.MjSyasyu + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.CdColor) ? "null" : "'" + dto.CdColor + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjColor) ? "null" : "'" + dto.MjColor + "'"));
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":ID_VHC", dto.IdVhc);
            command.Add(":DT_SAKUSEI", dto.DtSakusei);
            command.Add(":DT_KOSIN", dto.DtKosin);
            command.Add(":CD_SKSISYA", dto.CdSksisya);
            command.Add(":CD_KSNSYA", dto.CdKsnsya);
            command.Add(":CD_SKSIKINO", dto.CdSksikino);
            command.Add(":CD_KSNKINO", dto.CdKsnkino);

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知_顧客テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL203T(TVWL203TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL203T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , ID_CSTMR");
            sb.AppendLine("  , MJ_SHASIN");
            sb.AppendLine("  , KN_MEIGIME");
            sb.AppendLine("  , KJ_MEIGIME");
            sb.AppendLine("  , CD_TNTSC");
            sb.AppendLine("  , KJ_TNTSC");
            sb.AppendLine("  , CD_TNTSV");
            sb.AppendLine("  , KJ_TNTSV");
            sb.AppendLine("  , MJ_KONYUTENPO");
            sb.AppendLine("  , CD_SEIBETU");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.IdCstmr) ? "null" : "'" + dto.IdCstmr + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjShasin) ? "null" : "'" + dto.MjShasin + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.KnMeigime) ? "null" : "'" + dto.KnMeigime + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.KjMeigime) ? "null" : "'" + dto.KjMeigime + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.CdTntsc) ? "null" : "'" + dto.CdTntsc + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.KjTntsc) ? "null" : "'" + dto.KjTntsc + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.CdTntsv) ? "null" : "'" + dto.CdTntsv + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.KjTntsv) ? "null" : "'" + dto.KjTntsv + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjKonyutenpo) ? "null" : "'" + dto.MjKonyutenpo + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.CdSeibetu) ? "null" : "'" + dto.CdSeibetu + "'"));
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            //command.Add(":ID_CSTMR", dto.IdCstmr);
            //command.Add(":MJ_SHASIN", dto.MjShasin);
            //command.Add(":KN_MEIGIME", dto.KnMeigime);
            //command.Add(":KJ_MEIGIME", dto.KjMeigime);
            //command.Add(":CD_TNTSC", dto.CdTntsc);
            //command.Add(":KJ_TNTSC", dto.KjTntsc);
            //command.Add(":CD_TNTSV", dto.CdTntsv);
            //command.Add(":KJ_TNTSV", dto.KjTntsv);
            //command.Add(":MJ_KONYUTENPO", dto.MjKonyutenpo);
            //command.Add(":CD_SEIBETU", dto.CdSeibetu);
            command.Add(":DT_SAKUSEI", dto.DtSakusei);
            command.Add(":DT_KOSIN", dto.DtKosin);
            command.Add(":CD_SKSISYA", dto.CdSksisya);
            command.Add(":CD_KSNSYA", dto.CdKsnsya);
            command.Add(":CD_SKSIKINO", dto.CdSksikino);
            command.Add(":CD_KSNKINO", dto.CdKsnkino);
            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知_予定テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL204T(TVWL204TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL204T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , CD_YOTEI");
            sb.AppendLine("  , CD_MOKUTEKI");
            sb.AppendLine("  , MJ_MOKUTEKI");
            sb.AppendLine("  , DT_RTYOTEI");
            sb.AppendLine("  , TM_WORKST");
            sb.AppendLine("  , TM_WORKED");
            sb.AppendLine("  , TM_OUT");
            sb.AppendLine("  , MJ_GOYOUMEI");
            sb.AppendLine("  , MJ_TNTMEI");
            sb.AppendLine("  , MJ_BASYO");
            sb.AppendLine("  , MJ_MEKA");
            sb.AppendLine("  , KB_MATIAZUKARI");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :CD_YOTEI");
            sb.AppendLine("  , :CD_MOKUTEKI");
            sb.AppendLine("  , :MJ_MOKUTEKI");
            sb.AppendLine("  , :DT_RTYOTEI");
            sb.AppendLine("  , :TM_WORKST");
            sb.AppendLine("  , :TM_WORKED");
            sb.AppendLine("  , :TM_OUT");
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjGoyoumei) ? "null" : "'" + dto.MjGoyoumei + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjTntmei) ? "null" : "'" + dto.MjTntmei + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjBasyo) ? "null" : "'" + dto.MjBasyo + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.MjMeka) ? "null" : "'" + dto.MjMeka + "'"));
            sb.AppendLine("  , " + (string.IsNullOrEmpty(dto.KbMatiazukari) ? "null" : "'" + dto.KbMatiazukari + "'"));
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":CD_YOTEI", dto.CdYotei);
            command.Add(":CD_MOKUTEKI", dto.CdMokuteki);
            command.Add(":MJ_MOKUTEKI", dto.MjMokuteki);
            command.Add(":DT_RTYOTEI", dto.DtRtyotei);
            command.Add(":TM_WORKST", dto.TmWorkst);
            command.Add(":TM_WORKED", dto.TmWorked);
            command.Add(":TM_OUT", dto.TmOut);
            //command.Add(":MJ_GOYOUMEI", dto.MjGoyoumei);
            //command.Add(":MJ_TNTMEI", dto.MjTntmei);
            //command.Add(":MJ_BASYO", dto.MjBasyo);
            //command.Add(":MJ_MEKA", dto.MjMeka);
            //command.Add(":KB_MATIAZUKARI", dto.KbMatiazukari);
            command.Add(":DT_SAKUSEI", dto.DtSakusei);
            command.Add(":DT_KOSIN", dto.DtKosin);
            command.Add(":CD_SKSISYA", dto.CdSksisya);
            command.Add(":CD_KSNSYA", dto.CdKsnsya);
            command.Add(":CD_SKSIKINO", dto.CdSksikino);
            command.Add(":CD_KSNKINO", dto.CdKsnkino);

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知_eケアテーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL205T(TVWL205TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL205T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_ECARE");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , MJ_MEISYO");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_ECARE");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :MJ_MEISYO");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_ECARE", dto.CdEcare);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":MJ_MEISYO", dto.MjMeisyo);
            command.Add(":DT_SAKUSEI", dto.DtSakusei);
            command.Add(":DT_KOSIN", dto.DtKosin);
            command.Add(":CD_SKSISYA", dto.CdSksisya);
            command.Add(":CD_KSNSYA", dto.CdKsnsya);
            command.Add(":CD_SKSIKINO", dto.CdSksikino);
            command.Add(":CD_KSNKINO", dto.CdKsnkino);

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 該当店舗の端末設定情報を取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <returns>端末設定情報</returns>
        public DataTable GetAllDeviceInfos(string CdKaisya, string CdTenpo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  CD_KAISYA");
            sql.AppendLine("  , CD_TENPO");
            sql.AppendLine("  , CD_TANMATU");
            sql.AppendLine("  , CD_KINOU");
            sql.AppendLine("  , CD_SYAIN");
            sql.AppendLine("  , CD_ZYOGAI");
            sql.AppendLine("  , DT_SAKUSEI");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , CD_SKSISYA");
            sql.AppendLine("  , CD_KSNSYA");
            sql.AppendLine("  , CD_SKSIKINO");
            sql.AppendLine("  , CD_KSNKINO");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL212T");
            sql.AppendLine("WHERE");
            sql.AppendLine("  CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  and CD_TENPO = :CD_TENPO");
            sql.AppendLine("ORDER BY");
            sql.AppendLine("  CD_KAISYA");
            sql.AppendLine("  , CD_TENPO");
            sql.AppendLine("  , CD_TANMATU");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", CdKaisya);
            command.Add(":CD_TENPO", CdTenpo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        #endregion
    }
}
