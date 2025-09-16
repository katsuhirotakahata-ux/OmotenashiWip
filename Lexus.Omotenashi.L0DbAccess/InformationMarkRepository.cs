using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    class InformationMarkRepository : BaseRepository, IInformationMarkRepostory
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public InformationMarkRepository(BaseDbAccessContext context)
            :base(context)
        {
        }

        /// <summary>
        /// インフォメーションマーク情報(Key01～Key10)を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<InformationMarkDTO> getInformationMarkData(String cdKaisya, String cdTenpo)
        {
            //SQL作成
            string sql =
                "SELECT CD_KAISYA, CD_TENPO, CD_DISPLAY, KB_DISPLAY "
              + "FROM TVWL040M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA AND CD_TENPO = :CD_TENPO ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);

            //データ検索実行
            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            //戻しデータテーブル
            List<InformationMarkDTO> lstDto = new List<InformationMarkDTO>();

            //検索結果データ取得
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                var dto = new InformationMarkDTO();
                dto.CdKaisya = dt.Rows[row]["CD_KAISYA"].ToString();
                dto.CdTenpo = dt.Rows[row]["CD_TENPO"].ToString();
                dto.CdDisplay = dt.Rows[row]["CD_DISPLAY"].ToString();
                dto.KbDisplay = dt.Rows[row]["KB_DISPLAY"].ToString();
                lstDto.Add(dto);
            }

            //データテーブルを戻す
            return lstDto;
        }
    }
}
