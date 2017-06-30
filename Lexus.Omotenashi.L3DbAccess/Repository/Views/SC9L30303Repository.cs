using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30303;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30303Repository _SC9L30303 = null;
        public ISC9L30303Repository SC9L30303
        {
            get { return _SC9L30303 ?? (_SC9L30303 = DbProxy<ISC9L30303Repository>.Create(new SC9L30303Repository(this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30303Repository : L3BaseRepository, ISC9L30303Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30303Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 各エリアの必要なパラメータを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public SC9L30303_DTO GetParameter(string kaisyaCd, string tenpoCd, decimal rttID, decimal noChip)
        {
            using (var cmd = this.Connection.CreateCommand())
            {

                cmd.CommandText =
                    @"-- 詳細画面(SC9L30303) 
                       SELECT L225T.CD_VCL  
                            , L225T.CD_CSTMR 
                            , L310T.CD_CSTMR AS CHIP_CSTMR 
                            , L225T.CD_TODOID 
                            , L225T.CD_YOYAKU
                            , L101T.DT_YOYAKU
                         FROM TVWL225T L225T 
                    LEFT JOIN TVWL101T L101T
                           ON L101T.CD_YOYAKU = L225T.CD_YOYAKU
                    LEFT JOIN TVWL310T L310T
                           ON L310T.CD_RTT = L225T.CD_RTT
                          AND L310T.NO_RCHIP = :NO_RCHIP
                       WHERE L225T.CD_KAISYA = :CD_KAISYA  
                         AND L225T.CD_TENPO  = :CD_TENPO
                         AND L225T.CD_RTT    = :CD_RTT  ";

                cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttID));
                cmd.Parameters.Add(new OracleParameter(":NO_RCHIP", noChip));

                var dt = new DataTable();
                this.Fill(dt, cmd);

                SC9L30303_DTO para = new SC9L30303_DTO();
                CommonUtil.SetDTOValueFromDataTable(para, dt);

                return para;
            }
        }
    }
}
