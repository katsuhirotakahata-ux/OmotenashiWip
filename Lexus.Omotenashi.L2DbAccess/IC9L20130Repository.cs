using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System.Data;
using System.Data.Common;
using static Lexus.Omotenashi.Common.Constant.L2Constant;

namespace Lexus.Omotenashi.L2DbAccess
{
    class IC9L20130Repository : BaseRepository, IIC9L20130Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20130Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 顔認証カメラから受信した顔情報を登録する
        /// </summary>
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiDt">顔通知日時</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageSPath">顔画像(SS)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="zyotaiKb">状態区分</param>
        /// <param name="cameraCd">カメラコード</param>
        /// <param name="GroupId">グループID</param>
        /// <param name="verifyScore">照合スコア</param>
        public void SaveKaoTuti(decimal kaotutiCd, string kaisyaCd, string tenpoCd, DateTime tutiDt, decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string kaoImageSSPath, string zyotaiKb, string cameraCd, decimal GroupId, decimal verifyScore)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("INSERT");
            sql.AppendLine("INTO TVWL226T(");
            sql.AppendLine("  CD_HANBAITEN ");
            sql.AppendLine("  , CD_KAOTUTI");
            sql.AppendLine("  , CD_KAISYA");
            sql.AppendLine("  , CD_TENPO");
            sql.AppendLine("  , DT_KAOTUTI");
            sql.AppendLine("  , CD_KAOTOROKU");
            sql.AppendLine("  , MJ_SKAOIMG");
            sql.AppendLine("  , MJ_LKAOIMG");
            sql.AppendLine("  , KB_ZYOUTAI");
            sql.AppendLine("  , DT_SAKUSEI");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , CD_SKSISYA");
            sql.AppendLine("  , CD_KSNSYA");
            sql.AppendLine("  , CD_SKSIKINO");
            sql.AppendLine("  , CD_KSNKINO");
            sql.AppendLine("  , CD_KCAMERA");
            sql.AppendLine("  , MJ_SSKAOIMG");
            sql.AppendLine("  , KB_SAKUJYO");
            sql.AppendLine("  , CD_GROUP");
            sql.AppendLine("  , FG_YUUSEN");
            sql.AppendLine("  , CD_VERIFYSCORE");
            sql.AppendLine(")");
            sql.AppendLine("VALUES (");
            sql.AppendLine("  :CD_HANBAITEN ");
            sql.AppendLine("  , :CD_KAOTUTI");
            sql.AppendLine("  , :CD_KAISYA");
            sql.AppendLine("  , :CD_TENPO");
            sql.AppendLine("  , :DT_KAOTUTI");
            sql.AppendLine("  , :CD_KAOTOROKU");
            sql.AppendLine("  , :MJ_SKAOIMG");
            sql.AppendLine("  , :MJ_LKAOIMG");
            sql.AppendLine("  , :KB_ZYOUTAI");
            sql.AppendLine("  , SYSDATE");
            sql.AppendLine("  , SYSDATE");
            sql.AppendLine("  , :CD_SKSISYA");
            sql.AppendLine("  , :CD_KSNSYA");
            sql.AppendLine("  , :CD_SKSIKINO");
            sql.AppendLine("  , :CD_KSNKINO");
            sql.AppendLine("  , :CD_KCAMERA");
            sql.AppendLine("  , :MJ_SSKAOIMG");
            sql.AppendLine("  , :KB_SAKUJYO");
            sql.AppendLine("  , :CD_GROUP");
            sql.AppendLine("  , :FG_YUUSEN");
            sql.AppendLine("  , :CD_VERIFYSCORE");
            sql.AppendLine(")");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAOTUTI", kaotutiCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":DT_KAOTUTI", tutiDt);
            command.Add(":CD_KAOTOROKU", kaoTourokuId);
            command.Add(":MJ_SKAOIMG", kaoImageSPath);
            command.Add(":MJ_LKAOIMG", kaoImageLPath);
            command.Add(":KB_ZYOUTAI", zyotaiKb);
            command.Add(":CD_KCAMERA", cameraCd);
            command.Add(":MJ_SSKAOIMG", kaoImageSSPath);
            command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_GROUP", GroupId);
            command.Add(":FG_YUUSEN", L2Constant.TVWL226TConst.FG_YUUSEN.NotPrioritize);
            command.Add(":CD_VERIFYSCORE", verifyScore);

