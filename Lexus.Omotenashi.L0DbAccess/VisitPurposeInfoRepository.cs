using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 来店通知情報操作データアクセス
    /// </summary>
    class VisitPurposeInfoRepository : BaseRepository, IVisitPurposeInfoRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public VisitPurposeInfoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 排他エラー
            /// </summary>
            /// <remarks>既に別端末にて、受付完了の為画面を最新化します。</remarks>
            public static readonly int ExclusiveError = 7000;

        }

        #endregion
        #region 公開関数

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetVisitPurposeData(decimal cdYoyaku)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL106T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetVisitPurposeData(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL106T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND T1.DT_RAITEN = :DT_RAITEN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_RAITEN", dtRaiten);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店目的[洗車]を作成
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int CreateVisitPurposeCarWash(decimal cdRtt)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL106T ( ");
                sql.AppendLine("   CD_HANBAITEN");
                sql.AppendLine("   , CD_YOYAKU ");
                sql.AppendLine("   , CD_KAISYA ");
                sql.AppendLine("   , CD_TENPO ");
                sql.AppendLine("   , CD_VCL ");
                sql.AppendLine("   , CD_CSTMR ");
                sql.AppendLine("   , DT_RAITEN ");
                sql.AppendLine("   , TM_RAITEN ");
                sql.AppendLine("   , CD_MOKUTEKI ");
                sql.AppendLine("   , MJ_MOKUA ");
                sql.AppendLine("   , MJ_MOKUP ");
                sql.AppendLine("   , DD_SGYOED ");
                sql.AppendLine("   , TM_SGYOED ");
                sql.AppendLine("   , NO_WASH ");
                sql.AppendLine("   , KB_DELETE ");
                sql.AppendLine("   , DT_SAKUSEI ");
                sql.AppendLine("   , DT_KOSIN ");
                sql.AppendLine("   , CD_SKSISYA ");
                sql.AppendLine("   , CD_KSNSYA ");
                sql.AppendLine("   , CD_SKSIKINO ");
                sql.AppendLine("   , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" SELECT  ");
                sql.AppendLine("     :CD_HANBAITEN ");
                sql.AppendLine("   , TVWL101S.NEXTVAL ");
                sql.AppendLine("   , T1.CD_KAISYA ");
                sql.AppendLine("   , T1.CD_TENPO ");
                sql.AppendLine("   , T1.CD_VCL ");
                sql.AppendLine("   , T1.CD_CSTMR ");
                sql.AppendLine("   , TO_CHAR(T1.DT_KENTI, 'YYYYMMDD') ");
                sql.AppendLine("   , TO_CHAR(T1.DT_KENTI, 'HH24mm') ");
                sql.AppendLine("   , :CD_MOKUTEKI ");
                sql.AppendLine("   , (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_MOKUTEKI = :CD_MOKUTEKI) ");
                sql.AppendLine("   , (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_MOKUTEKI = :CD_MOKUTEKI) ");
                sql.AppendLine("   , T1.DD_SGYOED ");
                sql.AppendLine("   , T1.TM_SGYOED ");
                sql.AppendLine("   , T1.NO_WASH ");
                sql.AppendLine("   , :KB_DELETE ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , :CD_SKSISYA ");
                sql.AppendLine("   , :CD_KSNSYA ");
                sql.AppendLine("   , :CD_SKSIKINO ");
                sql.AppendLine("   , :CD_KSNKINO ");
                sql.AppendLine("   FROM TVWL225T T1 ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_MOKUTEKI", L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash);
                command.Add(":KB_DELETE", "0");
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", cdRtt);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的[洗車]情報を更新
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="noWash">洗車No</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHmm形式)</param>
        /// <returns>処理結果</returns>
        public int UpdateVisitPurposeCarWash(decimal cdYoyaku, string noWash, string ddSgyoed, string tmSgyoed)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL106T T1 ");
                sql.AppendLine("    SET T1.NO_WASH = :NO_WASH ");
                sql.AppendLine("      , T1.DD_SGYOED = :DD_SGYOED ");
                sql.AppendLine("      , T1.TM_SGYOED = :TM_SGYOED ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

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

                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的ワークを新規作成します（目的編集用）
        /// </summary>
        /// <param name="dto">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int InsertVisitPurposeForEdit(TVWL106TDTO dto)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL106T ( ");
                sql.AppendLine("     CD_HANBAITEN ");
                sql.AppendLine("   , CD_YOYAKU ");
                sql.AppendLine("   , CD_KAISYA ");
                sql.AppendLine("   , CD_TENPO ");
                sql.AppendLine("   , CD_VCL ");
                sql.AppendLine("   , CD_CSTMR ");
                sql.AppendLine("   , DT_RAITEN ");
                sql.AppendLine("   , DT_YOYAKU ");
                sql.AppendLine("   , TM_YOTEI ");
                sql.AppendLine("   , CD_MOKUTEKI ");
                sql.AppendLine("   , MJ_MOKUA ");
                sql.AppendLine("   , MJ_MOKUP ");
                sql.AppendLine("   , MJ_MEM ");
                sql.AppendLine("   , CD_STATUS ");
                sql.AppendLine("   , CD_RTT ");
                sql.AppendLine("   , DD_SGYOED ");
                sql.AppendLine("   , TM_SGYOED ");
                sql.AppendLine("   , DD_HKYOTEI ");
                sql.AppendLine("   , TM_HKYOTEI ");
                sql.AppendLine("   , NO_WASH ");
                sql.AppendLine("   , KB_LYOYAKU ");
                sql.AppendLine("   , KB_DELETE ");
                sql.AppendLine("   , DT_SAKUSEI ");
                sql.AppendLine("   , DT_KOSIN ");
                sql.AppendLine("   , CD_SKSISYA ");
                sql.AppendLine("   , CD_KSNSYA ");
                sql.AppendLine("   , CD_SKSIKINO ");
                sql.AppendLine("   , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" SELECT  ");
                sql.AppendLine("     T1.CD_HANBAITEN ");
                sql.AppendLine("   , :CD_YOYAKU ");
                sql.AppendLine("   , T1.CD_KAISYA ");
                sql.AppendLine("   , T1.CD_TENPO ");
                sql.AppendLine("   , T1.CD_VCL ");
                sql.AppendLine("   , T1.CD_CSTMR ");
                sql.AppendLine("   , TO_CHAR(T1.DT_KENTI, 'YYYYMMDD') ");
                sql.AppendLine("   , :DT_YOYAKU ");
                sql.AppendLine("   , :TM_YOTEI ");
                sql.AppendLine("   , :CD_MOKUTEKI ");
                sql.AppendLine("   , DECODE(:CD_MOKUTEKI, '99', NVL(SUBSTRB(TRIM(:MJ_MEM), 1, 20), (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN AND T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_HANBAITEN = :CD_HANBAITEN AND T2.CD_MOKUTEKI = :CD_MOKUTEKI)), (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN AND T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_HANBAITEN = :CD_HANBAITEN AND T2.CD_MOKUTEKI = :CD_MOKUTEKI)) ");
                sql.AppendLine("   , DECODE(:CD_MOKUTEKI, '99', NVL(SUBSTRB(TRIM(:MJ_MEM), 1, 20), (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN AND T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_HANBAITEN = :CD_HANBAITEN AND T2.CD_MOKUTEKI = :CD_MOKUTEKI)), (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN AND T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_HANBAITEN = :CD_HANBAITEN AND T2.CD_MOKUTEKI = :CD_MOKUTEKI)) ");
                sql.AppendLine("   , :MJ_MEM ");
                sql.AppendLine("   , :CD_STATUS ");
                sql.AppendLine("   , T1.CD_RTT ");
                sql.AppendLine("   , DECODE(:CD_MOKUTEKI, :CD_MOKUTEKI_WASH, T1.DD_SGYOED, NULL) "); // 洗車の時のみ入る項目。来店通知から取得
                sql.AppendLine("   , DECODE(:CD_MOKUTEKI, :CD_MOKUTEKI_WASH, T1.TM_SGYOED, NULL) "); // 洗車の時のみ入る項目。来店通知から取得
                sql.AppendLine("   , :DD_HKYOTEI ");
                sql.AppendLine("   , :TM_HKYOTEI ");
                sql.AppendLine("   , DECODE(:CD_MOKUTEKI, :CD_MOKUTEKI_WASH, T1.NO_WASH, NULL) "); // 洗車の時のみ入る項目。来店通知から取得
                sql.AppendLine("   , :KB_LYOYAKU ");
                sql.AppendLine("   , :KB_DELETE ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , :CD_SKSISYA ");
                sql.AppendLine("   , :CD_KSNSYA ");
                sql.AppendLine("   , :CD_SKSIKINO ");
                sql.AppendLine("   , :CD_KSNKINO ");
                sql.AppendLine("   FROM TVWL225T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", dto.CdYoyaku);
                if (!string.IsNullOrWhiteSpace(dto.DtYoyaku))
                {
                    command.Add(":DT_YOYAKU", dto.DtYoyaku);
                }
                else
                {
                    command.Add(":DT_YOYAKU", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dto.TmYotei))
                {
                    command.Add(":TM_YOTEI", dto.TmYotei);
                }
                else
                {
                    command.Add(":TM_YOTEI", DBNull.Value);
                }
                command.Add(":CD_MOKUTEKI", dto.CdMokuteki);
                if (!string.IsNullOrWhiteSpace(dto.MjMem))
                {
                    command.Add(":MJ_MEM", dto.MjMem);
                }
                else
                {
                    command.Add(":MJ_MEM", DBNull.Value);
                }
                command.Add(":CD_STATUS", "01"); // 来店予定
                command.Add(":CD_MOKUTEKI_WASH", L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash);
                if (!string.IsNullOrWhiteSpace(dto.DdHkyotei))
                {
                    command.Add(":DD_HKYOTEI", dto.DdHkyotei);
                }
                else
                {
                    command.Add(":DD_HKYOTEI", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dto.TmHkyotei))
                {
                    command.Add(":TM_HKYOTEI", dto.TmHkyotei);
                }
                else
                {
                    command.Add(":TM_HKYOTEI", DBNull.Value);
                }
                command.Add(":KB_LYOYAKU", "1"); // おもてなし予約
                command.Add(":KB_DELETE", "0"); // 使用
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", dto.CdRtt);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的情報を更新します（目的編集用）
        /// </summary>
        /// <param name="dto">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int UpdatetVisitPurposeForEdit(TVWL106TDTO dto)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL106T T1 ");
                sql.AppendLine("    SET T1.MJ_MEM = :MJ_MEM ");
                sql.AppendLine("      , T1.MJ_MOKUA = DECODE(T1.CD_MOKUTEKI, '99', NVL(SUBSTRB(TRIM(:MJ_MEM), 1, 20), (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN AND T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_MOKUTEKI = T1.CD_MOKUTEKI)), T1.MJ_MOKUA) ");
                sql.AppendLine("      , T1.MJ_MOKUP = DECODE(T1.CD_MOKUTEKI, '99', NVL(SUBSTRB(TRIM(:MJ_MEM), 1, 20), (SELECT MJ_MOKUTEKI FROM TVWL221M T2 WHERE T2.CD_HANBAITEN = T1.CD_HANBAITEN AND T2.CD_KAISYA = T1.CD_KAISYA AND T2.CD_TENPO = T1.CD_TENPO AND T2.CD_MOKUTEKI = T1.CD_MOKUTEKI)), T1.MJ_MOKUA) ");
                sql.AppendLine("      , T1.DD_HKYOTEI = :DD_HKYOTEI ");
                sql.AppendLine("      , T1.TM_HKYOTEI = :TM_HKYOTEI ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                if (!string.IsNullOrWhiteSpace(dto.MjMem))
                {
                    command.Add(":MJ_MEM", dto.MjMem);
                }
                else
                {
                    command.Add(":MJ_MEM", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dto.DdHkyotei))
                {
                    command.Add(":DD_HKYOTEI", dto.DdHkyotei);
                }
                else
                {
                    command.Add(":DD_HKYOTEI", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dto.TmHkyotei))
                {
                    command.Add(":TM_HKYOTEI", dto.TmHkyotei);
                }
                else
                {
                    command.Add(":TM_HKYOTEI", DBNull.Value);
                }
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_YOYAKU", dto.CdYoyaku);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的ワークを論理削除します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>処理結果</returns>
        public int DeleteVisitPurpose(decimal cdYoyaku)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL106T T1 ");
                sql.AppendLine("    SET T1.KB_DELETE = :KB_DELETE ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":KB_DELETE", "1");

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的ワークを削除します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>処理結果</returns>
        public int DeleteVisitPurpose(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" DELETE TVWL106T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetVisitPurposeDataFromView(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten)
        {
            DataTable dt = new DataTable();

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
                sql.AppendLine("    AND (T1.KB_DELETE IS NULL OR T1.KB_DELETE = '0') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_RAITEN", dtRaiten);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 洗車来店の来店予定リストから来店目的情報ワークへコピー
        /// </summary>
        /// <param name="cdYoyaku">予約コード</param>
        /// <returns>来店目的情報</returns>
        public int CopyBookToVisitPurposeData(decimal cdYoyaku) {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL106T ( ");
                sql.AppendLine("    CD_HANBAITEN, ");
                sql.AppendLine(" 	CD_YOYAKU, ");
                sql.AppendLine(" 	CD_KAISYA, ");
                sql.AppendLine(" 	CD_TENPO, ");
                sql.AppendLine(" 	CD_VCL, ");
                sql.AppendLine(" 	CD_CSTMR, ");
                sql.AppendLine("    DT_RAITEN, ");
                sql.AppendLine(" 	DT_YOYAKU, ");
                sql.AppendLine(" 	TM_YOTEI, ");
                sql.AppendLine(" 	CD_SMBYOYAKU, ");
                sql.AppendLine(" 	CD_MOKUTEKI, ");
                sql.AppendLine(" 	MJ_MOKUA, ");
                sql.AppendLine(" 	MJ_MOKUP, ");
                sql.AppendLine(" 	CD_NYUSYUKKO, ");
                sql.AppendLine(" 	MJ_DAISYAME, ");
                sql.AppendLine(" 	KJ_MEKA, ");
                sql.AppendLine(" 	MJ_SNTAGYME, ");
                sql.AppendLine(" 	MJ_MEM, ");
                sql.AppendLine(" 	CD_STATUS, ");
                sql.AppendLine(" 	CD_RTT, ");
                sql.AppendLine(" 	DD_SGYOED, ");
                sql.AppendLine(" 	TM_SGYOED, ");
                sql.AppendLine(" 	DD_HKYOTEI, ");
                sql.AppendLine(" 	TM_HKYOTEI, ");
                sql.AppendLine(" 	KB_LYOYAKU, ");
                sql.AppendLine(" 	KB_DELETE, ");
                sql.AppendLine(" 	DT_SAKUSEI, ");
                sql.AppendLine(" 	DT_KOSIN, ");
                sql.AppendLine(" 	CD_SKSISYA, ");
                sql.AppendLine(" 	CD_KSNSYA, ");
                sql.AppendLine(" 	CD_SKSIKINO, ");
                sql.AppendLine(" 	CD_KSNKINO) ");
                sql.AppendLine(" SELECT ");
                sql.AppendLine("    CD_HANBAITEN, ");
                sql.AppendLine("    CD_YOYAKU, ");
                sql.AppendLine(" 	CD_KAISYA, ");
                sql.AppendLine(" 	CD_TENPO, ");
                sql.AppendLine(" 	CD_VCL, ");
                sql.AppendLine(" 	CD_CSTMR, ");
                sql.AppendLine(" 	DT_YOYAKU, ");
                sql.AppendLine(" 	DT_YOYAKU, ");
                sql.AppendLine(" 	TM_YOTEI, ");
                sql.AppendLine(" 	CD_SMBYOYAKU, ");
                sql.AppendLine(" 	CD_MOKUTEKI, ");
                sql.AppendLine(" 	MJ_MOKUA, ");
                sql.AppendLine(" 	MJ_MOKUP, ");
                sql.AppendLine(" 	CD_NYUSYUKKO, ");
                sql.AppendLine(" 	MJ_DAISYAME, ");
                sql.AppendLine(" 	KJ_MEKA, ");
                sql.AppendLine(" 	MJ_SNTAGYME, ");
                sql.AppendLine(" 	MJ_MEM, ");
                sql.AppendLine(" 	CD_STATUS, ");
                sql.AppendLine(" 	CD_RTT, ");
                sql.AppendLine(" 	DD_SGYOED, ");
                sql.AppendLine(" 	TM_SGYOED, ");
                sql.AppendLine(" 	DD_HKYOTEI, ");
                sql.AppendLine(" 	TM_HKYOTEI, ");
                sql.AppendLine(" 	KB_LYOYAKU, ");
                sql.AppendLine(" 	'1', ");
                sql.AppendLine(" 	DT_SAKUSEI, ");
                sql.AppendLine(" 	DT_KOSIN, ");
                sql.AppendLine(" 	CD_SKSISYA, ");
                sql.AppendLine(" 	CD_KSNSYA, ");
                sql.AppendLine(" 	CD_SKSIKINO, ");
                sql.AppendLine(" 	CD_KSNKINO ");
                sql.AppendLine(" FROM TVWL101T T1 ");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店目的ワークを来店予定リストにマージする
        /// また、来店予定リストのステータス及び来店IDを更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        public VisitPurposeInfoRepositoryResultDTO MergeVisitPurpose(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal cdRtt)
        {
            // おもてなし-953 sh.ka 2019/11/12 START
            VisitPurposeInfoRepositoryResultDTO ret = new VisitPurposeInfoRepositoryResultDTO();
            ret.UpdateCount = 0;
            ret.ResultCode = 0;
            // おもてなし-953 sh.ka 2019/11/12 END

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("MERGE INTO TVWL101T T101  ");
                sql.AppendLine("USING (  ");
                sql.AppendLine("  SELECT CD_HANBAITEN ");
                sql.AppendLine("       , CD_KAISYA ");
                sql.AppendLine("       , CD_TENPO ");
                sql.AppendLine("       , CD_VCL ");
                sql.AppendLine("       , CD_CSTMR ");
                sql.AppendLine("       , DT_RAITEN ");
                sql.AppendLine("       , CD_YOYAKU ");
                sql.AppendLine("       , DT_YOYAKU ");
                sql.AppendLine("       , TM_YOTEI ");
                sql.AppendLine("       , CD_SMBYOYAKU ");
                sql.AppendLine("       , CD_MOKUTEKI ");
                sql.AppendLine("       , MJ_MOKUA ");
                sql.AppendLine("       , MJ_MOKUP ");
                sql.AppendLine("       , CD_NYUSYUKKO ");
                sql.AppendLine("       , MJ_DAISYAME ");
                sql.AppendLine("       , KJ_MEKA ");
                sql.AppendLine("       , MJ_SNTAGYME ");
                sql.AppendLine("       , MJ_MEM ");
                sql.AppendLine("       , CD_STATUS ");
                sql.AppendLine("       , CD_RTT ");
                sql.AppendLine("       , DD_SGYOED ");
                sql.AppendLine("       , TM_SGYOED ");
                sql.AppendLine("       , DD_HKYOTEI ");
                sql.AppendLine("       , TM_HKYOTEI ");
                sql.AppendLine("       , KB_LYOYAKU ");
                sql.AppendLine("       , KB_DELETE  ");
                sql.AppendLine("    FROM   ");
                sql.AppendLine("    (   ");
                sql.AppendLine("      SELECT");
                sql.AppendLine("     T101.CD_HANBAITEN");
                sql.AppendLine("    ,T101.CD_KAISYA");
                sql.AppendLine("    ,T101.CD_TENPO");
                sql.AppendLine("    ,T101.CD_VCL");
                sql.AppendLine("    ,T101.CD_CSTMR");
                sql.AppendLine("    ,T101.DT_YOYAKU  DT_RAITEN");
                sql.AppendLine("    ,T101.CD_YOYAKU");
                sql.AppendLine("    ,T101.DT_YOYAKU");
                sql.AppendLine("    ,T101.TM_YOTEI");
                sql.AppendLine("    ,T101.CD_SMBYOYAKU");
                sql.AppendLine("    ,T101.CD_MOKUTEKI");
                sql.AppendLine("    ,T101.MJ_MOKUA");
                sql.AppendLine("    ,T101.MJ_MOKUP");
                sql.AppendLine("    ,T101.CD_NYUSYUKKO");
                sql.AppendLine("    ,T101.MJ_DAISYAME");
                sql.AppendLine("    ,T101.KJ_MEKA");
                sql.AppendLine("    ,T101.MJ_SNTAGYME");
                sql.AppendLine("    ,T101.MJ_MEM");
                sql.AppendLine("    ,T101.CD_STATUS");
                sql.AppendLine("    ,T101.CD_RTT");
                sql.AppendLine("    ,T101.DD_SGYOED");
                sql.AppendLine("    ,T101.TM_SGYOED");
                sql.AppendLine("    ,T101.DD_HKYOTEI");
                sql.AppendLine("    ,T101.TM_HKYOTEI");
                sql.AppendLine("    ,T101.KB_LYOYAKU");
                sql.AppendLine("    ,T101.KB_DELETE");
                sql.AppendLine("    ,T101.CD_DNORIKUSI");
                sql.AppendLine("    ,T101.KJ_DRIKUSIM");
                sql.AppendLine("    ,T101.KB_DNOSYASYU");
                sql.AppendLine("    ,T101.CD_DNOGYOTAI");
                sql.AppendLine("    ,T101.CD_DNOGYOTAID");
                sql.AppendLine("    ,T101.NO_DNOSEIRI");
                sql.AppendLine("    ,T101.DT_SYUKOYT");
                sql.AppendLine("  FROM");
                sql.AppendLine("    TVWL101T T101");
                sql.AppendLine("  INNER JOIN  --当日直近の来店予定に絞り込む");
                sql.AppendLine("  (");
                sql.AppendLine("    SELECT");
                sql.AppendLine("         T101.CD_HANBAITEN");
                sql.AppendLine("        ,T101.CD_KAISYA");
                sql.AppendLine("        ,T101.CD_TENPO");
                sql.AppendLine("        ,T101.CD_VCL");
                sql.AppendLine("        ,T101.CD_CSTMR");
                sql.AppendLine("        ,T101.DT_YOYAKU  DT_RAITEN");
                sql.AppendLine("        ,MIN(T101.TM_YOTEI)  TM_RAITEN");
                sql.AppendLine("        ,MIN(T101.DT_SAKUSEI ) DT_SAKUSEI");
                sql.AppendLine("    FROM");
                sql.AppendLine("        TVWL101T T101");
                sql.AppendLine("    WHERE");
                sql.AppendLine("  T101.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T101.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  AND T101.CD_TENPO = :CD_TENPO");
                sql.AppendLine("  AND T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sql.AppendLine("    AND T101.CD_STATUS = '01'");
                sql.AppendLine("    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sql.AppendLine("    GROUP BY");
                sql.AppendLine("         T101.CD_HANBAITEN");
                sql.AppendLine("        ,T101.CD_KAISYA");
                sql.AppendLine("        ,T101.CD_TENPO");
                sql.AppendLine("        ,T101.CD_VCL");
                sql.AppendLine("        ,T101.CD_CSTMR");
                sql.AppendLine("        ,T101.DT_YOYAKU");
                sql.AppendLine("  ) TGT");
                sql.AppendLine("  ON  T101.CD_HANBAITEN   = TGT.CD_HANBAITEN");
                sql.AppendLine("  AND T101.CD_KAISYA      = TGT.CD_KAISYA");
                sql.AppendLine("  AND T101.CD_TENPO       = TGT.CD_TENPO");
                sql.AppendLine("  AND T101.CD_VCL         = TGT.CD_VCL");
                sql.AppendLine("  AND T101.CD_CSTMR       = TGT.CD_CSTMR");
                sql.AppendLine("  AND T101.DT_YOYAKU      = TGT.DT_RAITEN");
                sql.AppendLine("  AND T101.TM_YOTEI       = TGT.TM_RAITEN");
                sql.AppendLine("  LEFT JOIN TVWL106T TW ON ");
                sql.AppendLine("        TW.CD_HANBAITEN = T101.CD_HANBAITEN");
                sql.AppendLine("    AND TW.CD_YOYAKU = T101.CD_YOYAKU");
                sql.AppendLine("  LEFT JOIN TVWL225T T25 ON");
                sql.AppendLine("    T25.CD_HANBAITEN = T101.CD_HANBAITEN");
                sql.AppendLine("    AND T25.CD_KAISYA = T101.CD_KAISYA");
                sql.AppendLine("    AND T25.CD_TENPO = T101.CD_TENPO");
                sql.AppendLine("    AND T25.CD_VCL = T101.CD_VCL");
                sql.AppendLine("    AND T25.CD_CSTMR = T101.CD_CSTMR");
                sql.AppendLine("    AND T25.DT_KENTI BETWEEN TRUNC(SYSDATE) AND SYSDATE");
                sql.AppendLine("    AND TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
                sql.AppendLine("    AND T25.CD_UKEST IN ('00','10','20')");
                sql.AppendLine("  WHERE");
                sql.AppendLine("    -- ワークに無いものに絞る");
                sql.AppendLine("    TW.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("    AND TW.CD_YOYAKU IS NULL");
                sql.AppendLine("    AND T25.CD_KAISYA IS NULL");
                sql.AppendLine("    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sql.AppendLine("    AND T101.CD_STATUS <> '04'");
                sql.AppendLine("  UNION ALL");
                sql.AppendLine("  SELECT");
                sql.AppendLine("     T106.CD_HANBAITEN");
                sql.AppendLine("    ,T106.CD_KAISYA");
                sql.AppendLine("    ,T106.CD_TENPO");
                sql.AppendLine("    ,T106.CD_VCL");
                sql.AppendLine("    ,T106.CD_CSTMR");
                sql.AppendLine("    ,T106.DT_RAITEN");
                sql.AppendLine("    ,T106.CD_YOYAKU");
                sql.AppendLine("    ,T106.DT_YOYAKU");
                sql.AppendLine("    ,T106.TM_YOTEI");
                sql.AppendLine("    ,T106.CD_SMBYOYAKU");
                sql.AppendLine("    ,T106.CD_MOKUTEKI");
                sql.AppendLine("    ,T106.MJ_MOKUA");
                sql.AppendLine("    ,T106.MJ_MOKUP");
                sql.AppendLine("    ,T106.CD_NYUSYUKKO");
                sql.AppendLine("    ,T106.MJ_DAISYAME");
                sql.AppendLine("    ,T106.KJ_MEKA");
                sql.AppendLine("    ,T106.MJ_SNTAGYME");
                sql.AppendLine("    ,T106.MJ_MEM");
                sql.AppendLine("    ,T106.CD_STATUS");
                sql.AppendLine("    ,T106.CD_RTT");
                sql.AppendLine("    ,T106.DD_SGYOED");
                sql.AppendLine("    ,T106.TM_SGYOED");
                sql.AppendLine("    ,T106.DD_HKYOTEI");
                sql.AppendLine("    ,T106.TM_HKYOTEI");
                sql.AppendLine("    ,T106.KB_LYOYAKU");
                sql.AppendLine("    ,T106.KB_DELETE");
                sql.AppendLine("    ,'' CD_DNORIKUSI");
                sql.AppendLine("    ,'' KJ_DRIKUSIM");
                sql.AppendLine("    ,'' KB_DNOSYASYU");
                sql.AppendLine("    ,'' CD_DNOGYOTAI");
                sql.AppendLine("    ,'' CD_DNOGYOTAID");
                sql.AppendLine("    ,'' NO_DNOSEIRI");
                sql.AppendLine("    ,NULL DT_SYUKOYT");
                sql.AppendLine("  FROM");
                sql.AppendLine("    TVWL106T T106");
                sql.AppendLine("  WHERE");
                sql.AppendLine("  T106.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T106.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  AND T106.CD_TENPO = :CD_TENPO");
                sql.AppendLine("  AND T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sql.AppendLine("  AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)");
                sql.AppendLine(") V107");
                sql.AppendLine("   WHERE CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("     AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("     AND CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("     AND CD_VCL = :CD_VCL  ");
                sql.AppendLine("     AND CD_CSTMR = :CD_CSTMR  ");
                sql.AppendLine("     AND DT_RAITEN = :DT_RAITEN  ");
                sql.AppendLine(" ) V107  ");
                sql.AppendLine("ON (T101.CD_HANBAITEN = V107.CD_HANBAITEN AND T101.CD_YOYAKU = V107.CD_YOYAKU)  ");
                sql.AppendLine("WHEN MATCHED THEN  ");
                sql.AppendLine("  UPDATE SET  ");
                sql.AppendLine("    MJ_MEM = V107.MJ_MEM  ");
                sql.AppendLine("  , DD_SGYOED = V107.DD_SGYOED  ");
                sql.AppendLine("  , TM_SGYOED = V107.TM_SGYOED  ");
                sql.AppendLine("  , DD_HKYOTEI = V107.DD_HKYOTEI  ");
                sql.AppendLine("  , TM_HKYOTEI = V107.TM_HKYOTEI  ");
                sql.AppendLine("  , KB_DELETE = V107.KB_DELETE  ");
                sql.AppendLine("  , CD_RTT = :CD_RTT  ");
                sql.AppendLine("  , CD_STATUS = :CD_STATUS  ");
                sql.AppendLine("  , DT_KOSIN = SYSDATE  ");
                sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA  ");
                sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO  ");
                sql.AppendLine("WHEN NOT MATCHED THEN  ");
                sql.AppendLine("INSERT  ");
                sql.AppendLine("(  ");
                sql.AppendLine("    CD_HANBAITEN ");
                sql.AppendLine("  , CD_YOYAKU  ");
                sql.AppendLine("  , CD_KAISYA  ");
                sql.AppendLine("  , CD_TENPO  ");
                sql.AppendLine("  , CD_OKYAKU  ");
                sql.AppendLine("  , DT_YOYAKU  ");
                sql.AppendLine("  , CD_SMBYOYAKU  ");
                sql.AppendLine("  , TM_YOTEI  ");
                sql.AppendLine("  , KN_OKYAKUSE  ");
                sql.AppendLine("  , KN_OKYAKUME  ");
                sql.AppendLine("  , KJ_OKYAKUM1  ");
                sql.AppendLine("  , KJ_OKYAKUM2  ");
                sql.AppendLine("  , CD_NORIKUSI  ");
                sql.AppendLine("  , KJ_RIKUSIM  ");
                sql.AppendLine("  , KB_NOSYASYU  ");
                sql.AppendLine("  , CD_NOGYOTAI  ");
                sql.AppendLine("  , CD_NOGYOTAID  ");
                sql.AppendLine("  , NO_NOSEIRI  ");
                sql.AppendLine("  , MJ_SYAMEI  ");
                sql.AppendLine("  , KJ_COLOR  ");
                sql.AppendLine("  , CD_COLOR  ");
                sql.AppendLine("  , KJ_SYARYOPOINT  ");
                sql.AppendLine("  , CD_MOKUTEKI  ");
                sql.AppendLine("  , MJ_MOKUA  ");
                sql.AppendLine("  , MJ_MOKUP  ");
                sql.AppendLine("  , CD_NYUSYUKKO  ");
                sql.AppendLine("  , MJ_DAISYAME  ");
                sql.AppendLine("  , KJ_BUNRUI  ");
                sql.AppendLine("  , KJ_HANTENPO  ");
                sql.AppendLine("  , KJ_TANTO  ");
                sql.AppendLine("  , KJ_MEKA  ");
                sql.AppendLine("  , DD_SYKNMANR  ");
                sql.AppendLine("  , DD_SYODOTOR  ");
                sql.AppendLine("  , NU_SOUKOUKM  ");
                sql.AppendLine("  , MJ_SIYOSYA  ");
                sql.AppendLine("  , CD_STATUS  ");
                sql.AppendLine("  , CD_VCL  ");
                sql.AppendLine("  , CD_CSTMR  ");
                sql.AppendLine("  , CD_RTT  ");
                sql.AppendLine("  , CD_TODOID  ");
                sql.AppendLine("  , CD_TNTSC  ");
                sql.AppendLine("  , NO_TEL  ");
                sql.AppendLine("  , DD_HKYOTEI  ");
                sql.AppendLine("  , TM_HKYOTEI  ");
                sql.AppendLine("  , KB_EXTBIRTH  ");
                sql.AppendLine("  , KB_EXTECARE  ");
                sql.AppendLine("  , KB_EXTVIP  ");
                sql.AppendLine("  , KB_LYOYAKU  ");
                sql.AppendLine("  , MJ_SNTAGYME  ");
                sql.AppendLine("  , DT_SAKUSEI  ");
                sql.AppendLine("  , DT_KOSIN  ");
                sql.AppendLine("  , CD_SKSISYA  ");
                sql.AppendLine("  , CD_KSNSYA  ");
                sql.AppendLine("  , CD_SKSIKINO  ");
                sql.AppendLine("  , CD_KSNKINO  ");
                sql.AppendLine("  , MJ_MEM  ");
                sql.AppendLine("  , DD_SGYOED  ");
                sql.AppendLine("  , TM_SGYOED  ");
                sql.AppendLine("  , KB_DELETE  ");
                sql.AppendLine("  , KB_TOROKMOT  ");
                sql.AppendLine(")  ");
                sql.AppendLine("VALUES (  ");
                sql.AppendLine("    V107.CD_HANBAITEN ");
                sql.AppendLine("  , V107.CD_YOYAKU  ");
                sql.AppendLine("  , V107.CD_KAISYA  ");
                sql.AppendLine("  , V107.CD_TENPO  ");
                sql.AppendLine("  , NULL  "); //TODO: Oike お客さまコード いったんNULL
                sql.AppendLine("  , V107.DT_RAITEN  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , V107.CD_MOKUTEKI  ");
                sql.AppendLine("  , V107.MJ_MOKUA  ");
                sql.AppendLine("  , V107.MJ_MOKUP  ");
                sql.AppendLine("  , V107.CD_NYUSYUKKO  ");
                sql.AppendLine("  , V107.MJ_DAISYAME  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , V107.KJ_MEKA  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , :CD_STATUS  ");
                sql.AppendLine("  , V107.CD_VCL  ");
                sql.AppendLine("  , V107.CD_CSTMR  ");
                sql.AppendLine("  , V107.CD_RTT  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , V107.DD_HKYOTEI  ");
                sql.AppendLine("  , V107.TM_HKYOTEI  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , NULL  ");
                sql.AppendLine("  , :KB_LYOYAKU  ");
                sql.AppendLine("  , V107.MJ_SNTAGYME  ");
                sql.AppendLine("  , SYSDATE  ");
                sql.AppendLine("  , SYSDATE  ");
                sql.AppendLine("  , :CD_SKSISYA  ");
                sql.AppendLine("  , :CD_KSNSYA  ");
                sql.AppendLine("  , :CD_SKSIKINO  ");
                sql.AppendLine("  , :CD_KSNKINO  ");
                sql.AppendLine("  , V107.MJ_MEM  ");
                sql.AppendLine("  , V107.DD_SGYOED  ");
                sql.AppendLine("  , V107.TM_SGYOED  ");
                sql.AppendLine("  , V107.KB_DELETE  ");
                sql.AppendLine("  , :KB_TOROKMOT  ");
                sql.AppendLine(")  ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_RAITEN", dtRaiten);
                command.Add(":CD_RTT", cdRtt);
                command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.ComingStore);
                command.Add(":KB_LYOYAKU", L1Constant.TVWL101TConst.KB_LYOYAKU.OmotenashiResult);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":KB_TOROKMOT", L1Constant.TVWL101TConst.KB_TOROKMOT.Omotenashi);

                // おもてなし-953 sh.ka 2019/11/12 START
                try
                {
                    ret.UpdateCount = this.ExecuteNonQuery(command);
                }
                catch (Exception ex)
                {
                    ret.ResultCode = 9999;
                    if (ex.Message.Contains("ORA-00001"))
                    {
                        ret.ResultCode = ResultCode.ExclusiveError;
                        Log.Info("同タイミングで受付完了を行ったことによる一意制約違反。先に処理された方にて受付完了処理は済んでいるため、後に処理された方(一意制約違反が発生した方)は、処理中断で問題なし。");
                    }
                    else
                    {                        
                        Log.Error(string.Format("来店目的ワークを来店予定リストにマージする処理で、予期せぬ例外が発生しました。 <cdKaisya:{0}>,<cdTenpo:{1}>,<cdVcl:{2}>,<cdCstmr:{3}>,<dtRaiten:{4}>,<cdRtt:{5}>", cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten, cdRtt));
                        Log.Error(ex.ToString());
                    }
                    return ret;
                }
                // おもてなし-953 sh.ka 2019/11/12 END
            }
            return ret;
        }

        /// <summary>
        /// 来店目的ワークを来店予定リストにマージする（削除用）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理件数</returns>
        public int UpdateVisitPurposeDelete(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal cdRtt)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("  UPDATE TVWL101T");
                sql.AppendLine("  SET ");
                sql.AppendLine("      KB_DELETE = :KB_DELETE  ");
                sql.AppendLine("    , CD_RTT = :CD_RTT  ");
                sql.AppendLine("    , CD_STATUS = :CD_STATUS  ");
                sql.AppendLine("    , DT_KOSIN = SYSDATE  ");
                sql.AppendLine("    , CD_KSNSYA = :CD_KSNSYA  ");
                sql.AppendLine("    , CD_KSNKINO = :CD_KSNKINO  ");
                sql.AppendLine("   WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("     AND CD_YOYAKU IN ( ");
                sql.AppendLine("      SELECT CD_YOYAKU ");
                sql.AppendLine("        FROM TVWL106T  ");
                sql.AppendLine("       WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("         AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("         AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("         AND CD_VCL = :CD_VCL ");
                sql.AppendLine("         AND CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("         AND DT_RAITEN = :DT_RAITEN ");
                sql.AppendLine("         AND KB_DELETE = :KB_DELETE ");
                sql.AppendLine("   ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_RAITEN", dtRaiten);
                command.Add(":CD_RTT", cdRtt);
                command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.ComingStore);
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店予定リストから来店目的ワークにコピーを行う
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <returns>処理結果</returns>
        public int CopyVisitPurpose(decimal cdYoyaku, string dtRaiten)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" INSERT INTO TVWL106T ");
                sql.AppendLine(" ( ");
                sql.AppendLine("   CD_HANBAITEN ");
                sql.AppendLine(" , CD_YOYAKU ");
                sql.AppendLine(" , CD_KAISYA ");
                sql.AppendLine(" , CD_TENPO ");
                sql.AppendLine(" , CD_VCL ");
                sql.AppendLine(" , CD_CSTMR ");
                sql.AppendLine(" , DT_RAITEN ");
                sql.AppendLine(" , DT_YOYAKU ");
                sql.AppendLine(" , TM_YOTEI ");
                sql.AppendLine(" , CD_SMBYOYAKU ");
                sql.AppendLine(" , CD_MOKUTEKI ");
                sql.AppendLine(" , MJ_MOKUA ");
                sql.AppendLine(" , MJ_MOKUP ");
                sql.AppendLine(" , CD_NYUSYUKKO ");
                sql.AppendLine(" , MJ_DAISYAME ");
                sql.AppendLine(" , KJ_MEKA ");
                sql.AppendLine(" , MJ_SNTAGYME ");
                sql.AppendLine(" , MJ_MEM ");
                sql.AppendLine(" , CD_STATUS ");
                sql.AppendLine(" , CD_RTT ");
                sql.AppendLine(" , DD_SGYOED ");
                sql.AppendLine(" , TM_SGYOED ");
                sql.AppendLine(" , DD_HKYOTEI ");
                sql.AppendLine(" , TM_HKYOTEI ");
                sql.AppendLine(" , NO_WASH ");
                sql.AppendLine(" , KB_LYOYAKU ");
                sql.AppendLine(" , KB_DELETE ");
                sql.AppendLine(" , DT_SAKUSEI ");
                sql.AppendLine(" , DT_KOSIN ");
                sql.AppendLine(" , CD_SKSISYA ");
                sql.AppendLine(" , CD_KSNSYA ");
                sql.AppendLine(" , CD_SKSIKINO ");
                sql.AppendLine(" , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" SELECT ");
                sql.AppendLine("   CD_HANBAITEN ");
                sql.AppendLine(" , CD_YOYAKU ");
                sql.AppendLine(" , CD_KAISYA ");
                sql.AppendLine(" , CD_TENPO ");
                sql.AppendLine(" , CD_VCL ");
                sql.AppendLine(" , CD_CSTMR ");
                sql.AppendLine(" , :DT_RAITEN ");
                sql.AppendLine(" , DT_YOYAKU ");
                sql.AppendLine(" , TM_YOTEI ");
                sql.AppendLine(" , CD_SMBYOYAKU ");
                sql.AppendLine(" , CD_MOKUTEKI ");
                sql.AppendLine(" , MJ_MOKUA ");
                sql.AppendLine(" , MJ_MOKUP ");
                sql.AppendLine(" , CD_NYUSYUKKO ");
                sql.AppendLine(" , MJ_DAISYAME ");
                sql.AppendLine(" , KJ_MEKA ");
                sql.AppendLine(" , MJ_SNTAGYME ");
                sql.AppendLine(" , MJ_MEM ");
                sql.AppendLine(" , CD_STATUS ");
                sql.AppendLine(" , CD_RTT ");
                sql.AppendLine(" , DD_SGYOED ");
                sql.AppendLine(" , TM_SGYOED ");
                sql.AppendLine(" , DD_HKYOTEI ");
                sql.AppendLine(" , TM_HKYOTEI ");
                sql.AppendLine(" , NULL ");
                sql.AppendLine(" , KB_LYOYAKU ");
                sql.AppendLine(" , KB_DELETE ");
                sql.AppendLine(" , DT_SAKUSEI ");
                sql.AppendLine(" , DT_KOSIN ");
                sql.AppendLine(" , CD_SKSISYA ");
                sql.AppendLine(" , CD_KSNSYA ");
                sql.AppendLine(" , CD_SKSIKINO ");
                sql.AppendLine(" , CD_KSNKINO ");
                sql.AppendLine(" FROM TVWL101T ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);
                command.Add(":DT_RAITEN", dtRaiten);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 予約予定リストから来店通知IDに紐づく洗車来店と洗車を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>検索結果</returns>
        public DataTable GetCarWashAndCarWashVisit(decimal cdRtt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_YOYAKU ");
                sql.AppendLine("     , CD_MOKUTEKI ");
                sql.AppendLine("  FROM TVWL101T ");
                sql.AppendLine(" WHERE CD_HANBAITEN=:CD_HANBAITEN ");
                sql.AppendLine("   AND ((CD_MOKUTEKI = '22' AND KB_LYOYAKU='1' AND KB_DELETE = '1') "); // 洗車来店
                sql.AppendLine("    OR (CD_MOKUTEKI = '20' AND KB_LYOYAKU='2' AND KB_DELETE = '0')) "); // 洗車
                sql.AppendLine("   AND CD_RTT=:CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", cdRtt);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 洗車来店を洗車データで更新する
        /// </summary>
        /// <param name="carWashVisitCdYoyaku">洗車来店予約ID</param>
        /// <param name="carWashCdYoyaku">洗車予約ID</param>
        /// <returns>更新件数</returns>
        public int UpdateCarWashVisitFromCarWash(decimal carWashVisitCdYoyaku, decimal carWashCdYoyaku)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL101T ");
                sql.AppendLine("SET (CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP, KB_DELETE, DT_KOSIN, CD_KSNSYA, CD_KSNKINO) = ( ");
                sql.AppendLine("  SELECT CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP, KB_DELETE, DT_KOSIN, CD_KSNSYA, CD_KSNKINO ");
                sql.AppendLine("    FROM TVWL101T ");
                sql.AppendLine("   WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("     AND CD_YOYAKU = :CD_YOYAKU_CAR_WASH) ");
                sql.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND CD_YOYAKU = :CD_YOYAKU_CAR_WASH_VISIT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU_CAR_WASH", carWashCdYoyaku);
                command.Add(":CD_YOYAKU_CAR_WASH_VISIT", carWashVisitCdYoyaku);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 重複している申し送り情報を取得します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        public DataTable GetReservation(decimal cdYoyaku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                var sql = @"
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
                                CD_HANBAITEN = :CD_HANBAITEN
                                AND CD_YOYAKU = :CD_YOYAKU
                            ";

                command.CommandText = sql;
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

                this.Fill(dt, command);
            }

            return dt;
        }

        #endregion

        #region 非公開関数



        #endregion
    }
}
