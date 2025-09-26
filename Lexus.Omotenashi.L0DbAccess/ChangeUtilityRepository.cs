using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// ChangeUtility データアクセス
    /// </summary>
    public class ChangeUtilityRepository : BaseRepository, IChangeUtilityRepository
    {
        #region コンストラクタ
        public ChangeUtilityRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// カラー表示名を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="colorCd">カラーコード</param>
        /// <returns>ご用命入力補助マスタ</returns>
        public DataTable GetColorName(string kaisyaCd, string colorCd)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_SYATAISK AS CD_COLOR");
                sb.AppendLine("  , Trim(MJ_SYATAISK) AS KJ_COLOR");
                sb.AppendLine("FROM");
                sb.AppendLine("  TBBG075M");// 車体色DB
                sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND Trim(CD_KAISYA) = Trim(:CD_KAISYA)");
                sb.AppendLine("  AND Trim(CD_SYATAISK) = Trim(:CD_COLOR)");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd ?? string.Empty);
                command.Add(":CD_COLOR", colorCd ?? string.Empty);

                this.Fill(dt, command);
            }

            return dt;
        }

        #endregion
    }
}