            this.ExecuteNonQuery(command);

        }

        /// <summary>
        /// 顔通知履歴の顔通知ID用にシーケンスを取得
        /// </summary>
        /// <returns>シーケンス</returns>
        public decimal GetSequence()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL226S.NEXTVAL AS CD_KAOTUTI ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            //取得した値を取り出す
            decimal kaotutiCd = Convert.ToDecimal(dt.Rows[0]["CD_KAOTUTI"]);

            return kaotutiCd;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetKokyakuKihon(string kaisyaCd, string tenpoCd, decimal kaoTourokuId, decimal? cstmrCd = null)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_CSTMR ");
                sql.AppendLine("     , KN_OKYAKUSE ");
                sql.AppendLine("     , KN_OKYAKUME ");
                sql.AppendLine("     , KJ_OKYAKUM ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("  FROM TVWL010T ");
                if (cstmrCd.HasValue)
                {
                    sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("   AND CD_CSTMR = :CD_CSTMR ");
                } else
                {
                    sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("   AND CD_KAOTOROKU = :CD_KAOTOROKU ");
                }
                
                command.CommandText = sql.ToString();

                // パラメータ構築
                if (cstmrCd.HasValue)
                {
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cstmrCd);
                }
                else
                {
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_KAOTOROKU", kaoTourokuId);
                }

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 顧客関連性を取得する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetKokyakuKanrensei(decimal kokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_VCL ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , KB_ZOKUGARA ");
                sql.AppendLine("  FROM TVWL013T ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine(" AND CD_KANRENCSTMR = :CD_CSTMR ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", kokyakuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        public DataTable GetRaitenTuti(string kaisyaCd, string tenpoCd, decimal ownKokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T1.CD_RTT ");
                sql.AppendLine("  FROM TVWL225T T1, TVWL310T T2");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("   AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND TRIM(T1.CD_TENPO) = TRIM(:CD_TENPO) ");
                sql.AppendLine("   AND T1.CD_UKEST IN ('00','10','20','30') ");
                sql.AppendLine("   AND T1.DT_KENTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2");
                sql.AppendLine("   AND T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("   AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("   AND T2.KB_RCHIP = '1' ");
                sql.AppendLine("   AND T2.DD_TAITEN IS NULL ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", ownKokyakuId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_KAOTUTI1", DateTime.Today);
                command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        public DataTable GetRaitenTuti(string kaisyaCd, string tenpoCd, decimal syaryoId, decimal ownKokyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T1.CD_RTT ");
                sql.AppendLine("   , T1.FG_TOHO ");
                sql.AppendLine("   , T1.FG_YOTEI ");
                sql.AppendLine("  FROM TVWL225T T1, TVWL310T T2");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("   AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("   AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND TRIM(T1.CD_TENPO) = TRIM(:CD_TENPO) ");
                sql.AppendLine("   AND T1.CD_UKEST IN ('00','10','20','30') ");
                sql.AppendLine("   AND T1.DT_KENTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2");
                sql.AppendLine("   AND T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("   AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("   AND T2.KB_RCHIP = '1' ");
                sql.AppendLine("   AND T2.DD_TAITEN IS NULL ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", syaryoId);
                command.Add(":CD_CSTMR", ownKokyakuId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_KAOTUTI1", DateTime.Today);
                command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店_客リストを取得する
        /// </summary>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>取得結果</returns>
        public DataTable GetRaitenKyakuList(decimal? raitenTutiId, decimal GroupId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  T1.CD_RTT");
                sql.AppendLine("  , T1.CD_KAOTUTI");
                sql.AppendLine("  , T1.CD_CSTMR");
                sql.AppendLine("  , T1.KN_OKYAKUSE");
                sql.AppendLine("  , T1.KN_OKYAKUME");
                sql.AppendLine("  , T1.KJ_OKYAKUM");
                sql.AppendLine("  , T1.KB_ZOKUGARA");
                sql.AppendLine("  , T1.DT_SAKUSEI");
                sql.AppendLine("  , T1.DT_KOSIN");
                sql.AppendLine("  , T1.CD_SKSISYA");
                sql.AppendLine("  , T1.CD_KSNSYA");
                sql.AppendLine("  , T1.CD_SKSIKINO");
                sql.AppendLine("  , T1.CD_KSNKINO");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL227T T1,");
                sql.AppendLine("  TVWL226T T2");
                sql.AppendLine("WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_HANBAITEN = T2.CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_KAOTUTI = T2.CD_KAOTUTI");
                if (raitenTutiId != null)
                {
                    sql.AppendLine("  AND T1.CD_RTT = :CD_RTT");
                }
                sql.AppendLine("  AND T2.CD_GROUP = :CD_GROUP");
                sql.AppendLine("  AND T2.DT_KAOTUTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  T1.CD_RTT");
                sql.AppendLine("  , T1.CD_KAOTUTI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                if (raitenTutiId != null)
                {
                    command.Add(":CD_RTT", raitenTutiId);
                }
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_GROUP", GroupId);
                command.Add(":DT_KAOTUTI1", DateTime.Today);
                command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// おもてなし_顧客基本を更新する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="kaoImageSSPath">顔画像(SS)パス</param>
        public int UpdateKokyakuKihon(DbTransaction tx, string kaisyaCd, string tenpoCd, decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string kaoImageSSPath)
        {
            //更新結果
            int ret;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                if (tx != null)
                {
                    command.Transaction = tx;
                }

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL010T ");
                sql.AppendLine("   SET MJ_SKAOIMG = :MJ_SKAOIMG ");
                sql.AppendLine("     , MJ_LKAOIMG = :MJ_LKAOIMG ");
                sql.AppendLine("     , MJ_SSKAOIMG = :MJ_SSKAOIMG ");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND CD_KAOTOROKU = :CD_KAOTOROKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":MJ_SKAOIMG", kaoImageSPath);
                command.Add(":MJ_LKAOIMG", kaoImageLPath);
                command.Add(":MJ_SSKAOIMG", kaoImageSSPath);
                command.Add(":CD_KAOTOROKU", kaoTourokuId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }
         
        /// <summary>
        /// 来店_客リストを登録する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kanaSei">お客様カナ姓</param>
        /// <param name="kanaMei">お客様カナ名</param>
        /// <param name="knjSei">お客さま名漢字</param>
        /// <param name="zokugaraKb">続柄区分</param>
        public void SaveRaitenKyakuList(DbTransaction tx, decimal raitenTutiId, decimal kaoTutiId, decimal kokyakuId, string kanaSei, string kanaMei, string knjName, string zokugaraKb)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("INSERT ");
                sql.AppendLine("  INTO TVWL227T ( ");
                sql.AppendLine("       CD_HANBAITEN ");
                sql.AppendLine("     , CD_RTT ");
                sql.AppendLine("     , CD_KAOTUTI ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , KN_OKYAKUSE ");
                sql.AppendLine("     , KN_OKYAKUME");
                sql.AppendLine("     , KJ_OKYAKUM");
                sql.AppendLine("     , KB_ZOKUGARA ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine(") ");
                sql.AppendLine("VALUES ( ");
                sql.AppendLine("       :CD_HANBAITEN ");
                sql.AppendLine("     , :CD_RTT ");
                sql.AppendLine("     , :CD_KAOTUTI ");
                sql.AppendLine("     , :CD_CSTMR ");
                sql.AppendLine("     , :KN_OKYAKUSE ");
                sql.AppendLine("     , :KN_OKYAKUME");
                sql.AppendLine("     , :KJ_OKYAKUM");
                sql.AppendLine("     , :KB_ZOKUGARA ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , :CD_SKSISYA ");
                sql.AppendLine("     , :CD_KSNSYA ");
                sql.AppendLine("     , :CD_SKSIKINO ");
                sql.AppendLine("     , :CD_KSNKINO ");
                sql.AppendLine(") ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":KN_OKYAKUSE", kanaSei ?? string.Empty);
                command.Add(":KN_OKYAKUME", kanaMei ?? string.Empty);
                command.Add(":KJ_OKYAKUM", knjName ?? string.Empty);
                command.Add(":KB_ZOKUGARA", zokugaraKb);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                this.ExecuteNonQuery(command);
            }

        }

        /// <summary>
        /// 顔非通知情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="id">顔通知ID</param>
        /// <returns>顔非通知情報</returns>
        public DataTable GetNonNotifFaceInfo(string kaisyaCd, string tenpoCd, decimal id)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAOHTT");
                sb.AppendLine("  , CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_KAOTUTI");
                sb.AppendLine("  , CD_KAOTOROKU");
                sb.AppendLine("  , DT_SAKUSEI");
                sb.AppendLine("  , DT_KOSIN");
                sb.AppendLine("  , CD_SKSISYA");
                sb.AppendLine("  , CD_KSNSYA");
                sb.AppendLine("  , CD_SKSIKINO");
                sb.AppendLine("  , CD_KSNKINO");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL229T");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND CD_KAOTOROKU = :ID");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":ID", id);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 既に削除済みの顔情報か確認する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="groupCd">グループID</param>
        /// <returns></returns>
        public bool IsDeleted(string kaisyaCd, string tenpoCd, decimal groupCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_GROUP = :CD_GROUP ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI ");
                sql.AppendLine("    AND T1.DT_KAOTUTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2 ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_GROUP", groupCd);
                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.Delete);
                command.Add(":DT_KAOTUTI1", DateTime.Today);
                command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));

                // 実行
                this.Fill(dt, command);
            }
            return dt.Rows.Count > 0;
        }

        /// <summary>
        /// 同一グループIDの顔画像が既に来店通知情報に紐づいているか確認する
        /// </summary>
        /// <param name="groupCd">グループID</param>
        /// <returns></returns>
        public bool IsFaceChipAssignToVisitChip(decimal groupCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  INNER JOIN TVWL227T T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("  INNER JOIN TVWL225T T3 ");
                sql.AppendLine("     ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T3.CD_RTT = T2.CD_RTT ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_GROUP = :CD_GROUP ");
                sql.AppendLine("    AND T1.DT_KAOTUTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2 ");
                sql.AppendLine("    AND T3.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30) "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_GROUP", groupCd);
                command.Add(":DT_KAOTUTI1", DateTime.Today);
                command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);

                // 実行
                this.Fill(dt, command);
            }
            return dt.Rows.Count > 0;
        }

        /// <summary>
        /// 顔認証非通知設定を更新する
        /// </summary>
        /// <param name="kaotutiid">顔通知ID</param>
        /// <param name="kaohitutiid">顔認証非通知ID</param>
        public void UpdateNonNotifFaceInfo(decimal kaotutiid, decimal kaohitutiid)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("UPDATE TVWL229T ");
                sb.AppendLine("   SET CD_KAOTUTI = :CD_KAOTUTI ");
                sb.AppendLine("     , DT_KOSIN = SYSDATE ");
                sb.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sb.AppendLine("   AND CD_KAOHTT = :CD_KAOHTT ");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", kaotutiid);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAOHTT", kaohitutiid);

                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        /// 顧客関連顔情報
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>顧客関連顔情報</returns>
        public DataTable GetKokyakuKanrenKaoInfo(decimal kaoTourokuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAOTUTI");
                sb.AppendLine("  , CD_CSTMR");
                sb.AppendLine("  , CD_KAOTOROKU");
                sb.AppendLine("  , KB_ZOKUGARA");
                sb.AppendLine("  , DT_SAKUSEI");
                sb.AppendLine("  , DT_KOSIN");
                sb.AppendLine("  , CD_SKSISYA");
                sb.AppendLine("  , CD_KSNSYA");
                sb.AppendLine("  , CD_SKSIKINO");
                sb.AppendLine("  , CD_KSNKINO");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL246T");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAOTOROKU = :CD_KAOTOROKU");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_KAOTUTI DESC");


                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTOROKU", kaoTourokuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 既にご本人様が来店済みか確認する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>取得結果</returns>
        public DataTable GetRaitenKyakuListPrincipal(decimal raitenTutiId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  T1.CD_RTT");
                sql.AppendLine("  , T1.CD_KAOTUTI");
                sql.AppendLine("  , T1.CD_CSTMR");
                sql.AppendLine("  , T1.KN_OKYAKUSE");
                sql.AppendLine("  , T1.KN_OKYAKUME");
                sql.AppendLine("  , T1.KJ_OKYAKUM");
                sql.AppendLine("  , T1.KB_ZOKUGARA");
                sql.AppendLine("  , T1.DT_SAKUSEI");
                sql.AppendLine("  , T1.DT_KOSIN");
                sql.AppendLine("  , T1.CD_SKSISYA");
                sql.AppendLine("  , T1.CD_KSNSYA");
                sql.AppendLine("  , T1.CD_SKSIKINO");
                sql.AppendLine("  , T1.CD_KSNKINO");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL227T T1");
                sql.AppendLine("WHERE");
                sql.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_RTT = :CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);


                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店予定を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社CD</param>
        /// <param name="tenpoCd">店舗CD</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        public List<ReservationDTO> GetRaitenYotei(string kaisyaCd, string tenpoCd, decimal kokyakuId)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , CD_OKYAKU ");
                sql.AppendLine("     , DT_YOYAKU ");
                sql.AppendLine("     , CD_YOYAKU ");
                sql.AppendLine("     , CD_SMBYOYAKU ");
                sql.AppendLine("     , TM_YOTEI ");
                sql.AppendLine("     , KN_OKYAKUSE ");
                sql.AppendLine("     , KN_OKYAKUME ");
                sql.AppendLine("     , KJ_OKYAKUM1 ");
                sql.AppendLine("     , KJ_OKYAKUM2 ");
                sql.AppendLine("     , CD_NORIKUSI ");
                sql.AppendLine("     , KJ_RIKUSIM ");
                sql.AppendLine("     , KB_NOSYASYU ");
                sql.AppendLine("     , CD_NOGYOTAI ");
                sql.AppendLine("     , CD_NOGYOTAID ");
                sql.AppendLine("     , NO_NOSEIRI ");
                sql.AppendLine("     , MJ_SYAMEI ");
                sql.AppendLine("     , KJ_COLOR ");
                sql.AppendLine("     , CD_COLOR ");
                sql.AppendLine("     , KJ_SYARYOPOINT ");
                sql.AppendLine("     , CD_MOKUTEKI ");
                sql.AppendLine("     , MJ_MOKUA ");
                sql.AppendLine("     , MJ_MOKUP ");
                sql.AppendLine("     , CD_NYUSYUKKO ");
                sql.AppendLine("     , MJ_DAISYAME ");
                sql.AppendLine("     , KJ_BUNRUI ");
                sql.AppendLine("     , KJ_HANTENPO ");
                sql.AppendLine("     , KJ_TANTO ");
                sql.AppendLine("     , KJ_MEKA ");
                sql.AppendLine("     , DD_SYKNMANR ");
                sql.AppendLine("     , DD_SYODOTOR ");
                sql.AppendLine("     , NU_SOUKOUKM ");
                sql.AppendLine("     , MJ_MEM ");
                sql.AppendLine("     , MJ_SIYOSYA ");
                sql.AppendLine("     , CD_STATUS ");
                sql.AppendLine("     , CD_VCL ");
                sql.AppendLine("     , CD_CSTMR ");
                sql.AppendLine("     , CD_RTT ");
                sql.AppendLine("     , CD_TODOID ");
                sql.AppendLine("     , CD_TNTSC ");
                sql.AppendLine("     , NO_TEL ");
                sql.AppendLine("     , DD_SGYOED ");
                sql.AppendLine("     , TM_SGYOED ");
                sql.AppendLine("     , KB_EXTBIRTH ");
                sql.AppendLine("     , KB_EXTECARE ");
                sql.AppendLine("     , KB_EXTVIP ");
                sql.AppendLine("     , MJ_SNTAGYME ");
                sql.AppendLine("     , KB_LYOYAKU ");
                sql.AppendLine("     , DD_HKYOTEI ");
                sql.AppendLine("     , TM_HKYOTEI ");
                sql.AppendLine("     , CD_DNORIKUSI ");
                sql.AppendLine("     , KJ_DRIKUSIM ");
                sql.AppendLine("     , KB_DNOSYASYU ");
                sql.AppendLine("     , CD_DNOGYOTAI ");
                sql.AppendLine("     , CD_DNOGYOTAID ");
                sql.AppendLine("     , NO_DNOSEIRI ");
                sql.AppendLine("     , KB_TOROKMOT ");
                sql.AppendLine("     , KB_SENSHA ");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL101T T1");
                sql.AppendLine("WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
                sql.AppendLine("  AND T1.CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("  AND (KB_DELETE IS NULL OR T1.KB_DELETE = :KB_DELETE)");
                sql.AppendLine("  AND KB_TEMP = :KB_TEMP");
                //来店目的Viewに存在すること
                sql.AppendLine("  AND EXISTS (SELECT 1 FROM TVWL107V V1 WHERE V1.CD_HANBAITEN = T1.CD_HANBAITEN AND V1.CD_YOYAKU = T1.CD_YOYAKU)");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  T1.TM_YOTEI ASC");
                sql.AppendLine(" ,TO_NUMBER(T1.CD_MOKUTEKI) ASC");
                sql.AppendLine(" ,T1.CD_YOYAKU ASC");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);
                command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.DEFAULT);

                // 実行
                this.Fill(dt, command);
            }
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        #endregion
    }
}
