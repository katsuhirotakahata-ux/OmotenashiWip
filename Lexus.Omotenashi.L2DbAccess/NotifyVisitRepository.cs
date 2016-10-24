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
        public int MergeTVWL215M(TVWL215MDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TVWL215M");
            sb.AppendLine("USING DUAL");
            sb.AppendLine("ON (TVWL215M.CD_CSTMR = :CD_CSTMR)");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("  UPDATE");
            sb.AppendLine("     SET KN_SIMEI   = :KN_SIMEI,");
            sb.AppendLine("         KJ_SIMEI   = :KJ_SIMEI,");
            sb.AppendLine("         CD_TNTSC   = :CD_TNTSC,");
            sb.AppendLine("         NO_TEL     = :NO_TEL,");
            sb.AppendLine("         DT_KOSIN   = :DT_KOSIN,");
            sb.AppendLine("         CD_KSNSYA  = :CD_KSNSYA,");
            sb.AppendLine("         CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("  INSERT INTO");
            sb.AppendLine("    (CD_CSTMR,");
            sb.AppendLine("     CD_DCSTMR,");
            sb.AppendLine("     CD_KAISYA,");
            sb.AppendLine("     CD_TENPO,");
            sb.AppendLine("     KN_SIMEI,");
            sb.AppendLine("     KJ_SIMEI,");
            sb.AppendLine("     CD_TNTSC,");
            sb.AppendLine("     NO_TEL,");
            sb.AppendLine("     DT_SAKUSEI,");
            sb.AppendLine("     DT_KOSIN,");
            sb.AppendLine("     CD_SKSISYA,");
            sb.AppendLine("     CD_KSNSYA,");
            sb.AppendLine("     CD_SKSIKINO,");
            sb.AppendLine("     CD_KSNKINO)");
            sb.AppendLine("  VALUES");
            sb.AppendLine("    (:CD_CSTMR,");
            sb.AppendLine("     :CD_DCSTMR,");
            sb.AppendLine("     :CD_KAISYA,");
            sb.AppendLine("     :CD_TENPO,");
            sb.AppendLine("     :KN_SIMEI,");
            sb.AppendLine("     :KJ_SIMEI,");
            sb.AppendLine("     :CD_TNTSC,");
            sb.AppendLine("     :NO_TEL,");
            sb.AppendLine("     :DT_SAKUSEI,");
            sb.AppendLine("     :DT_KOSIN,");
            sb.AppendLine("     :CD_SKSISYA,");
            sb.AppendLine("     :CD_KSNSYA,");
            sb.AppendLine("     :CD_SKSIKINO,");
            sb.AppendLine("     :CD_KSNKINO)");

            command.CommandText = sb.ToString();

            // パラメータ構築
            //command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":CD_CSTMR", dto.CdCstmr);
            command.Add(":CD_DCSTMR", dto.CdDcstmr);
            command.Add(":KN_SIMEI", dto.KnSimei);
            command.Add(":KJ_SIMEI", dto.KjSimei);
            command.Add(":CD_TNTSC", dto.CdTntsc);
            command.Add(":NO_TEL", dto.NoTel);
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

            sb.AppendLine("MERGE INTO TVWL216M");
            sb.AppendLine("USING DUAL");
            sb.AppendLine("ON (TVWL216M.CD_VCL = :CD_VCL)");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("  UPDATE");
            sb.AppendLine("     SET MJ_SYAMEI     = :MJ_SYAMEI,");
            sb.AppendLine("         MJ_COLOR      = :MJ_COLOR,");
            sb.AppendLine("         DD_SYOTORO    = :DD_SYOTORO,");
            sb.AppendLine("         MJ_KONYUTENPO = :MJ_KONYUTENPO,");
            sb.AppendLine("         DT_KOSIN      = :DT_KOSIN,");
            sb.AppendLine("         CD_KSNSYA     = :CD_KSNSYA,");
            sb.AppendLine("         CD_KSNKINO    = :CD_KSNKINO");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("  INSERT INTO");
            sb.AppendLine("    (CD_VCL,");
            sb.AppendLine("     CD_CSTMR,");
            sb.AppendLine("     CD_KAISYA,");
            sb.AppendLine("     CD_TENPO,");
            sb.AppendLine("     CD_NORIKUSI,");
            sb.AppendLine("     KJ_RIKUSIM,");
            sb.AppendLine("     KB_NOSYASYU,");
            sb.AppendLine("     CD_NOGYOTAI,");
            sb.AppendLine("     CD_NOGYOTAID,");
            sb.AppendLine("     NO_NOSEIRI,");
            sb.AppendLine("     MJ_SYAMEI,");
            sb.AppendLine("     MJ_COLOR,");
            sb.AppendLine("     DD_SYOTORO,");
            sb.AppendLine("     MJ_KONYUTENPO,");
            sb.AppendLine("     DT_SAKUSEI,");
            sb.AppendLine("     DT_KOSIN,");
            sb.AppendLine("     CD_SKSISYA,");
            sb.AppendLine("     CD_KSNSYA,");
            sb.AppendLine("     CD_SKSIKINO,");
            sb.AppendLine("     CD_KSNKINO)");
            sb.AppendLine("  VALUES");
            sb.AppendLine("    (:CD_VCL,");
            sb.AppendLine("     :CD_CSTMR,");
            sb.AppendLine("     :CD_KAISYA,");
            sb.AppendLine("     :CD_TENPO,");
            sb.AppendLine("     :CD_NORIKUSI,");
            sb.AppendLine("     :KJ_RIKUSIM,");
            sb.AppendLine("     :KB_NOSYASYU,");
            sb.AppendLine("     :CD_NOGYOTAI,");
            sb.AppendLine("     :CD_NOGYOTAID,");
            sb.AppendLine("     :NO_NOSEIRI,");
            sb.AppendLine("     :MJ_SYAMEI,");
            sb.AppendLine("     :MJ_COLOR,");
            sb.AppendLine("     :DD_SYOTORO,");
            sb.AppendLine("     :MJ_KONYUTENPO,");
            sb.AppendLine("     :DT_SAKUSEI,");
            sb.AppendLine("     :DT_KOSIN,");
            sb.AppendLine("     :CD_SKSISYA,");
            sb.AppendLine("     :CD_KSNSYA,");
            sb.AppendLine("     :CD_SKSIKINO,");
            sb.AppendLine("     :CD_KSNKINO)");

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
