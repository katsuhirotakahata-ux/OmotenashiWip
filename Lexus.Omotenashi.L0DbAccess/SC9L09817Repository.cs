using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using static Lexus.Omotenashi.Common.Constant.L0Constant.TVWL003MConst.L1;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09817_CSVログ出力データアクセス
    /// </summary>
    class SC9L09817Repository : BaseRepository, ISC9L09817Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09817Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        #region 取得

        /// <summary>
        /// CSV出力ログを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <param name="cdSyuturyoku">出力ユーザー</param>
        /// <param name="kbBunrui">分類</param>s
        /// <returns>CSV出力ログリスト</returns>
        public List<TVWL046TDTO> GetCsvOutputLog(string cdKaisya, string cdTenpo, string ddSyuturyokuSt, string ddSyuturyokuEd, string cdSyuturyoku, string[] kbBunrui)
        {
            List<TVWL046TDTO> data = new List<TVWL046TDTO>();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine(" FROM TVWL046T ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("   CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("   AND DT_SYUTURYOKU BETWEEN :DD_SYUTURYOKUST AND :DD_SYUTURYOKUED ");
                sql.AppendLine("   AND CD_SYUTURYOKU LIKE :CD_SYUTURYOKU ");

                if (kbBunrui != null && kbBunrui.Length > 0)
                {
                    sql.AppendLine(" AND TRIM(KB_BUNRUI) IN ( ");
                    for (int i = 0; i < kbBunrui.Length; i++)
                    {
                        if (i > 0) sql.AppendLine(", ");
                        sql.AppendLine($":KB_BUNRUI{i}");
                    }
                    sql.AppendLine(" ) ");
                }

                sql.AppendLine(" ORDER BY ");
                sql.AppendLine("   DT_KOSIN ");
                sql.AppendLine("   DESC ");

                command.CommandText = sql.ToString();

                DateTime startDate;
                DateTime endDate;

                if (DateTime.TryParse(ddSyuturyokuSt, out startDate))
                {
                    // 00:00:00に変換
                    startDate = startDate.Date.AddHours(00).AddMinutes(00).AddSeconds(00);
                }

                if (DateTime.TryParse(ddSyuturyokuEd, out endDate))
                {
                    // 23:59:59に変換
                    endDate = endDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                }

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":DD_SYUTURYOKUST", startDate.ToString());
                command.Add(":DD_SYUTURYOKUED", endDate.ToString());
                command.Add(":CD_SYUTURYOKU", cdSyuturyoku + "%");

                if (kbBunrui != null && kbBunrui.Length > 0)
                {
                    for (int i = 0; i < kbBunrui.Length; i++)
                    {
                        command.Add($":KB_BUNRUI{i}", kbBunrui[i]);
                    }
                }

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, command);
                    CommonUtil.SetDTOListValueFromDataTable(data, dt);
                }

            }

            return data;
        }

        #endregion

        #region 更新

        #endregion

        #region 削除

        #endregion

        #endregion

        #region 非公開関数

        #endregion

    }
}
