using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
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

            // Netz東埼玉で発生した障害事象の確認ログ
            var tvwl310t = this.DbContext.TVWL310T.Select(kaisyaCd, tenpoCd, RttCd, ChipNo);

            // 退店済み顧客のエリア移動時のエラーログ出力を事象が発生しなくなったため停止
            //if (tvwl310t.DdTaiten != null)
            //{
            //    Log.Error(string.Format("退店済顧客のエリア移動. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5}"
            //                            , kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));
            //}

            int cnt = this.DbContext.VisitorTable.UpdateVisitorTable(kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo);

            if (cnt <= 0){
                throw new ApplicationException("DB Update Err (AC9L30325 " + dbaccess +
                                 string.Format(" kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, FromTAreaCd:{4}, FromTableNo:{5}, ToTAreaCd:{6}, ToTableNo:{7})",
                                               kaisyaCd, tenpoCd, RttCd, ChipNo, tvwl310t.CdTArea, tvwl310t.CdTableNo, TAreaCd, TableNo));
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

        #region 店内空き情報取得（設定対象テーブル単位）
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する（設定対象テーブル単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>店内空きテーブルクラス</returns>
        public TenpoAreaModel.AreaEmpty GetAreaEmpty(string kaisyaCd, string tenpoCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetTableCapacity TenpoAreaService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 入力チェック
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (AC9L30311  kaisyaCd)");
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (AC9L30311  tenpoCd)");
            }

            //受付アンドンの設定値を取得
            SettingMasterModel setting = this.ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.SEAT_NUMBERS);

            //取得設定値チェック
            if (setting == null)
            {
                throw new InvalidOperationException("InvalidOperation Err (AC9L30311  SettingMaster)");
            }
            if (string.IsNullOrEmpty(setting.SettingValue) || string.IsNullOrWhiteSpace(setting.SettingValue))
            {
                throw new InvalidOperationException("InvalidOperation Err (AC9L30311  SettingMaster setting.SettingValue)");
            }

            //設定値の格納
            var sortDataList = new List<TenpoAreaModel.SortData>();
            String settingValue = setting.SettingValue;
            var settingSeats = new List<int>();
            string[] settingSeatAry = settingValue.Split(',');
            foreach (string str in settingSeatAry)
            {
                var sortData = new TenpoAreaModel.SortData();
                sortData.Seats = Int32.Parse(str);

                //戻り値用
                sortDataList.Add(sortData);
                //GetAreaEmpty引数用
                settingSeats.Add(sortData.Seats);
            }

            // 店内エリアの空き情報を取得
            List<TenpoEmptyAreaDTO> list = new List<TenpoEmptyAreaDTO>();
            list = this.DbContext.VisitorTable.GetAreaEmpty(kaisyaCd, tenpoCd, settingSeats);

            // 取得情報の格納
            List<TenpoAreaModel.AreaEmptyData> areaEmptyDataList = new List<TenpoAreaModel.AreaEmptyData>();
            
            //対象のエリアコードを取得
            var areaList = list.GroupBy(emptyArea => emptyArea.CdTarea).ToList();
            for (int i = 0; i < areaList.Count; i++ )
            {
                //対象のエリアコードのレコードを取得
                var areaTableList = list.Where(emptyArea => emptyArea.CdTarea == areaList[i].Key).ToList();

                var tableData = new TenpoAreaModel.TableEmptyData();
                var tableDataList = new List<TenpoAreaModel.TableEmptyData>();
                
                //最大収容組数で分岐
                switch (areaTableList[0].KbDispcapa)
                {
                    case L3Constant.DB.KB_DISPCAPA.EMPTY_TABLE:
                        //最大収容組数が"1"(:テーブル数)のとき
                        tableData = new TenpoAreaModel.TableEmptyData
                        {
                            EmptyTable = areaTableList[0].EmptyTable
                        };
                        tableDataList.Add(tableData);
                        break;

                    case L3Constant.DB.KB_DISPCAPA.EMPTY_TABLE_PEOPLE:
                        //最大収容組数が"2"(:テーブル数 人数)のとき

                        //設定された人掛数のテーブルを探索
                        foreach (int seats in settingSeats)
                        {
                            int? isEmpties = null;
                            foreach (TenpoEmptyAreaDTO recode in areaTableList)
                            {
                                //設定された人掛数のテーブルを見つけた場合、空きテーブル数を格納
                                if (seats == recode.NoPeople) isEmpties = recode.EmptyTable;
                            }

                            tableData = new TenpoAreaModel.TableEmptyData
                            {
                                EmptyTable = isEmpties
                            };
                            tableDataList.Add(tableData);
                        }
                        break;

                    case L3Constant.DB.KB_DISPCAPA.NONE:
                        //最大収容組数が"0"(:無)のとき
                        //１行のみNullを格納
                        tableData = new TenpoAreaModel.TableEmptyData
                        {
                            EmptyTable = null
                        };
                        tableDataList.Add(tableData);
                        break;

                    default:
                        break;
                }

                //処理したデータをリストに格納
                var areaData = new TenpoAreaModel.AreaEmptyData
                {
                    Cd = areaTableList[0].CdTarea,
                    Name = areaTableList[0].MjTanameA,
                    TableEmptyData = tableDataList.ToArray()
                };
                areaEmptyDataList.Add(areaData);
            }

            var areaEmpty = new TenpoAreaModel.AreaEmpty();
            areaEmpty.AreaEmptyData = areaEmptyDataList.ToArray();
            areaEmpty.Result = (int)ErrCode.OK;
            areaEmpty.SortData = sortDataList.ToArray();

            Log.Trace(string.Format("GetAreaEmpty End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return areaEmpty;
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