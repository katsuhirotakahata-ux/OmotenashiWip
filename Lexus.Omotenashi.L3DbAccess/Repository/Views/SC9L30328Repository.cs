using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30328Repository _SC9L30328 = null;
        public ISC9L30328Repository SC9L30328
        {
            get { return _SC9L30328 ?? (_SC9L30328 = new SC9L30328Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30328Repository : L3BaseRepository, ISC9L30328Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30328Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 最大収容組数表示区分の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>最大収容組数表示区分の値</returns>
        public SC9L30328_DISPCAPA_DTO GetKbDispcapa(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"
                -- 店内利用状況詳細(SC9L30328)
                SELECT
                  KB_DISPCAPA
                FROM
                  TVWL301M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_TAREA  = :CD_TAREA";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_TAREA", tAreaCd);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            var dto = new SC9L30328_DISPCAPA_DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        //満席フラグを立てて更新

        #endregion

    }
}
