using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// IC9L20135_カメラ設置場所一覧取得IFのデータアクセスクラス
    /// </summary>
    class IC9L20135Repository : BaseRepository, IIC9L20135Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20135Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// ゲートカメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ情報</returns>
        public DataTable GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
SELECT TRIM(MAIN.CD_GETO)         AS CD_GCAMERA 
     , MAIN.MJ_GCAMERANM
     , MAIN.NO_DISPODR
     , MAIN.CD_PAREA
     , CAMERA.FL_SELECT
  FROM (
           SELECT CAMERAM.CD_HANBAITEN
                , CAMERAM.CD_KAISYA
                , CAMERAM.CD_TENPO
                , CAMERAM.CD_GETO
                , CAMERAM.MJ_GCAMERANM 
                , MIN(CAMERAM.NO_DISPODR) AS NO_DISPODR 
                , CAMERAM.CD_PAREA 
             FROM TVWL201M CAMERAM
            WHERE CAMERAM.CD_HANBAITEN = :CD_HANBAITEN  
              AND CAMERAM.CD_KAISYA = :CD_KAISYA  
              AND CAMERAM.CD_TENPO  = :CD_TENPO 
         GROUP BY CAMERAM.CD_HANBAITEN
                , CAMERAM.CD_KAISYA
                , CAMERAM.CD_TENPO
                , CAMERAM.CD_GETO 
                , CAMERAM.MJ_GCAMERANM 
                , CAMERAM.CD_PAREA 
     ) MAIN
   LEFT JOIN TVWL230T CAMERA
          ON CAMERA.CD_HANBAITEN  = MAIN.CD_HANBAITEN
         AND CAMERA.CD_KAISYA  = MAIN.CD_KAISYA
         AND CAMERA.CD_TENPO   = MAIN.CD_TENPO
         AND CAMERA.CD_GCAMERA = MAIN.CD_GETO
         AND CAMERA.CD_SYAIN   = :CD_SYAIN
    ORDER BY NO_DISPODR
";

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            return dt;
        }

        #endregion
    }
}
