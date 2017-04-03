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
        /// <param name="colorCd">カラーコード</param>
        /// <returns>ご用命入力補助マスタ</returns>
        public DataTable GetColorName(string colorCd)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_COLOR AS CD_COLOR");
                sb.AppendLine("  , Trim(KJ_COLOR) AS KJ_COLOR");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL101T");
                //sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  WHERE Trim(CD_COLOR) = Trim(:CD_COLOR)");

                command.CommandText = sb.ToString();
                command.Add(":CD_COLOR", colorCd);

                this.Fill(dt, command);
            }

            return dt;
        }

        #endregion
    }
}
