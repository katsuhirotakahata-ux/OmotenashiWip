using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class GetRiyouHanbaitenMasterRepository : BaseRepository, IGetRiyouHanbaitenMasterRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GetRiyouHanbaitenMasterRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 利用販売店マスタを取得
        /// </summary>
        /// <param name="hanbaitenCd"></param>
        /// <param name="key"></param>
        /// <returns>取得対象カラム、設定値</returns>
        public DataTable Get_TVWL049M_all(string hanbaitenCd, string key)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT {0}");
                sql.AppendLine("FROM TVWL049M");
                sql.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");

                command.CommandText = string.Format(sql.ToString(), key);

                // パラメータ構築
                command.Add(":CD_HANBAITEN", hanbaitenCd);
                command.Add(":key", key);
                this.Fill(dt, command);
            }
            return dt;
        }
    }
}
