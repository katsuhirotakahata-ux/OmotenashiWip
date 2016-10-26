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
        public int InsertTVWL225T(TVWL225TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL225T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , DT_KENTI");
            sb.AppendLine("  , KJ_RIKUSIM");
            sb.AppendLine("  , KB_NOSYASYU");
            sb.AppendLine("  , CD_NOGYOTAI");
            sb.AppendLine("  , NO_NOSEIRI");
            sb.AppendLine("  , CD_GCAMERA");
            sb.AppendLine("  , KB_SYASYU");
            sb.AppendLine("  , KB_INOUT");
            sb.AppendLine("  , MJ_VCLPICNM");
            sb.AppendLine("  , KB_RTT");
            sb.AppendLine("  , CD_CSTMR");
            sb.AppendLine("  , KN_MEIGIMEI");
            sb.AppendLine("  , KJ_MEIGIMEI");
            sb.AppendLine("  , KN_SIYOMEI");
            sb.AppendLine("  , KJ_SIYOMEI");
            sb.AppendLine("  , KB_ONAJI");
            sb.AppendLine("  , KJ_TANSCMEI");
            sb.AppendLine("  , KJ_TANSCPMEI");
            sb.AppendLine("  , MJ_TUNAGARI");
            sb.AppendLine("  , MJ_JUYO");
            sb.AppendLine("  , CD_VCL");
            sb.AppendLine("  , MJ_SYASYU");
            sb.AppendLine("  , MJ_COLOR");
            sb.AppendLine("  , DT_SHODO");
            sb.AppendLine("  , MJ_KONYUTENPO");
            sb.AppendLine("  , FG_NEW");
            sb.AppendLine("  , FG_YOTEI");
            sb.AppendLine("  , FG_TOHO");
            sb.AppendLine("  , CD_RAIHOID");
            sb.AppendLine("  , CD_UKEST");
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
            sb.AppendLine("  , :DT_KENTI");
            sb.AppendLine("  , :KJ_RIKUSIM");
            sb.AppendLine("  , :KB_NOSYASYU");
            sb.AppendLine("  , :CD_NOGYOTAI");
            sb.AppendLine("  , :NO_NOSEIRI");
            sb.AppendLine("  , :CD_GCAMERA");
            sb.AppendLine("  , :KB_SYASYU");
            sb.AppendLine("  , :KB_INOUT");
            sb.AppendLine("  , :MJ_VCLPICNM");
            sb.AppendLine("  , :KB_RTT");
            sb.AppendLine("  , :CD_CSTMR");
            sb.AppendLine("  , :KN_MEIGIMEI");
            sb.AppendLine("  , :KJ_MEIGIMEI");
            sb.AppendLine("  , :KN_SIYOMEI");
            sb.AppendLine("  , :KJ_SIYOMEI");
            sb.AppendLine("  , :KB_ONAJI");
            sb.AppendLine("  , :KJ_TANSCMEI");
            sb.AppendLine("  , (");
            sb.AppendLine("SELECT");
            sb.AppendLine("  T2.KJ_SYAINMEI");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL222M T1");
            sb.AppendLine("  LEFT JOIN TBV0214M@AI21J T2");
            sb.AppendLine("    ON T1.CD_PEASYAIN = T2.CD_SYAIN");
            sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
            sb.AppendLine("  AND T2.CD_SYAIN = :KJ_TANSCPMEI)");
            sb.AppendLine("  , :MJ_TUNAGARI");
            sb.AppendLine("  , :MJ_JUYO");
            sb.AppendLine("  , :CD_VCL");
            sb.AppendLine("  , :MJ_SYASYU");
            sb.AppendLine("  , :MJ_COLOR");
            sb.AppendLine("  , :DT_SHODO");
            sb.AppendLine("  , :MJ_KONYUTENPO");
            sb.AppendLine("  , :FG_NEW");
            sb.AppendLine("  , :FG_YOTEI");
            sb.AppendLine("  , :FG_TOHO");
            sb.AppendLine("  , :CD_RAIHOID");
            sb.AppendLine("  , :CD_UKEST");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", ChangeNulltoDBNull(dto.CdRtt));
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));
            command.Add(":CD_TENPO", ChangeNulltoDBNull(dto.CdTenpo));
            command.Add(":DT_KENTI", ChangeNulltoDBNull(dto.DtKenti));
            command.Add(":KJ_RIKUSIM", ChangeNulltoDBNull(dto.KjRikusim));
            command.Add(":KB_NOSYASYU", ChangeNulltoDBNull(dto.KbNosyasyu));
            command.Add(":CD_NOGYOTAI", ChangeNulltoDBNull(dto.CdNogyotai));
            command.Add(":NO_NOSEIRI", ChangeNulltoDBNull(dto.NoNoseiri));
            command.Add(":CD_GCAMERA", ChangeNulltoDBNull(dto.CdGkamera));
            command.Add(":KB_SYASYU", ChangeNulltoDBNull(dto.KbSyasyu));
            command.Add(":KB_INOUT", ChangeNulltoDBNull(dto.KbInout));
            command.Add(":MJ_VCLPICNM", ChangeNulltoDBNull(dto.MjVclpicnm));
            command.Add(":KB_RTT", ChangeNulltoDBNull(dto.KbRtt));
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));
            command.Add(":KN_MEIGIMEI", ChangeNulltoDBNull(dto.KnMeigimei));
            command.Add(":KJ_MEIGIMEI", ChangeNulltoDBNull(dto.KjMeigimei));
            command.Add(":KN_SIYOMEI", ChangeNulltoDBNull(dto.KnSiyomei));
            command.Add(":KJ_SIYOMEI", ChangeNulltoDBNull(dto.KjSiyomei));
            command.Add(":KB_ONAJI", ChangeNulltoDBNull(dto.KbOnaji));
            command.Add(":KJ_TANSCMEI", ChangeNulltoDBNull(dto.KjTanscmei));
            command.Add(":KJ_TANSCPMEI", ChangeNulltoDBNull(dto.KjTanscpmei));
            command.Add(":MJ_TUNAGARI", ChangeNulltoDBNull(dto.MjTunagari));
            command.Add(":MJ_JUYO", ChangeNulltoDBNull(dto.MjJuyo));
            command.Add(":CD_VCL", ChangeNulltoDBNull(dto.CdVcl));
            command.Add(":MJ_SYASYU", ChangeNulltoDBNull(dto.MjSyasyu));
            command.Add(":MJ_COLOR", ChangeNulltoDBNull(dto.MjColor));
            command.Add(":DT_SHODO", ChangeNulltoDBNull(dto.DtShodo));
            command.Add(":MJ_KONYUTENPO", ChangeNulltoDBNull(dto.MjKonyutenpo));
            command.Add(":FG_NEW", ChangeNulltoDBNull(dto.FgNew));
            command.Add(":FG_YOTEI", ChangeNulltoDBNull(dto.FgYotei));
            command.Add(":FG_TOHO", ChangeNulltoDBNull(dto.FgToho));
            command.Add(":CD_RAIHOID", ChangeNulltoDBNull(dto.CdRaihoid));
            command.Add(":CD_UKEST", ChangeNulltoDBNull(dto.CdUkest));
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 顧客基本テーブル作成処理
        /// </summary>
        /// <param name="dto">顧客基本テーブルDTO</param>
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
            sb.AppendLine("  INSERT ");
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
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));
            command.Add(":CD_TENPO", ChangeNulltoDBNull(dto.CdTenpo));
            command.Add(":CD_DCSTMR", ChangeNulltoDBNull(dto.CdDcstmr));
            command.Add(":KN_SIMEI", ChangeNulltoDBNull(dto.KnSimei));
            command.Add(":KJ_SIMEI", ChangeNulltoDBNull(dto.KjSimei));
            command.Add(":CD_TNTSC", ChangeNulltoDBNull(dto.CdTntsc));
            command.Add(":NO_TEL", ChangeNulltoDBNull(dto.NoTel));
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));
            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 車両基本テーブル作成処理
        /// </summary>
        /// <param name="dto">車両基本テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int MergeTVWL216M(TVWL216MDTO dto, DbTransaction tx)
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
            sb.AppendLine("  INSERT ");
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
            command.Add(":CD_VCL", ChangeNulltoDBNull(dto.CdVcl));
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));
            command.Add(":CD_TENPO", ChangeNulltoDBNull(dto.CdTenpo));
            command.Add(":CD_NORIKUSI", ChangeNulltoDBNull(dto.CdNorikusi));
            command.Add(":KJ_RIKUSIM", ChangeNulltoDBNull(dto.KjRikusim));
            command.Add(":KB_NOSYASYU", ChangeNulltoDBNull(dto.KbNosyasyu));
            command.Add(":CD_NOGYOTAI", ChangeNulltoDBNull(dto.CdNogyotai));
            command.Add(":CD_NOGYOTAID", ChangeNulltoDBNull(dto.CdNogyotaid));
            command.Add(":NO_NOSEIRI", ChangeNulltoDBNull(dto.NoNoseiri));
            command.Add(":MJ_SYAMEI", ChangeNulltoDBNull(dto.MjSyamei));
            command.Add(":MJ_COLOR", ChangeNulltoDBNull(dto.MjColor));
            command.Add(":DD_SYOTORO", ChangeNulltoDBNull(dto.DdSyotoro));
            command.Add(":MJ_KONYUTENPO", ChangeNulltoDBNull(dto.MjKonyutenpo));
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));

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

        /// <summary>
        /// nullをDBNullに変換して返す
        /// </summary>
        /// <param name="value">object</param>
        /// <returns>object</returns>
        private object ChangeNulltoDBNull(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            return value;
        }

        #endregion
    }
}
