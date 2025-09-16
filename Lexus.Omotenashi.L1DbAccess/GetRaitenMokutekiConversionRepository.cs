using Lexus.Omotenashi.Common.Constant;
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
        /// 来店目的名称(AppleWatch表示用とPCモニタ表示用)を抽出します。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="NO_SYOHIN">SMB商品番号</param>
        /// <param name="CD_Teitensb">定点整備コード</param>
        /// <param name="KB_Duo">DUO区分</param>
        /// <param name="isLexus">レクサス店フラグ</param>
        /// <returns>通知用来店目的名称</returns>
        public RaitenMokutekiConversionDTO GetRaitenMokutekiConversion(string CD_Kaisya, string CD_Tenpo, string NO_SYOHIN, string CD_Teitensb, string KB_Duo, bool isLexus)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_KAISYA");
            sb.AppendLine(",CD_TENPO");
            sb.AppendLine(",NO_SYOHIN");
            sb.AppendLine(",MJ_MOKUA");
            sb.AppendLine(",MJ_MOKUP");
            sb.AppendLine(" FROM TVWL103M ");
            sb.AppendLine(" WHERE CD_HANBAITEN=:CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA=:CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO=:CD_TENPO");

            // 表示用の来店目的名称の取り方はサービスカテゴリマスタＤＢのカテゴリ名称の取り方と同じにする
            if (isLexus || (!isLexus && CD_Teitensb == L1Constant.TVWL103MConst.CD_TEITENSB.NotSet))
            {
                sb.AppendLine(" AND NO_SYOHIN=:NO_SYOHIN");
            }
            else
            {
                sb.AppendLine(" AND CD_TEITENSB=:CD_TEITENSB");
                sb.AppendLine(" AND KB_DUO=:KB_DUO");
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            
            if (isLexus || (!isLexus && CD_Teitensb == L1Constant.TVWL103MConst.CD_TEITENSB.NotSet))
            {
                command.Add(":NO_SYOHIN", NO_SYOHIN);
            }
            else
            {
                command.Add(":CD_TEITENSB", CD_Teitensb ?? string.Empty);
                command.Add(":KB_DUO", KB_Duo ?? string.Empty);
            }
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
