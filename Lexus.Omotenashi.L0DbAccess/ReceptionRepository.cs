using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 受付共通処理データアクセス
    /// </summary>
    class ReceptionRepository : BaseRepository, IReceptionRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public ReceptionRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        public int ReceptionCompletion(ReceptionCompletionDTO dto)
        {
            int ret = 0;

            // 来店通知テーブル更新処理
            ret = UpdateRaitenTuti(dto);

            return ret;
        }
        
        /// <summary>
        /// 来店通知の受付ステータスチェック
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="statusList">チェック対象の受付ステータスリスト</param>
        /// <returns>
        /// 引数[raitenTutiId]に該当する来店通知の受付ステータスが引数[statusList]と一致する場合True
        /// 上記外の場合はFalse
        /// </returns>
        public bool ReceptionStatusCheck(decimal raitenTutiId, string[] statusList)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * "); 
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                sql.Append("    AND CD_UKEST IN(");
                for (int i = 0; i < statusList.Length; i++)
                {
                    if (i == 0)
                    {
                        sql.Append("'" + statusList[i] + "'");
                    }
                    else
                    {
                        sql.Append(", '" + statusList[i] + "'");
                    }
                }
                sql.AppendLine(") ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// 受付仮登録処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        public int ReceptionTemporarilyRegister(ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UMOKUTEKI = :CD_MOKUTEKI ");
                sql.AppendLine("      , MJ_UMOKUTEKI = :MJ_MOKUTEKI ");
                sql.AppendLine("      , KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
                sql.AppendLine("      , DD_UMODORI = :DD_MODORI ");
                sql.AppendLine("      , TM_UMODORI = :TM_MODORI ");
                sql.AppendLine("      , FG_KYUKEIGAISYUTU = :FG_KYUKEIGAISYUTU ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");

                if (dto.SyaryoId != 0 && dto.MeiKokyakuId != 0)
                {
                    // 車両ID及び名義人顧客IDが共に指定されている場合は
                    // 同一顧客車両の来店通知情報を一律更新する
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                    sql.AppendLine("    AND (DT_KENTI >= TRUNC(SYSDATE) AND DT_KENTI<TRUNC(SYSDATE) +1) ");
                    sql.AppendLine("    AND CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                    sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                    command.Add(":CD_CSTMR", dto.MeiKokyakuId);
                    command.Add(":CD_VCL", dto.SyaryoId);
                    command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                    command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                    command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                    command.Add(":CD_KAISYA", dto.KaisyaCd ?? string.Empty);
                    command.Add(":CD_TENPO", dto.TenpoCd ?? string.Empty);
                }
                else
                {
                    // 車両ID及び名義人顧客IDのいづれかでも指定されていない場合は
                    // 指定された来店通知IDに紐づく来店通知のみ更新する
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                    command.Add(":CD_RTT", dto.RaitenTutiId);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_MOKUTEKI", dto.RaitenMokutekiCd);
                command.Add(":MJ_MOKUTEKI", dto.RaitenMokutekiName);
                command.Add(":KB_UMATIGAISYUTU", dto.MatiazukariKbn ?? string.Empty);
                command.Add(":DD_MODORI", dto.ModoriDate ?? string.Empty);
                command.Add(":TM_MODORI", dto.ModoriTime ?? string.Empty);
                command.Add(":FG_KYUKEIGAISYUTU", dto.KyukeiGaisyutuFlg ?? string.Empty);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店客リストよりメインとなる顧客IDを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>メイン顧客の顧客ID</returns>
        public decimal GetRaitenKyakuMeinKyakuId(decimal raitenTutiId)
        {
            decimal mainCstid = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_CSTMR ");
                sql.AppendLine("   FROM TVWL227T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_HANBAITEN ");
                sql.AppendLine("      , T1.CD_RTT ");
                sql.AppendLine("      , T1.KB_ZOKUGARA ");
                sql.AppendLine("      , T1.DT_SAKUSEI ");
                sql.AppendLine("      , T1.CD_CSTMR "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                var dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    mainCstid = Convert.ToDecimal(dt.Rows[0]["CD_CSTMR"]);
                }
            }
            return mainCstid;
        }

        /// <summary>
        /// 来店通知情報を取得(TVWL225V)
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public DataTable GetRaitenTutiData(decimal raitenTutiId)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225V ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知情報を取得(TVWL225T)
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public DataTable GetRaitenTutiDataOrg(decimal raitenTutiId)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの洗車予約情報(「洗車番号」「作業終了年月日」「作業終了時間」「洗車予約取得元区分」)を更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="noWash">洗車No</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHMM形式)</param>
        /// <param name="kbWashMoto">洗車予約取得元区分</param>
        /// <param name="cdKaisya">会社コード（規定値null）</param>
        /// <param name="cdTenpo">店舗コード（規定値null）</param>
        /// <returns>処理結果コード</returns>
        public int UpdateCarWashReservInfo(decimal cdRtt, decimal cdCstmr, decimal cdVcl, string noWash, string ddSgyoed, string tmSgyoed, string kbWashMoto, string cdKaisya = null, string cdTenpo = null)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.NO_WASH = :NO_WASH ");
                sql.AppendLine("      , T1.DD_SGYOED = :DD_SGYOED ");
                sql.AppendLine("      , T1.TM_SGYOED = :TM_SGYOED ");
                sql.AppendLine("      , T1.KB_WASHMOTO = :KB_WASHMOTO ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");

                if (cdCstmr != 0 && cdVcl != 0)
                {
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                    sql.AppendLine("    AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                    sql.AppendLine("    AND (DT_KENTI >= TRUNC(SYSDATE) AND DT_KENTI < TRUNC(SYSDATE) + 1) ");
                    sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                    command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                    command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                    command.Add(":CD_KAISYA", cdKaisya ?? string.Empty);
                    command.Add(":CD_TENPO", cdTenpo ?? string.Empty);
                }
                else
                {
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
                    command.Add(":CD_RTT", cdRtt);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                if (!string.IsNullOrWhiteSpace(noWash))
                {
                    command.Add(":NO_WASH", noWash);
                }
                else
                {
                    command.Add(":NO_WASH", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(ddSgyoed))
                {
                    command.Add(":DD_SGYOED", ddSgyoed);
                }
                else
                {
                    command.Add(":DD_SGYOED", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(tmSgyoed))
                {
                    command.Add(":TM_SGYOED", tmSgyoed);
                }
                else
                {
                    command.Add(":TM_SGYOED", DBNull.Value);
                }

                if (!string.IsNullOrWhiteSpace(kbWashMoto))
                {
                    command.Add(":KB_WASHMOTO", kbWashMoto);
                }
                else
                {
                    command.Add(":KB_WASHMOTO", DBNull.Value);
                }

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        
        /// <summary>
        /// 来店目的コードに紐付く来店目的分類を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRaitenMokuteki">来店目的コード</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetKbRaitenMokuteki(string kaisyaCd, string tenpoCd, string cdRaitenMokuteki)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_MOKUTEKI");
                sb.AppendLine("  , KB_MOKUTEKI");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL221M");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND CD_MOKUTEKI = :CD_MOKUTEKI");
                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_MOKUTEKI", cdRaitenMokuteki);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの受付情報(「待ち外出区分」「戻り予定日時」「戻り予定時間」)を初期化する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        public int ClearReceptionInfo(decimal NotifyVisitID)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
                sql.AppendLine("      , T1.FG_KYUKEIGAISYUTU = :FG_KYUKEIGAISYUTU ");
                sql.AppendLine("      , T1.DD_UMODORI = :DD_UMODORI ");
                sql.AppendLine("      , T1.TM_UMODORI = :TM_UMODORI ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":KB_UMATIGAISYUTU", DBNull.Value);
                command.Add(":FG_KYUKEIGAISYUTU", DBNull.Value);
                command.Add(":DD_UMODORI", DBNull.Value);
                command.Add(":TM_UMODORI", DBNull.Value);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", NotifyVisitID);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public DataTable GetRaitenTutiData(decimal cdCstmr, decimal cdVcl, string cdKaisya, string cdTenpo)
        {
            var dt = new DataTable();
            using (var command = this.Connection.CreateCommand())
            {
                // SQL構築
                var sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225V ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                sql.AppendLine("    AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_KAISYA", cdKaisya ?? string.Empty);
                command.Add(":CD_TENPO", cdTenpo ?? string.Empty);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 受付ｽﾃｰﾀｽを更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdUkest">受付ステータス</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        public int UpdateUketukeStatus(decimal cdRtt, string cdUkest)
        {
            var ret = 0;
            using (var command = this.Connection.CreateCommand())
            {
                // SQL構築
                var sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.CD_UKEST = :CD_UKEST ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_UKEST", cdUkest);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", cdRtt);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        

        /// <summary>
        /// 予約情報の取得
        /// </summary>
        /// <param name="YoyakuCd">予約ID</param>
        /// <returns></returns>
        public TVWL101TDTO GetYoyakuData(string YoyakuCd)
        {
            TVWL101TDTO dto = new TVWL101TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  *");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL101T");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_YOYAKU = :CD_YOYAKU");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", YoyakuCd);

                DataTable dt = new DataTable();
                this.Fill(dt, command);
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 車両情報の取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public TVWL011TDTO GetSyaryoData(decimal raitenTutiId)
        {
            TVWL011TDTO dto = new TVWL011TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  T2.*");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL225T T1");
                sql.AppendLine("  INNER JOIN TVWL011T T2");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
                sql.AppendLine("    AND T1.CD_VCL = T2.CD_VCL");
                sql.AppendLine("    AND T1.CD_CSTMR = T2.CD_CSTMR");
                sql.AppendLine("WHERE");
                sql.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_RTT = :CD_RTT");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  T1.CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                DataTable dt = new DataTable();
                this.Fill(dt, command);
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 車両情報の更新
        /// </summary>
        /// <param name="dto">車両情報のDTO</param>
        /// <returns>処理結果</returns>
        public int UpdateSyaryoData(TVWL011TDTO dto, decimal syaryoId, decimal kokyakuId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL011T");
                sql.AppendLine("SET");
                sql.AppendLine("   CD_NORIKUSI = :CD_NORIKUSI");
                sql.AppendLine("  , KJ_RIKUSIM = :KJ_RIKUSIM");
                sql.AppendLine("  , KB_NOSYASYU = :KB_NOSYASYU");
                sql.AppendLine("  , CD_NOGYOTAI = :CD_NOGYOTAI");
                sql.AppendLine("  , CD_NOGYOTAID = :CD_NOGYOTAID");
                sql.AppendLine("  , NO_NOSEIRI = :NO_NOSEIRI");
                sql.AppendLine("  , MJ_SYAMEI = :MJ_SYAMEI");
                sql.AppendLine("  , MJ_COLOR = :MJ_COLOR");
                sql.AppendLine("  , DD_SYOTORO = :DD_SYOTORO");
                sql.AppendLine("  , CD_HANKAISY = :CD_HANKAISY");
                sql.AppendLine("  , CD_HANTENPO = :CD_HANTENPO");
                sql.AppendLine("  , MJ_FRAMEKAT = :MJ_FRAMEKAT");
                sql.AppendLine("  , NO_FRAME = :NO_FRAME");
                sql.AppendLine("  , DT_KOSIN = SYSDATE");
                sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  and CD_VCL = :CD_VCL");
                sql.AppendLine("  and CD_CSTMR = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", ChangeNulltoDBNull(syaryoId));
                command.Add(":CD_CSTMR", ChangeNulltoDBNull(kokyakuId));
                command.Add(":CD_NORIKUSI", ChangeNulltoDBNull(dto.CdNorikusi));
                command.Add(":KJ_RIKUSIM", ChangeNulltoDBNull(dto.KjRikusim));
                command.Add(":KB_NOSYASYU", ChangeNulltoDBNull(dto.KbNosyasyu));
                command.Add(":CD_NOGYOTAI", ChangeNulltoDBNull(dto.CdNogyotai));
                command.Add(":CD_NOGYOTAID", ChangeNulltoDBNull(dto.CdNogyotaid));
                command.Add(":NO_NOSEIRI", ChangeNulltoDBNull(dto.NoNoseiri));
                command.Add(":MJ_SYAMEI", ChangeNulltoDBNull(dto.MjSyamei));
                command.Add(":MJ_COLOR", ChangeNulltoDBNull(dto.MjColor));
                command.Add(":DD_SYOTORO", ChangeNulltoDBNull(dto.DdSyotoro));
                command.Add(":CD_HANKAISY", ChangeNulltoDBNull(dto.CdHankaisy));
                command.Add(":CD_HANTENPO", ChangeNulltoDBNull(dto.CdHantenpo));
                command.Add(":MJ_FRAMEKAT", ChangeNulltoDBNull(dto.MjFramekat));
                command.Add(":NO_FRAME", ChangeNulltoDBNull(dto.NoFrame));
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="syaryoId">来店通知ID</param>
        /// <param name="kokyakuId">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int UpdateRaitenTuti(decimal raitenTutiId, decimal syaryoId, decimal kokyakuId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_VCL = :CD_VCL ");
                sql.AppendLine("      , CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", syaryoId);
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", raitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <create>NTPS</create>
        /// <summary>
        /// 来店通知テーブル(TVWL225T)を取得する
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        public TVWL225TDTO GetRaitenTutiReal(decimal rttId)
        {
            TVWL225TDTO dto = new TVWL225TDTO();

            using (DataTable dt = new DataTable())
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT *                ");
                sql.AppendLine("   FROM TVWL225T         ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", rttId);

                // 実行
                this.Fill(dt, command);
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }
            return dto;
        }

        
        /// <summary>
        /// 対象の来店通知データをロックする
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public DataTable LockNotifyVisitInfo(decimal cdRtt)
        {
            DataTable dt = new DataTable();
            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("    FOR UPDATE NOWAIT ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", cdRtt);

                // 実行
                this.Fill(dt, command);
            }
            catch (OracleException oex)
            {
                // ロックできない場合
                if (oex.Number == 54)
                {
                    throw new ApplicationException("7000", oex);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return dt;
        }

        /// <summary>
        /// 引渡予定日時を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>引渡予定日時</returns>
        public DataTable GetHikiwatashiYoteiDate(decimal cdRtt)
        {

            StringBuilder sql = new StringBuilder();
            DbCommand command = this.Connection.CreateCommand();

            sql.Append("SELECT t101.DD_HKYOTEI, t101.TM_HKYOTEI ");
            sql.Append("FROM TVWL225T t225");
            sql.Append("  INNER JOIN TVWL101T t101");
            sql.Append("    ON t225.CD_HANBAITEN = t101.CD_HANBAITEN ");
            sql.Append("   AND t225.CD_YOYAKU = t101.CD_YOYAKU ");
            sql.Append("WHERE t225.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("  AND t225.CD_RTT = :CD_RTT ");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }
        
        #endregion

        #region 非公開メソッド

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateRaitenTuti(ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.CD_UKEST = :CD_UKEST  ");
                sql.AppendLine("      , T1.DT_UKETSIKE = SYSDATE  ");
                sql.AppendLine("      , T1.CD_UKESYA = :CD_UKESYA ");
                sql.AppendLine("      , T1.KB_UMATIGAISYUTU = CASE WHEN T1.KB_UMATIGAISYUTU IS NULL THEN :KB_UMATIGAISYUTU ");
                sql.AppendLine("                                   ELSE T1.KB_UMATIGAISYUTU ");
                sql.AppendLine("                              END ");
                sql.AppendLine("      , T1.FG_KYUKEIGAISYUTU = CASE WHEN T1.FG_KYUKEIGAISYUTU IS NULL THEN :FG_KYUKEIGAISYUTU ");
                sql.AppendLine("                                   ELSE T1.FG_KYUKEIGAISYUTU ");
                sql.AppendLine("                              END ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE  ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA  ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":CD_UKESYA", dto.UketukeId.Split('@')[0]);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":KB_UMATIGAISYUTU", L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait);
                command.Add(":FG_KYUKEIGAISYUTU", L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顔通知履歴を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateFaceHistory(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL226T T1 ");
                sql.AppendLine("    SET T1.KB_ZYOUTAI = :KB_ZYOUTAI ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE EXISTS ( ");
                sql.AppendLine("     SELECT 1 ");
                sql.AppendLine("       FROM TVWL227T T2 ");
                sql.AppendLine("      WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("        AND T2.CD_RTT = :CD_RTT ");
                sql.AppendLine("        AND T2.CD_KAOTUTI = T1.CD_KAOTUTI ");
                sql.AppendLine("  ) ");
                sql.AppendLine("    AND  T1.CD_HANBAITEN = :CD_HANBAITEN");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし_顧客基本を作成/更新する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int InsertOrUpdateOmotenashiCustomer(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL010T CS ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("      SELECT T2.CD_CSTMR ");
                sql.AppendLine("           , NVL(T2.KN_OKYAKUSE, T4.KN_OKYAKUSE) AS KN_OKYAKUSE ");
                sql.AppendLine("           , NVL(T2.KN_OKYAKUME, T4.KN_OKYAKUME) AS KN_OKYAKUME ");
                sql.AppendLine("           , NVL(T2.KJ_OKYAKUSE, T4.KJ_OKYAKUSE) AS KJ_OKYAKUSE ");
                sql.AppendLine("           , NVL(T2.KJ_OKYAKUME, T4.KJ_OKYAKUME) AS KJ_OKYAKUME ");
                sql.AppendLine("           , T3.MJ_SKAOIMG ");
                sql.AppendLine("           , T3.MJ_LKAOIMG ");
                sql.AppendLine("        FROM TVWL227T T2 ");
                sql.AppendLine("       INNER JOIN TVWL226T T3 ");
                sql.AppendLine("          ON T3.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("        LEFT JOIN TVWL010T T4 ");
                sql.AppendLine("          ON T4.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("       WHERE T2.CD_RTT = :CD_RTT ");
                sql.AppendLine(" ) UI ");
                sql.AppendLine(" ON (CS.CD_CSTMR = UI.CD_CSTMR) ");
                sql.AppendLine(" WHEN MATCHED THEN ");
                sql.AppendLine(" UPDATE  ");
                sql.AppendLine("    SET KN_OKYAKUSE = UI.KN_OKYAKUSE ");
                sql.AppendLine("      , KN_OKYAKUME = UI.KN_OKYAKUME ");
                sql.AppendLine("      , KJ_OKYAKUSE = UI.KJ_OKYAKUSE ");
                sql.AppendLine("      , KJ_OKYAKUME = UI.KJ_OKYAKUME ");
                sql.AppendLine("      , MJ_SKAOIMG = UI.MJ_SKAOIMG ");
                sql.AppendLine("      , MJ_LKAOIMG = UI.MJ_LKAOIMG ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHEN NOT MATCHED THEN ");
                sql.AppendLine(" INSERT ( ");
                sql.AppendLine("        CD_CSTMR ");
                sql.AppendLine("      , CD_KAISYA ");
                sql.AppendLine("      , KN_OKYAKUSE ");
                sql.AppendLine("      , KN_OKYAKUME ");
                sql.AppendLine("      , KJ_OKYAKUSE ");
                sql.AppendLine("      , KJ_OKYAKUME ");
                sql.AppendLine("      , MJ_SKAOIMG ");
                sql.AppendLine("      , MJ_LKAOIMG ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) VALUES ( ");
                sql.AppendLine("        TVWL010S.NEXTVAL ");
                sql.AppendLine("      , :CD_KAISYA ");
                sql.AppendLine("      , UI.KN_OKYAKUSE ");
                sql.AppendLine("      , UI.KN_OKYAKUME ");
                sql.AppendLine("      , UI.KJ_OKYAKUSE ");
                sql.AppendLine("      , UI.KJ_OKYAKUME ");
                sql.AppendLine("      , UI.MJ_SKAOIMG ");
                sql.AppendLine("      , UI.MJ_LKAOIMG ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine(" ) "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", dto.RaitenTutiId);
                command.Add(":CD_KAISYA", dto.KaisyaCd);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性を作成/更新する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int InsertOrUpdateCustomerRelationship(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL013T M1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT T1.CD_VCL ");
                sql.AppendLine("            , T1.CD_CSTMR AS CD_USCSTMR ");
                sql.AppendLine("            , T4.CD_CSTMR ");
                sql.AppendLine("            , T2.KB_ZOKUGARA ");
                sql.AppendLine("         FROM TVWL225T T1 ");
                sql.AppendLine("        INNER JOIN TVWL227T T2 ");
                sql.AppendLine("           ON T1.CD_RTT = T2.CD_RTT ");
                sql.AppendLine("        INNER JOIN TVWL226T T3 ");
                sql.AppendLine("           ON T2.CD_KAOTUTI = T3.CD_KAOTUTI ");
                sql.AppendLine("        INNER JOIN TVWL010T T4 ");
                sql.AppendLine("           ON T3.MJ_SKAOIMG = T4.MJ_SKAOIMG ");
                sql.AppendLine("        WHERE T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("       ) T3 ");
                sql.AppendLine("    ON (  ");
                sql.AppendLine("           M1.CD_VCL = T3.CD_VCL ");
                sql.AppendLine("       AND M1.CD_OWCSTMR = T3.CD_USCSTMR ");
                sql.AppendLine("       AND M1.CD_CSTMR = T3.CD_CSTMR ");
                sql.AppendLine("       ) ");
                sql.AppendLine(" WHEN MATCHED THEN ");
                sql.AppendLine(" UPDATE  ");
                sql.AppendLine("    SET KB_ZOKUGARA = T3.KB_ZOKUGARA ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHEN NOT MATCHED THEN ");
                sql.AppendLine(" INSERT ( ");
                sql.AppendLine("        CD_VCL ");
                sql.AppendLine("      , CD_OWCSTMR ");
                sql.AppendLine("      , CD_CSTMR ");
                sql.AppendLine("      , KB_ZOKUGARA ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) VALUES ( ");
                sql.AppendLine("        T3.CD_VCL ");
                sql.AppendLine("      , T3.CD_USCSTMR ");
                sql.AppendLine("      , T3.CD_CSTMR ");
                sql.AppendLine("      , T3.KB_ZOKUGARA ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine(" ) "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", dto.RaitenTutiId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店客リストを更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        private int UpdateRaitenKyakuList(DbTransaction tx, ReceptionCompletionDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL227T T5 "); 
                sql.AppendLine("    SET ( "); 
                sql.AppendLine("         T5.CD_CSTMR "); 
                sql.AppendLine("       , T5.DT_KOSIN ");
                sql.AppendLine("       , T5.CD_KSNSYA "); 
                sql.AppendLine("       , T5.CD_KSNKINO "); 
                sql.AppendLine("    ) = ( "); 
                sql.AppendLine("       SELECT T4.CD_CSTMR "); 
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , :CD_KSNSYA ");
                sql.AppendLine("            , :CD_KSNKINO "); 
                sql.AppendLine("         FROM TVWL225T T1 "); 
                sql.AppendLine("        INNER JOIN TVWL227T T2 ");
                sql.AppendLine("           ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("          AND T1.CD_RTT = T2.CD_RTT ");
                sql.AppendLine("        INNER JOIN TVWL226T T3 ");
                sql.AppendLine("           ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("          AND T2.CD_KAOTUTI = T3.CD_KAOTUTI ");
                sql.AppendLine("        INNER JOIN TVWL010T T4 ");
                sql.AppendLine("           ON T3.CD_HANBAITEN = T4.CD_HANBAITEN ");
                sql.AppendLine("          AND T3.MJ_SKAOIMG = T4.MJ_SKAOIMG ");
                sql.AppendLine("        WHERE T5.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("          AND T5.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("          AND T5.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("          AND T5.CD_KAOTUTI = T2.CD_KAOTUTI "); 
                sql.AppendLine("          AND T2.CD_CSTMR = 0 ");
                sql.AppendLine("          AND T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("          AND T1.CD_RTT = :CD_RTT "); 
                sql.AppendLine("    ) "); 
                sql.AppendLine("    WHERE EXISTS ( "); 
                sql.AppendLine("       SELECT 1 "); 
                sql.AppendLine("         FROM TVWL225T T1 "); 
                sql.AppendLine("        INNER JOIN TVWL227T T2 "); 
                sql.AppendLine("           ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("          AND T1.CD_RTT = T2.CD_RTT ");
                sql.AppendLine("        INNER JOIN TVWL226T T3 ");
                sql.AppendLine("           ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("          AND T2.CD_KAOTUTI = T3.CD_KAOTUTI ");
                sql.AppendLine("        INNER JOIN TVWL010T T4 ");
                sql.AppendLine("           ON T3.CD_HANBAITEN = T4.CD_HANBAITEN ");
                sql.AppendLine("          AND T3.MJ_SKAOIMG = T4.MJ_SKAOIMG ");
                sql.AppendLine("        WHERE T5.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("          AND T5.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("          AND T5.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("          AND T5.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("          AND T2.CD_CSTMR = 0 ");
                sql.AppendLine("          AND T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("          AND T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("    )  "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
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
