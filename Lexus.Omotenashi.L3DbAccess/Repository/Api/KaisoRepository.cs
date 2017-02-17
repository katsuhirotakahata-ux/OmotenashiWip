using System;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IKaisoRepository _kaiso = null;
        public IKaisoRepository kaiso
        {
            get { return _kaiso ?? (_kaiso = new KaisoRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 回送リポジトリ
    /// </summary>
    public class KaisoRepository : L3BaseRepository, IKaisoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public KaisoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 回送指示
        /// <summary>
        /// 回送指示登録/取消
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="idVehicle"></param>
        /// <param name="orgParkArea"></param>
        /// <param name="dstParkArea"></param>
        /// <returns></returns>
        public int SetKaisoSiji(string cdKaisya, decimal idVehicle, 
                                string siji, string orgParkingArea, string dstParkingArea, DateTime nowTime)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--回送指示/取消登録 (AC9L30601)
                     UPDATE TVWL306T
                        SET KB_KAISOST  = :KB_KAISOST  ,
                            DT_KSIJI    = :DT_KSIJI    ,
                            CD_ORGPAREA = :CD_ORGPAREA ,
                            CD_DSTPAREA = :CD_DSTPAREA ,
                            CD_KASYAIN  =  NULL        ,
                            DT_KOSIN    =  SYSTIMESTAMP,
                            CD_KSNSYA   = :CD_KSNSYA   ,
                            CD_KSNKINO  = :CD_KSNKINO  
                      WHERE CD_KAISYA   = :CD_KAISYA
                        AND CD_VCL      = :CD_VCL";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", cdKaisya);                 // 会社コード
                cmd.Add(":CD_VCL", idVehicle);                   // 車両ＩＤ
                cmd.Add(":KB_KAISOST", siji);                    // 指示or取消
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // 回送指示
                if (siji == L3Constant.DB.KB_KAISOST.SIJI_DOING)
                {
                    cmd.Add(":DT_KSIJI", nowTime);               // 
                    cmd.Add(":CD_ORGPAREA", orgParkingArea);     // 回送元駐車エリアコード
                    cmd.Add(":CD_DSTPAREA", dstParkingArea);     // 回送先駐車エリアコード
                }
                // 回送取消
                else
                {
                    cmd.Add(":DT_KSIJI", DBNull.Value);
                    cmd.Add(":CD_ORGPAREA", DBNull.Value);
                    cmd.Add(":CD_DSTPAREA", DBNull.Value);    
                }

                // コマンド実行
                return this.ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 回送指示履歴登録
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="strchipKbn">チップ区分</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public int SetKaisoSijiHistory(string cdKaisya, string cdTenpo, decimal idVehicle, decimal? rtt, 
                                       string siji, string orgParkingArea, string dstParkingArea, DateTime nowTime)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--回送指示/取消 履歴登録(AC9L30601)
                     INSERT INTO TVWL308T (
　　　　　　　　　　　　   NO_SEQ,
　　　　　　　　　　　　   CD_KAISYA,
　　　　　　　　　　　　   CD_TENPO,
　　　　　　　　　　　　   CD_VCL,
　　　　　　　　　　　　   CD_RTT,
　　　　　　　　　　　　   KB_KSSIJI,
　　　　　　　　　　　　   CD_KSMOTOPA,
　　　　　　　　　　　　   CD_KSSAKIPA,
　　　　　　　　　　　　   DT_KSSIJI,
　　　　　　　　　　　　   DT_SAKUSEI,
　　　　　　　　　　　　   DT_KOSIN,
　　　　　　　　　　　　   CD_SKSISYA,
　　　　　　　　　　　　   CD_KSNSYA,
　　　　　　　　　　　　   CD_SKSIKINO,
　　　　　　　　　　　　   CD_KSNKINO
　　　　　　　　　　　　)
　　　　　　　　　　　　VALUES(
　　　　　　　　　　　　   TVWL308S.NEXTVAL,
　　　　　　　　　　　　   :CD_KAISYA,
　　　　　　　　　　　　   :CD_TENPO,
　　　　　　　　　　　　   :CD_VCL,
　　　　　　　　　　　　   :CD_RTT,
　　　　　　　　　　　　   :KB_KSSIJI,
　　　　　　　　　　　　   :CD_KSMOTOPA,
　　　　　　　　　　　　   :CD_KSSAKIPA,
　　　　　　　　　　　　   :DT_KSSIJI,
　　　　　　　　　　　　   SYSDATE,
　　　　　　　　　　　　   SYSDATE,
　　　　　　　　　　　　   :CD_SKSISYA,
　　　　　　　　　　　　   :CD_KSNSYA,
　　　　　　　　　　　　   :CD_SKSIKINO,
　　　　　　　　　　　　   :CD_KSNKINO
　　　　　　　　　　　　)";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", cdKaisya);                 // 会社コード
                cmd.Add(":CD_TENPO", GetNullOrValue(cdTenpo));   // 店舗コード
                cmd.Add(":CD_VCL", idVehicle);                   // 車両ＩＤ
                cmd.Add(":CD_RTT", GetNullOrValue(rtt));
                cmd.Add(":KB_KSSIJI", siji);                     // 指示or取消
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // 回送指示
                if (siji == L3Constant.DB.KB_KSSIJI.SIJI_REGIST)
                {
                    cmd.Add(":DT_KSSIJI", nowTime);               // 
                    cmd.Add(":CD_KSMOTOPA", orgParkingArea);      // 回送元駐車エリアコード
                    cmd.Add(":CD_KSSAKIPA", dstParkingArea);      // 回送先駐車エリアコード
                }
                // 回送取消
                else
                {
                    cmd.Add(":DT_KSSIJI", DBNull.Value);
                    cmd.Add(":CD_KSMOTOPA", DBNull.Value);
                    cmd.Add(":CD_KSSAKIPA", DBNull.Value);
                }

                // コマンド実行
                return this.ExecuteNonQuery(cmd);
            }
        }
        #endregion

        #region 回送応対
        /// <summary>
        /// 回送指示取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public AC9L30601_DTO GetKaisoInfo(string kaisyaCd, decimal vclId)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                  @"-- 回送指示取得(AC9L30601)
                SELECT KB_KAISOST
                     , DT_KSIJI
                     , CD_ORGPAREA
                     , CD_DSTPAREA
                     , CD_KASYAIN
                  FROM TVWL306T
                 WHERE CD_KAISYA = :CD_KAISYA
                   AND CD_VCL    = :CD_VCL";

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclId);

                var dt = new DataTable();
                this.Fill(dt, cmd);

                var dto = new AC9L30601_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                return dto;
            }
        }

        /// <summary>
        /// 回送応対登録/取消
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="idVehicle"></param>
        /// <param name="siji"></param>
        /// <param name="answerSyain"></param>
        /// <returns></returns>
        public int SetKaisoAnswer(string cdKaisya, decimal idVehicle, string siji, string answerSyain)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--回送応対 登録/取消 (AC9L30601)
                     UPDATE TVWL306T
                        SET KB_KAISOST  = :KB_KAISOST  ,
                            CD_KASYAIN  = :CD_KASYAIN  ,
                            DT_KOSIN    =  SYSTIMESTAMP,
                            CD_KSNSYA   = :CD_KSNSYA   ,
                            CD_KSNKINO  = :CD_KSNKINO  
                      WHERE CD_KAISYA   = :CD_KAISYA
                        AND CD_VCL      = :CD_VCL";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", cdKaisya);                 // 会社コード
                cmd.Add(":CD_VCL", idVehicle);                   // 車両ＩＤ
                cmd.Add(":KB_KAISOST", siji);                    // 指示or取消
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // 回送応対登録
                if (siji == L3Constant.DB.KB_KAISOST.ANSWER_DOING)
                {
                    cmd.Add(":CD_KASYAIN", answerSyain);             
                }
                // 回送応対取消
                else
                {
                    cmd.Add(":CD_KASYAIN", DBNull.Value);
                }

                // コマンド実行
                return this.ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 回送指示履歴登録
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="strchipKbn">チップ区分</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public int SetKaisoAnswerHistory(KaisoHistoryT_DTO dto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--回送応対 履歴登録(AC9L30601)
                     INSERT INTO TVWL308T (
　　　　　　　　　　　　   NO_SEQ,
　　　　　　　　　　　　   CD_KAISYA,
　　　　　　　　　　　　   CD_TENPO,
　　　　　　　　　　　　   CD_VCL,
　　　　　　　　　　　　   CD_RTT,
　　　　　　　　　　　　   KB_KSSIJI,
　　　　　　　　　　　　   CD_KSMOTOPA,
　　　　　　　　　　　　   CD_KSSAKIPA,
　　　　　　　　　　　　   DT_KSSIJI,
　　　　　　　　　　　　   CD_KSOSYAIN,
　　　　　　　　　　　　   DT_SAKUSEI,
　　　　　　　　　　　　   DT_KOSIN,
　　　　　　　　　　　　   CD_SKSISYA,
　　　　　　　　　　　　   CD_KSNSYA,
　　　　　　　　　　　　   CD_SKSIKINO,
　　　　　　　　　　　　   CD_KSNKINO
　　　　　　　　　　　　)
　　　　　　　　　　　　VALUES(
　　　　　　　　　　　　   TVWL308S.NEXTVAL,
　　　　　　　　　　　　   :CD_KAISYA,
　　　　　　　　　　　　   :CD_TENPO,
　　　　　　　　　　　　   :CD_VCL,
　　　　　　　　　　　　   :CD_RTT,
　　　　　　　　　　　　   :KB_KSSIJI,
　　　　　　　　　　　　   :CD_KSMOTOPA,
　　　　　　　　　　　　   :CD_KSSAKIPA,
　　　　　　　　　　　　   :DT_KSSIJI,
　　　　　　　　　　　　　 :CD_KASYAIN,
　　　　　　　　　　　　   SYSDATE,
　　　　　　　　　　　　   SYSDATE,
　　　　　　　　　　　　   :CD_SKSISYA,
　　　　　　　　　　　　   :CD_KSNSYA,
　　　　　　　　　　　　   :CD_SKSIKINO,
　　　　　　　　　　　　   :CD_KSNKINO
　　　　　　　　　　　　)";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", dto.CdKaisya);                 // 会社コード
                cmd.Add(":CD_TENPO", dto.CdTenpo);                   // 店舗コード
                cmd.Add(":CD_VCL", dto.CdVehicle);                   // 車両ＩＤ
                cmd.Add(":CD_RTT", GetNullOrValue(dto.CdRtt));       // 来店通知ＩＤ
                
                cmd.Add(":KB_KSSIJI", dto.KbKaisoSiji);              // 回送指示
                cmd.Add(":DT_KSSIJI", dto.DtKaisoSiji);              // 回送指示日時
                cmd.Add(":CD_KSMOTOPA", dto.CdKaisoOrgParking);      // 回送元駐車エリアコード
                cmd.Add(":CD_KSSAKIPA", dto.CdKaisoDstParking);      // 回送先駐車エリアコード

                cmd.Add(":CD_SKSISYA", dto.CdSksisya);
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
                cmd.Add(":CD_SKSIKINO", dto.CdSksikino);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

                // 回送応対登録
                if (dto.KbKaisoSiji == L3Constant.DB.KB_KSSIJI.ANSWER_REGIST)
                {
                    cmd.Add(":CD_KASYAIN", dto.CdKaisoSyain);
                }
                // 回送応対取消
                else
                {
                    cmd.Add(":CD_KASYAIN", DBNull.Value);
                }

                // コマンド実行
                return this.ExecuteNonQuery(cmd);
            }
        }

        #endregion
    }
}
