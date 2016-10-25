using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess
{
    class GetRaitenMokutekiConversionRepository : BaseRepository, IGetRaitenMokutekiConversionRepository
    {
        #region コンストラクタ
        public GetRaitenMokutekiConversionRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// AppleWatch表示用の来店目的名称を抽出します。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Svkategr">サービスカテゴリコード</param>
        /// <returns>通知用来店目的名称</returns>
        public RaitenMokutekiConversionDTO GetRaitenMokutekiConversion(string CD_Kaisya, string CD_Tenpo, string CD_Svkategr)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_KAISYA");
            sb.AppendLine(",CD_TENPO");
            sb.AppendLine(",CD_SVKATEGR");
            sb.AppendLine(",MJ_TUTIMOKU");
            sb.AppendLine(",MJ_MOKUTEKI");
            sb.AppendLine(" FROM TVWL102M ");
            sb.AppendLine(" WHERE CD_KAISYA=:CD_Kaisya");
            sb.AppendLine(" AND CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND CD_SVKATEGR=:CD_SVKATEGR");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":CD_SVKATEGR", CD_Svkategr);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // 検索結果が0件の場合は、nullを返す
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            RaitenMokutekiConversionDTO raitenmokuteki = new RaitenMokutekiConversionDTO();
            CommonUtil.SetDTOValueFromDataTable(raitenmokuteki, dt);
            return raitenmokuteki;
        }
        #endregion
    }
}
