using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class TenpoAreaService : BaseService<L0ServiceContext, L0DbAccessContext>, ITenpoAreaService
    {

        #region コンストラクタ
        public TenpoAreaService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum ErrCode
        {
            OK = 0                            /* Errなし                    */
            //ERR_ARG = 1000,                    /* 引数エラー                 */
            //SETTING = 1001,                    /* 設定エラー                 */
            //ERR_UPDATE_TENPO_INFO = 9010,      /* 来店者_店内情報更新エラー  */
            //ERR_INSERT_DUPLICATE = 9001,       /*      〃        重複エラー  */
            //ERR_EXCEPTION = 9300               /* 例外エラー                 */
        }
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 店内エリアの情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TAreaCd"></param>
        /// <param name="TableNo"></param>
        /// <returns></returns>
        public void SetTenpoAreaInfo(string kaisyaCd, string tenpoCd, decimal RttCd, decimal ChipNo, string TAreaCd, string TableNo)
        {
            string dbaccess = "";

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetTenpoAreaInfo Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5}"
                                    , kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));

            // 必須項目エラー
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (AC9L30325 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (AC9L30325 tenpoCd)");
            }

            dbaccess = "UpdateVisitorTable";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int cnt = this.DbContext.VisitorTable.UpdateVisitorTable(kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);
            if (cnt <= 0){
                throw new ApplicationException("DB Update Err (AC9L30325 " + dbaccess + 
                                 string.Format(" kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5} )",
                                               kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));
            }

            Log.Trace(string.Format("SetTenpoAreaInfo End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        }

        #region 店内空き情報取得（エリア単位）
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する（エリア単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>店内空きテーブルクラス</returns>
        public TenpoAreaModel.AreaCapacity GetAreaCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetAreaCapacity TenpoAreaService Begin. kaisyaCd:{0}, tenpoCd:{1}, tAreaCd:{2}"
                        , kaisyaCd, tenpoCd, tAreaCd));

            // 入力チェック
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (AC9L30311  kaisyaCd)");
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (AC9L30311  tenpoCd)");
            }

            // 店内エリアの空き情報を取得
            List<TenpoAreaDTO> dtoList = new List<TenpoAreaDTO>();
            SqlTraceLog(LogDiv.SQL_START, "GetAreaCapacity");
            dtoList = this.DbContext.VisitorTable.GetAreaCapacity(kaisyaCd, tenpoCd, tAreaCd);
            SqlTraceLog(LogDiv.SQL_END, "GetAreaCapacity");

            // 取得情報の格納
            var freeAreaDataList = new List<TenpoAreaModel.FreeAreaData>();
            foreach (TenpoAreaDTO dto in dtoList)
            {
                var freeAreaData = new TenpoAreaModel.FreeAreaData
                {
                    Cd = dto.CdTarea,
                    Name = dto.MjTaname,
                    FullFlg = dto.KbManseki,
                    UsingTable = dto.UsingTable,
                    EmptyTable = dto.EmptyTable
                };
                freeAreaDataList.Add(freeAreaData);
            }
            var areaCapacity = new TenpoAreaModel.AreaCapacity();
            areaCapacity.FreeAreaData = freeAreaDataList.ToArray();
            areaCapacity.Result = (int)ErrCode.OK;

            Log.Trace(string.Format("GetAreaCapacity End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return areaCapacity;
        }
        #endregion

        #region 店内空き情報取得（テーブル単位）
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する（テーブル単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>店内空きテーブルクラス</returns>
        public TenpoAreaModel.TableCapacity GetTableCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetTableCapacity TenpoAreaService Begin. kaisyaCd:{0}, tenpoCd:{1}, tAreaCd:{2}"
                        , kaisyaCd, tenpoCd, tAreaCd));


            // 入力チェック
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (AC9L30311  kaisyaCd)");
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (AC9L30311  tenpoCd)");
            }
            

            // 店内エリアの空き情報を取得
            List<TenpoAreaDTO> list = new List<TenpoAreaDTO>();
            SqlTraceLog(LogDiv.SQL_START, "GetAreaCapacity");
            list = this.DbContext.VisitorTable.GetTableCapacity(kaisyaCd, tenpoCd, tAreaCd);
            SqlTraceLog(LogDiv.SQL_END, "GetAreaCapacity");

            // 取得情報の格納
            List<TenpoAreaModel.AreaData> areaDataList = new List<TenpoAreaModel.AreaData>();
            foreach (TenpoAreaDTO dto in list)
            {
                // 要素数を取得
                int count = areaDataList.Count;
                // 要素数が０の場合
                if (count == 0)
                {
                    // 店内エリア情報クラスを新規に追加
                    var tableData = new TenpoAreaModel.TableData
                    {
                        Steat = dto.NoPeople,
                        UsingTable = dto.UsingTable,
                        EmptyTable = dto.EmptyTable
                    };
                    var tableDataList = new List<TenpoAreaModel.TableData>();
                    tableDataList.Add(tableData);
                    var areaData = new TenpoAreaModel.AreaData
                    {
                        Cd = dto.CdTarea,
                        Name = dto.MjTaname,
                        FullFlg = dto.KbManseki,
                        TableData = tableDataList.ToArray()
                    };
                    areaDataList.Add(areaData);
                }
                else
                {
                    var beforeData = areaDataList[count - 1];
                    // 格納済みリストの末尾とデータが同じか判定
                    if (beforeData.Cd == dto.CdTarea)
                    {
                        // テーブル情報クラスのみ格納
                        var tableData = new TenpoAreaModel.TableData
                        {
                            Steat = dto.NoPeople,
                            UsingTable = dto.UsingTable,
                            EmptyTable = dto.EmptyTable
                        };
                        var tableDataToList = new List<TenpoAreaModel.TableData>();
                        // 格納済みのテーブル情報クラスをリストに格納
                        tableDataToList.AddRange(beforeData.TableData);
                        // 追加テーブル情報をリストに格納
                        tableDataToList.Add(tableData);
                        // 店内エリア情報クラスへテーブル情報クラスを格納
                        areaDataList[count - 1].TableData = tableDataToList.ToArray();
                    }
                    else
                    {
                        // 店内エリア情報クラスを新規に追加
                        var tableData = new TenpoAreaModel.TableData
                        {
                            Steat = dto.NoPeople,
                            UsingTable = dto.UsingTable,
                            EmptyTable = dto.EmptyTable
                        };
                        var tableDataToList = new List<TenpoAreaModel.TableData>();
                        tableDataToList.Add(tableData);
                        var areaData = new TenpoAreaModel.AreaData
                        {
                            Cd = dto.CdTarea,
                            Name = dto.MjTaname,
                            FullFlg = dto.KbManseki,
                            TableData = tableDataToList.ToArray()
                        };
                        areaDataList.Add(areaData);
                    }
                }
            }
            var tableCapacity = new TenpoAreaModel.TableCapacity();
            tableCapacity.AreaData = areaDataList.ToArray();
            tableCapacity.Result = (int)ErrCode.OK;

            Log.Trace(string.Format("GetTableCapacity End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return tableCapacity;
        }
        #endregion


        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string SqlName)
        {
            // 共通メッセージ
            string msg = (this.ProgramId == null ? "機能ID:<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + SqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + SqlName + "]");
                    break;
            }
        }
        #endregion
        #endregion
    }
}