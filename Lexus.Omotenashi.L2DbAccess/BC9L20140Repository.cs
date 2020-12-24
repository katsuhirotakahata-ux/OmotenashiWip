using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess
{
    class BC9L20140Repository : BaseRepository, IBC9L20140Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public BC9L20140Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 削除対象データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="jyogaiJikan">除外時間</param>
        /// <param name="faceImgSaveFlg">顔画像保存フラグ</param>
        /// <returns></returns>
        public DataTable GetDelFaceImgs(string kaisyaCd, string tenpoCd, decimal jyogaiJikan, string faceImgSaveFlg)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT ");
            sql.AppendLine("     T226.CD_KAOTUTI ");
            sql.AppendLine("   , T226.MJ_SKAOIMG ");
            sql.AppendLine("   , T226.MJ_LKAOIMG ");
            sql.AppendLine("   , T226.MJ_SSKAOIMG ");
            sql.AppendLine("  FROM TVWL226T T226 ");
            sql.AppendLine(" WHERE T226.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("   AND T226.CD_TENPO  = :CD_TENPO ");
            if (faceImgSaveFlg == "1")
            {
                sql.AppendLine(" AND ( ");
                sql.AppendLine("       (     T226.KB_ZYOUTAI = '9' ");
                sql.AppendLine("         AND (T226.KB_SAKUJYO <> '1' OR T226.KB_SAKUJYO IS NULL) ");
                sql.AppendLine("         AND NOT EXISTS ( SELECT 1 FROM TVWL229T T229 ");
                sql.AppendLine("                          WHERE T226.CD_KAISYA  = T229.CD_KAISYA ");
                sql.AppendLine("                            AND T226.CD_TENPO   = T229.CD_TENPO ");
                sql.AppendLine("                            AND T226.CD_KAOTUTI = T229.CD_KAOTUTI) ");
                sql.AppendLine("         AND T226.DT_KAOTUTI < SYSDATE - " + jyogaiJikan / 24);
                sql.AppendLine("       )");
                sql.AppendLine("    OR (     T226.KB_ZYOUTAI = '0' ");
                sql.AppendLine("         AND TO_CHAR(T226.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR(SYSDATE,'YYYYMMDD') ");
                sql.AppendLine("       ) ");
                sql.AppendLine("     ) ");
            }
            else {
                sql.AppendLine(" AND (T226.KB_SAKUJYO <> '1' OR T226.KB_SAKUJYO IS NULL) ");
                sql.AppendLine(" AND NOT EXISTS ( SELECT 1 FROM TVWL229T T229 ");
                sql.AppendLine("                  WHERE T226.CD_KAISYA  = T229.CD_KAISYA ");
                sql.AppendLine("                    AND T226.CD_TENPO   = T229.CD_TENPO ");
                sql.AppendLine("                    AND T226.CD_KAOTUTI = T229.CD_KAOTUTI) ");
                sql.AppendLine(" AND T226.DT_KAOTUTI < SYSDATE - " + jyogaiJikan / 24);
            }
            sql.AppendLine(" ORDER BY T226.CD_KAOTUTI");
            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顔通知履歴のファイル削除フラグを更新する
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <returns></returns>
        public int UpdateFaceNotifyHistory(decimal kaotutiCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" UPDATE TVWL226T");
            sql.AppendLine("    SET KB_SAKUJYO = '1' ");
            sql.AppendLine("      , DT_KOSIN   = SYSDATE ");
            sql.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine(" WHERE CD_KAOTUTI = :CD_KAOTUTI ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAOTUTI", kaotutiCd);
            command.Add(":CD_KSNSYA", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);

            // 実行
            return this.ExecuteNonQuery(command);
        }

        //おもてなし-1029 a.yoneda 2018/11/19 ST
        /// <summary>
        /// 顔通知履歴のデータを削除する
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <returns></returns>
        public int DeleteFaceNotifyHistory(decimal kaotutiCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" DELETE FROM TVWL226T");
            sql.AppendLine(" WHERE CD_KAOTUTI = :CD_KAOTUTI ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAOTUTI", kaotutiCd);

            // 実行
            return this.ExecuteNonQuery(command);
        }
        //おもてなし-1029 a.yoneda 2018/11/19 ED
        #endregion
    }
}
