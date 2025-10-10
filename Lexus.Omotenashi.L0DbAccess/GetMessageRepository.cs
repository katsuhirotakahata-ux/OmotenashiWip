using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0DbAccess
{
    class GetMessageRepository : BaseRepository, IGetMessageRepository
    {
        #region コンストラクタ
        public GetMessageRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        public List<MessageDTO> GetAllMessages()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_KAISYA, CD_TENPO, CD_MESSAGE, MJ_MESSAGE"); 
            sb.AppendLine(" FROM TVWL004M");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" ORDER BY CD_MESSAGE, CD_KAISYA, CD_TENPO");

            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            this.Fill(dt, command);

            List<MessageDTO> list = new List<MessageDTO>();
            CommonUtil.SetDTOListValueFromDataTable<MessageDTO>(list, dt);

            foreach (MessageDTO message in list)
            {
                message.CdMessage = message.CdMessage.Trim();
            }

            return list;
        }
    }
}
