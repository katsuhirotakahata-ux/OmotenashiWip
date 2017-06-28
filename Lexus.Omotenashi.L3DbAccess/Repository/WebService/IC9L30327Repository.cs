using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30327Repository _IC9L30327 = null;
        public IC9L30327Repository IC9L30327
        {
            get { return _IC9L30327 ?? (_IC9L30327 = new IC9L30327Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30327_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30327Repository : BaseRepository, IIC9L30327Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30327Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 指定エリア内の顧客情報一覧の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaCd">エリアコード</param>
        /// <returns></returns>
        public List<IC9L30327_DTO> GetCustomerInfo(string kaisyaCd, string tenpoCd, string areaCd)
        {
            DataTable dt = new DataTable();
            string[] arrAreaCd = areaCd.Split(',');

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                //DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = @"--指定エリア内の顧客情報一覧の取得(IC9L30327)";

                cmd.CommandText += @"

                    SELECT
                      ROWNUM ROW_ID,
                      L310T.CD_RTT,
                      L310T.NO_RCHIP,
                      L310T.KB_RCHIP,
                      L310T.CD_CSTMR,
                      L240V.KN_OKYAKUME MEI,
                      L240V.KN_OKYAKUSE SEI,
                      L240V.KJ_OKYAKUM  SEIMEI,
                      NVL(L241V.MJ_SSKAOIMG, '') MJ_SKAOIMG,
                      CASE WHEN L240V.FG_RYUUI = '1' OR TRIM(NVL(L240V.KJ_KYAYOBI1,'') || NVL(L240V.KJ_KYAYOBI2, '')) is not null THEN '1'
                      ELSE '0' END FG_RYUUI,
                      CASE WHEN L240V.CD_TODOID = 1 THEN '1'
                      ELSE '0' END FG_MOUSI,
                      --L240V.FG_RYUUI
                      DECODE(L310T.DD_TAITEN , NULL,L310T.CD_TAREA,:CD_TAITEN) CD_TAREA,
                      DECODE(L310T.DD_TAITEN , NULL,L301M.MJ_TANAMEA,:MJ_TAITEN) MJ_TANAMEA,
                      DECODE(L310T.DD_TAITEN , NULL,L310T.CD_TABLENO,'') CD_TABLENO,
                      DECODE(L310T.DD_TAITEN , NULL,L302M.MJ_TABLENO,'') MJ_TABLENO
                    FROM
                      TVWL310T L310T
                    INNER JOIN TVWL240V L240V
                            ON L310T.CD_RTT = L240V.CD_RTT
                    LEFT  JOIN TVWL241V L241V
                            ON L240V.CD_RTT   = L241V.CD_RTT
                           AND L310T.CD_CSTMR = L241V.CD_CSTMR
                    LEFT  JOIN TVWL301M L301M
                            ON L310T.CD_KAISYA   = L301M.CD_KAISYA
                           AND L310T.CD_TENPO    = L301M.CD_TENPO
                           AND L310T.CD_TAREA    = L301M.CD_TAREA
                    LEFT  JOIN TVWL302M L302M
                            ON L310T.CD_KAISYA   = L302M.CD_KAISYA
                           AND L310T.CD_TENPO    = L302M.CD_TENPO
                           AND L310T.CD_TAREA    = L302M.CD_TAREA
                           AND L310T.CD_TABLENO  = L302M.CD_TABLENO
                    WHERE
                          L310T.CD_KAISYA   = :CD_KAISYA
                      AND L310T.CD_TENPO    = :CD_TENPO
                      AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                      AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')";

                // 全エリア指定か退店エリアを含む検索
                if ((arrAreaCd.Length == 1 && arrAreaCd[0].Trim().Length == 0) || (arrAreaCd.Length > 1 && areaCd.Contains(L3Constant.API_CONST.CD_VTENPOAREA.TAITEN)))
                {
                    cmd.CommandText += @"
                      AND (L310T.DD_TAITEN  IS NULL
                      OR TO_CHAR(L310T.DD_TAITEN,'YYYYMMDD')  = TO_CHAR(SYSDATE,   'YYYYMMDD'))";
                }
                // 退店エリアのみの検索
                else if (arrAreaCd.Length == 1 && areaCd.Contains(L3Constant.API_CONST.CD_VTENPOAREA.TAITEN))
                {
                    cmd.CommandText += @"
                      AND TO_CHAR(L310T.DD_TAITEN,'YYYYMMDD')  = TO_CHAR(SYSDATE,   'YYYYMMDD')";
                }
                // 退店エリアを含まない検索
                else
                {
                    cmd.CommandText += @"
                      AND L310T.DD_TAITEN  IS NULL";
                }

                cmd.CommandText += @"
                      AND L310T.KB_DELETE   = :KB_DELETE
                    ORDER BY
                      DECODE(L310T.DD_TAITEN , NULL,L301M.NU_DSPORDRA,NULL) NULLS LAST, L310T.CD_TABLENO NULLS LAST, L240V.KJ_SIYOM, L310T.CD_RTT, L310T.NO_RCHIP";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_TAITEN", L3Constant.API_CONST.CD_VTENPOAREA.TAITEN);
                cmd.Add(":MJ_TAITEN", L3Constant.API_CONST.MJ_VTENPOAREA.TAITEN);

                // コマンド実行
                this.Fill(dt, cmd);

                List<IC9L30327_DTO> list = new List<IC9L30327_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<IC9L30327_DTO>(list, dt);

                return list;
            }
        }

        #endregion
    }
}
