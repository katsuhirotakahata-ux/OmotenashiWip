using System;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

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

        /// <summary>
        /// 回送指示登録/取消
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="idVehicle"></param>
        /// <param name="orgParkArea"></param>
        /// <param name="dstParkArea"></param>
        /// <returns></returns>
        public int SetKaisoSiji(string cdKaisya, decimal idVehicle, string siji, string orgParkingArea, string dstParkingArea)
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
                    cmd.Add(":DT_KSIJI", new DateTime());        // 
                    cmd.Add(":CD_ORGPAREA", orgParkingArea);        // 回送元駐車エリアコード
                    cmd.Add(":CD_DSTPAREA", dstParkingArea);        // 回送先駐車エリアコード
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
        public int SetKaisoSijiHistory(string cdKaisya, string cdTenpo, decimal idVehicle, decimal? rtt, string siji, string orgParkingArea, string dstParkingArea)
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
                cmd.Add(":CD_TENPO", cdTenpo);                   // 店舗コード
                cmd.Add(":CD_VCL", idVehicle);                   // 車両ＩＤ
                if (rtt == null)　　　　　　　　　　　　　　　　// 来店通知ＩＤ
                {
                    cmd.Add(":CD_RTT", DBNull.Value);           
                }
                else 
                {
                    cmd.Add(":CD_RTT", rtt);
                }
                cmd.Add(":KB_KSSIJI", siji);                    　// 指示or取消
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // 回送指示
                if (siji == L3Constant.DB.KB_KSSIJI.SIJI_REGIST)
                {
                    cmd.Add(":DT_KSSIJI", new DateTime());        // 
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
    }
}
