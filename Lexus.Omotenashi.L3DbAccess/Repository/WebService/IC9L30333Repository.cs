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
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30333;

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30333_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30333Repository : BaseRepository, IIC9L30333Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30333Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// エリア情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        public List<IC9L30333AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
    -- エリア情報一覧取得(IC9L30333)
    SELECT MAIN.CD_HANBAITEN
         , MAIN.CD_TAREA
         , MAIN.KB_TAREA
         , MAIN.MJ_TANAME
         , MAIN.NU_DSPORDRA
         , MAIN.CAPACITY_TABLE
         , MAIN.EMPTY_TABLE
         , MAIN.KB_MANSEKI
         , AREA.FL_SELECT
         , AREA.FL_WORKNOTI
         , AREA.FL_FLOORMOVE
      FROM (
                    SELECT T1.CD_HANBAITEN
                         , T1.CD_KAISYA
                         , T1.CD_TENPO
                         , T1.CD_TAREA
                         , T1.KB_TAREA
                         , T1.MJ_TANAME
                         , T1.NU_DSPORDRA
                         , CASE WHEN T1.KB_DISPCAPA = '0' THEN '' 
                                ELSE TO_CHAR(COUNT(T1.CD_TAREA)) 
                                 END CAPACITY_TABLE
                         , CASE WHEN T1.KB_DISPCAPA = '0' THEN '' 
                                ELSE TO_CHAR(SUM(CASE WHEN T2.CD_KAISYA IS NULL THEN '1' ELSE '0' END)) 
                                 END EMPTY_TABLE
                         , T1.KB_MANSEKI
                      FROM (
                                     SELECT L301M.CD_HANBAITEN
                                          , L301M.CD_KAISYA
                                          , L301M.CD_TENPO
                                          , L301M.CD_TAREA
                                          , L301M.KB_TAREA
                                          , L301M.MJ_TANAMEA       AS MJ_TANAME
                                          , L301M.KB_DISPCAPA
                                          , L301M.KB_MANSEKI
                                          , L301M.NU_DSPORDRA
                                          , L302M.CD_TABLENO 
                                       FROM TVWL301M L301M
                                  LEFT JOIN TVWL302M L302M 
                                         ON L301M.CD_HANBAITEN = L302M.CD_HANBAITEN 
                                        AND L301M.CD_KAISYA = L302M.CD_KAISYA 
                                        AND L301M.CD_TENPO = L302M.CD_TENPO 
                                        AND L301M.CD_TAREA = L302M.CD_TAREA 
                                      WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN 
                                        AND L301M.CD_KAISYA = :CD_KAISYA 
                                        AND L301M.CD_TENPO = :CD_TENPO
                            ) T1
                 LEFT JOIN ( 
                                     SELECT L310T.CD_HANBAITEN
                                          , L310T.CD_KAISYA
                                          , L310T.CD_TENPO
                                          , L310T.CD_TAREA
                                          , L310T.CD_TABLENO 
                                       FROM TVWL310T L310T
                                      WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN 
                                        AND L310T.CD_KAISYA = :CD_KAISYA 
                                        AND L310T.CD_TENPO = :CD_TENPO 
                                        AND L310T.KB_DELETE = :KB_DELETE 
                                        AND L310T.DD_TAITEN IS NULL 
                                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                                        AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                                   GROUP BY L310T.CD_HANBAITEN
                                          , L310T.CD_KAISYA
                                          , L310T.CD_TENPO
                                          , L310T.CD_TAREA
                                          , L310T.CD_TABLENO
                            ) T2
                        ON T1.CD_HANBAITEN = T2.CD_HANBAITEN 
                       AND T1.CD_KAISYA = T2.CD_KAISYA 
                       AND T1.CD_TENPO = T2.CD_TENPO 
                       AND T1.CD_TAREA = T2.CD_TAREA 
                       AND T1.CD_TABLENO = T2.CD_TABLENO 
                  GROUP BY T1.CD_HANBAITEN
                         , T1.CD_KAISYA
                         , T1.CD_TENPO
                         , T1.CD_TAREA
                         , T1.KB_TAREA
                         , T1.MJ_TANAME
                         , T1.KB_DISPCAPA
                         , T1.KB_MANSEKI
                         , T1.NU_DSPORDRA
         ) MAIN
 LEFT JOIN TVWL319T AREA 
        ON AREA.CD_HANBAITEN = MAIN.CD_HANBAITEN
       AND AREA.CD_KAISYA = MAIN.CD_KAISYA 
       AND AREA.CD_TENPO = MAIN.CD_TENPO 
       AND AREA.CD_TAREA = MAIN.CD_TAREA 
       AND AREA.CD_SYAIN = :CD_SYAIN 
  ORDER BY NU_DSPORDRA
";
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, command);
            }

            List<IC9L30333AreaInfoDataDTO> list = new List<IC9L30333AreaInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        #endregion
    }
}
