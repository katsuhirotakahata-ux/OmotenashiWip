using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09909Common.Constant;
using Lexus.Omotenashi.BC9L09909Common.DbUtil;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;
using Lexus.Omotenashi.BC9L09909DBAccess.Interface;
using Lexus.Omotenashi.BC9L09909DBAccess.Repository;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.BC9L09909DBAccess
{
    public partial class BC9L09909DbAccessContext : BaseDbAccessContext
    {
        private IBC9L09909Repository _BC9L09909Repository = null;
        public IBC9L09909Repository BC9L09909Repository
        {
            get { return _BC9L09909Repository ?? (_BC9L09909Repository = new BC9L09909Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09909DBAccess.Repository
{
    public class BC9L09909Repository : BaseRepository, IBC9L09909Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public BC9L09909Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// TVWL041Tを取得する
        /// </summary>
        /// <returns></returns>
        public BC9L09909TVWL041TDTO SelectTVWL041T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT FL_ONLN_FAIL        ");
            sql.AppendLine("     , TO_CHAR(DT_KEKKA_KOSIN, 'yyyy/MM/dd HH24:MI:SS') AS DT_KEKKA_KOSIN ");
            sql.AppendLine("  FROM TVWL041T               ");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("   AND KB_SYSTEM = :KB_SYSTEM ");
            cmd.CommandText = sql.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":KB_SYSTEM", Constant.TVWL041TConst.KB_SYSTEM_AI21);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            BC9L09909TVWL041TDTO dto = null;
            if (dt.Rows.Count == 0)
            {
                return dto;
            }
            else
            {
                dto = new BC9L09909TVWL041TDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                return dto;
            }
        }

        /// <sammary>
        /// 設定値マスタから一意の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// <param name="settingCd">設定値コード</param>
        /// </sammary>
        public SettingMasterDTO GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_SETTING   ");
            sb.AppendLine("     , MJ_SETTING   ");
            sb.AppendLine("     , MJ_SETVALUE  ");
            sb.AppendLine("  FROM TVWL003M     ");
            sb.AppendLine(" WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
            sb.AppendLine("   AND CD_KAISYA  = :CD_KAISYA  ");
            sb.AppendLine("   AND CD_TENPO   = :CD_TENPO   ");
            sb.AppendLine("   AND CD_GMBLOCK = :CD_GMBLOCK ");
            sb.AppendLine("   AND CD_SETTING = :CD_SETTING ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_GMBLOCK", gmblockCd);
            command.Add(":CD_SETTING", settingCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // 検索結果が0件の場合は、nullを返す
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            SettingMasterDTO settingmaster = new SettingMasterDTO();
            CommonUtil.SetDTOValueFromDataTable(settingmaster, dt);

            return settingmaster;
        }
    }
}
