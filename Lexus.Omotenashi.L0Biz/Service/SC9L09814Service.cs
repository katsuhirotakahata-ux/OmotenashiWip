using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models.SC9L09814;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L09814_フロアレイアウト編集画面サービス
    /// </summary>
    public class SC9L09814Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09814Service
    {
        #region 定数
        private const string FUNC_ID = "SC9L09814";
        private const string TABLE_MODE_NONE = "0";         // テーブル状態(無し)
        private const string TABLE_MODE_INDIVIDUAL = "1";   // テーブル状態(分割あり or 分割+席数あり)
        private const string TABLE_MODE_MERGE = "2";        // テーブル状態(分割なし)
        #endregion

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09814Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        
        /// <summary>
        /// お客様タブマスタ取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public IList<TabItem> GetTabMaster(CommonParameter cp)
        {
            var result = new List<TabItem>();

            foreach (TabM_DTO row in DbContext.SC9L09814.GetTabMaster(cp.cdKaisya, cp.cdTenpo))
            {
                var tabId = row.CdVtab;
                var tabLbl = row.MjVtab;
                var tabUrl = row.MjVtabUrl;
                var cdFloor = "";
                var cdLayout = "";

                if(tabUrl.IndexOf("Floor=") > 0){
                    cdFloor = tabUrl.Substring(tabUrl.IndexOf("Floor=") + 6, 2);
                }

                if (tabUrl.IndexOf("Layout=") > 0)
                {
                    cdLayout = tabUrl.Substring(tabUrl.IndexOf("Layout=") + 7, 1);
                }
                else
                {
                    cdLayout = "0";
                }

                var tab = new TabItem(tabId, tabLbl, cdFloor, cdLayout);
                result.Add(tab);
            }

            return result;
        }

        /// <summary>
        /// 表示情報全般取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public SC9L09814Model GetDispLayoutData(CommonParameter cp, string cdFloor, string cdLayout)
        {
            var result = new SC9L09814Model();

            result.Layout.Width = 5;
            result.Layout.Height = 6;
            result.Areas = GetAreaMaster(cp, cdFloor, cdLayout).ToList();
            result.Layout.DispAreas = GetDispAreas(cp, cdFloor, cdLayout, result.Areas);
            result.ShowOutButton = GetFloorTaiten(cp, cdFloor);
            result.NoPeoples = GetTableNumbers(cp);
            result.L302M_DtKosin = DbContext.SC9L09814.GetAreaTableMasterKosin(cp.cdKaisya, cp.cdTenpo, cdFloor);
            result.L312M_DtKosin = DbContext.SC9L09814.GetLayoutMasterKosin(cp.cdKaisya, cp.cdTenpo, cdFloor, cdLayout);

            return result;
        }

        /// <summary>
        /// エリアテーブルとフロアレイアウトデータ登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <param name="regModel"></param>
        /// <returns></returns>
        public bool SetLayoutData(CommonParameter cp, string cdFloor, string cdLayout, List<DispArea> regModel) 
        {
            var result = true;      // 戻り値

            // エリアごとの、表示順、TABLENOを設定するためのDictionary定義
            var tableNoDic = new Dictionary<string, int>();
            var noOrderDic = new Dictionary<string, int>();

            // もしコネクションが閉じている場合はオープンする
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }

            // トランザクションの開始
            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                try
                {
                    // 該当タブに関連するTVWL302M(エリアテーブル)とTVWL312M(フロアレイアウト)のデータ削除
                    DbContext.SC9L09814.DeleteAreaTableMaster(transaction, cp.cdKaisya, cp.cdTenpo, cdFloor, cdLayout);
                    DbContext.SC9L09814.DeleteLayoutMaster(transaction, cp.cdKaisya, cp.cdTenpo, cdFloor, cdLayout);

                    // 画面から取得した0～29のセルのデータを基にTVWL302M(エリアテーブル)とTVWL312M(フロアレイアウト)の登録
                    foreach (var model in regModel)
                    {
                        var areaCd = model.AreaCd;
                        var dispAreaNo = model.DispAreaNo;
                        var tableName = model.TableName;
                        var tableMode = model.TableMode;
                        var tableNumbers = model.TableNumbers;

                        // エリア選択がされていないセルの場合は次のループへ
                        if (areaCd == null || areaCd.Length == 0) continue;

                        // テーブル状態が"分割なし"以外の場合は、TVWL302Mの登録処理に進む
                        if (tableMode != TABLE_MODE_MERGE)
                        {
                            // そのエリアに該当するテーブルNoのデータが無ければ初期値として1で設定
                            if (!tableNoDic.ContainsKey(areaCd))
                            {
                                tableNoDic[areaCd] = 1;
                            }

                            // そのエリアに該当する表示順のデータが無ければ初期値として1で設定
                            if (!noOrderDic.ContainsKey(areaCd))
                            {
                                noOrderDic[areaCd] = 1;
                            }

                            // そのエリアの次に登録するテーブルNoと表示順を取得
                            var tableNo = tableNoDic[areaCd];
                            var noOrder = noOrderDic[areaCd];

                            if (tableMode == TABLE_MODE_INDIVIDUAL)
                            {
                                // テーブル状態が個別設定の場合は登録

                                // DTO作成
                                var l302Dto = new TenpoAreaTableM_DTO();
                                l302Dto.CdKaisya = cp.cdKaisya;
                                l302Dto.CdTenpo = cp.cdTenpo;
                                l302Dto.CdTarea = areaCd;
                                l302Dto.NoTable = tableNo.ToString();
                                l302Dto.TableDispName = tableName;
                                l302Dto.NoPeople = tableNumbers;
                                l302Dto.DispOrder = noOrder;

                                // データ登録
                                DbContext.SC9L09814.InsertAreaTableMaster(transaction, l302Dto);

                                // エリアごとのテーブルNoと表示順の増分
                                tableNoDic[areaCd]++;
                                noOrderDic[areaCd]++;
                            }
                            else
                            {
                                // テーブル状態がなし設定の場合は表示順のみを次の値にする
                                noOrderDic[areaCd]++;
                            }
                        }

                        // 以下はTVWL312Mの登録
                        var l312Dto = new FloorLayoutM_DTO();
                        l312Dto.CdKaisya = cp.cdKaisya;
                        l312Dto.CdTenpo = cp.cdTenpo;
                        l312Dto.CdFloor = cdFloor;
                        l312Dto.CdLayout = cdLayout;
                        l312Dto.CdClass = dispAreaNo;
                        l312Dto.CdTarea = areaCd;

                        // データ登録
                        DbContext.SC9L09814.InsertLayoutMaster(transaction, l312Dto);

                    }

                    // コミット
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    // なんらかエラーになった場合はロールバック
                    transaction.Rollback();

                    // エラーログに出力
                    Log.Error(ex);
                    Log.Error(ex.Message);

                    result = false;
                }
            
            }

            return result;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 表示エリア情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <param name="areas"></param>
        /// <returns></returns>
        private IList<DispArea> GetDispAreas(CommonParameter cp, string cdFloor, string cdLayout, IList<Area> areas)
        {
            var result = new List<DispArea>();

            // フロアレイアウト情報とエリアごとのテーブル情報を取得
            var layout = GetLayout(cp, cdFloor, cdLayout);
            var areaTables = GetAreaTableMaster(cp, cdFloor);

            // 各エリアごとに何番目を取得したかを保持する用の変数
            var areaDic = new Dictionary<string, int>();

            // エリアごとの保持用変数の初期化
            foreach (var aTable in areaTables.GroupBy(a => a.AreaCd))
            {
                areaDic.Add(aTable.Key, 1);
            }

            // レイアウトとエリアごとのテーブルから表示情報を構成
            foreach (var row in layout.ToList())
            {
                var dArea = new DispArea();

                dArea.DispAreaNo = row.NoDispArea;      // 表示番号

                var areaCd = row.CdTArea;
                dArea.AreaCd = areaCd;

                var area = areas.SingleOrDefault(a => a.Id == areaCd);
                var dispCapa = "";

                if (area != null)
                {
                    dispCapa = area.DispCapaMode;
                    dArea.DispCapaMode = dispCapa;
                }

                var areaTable = new AreaTable();

                if (areaDic.ContainsKey(areaCd))
                {
                    var areaDispNo = areaDic[areaCd];       // 現在取得すべきエリア単位の表示順
                    areaTable = areaTables.DefaultIfEmpty(null).SingleOrDefault(aTable => aTable.AreaCd == areaCd && aTable.DispOrderNo == areaDispNo);

                    areaDic[areaCd] = areaDispNo + 1;
                }
                if (areaTable != null && areaTable.AreaCd != null)
                {
                    // そのエリアの表示順に該当するテーブルデータがあればセット
                    dArea.TableName = areaTable.TableName;
                    dArea.TableNumbers = areaTable.PeopleNo;
                    dArea.TableMode = TABLE_MODE_INDIVIDUAL;
                }
                else
                {
                    // そのエリアの表示順に該当するテーブルデータがなければテーブル状態以外はセットしない
                    if (dispCapa == "0")
                    {
                        // 分割なし
                        dArea.TableMode = TABLE_MODE_MERGE;
                    }
                    else 
                    {
                        // 分割あり or 分割+席数あり
                        dArea.TableMode = TABLE_MODE_NONE;
                    }

                }

                result.Add(dArea);

            }

            return result;
        }

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        private IEnumerable<LayoutRaw> GetLayout(CommonParameter cp, string cdFloor, string cdLayout)
        {
            foreach (FloorLayoutM_DTO row in DbContext.SC9L09814.GetLayoutMaster(cp.cdKaisya, cp.cdTenpo, cdFloor, cdLayout))
            {
                yield return new LayoutRaw(row.CdFloor, row.CdClass, row.CdLayout, row.CdTarea);
            }
        }

        /// <summary>
        /// エリアマスタ取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        private IEnumerable<Area> GetAreaMaster(CommonParameter cp, string cdFloor, string cdLayout)
        {
            foreach (TenpoAreaM_DTO row in DbContext.SC9L09814.GetAreaMaster(cp.cdKaisya, cp.cdTenpo, cdFloor, cdLayout))
            {
                var area = new Area();
                area.Id = row.CdTarea;
                area.Name = row.MjTaname;
                area.DispCapaMode = row.KbDispCapacity;
                yield return area;
            }
        }

        /// <summary>
        /// エリアテーブルマスタ取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        private IEnumerable<AreaTable> GetAreaTableMaster(CommonParameter cp, string cdFloor)
        {
            foreach (TenpoAreaTableM_DTO row in DbContext.SC9L09814.GetAreaTableMaster(cp.cdKaisya, cp.cdTenpo, cdFloor))
            {
                var areaTable = new AreaTable();

                areaTable.AreaCd = row.CdTarea;
                areaTable.TableNo = row.NoTable;
                areaTable.TableName = row.TableDispName;
                areaTable.PeopleNo = row.NoPeople;
                areaTable.DispOrderNo = row.DispOrder;

                yield return areaTable;
            }
        }

        /// <summary>
        /// フロアマスタの退店フラグ取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        private bool GetFloorTaiten(CommonParameter cp, string cdFloor)
        {
            var result = DbContext.SC9L09814.GetFloorTaiten(cp.cdKaisya, cp.cdTenpo, cdFloor);

            return result;
        }

        /// <summary>
        /// 設定値マスタから受付アンドン表示のテーブル掛人数の取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        private IList<String> GetTableNumbers(CommonParameter cp)
        {
            SettingMasterModel sm = ServiceContext.SettingMaster.GetSettingMaster(cp.cdKaisya, cp.cdTenpo, L0Constant.TVWL003MConst.L3.CdGmBlock, L0Constant.TVWL003MConst.L3.AndonSheetNumbers.CdSetting);

            var result = new List<String>();

            foreach (var str in sm.SettingValue.Split(','))
            {
                result.Add(str);
            }

            return result;
        }

        #endregion
    }
}
