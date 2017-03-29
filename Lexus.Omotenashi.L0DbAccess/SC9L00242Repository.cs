using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00242_顧客車両情報検索のデータアクセスクラス
    /// </summary>
    class SC9L00242Repository : BaseRepository, ISC9L00242Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L00242Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔通知IDに紐付くデータを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>車両情報</returns>
        public DataTable GetKaoTutiIdData(string kaisyaCd, string tenpoCd, decimal[] kaoTutiIdList)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.CD_KAOTUTI");
            sql.AppendLine("  , T2.CD_KAOTOROKU");
            sql.AppendLine("  , T2.MJ_SSKAOIMG");
            sql.AppendLine("  , T2.MJ_SKAOIMG");
            sql.AppendLine("  , T2.MJ_LKAOIMG");
            sql.AppendLine("  , T2.KB_ZYOUTAI");
            sql.AppendLine("  , T2.CD_GROUP");
            sql.AppendLine("  , T2.CD_KCAMERA");
            sql.AppendLine("  , T1.CD_CSTMR");
            sql.AppendLine("  , T1.KB_ZOKUGARA");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL227T T1");
            sql.AppendLine("  LEFT JOIN TVWL226T T2");
            sql.AppendLine("    ON T1.CD_KAOTUTI = T2.CD_KAOTUTI");
            sql.AppendLine("WHERE");

            if (kaoTutiIdList != null && kaoTutiIdList.Count() >= 0)
            {
                sql.Append("   T2.CD_KAOTUTI IN (");
                sql.Append(string.Join(",", kaoTutiIdList));
                sql.AppendLine(")");
            }

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// グループIDに紐付くデータを取得
        /// </summary>
        /// <param name="GroupId">グループID</param>
        /// <returns>車両情報</returns>
        public DataTable GetSameGroupIdData(string[] GroupId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.CD_KAOTUTI");
            sql.AppendLine("  , T2.DT_KAOTUTI");
            sql.AppendLine("  , T2.CD_KAOTOROKU");
            sql.AppendLine("  , T2.MJ_SSKAOIMG");
            sql.AppendLine("  , T2.MJ_SKAOIMG");
            sql.AppendLine("  , T2.MJ_LKAOIMG");
            sql.AppendLine("  , T2.KB_ZYOUTAI");
            sql.AppendLine("  , T2.CD_GROUP");
            sql.AppendLine("  , T2.CD_KCAMERA");
            sql.AppendLine("  , T1.CD_CSTMR");
            sql.AppendLine("  , T1.KB_ZOKUGARA");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL227T T1");
            sql.AppendLine("  LEFT JOIN TVWL226T T2");
            sql.AppendLine("    ON T1.CD_KAOTUTI = T2.CD_KAOTUTI");
            sql.AppendLine("WHERE");

            if (GroupId != null && GroupId.Count() >= 0)
            {
                sql.Append("   T2.CD_GROUP IN (");
                sql.Append(string.Join(",", GroupId));
                sql.AppendLine(")");
            }

            sql.AppendLine("ORDER BY T2.DT_KAOTUTI DESC");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顔グループを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔情報</returns>
        public DataTable GetFaceInfoListByGroupId(string kaisyaCd, string tenpoCd, string GroupId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT * FROM ( ");
            sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
            sql.AppendLine("      , T1.MJ_SKAOIMG ");
            sql.AppendLine("      , T1.MJ_LKAOIMG ");
            sql.AppendLine("      , T1.DT_KAOTUTI ");
            sql.AppendLine("      , T1.CD_GROUP ");
            sql.AppendLine("      , T1.CD_KCAMERA ");
            sql.AppendLine("   FROM TVWL226T T1 ");
            sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
            sql.AppendLine("    AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
            sql.AppendLine("    AND T1.CD_GROUP = :CD_GROUP ");
            sql.AppendLine("  ORDER BY T1.DT_KAOTUTI DESC ");
            sql.AppendLine("         , T1.CD_KAOTUTI ");
            sql.AppendLine("  )  WHERE ROWNUM <= 5 ");

            command.CommandText = sql.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);
            command.Add(":CD_GROUP", GroupId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        #endregion
    }
}
