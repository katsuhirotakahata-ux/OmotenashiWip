using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.VehicleWashMaster;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Microsoft.VisualBasic;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashMasterService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashMasterService
    {

        #region 変数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWashMasterService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// 一致判定
        /// </summary>
        private bool IsChanged(List<WashWorkerNumInfo> checkDataList, List<WashWorkerNumInfo> masterDataList)
        {
            bool isChecked = false;

            foreach (var checkData in checkDataList)
            {
                isChecked = false;

                foreach (var masterData in masterDataList)
                {
                    if (checkData.noWPeople == masterData.noWPeople)
                    {
                        if (!this.Equal(checkData, masterData))
                        {
                            // 変更が有った場合は、変更有りで取得する
                            return true;
                        }

                        isChecked = true;
                        break;
                    }
                }

                // チェックデータがマスタに存在しない場合
                if (isChecked == false) 
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 一致判定
        /// </summary>
        private bool IsChanged(List<WashTimeMasterInfo> checkDataList, List<WashTimeMasterInfo> masterDataList)
        {
            bool isChecked = false;

            foreach (var checkData in checkDataList)
            {
                isChecked = false;

                foreach (var masterData in masterDataList)
                {
                    if (checkData.noSetting == masterData.noSetting)
                    {
                        if (!this.Equal(checkData, masterData))
                        {
                            // 変更が有った場合は、変更有りで取得する
                            return true;
                        }

                        isChecked = true;
                        break;
                    }
                }

                // チェックデータがマスタに存在しない場合
                if (isChecked == false)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 一致判定
        /// </summary>
        private bool Equal(WashWorkerNumInfo checkData, WashWorkerNumInfo masterData)
        {
            if (checkData.noWPeople != masterData.noWPeople)
                return false;

            if (checkData.noHourSpec != masterData.noHourSpec)
                return false;

            if (checkData.flWDefault != masterData.flWDefault)
                return false;

            if (checkData.dtkoshin != masterData.dtkoshin)
                return false;

            return true;
        }

        /// <summary>
        /// 一致判定
        /// </summary>
        private bool Equal(WashTimeMasterInfo checkData, WashTimeMasterInfo masterData)
        {
            if (checkData.noSetting != masterData.noSetting)
                return false;

            if (checkData.flWDefault != masterData.flWDefault)
                return false;

            if (checkData.tmWSpecSt != masterData.tmWSpecSt)
                return false;

            if (checkData.tmWSpecEd != masterData.tmWSpecEd)
                return false;

            if (checkData.dtkoshin != masterData.dtkoshin)
                return false;

            return true;
        }

        /// <summary>
        /// 必須入力チェック
        /// </summary>
        private void CheckSetData(List<WashTimeMasterInfo> washWorkInfoList)
        {
            // 必須項目チェック
            foreach (var data in washWorkInfoList)
            {
                CheckSetData(data);
            }
        }

        /// <summary>
        /// 必須入力チェック
        /// </summary>
        private void CheckSetData(WashTimeMasterInfo washWorkInfo)
        {
            Log.Info(string.Format("Begin. tmWSpecSt:{0}, tmWSpecEd:{1}, flWDefault:{2}, {3}レコード目", washWorkInfo[i].tmWSpecSt, washWorkInfo[i].tmWSpecEd, washWorkInfo[i].flWDefault, i + 1));

            if (String.IsNullOrEmpty(washWorkInfo.tmWSpecSt))
                throw new ArgumentException("Argument Err (dtWSpecSt)");

            if (String.IsNullOrEmpty(washWorkInfo.tmWSpecEd))
                throw new ArgumentException("Argument Err (dtWSpecEd)");

            if (String.IsNullOrEmpty(washWorkInfo.flWDefault))
                throw new ArgumentException("Argument Err (flWDefault)");
        }

        /// <summary>
        /// 必須入力チェック
        /// </summary>
        private void CheckSetData(List<WashWorkerNumInfo> washWorkerNumList)
        {
            foreach (var data in washWorkerNumList)
            {
                CheckSetData(data);
            }
        }

        /// <summary>
        /// 必須入力チェック
        /// </summary>
        private void CheckSetData(WashWorkerNumInfo washWorkerNum)
        {
            Log.Info(string.Format("Begin. dtWSpecSt:{0}, dtWSpecEd:{1}, flWDefault:{2}", washWorkerNum.noWPeople, washWorkerNum.noHourSpec, washWorkerNum.flWDefault));

            if (String.IsNullOrEmpty(washWorkerNum.flWDefault))
                throw new ArgumentException("Argument Err (flWDefault)");
        }

        /// <summary>
        /// 必須入力チェック
        /// </summary>
        private void CheckSetData(CommonParameter commonParam)
        {
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");
        }
        #endregion 非公開関数

        #region 洗車マスタチェック
        /// <summary>
        /// 洗車作業時間情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public bool IsChangedWashTimeMaster(CommonParameter commonParam, List<WashTimeMasterInfo> washWorkInfo)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 引数とマスタを比較する
            List<WashTimeMasterInfo> master = this.GetWashTimeMasterList(commonParam);

            if (washWorkInfo.Count() != master.Count())
            {
                return true;
            }

            if (IsChanged(washWorkInfo, master) == true)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 洗車作業人数情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public bool IsChangedWashWorkerNumMaster(CommonParameter commonParam, List<WashWorkerNumInfo> washWorkInfo)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 引数とマスタを比較する
            List<WashWorkerNumInfo> masterWashWorkerNum = this.GetWashWorkerNumList(commonParam);

            if (washWorkInfo.Count() != masterWashWorkerNum.Count())
            {
                return true;
            }

            if (IsChanged(washWorkInfo, masterWashWorkerNum) == true)
            {
                return true;
            }

            return false;
        }
        #endregion

        #region 洗車マスタ取得
        /// <summary>
        /// 洗車作業人数マスタ情報取得
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public List<WashWorkerNumInfo> GetWashWorkerNumList(CommonParameter commonParam)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 洗車作業人数マスタを取得する
            List<TVWL320MDTO> resultDTO = this.DbContext.TVWL320M.SelectAll(commonParam.cdKaisya, commonParam.cdTenpo);
            List<WashWorkerNumInfo> returnModel = new List<WashWorkerNumInfo>();

            if (0 < resultDTO.Count)
            {
                // 作業人数
                resultDTO.OrderBy(data => data.noWashPeople);

                // リクエストの件数だけ結果をセットする
                foreach (var info in resultDTO)
                {
                    returnModel.Add(new WashWorkerNumInfo()
                    {
                        noHourSpec = info.noHourSpec,
                        noWPeople  = info.noWashPeople,
                        flWDefault = info.flWashDefault,
                        dtkoshin = info.DtKosin
                    });
                }
            }

            return returnModel;
        }

        /// <summary>
        /// 洗車作業時間マスタを検索し、対象時間の作業人数を取得する
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="targetTime">対象時間</param>
        /// <returns></returns>
        public int GetVehicleWashWorkerCount(CommonParameter commonParam, DateTime targetTime)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, targetTime:{2}", commonParam.cdKaisya, commonParam.cdTenpo, targetTime));

            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 作業人数取得
            List<TVWL321M_DTO> list = DbContext.VehicleWashMaster.GetVehicleWashWorkerCount(commonParam.cdKaisya, commonParam.cdTenpo, targetTime.ToString("HHmm"));

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            // 洗車作業時間マスタ.基本設定フラグが0：追加設定のレコードが取得できた場合
            if (list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.ADD_SETTING).Count() > 0)
            {
                return list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.ADD_SETTING).Single().NoWPeople;
            }
            // 洗車作業時間マスタ.基本設定フラグが1：基本設定のレコードのみの場合
            else if (list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.DEFAULT_SETTING).Count() > 0)
            {
                return list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.DEFAULT_SETTING).Single().NoWPeople;
            }
            //レコードが取得できなかった場合
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 洗車作業時間マスタを検索し、時間毎の作業人数を取得する。
        /// </summary>
        /// <param name="commonParam"></param>
        /// <returns></returns>
        public List<WashTimeMasterInfo> GetWashTimeMasterList(CommonParameter commonParam)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}", commonParam.cdKaisya, commonParam.cdTenpo));

            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 洗車枠情報取得
            List<TVWL321M_DTO> list = DbContext.VehicleWashMaster.GetWashTimeMasterList(commonParam.cdKaisya, commonParam.cdTenpo);


            // 取得した洗車枠情報を戻り値に格納する
            var retList = list.AsParallel().AsOrdered().Select(row => new WashTimeMasterInfo()
            {
                noSetting = row.NoSetting,      // 洗車枠設定行番号
                flWDefault = row.FlWDefault,    // 基本設定フラグ
                tmWSpecSt = row.DtWSpecSt,      // 洗車枠開始時間
                tmWSpecEd = row.DtWSpecEd,      // 洗車枠終了時間
                noWPeople = row.NoWPeople,       // 1時間あたりの作業人数
                dtkoshin = row.DtKosin          // 更新時間
            }).ToList();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return retList;
        }

        #endregion

        #region 洗車マスタ登録
        /// <summary>
        /// 洗車枠/作業人数登録
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public int SetWashWasterInfo(CommonParameter commonParam, 
                                     List<WashTimeMasterInfo> washWorkInfo,
                                     List<WashWorkerNumInfo> washWorkerNum)
        {
            // 入力必須
            CheckSetData(commonParam);
            CheckSetData(washWorkInfo);
            CheckSetData(washWorkerNum);

            // 洗車作業人数マスタを削除する
            this.DbContext.TVWL320M.DeleteAll(commonParam.cdKaisya, commonParam.cdTenpo);

            // 洗車作業人数マスタを新規作成する
            foreach (var data in washWorkerNum) 
            {
                TVWL320MDTO insertModel = new TVWL320MDTO()
                {
                    cdKaisya = commonParam.cdKaisya,
                    cdTenpo = commonParam.cdTenpo,
                    noHourSpec = data.noHourSpec,
                    noWashPeople = data.noWPeople,
                    flWashDefault = data.flWDefault,
                    DtKosin = DateTime.Now,
                };

                // 洗車作業人数マスタにデータを作成する
                this.DbContext.TVWL320M.Insert(insertModel);
            }

            // 洗車作業時間マスタの更新、洗車時間枠マスタの更新を行う
            this.SetWashTimeMaster(commonParam, washWorkInfo);

            return 0;
        }

        /// <summary>
        /// 洗車作業時間マスタと洗車時間枠マスタの内容を洗い替える。
        /// </summary>
        /// <param name="washWorkInfo">洗車作業時間情報</param>
        /// <returns></returns>
        public int SetWashTimeMaster(CommonParameter commonParam, List<WashTimeMasterInfo> washWorkInfo)
        {
            var watch = Stopwatch.StartNew();
            Hashtable noCar = new Hashtable();      // 1時間あたりの洗車台数用
            Hashtable washTime = new Hashtable();   // 0：追加設定用
            //var washTimeList = new List<TVWL314MDTO>();   // 0：追加設定用
            var washTimeList_base = new List<TVWL314MDTO>();   // 0：追加設定用

            // 必須項目チェック
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}", commonParam.cdKaisya, commonParam.cdTenpo));

            // 入力必須
            CheckSetData(commonParam);
            CheckSetData(washWorkInfo);
            if (washWorkInfo.Count() == 0)
                throw new ArgumentException("Argument Err (washWorkInfo)");

            // 洗車作業時間マスタ登録
            // 洗車作業時間マスタから洗車作業人数情報を削除する
            this.DbContext.TVWL321M.Delete(commonParam.cdKaisya, commonParam.cdTenpo);

            // 受け取った洗車作業人数情報の件数分、以下の処理を行う
            for (int i = 0; i < washWorkInfo.Count(); i++)
            {
                var dto = new TVWL321MDTO(ProgramId, UserId);
                dto.cdKaisya = commonParam.cdKaisya;                // 会社コード
                dto.cdTenpo = commonParam.cdTenpo;                  // 店舗コード
                dto.noWashSetting = washWorkInfo[i].noSetting;      // 洗車枠設定行番号
                dto.flWashDefault = washWorkInfo[i].flWDefault;     // 基本設定フラグ
                dto.tmWashSpecStart = washWorkInfo[i].tmWSpecSt;    // 洗車枠開始時間
                dto.tmWashSpecEnd = washWorkInfo[i].tmWSpecEd;      // 洗車枠終了時間
                dto.noWashPeople = washWorkInfo[i].noWPeople;       // 1時間あたりの作業人数

                // 洗車作業時間マスタに登録する
                this.DbContext.TVWL321M.Insert(dto);
            }

            // 洗車作業人数マスタを取得する
            List<TVWL320MDTO> resultDTO = this.DbContext.TVWL320M.SelectAll(commonParam.cdKaisya, commonParam.cdTenpo);

            // 洗車時間枠マスタ登録
            // 洗車時間枠マスタからレコードを削除する
            this.DbContext.TVWL314M.Delete(commonParam.cdKaisya, commonParam.cdTenpo, "*");
            this.DbContext.TVWL314M.Delete(commonParam.cdKaisya, commonParam.cdTenpo, DateTime.Now.ToWashPlan());

            // 洗車時間枠マスタに1：基本設定のレコードを追加する
            var defaultSetting = washWorkInfo.Where(s => s.flWDefault == L3Constant.DB.FL_WDEFAULT.DEFAULT_SETTING);
            int stratTime = int.Parse(defaultSetting.Single().tmWSpecSt.Substring(0, 2));
            int endTime = int.Parse(defaultSetting.Single().tmWSpecEd.Substring(0, 2));

            // 洗車枠終了時間 - 洗車枠開始時間の分、以下の処理を行う
            for (int i = 0; i < endTime - stratTime; i++)
            {
                var dto = new TVWL314MDTO();
                dto.CdKaisya = commonParam.cdKaisya;                                                // 会社コード
                dto.CdTenpo = commonParam.cdTenpo;                                                  // 店舗コード
                dto.DdWashplan = "*";                                                               // 洗車計画日
                dto.TmWashHour = i + stratTime;                                                     // 洗車計画時間
                dto.NoHourSpec = int.Parse(resultDTO.Where(s => s.noWashPeople == defaultSetting.Single().noWPeople).Single().noHourSpec.ToString());    // 1時間あたりの洗車台数
                dto.NoWPeople = defaultSetting.Single().noWPeople;                                  // 1時間あたりの作業人数

                //// 洗車時間枠マスタに登録する
                //this.DbContext.TVWL314M.Insert(dto);

                //0：追加設定用に1：基本設定を保存する
                dto.DdWashplan = DateTime.Now.ToWashPlan();                                         // 洗車計画日
                washTime.Add(dto.TmWashHour, dto);
            }

            // 洗車時間枠マスタに0：追加設定のレコードを追加する
            var addSetting = washWorkInfo.Where(s => s.flWDefault == L3Constant.DB.FL_WDEFAULT.ADD_SETTING).OrderBy(o => o.tmWSpecEd);

            // 0：追加設定のレコードがある場合、以下の処理を行う
            if (addSetting.Count() > 0)
            {
                // 洗車枠終了時間 - 洗車枠開始時間の分、以下の処理を行う
                for (int i = 0; i < addSetting.Count(); i++)
                {
                    for (int j = 0; j < int.Parse(addSetting.ElementAt(i).tmWSpecEd.Substring(0, 2)) - int.Parse(addSetting.ElementAt(i).tmWSpecSt.Substring(0, 2)); j++)
                    {
                        var dto = new TVWL314MDTO();
                        dto.CdKaisya = commonParam.cdKaisya;                                                            // 会社コード
                        dto.CdTenpo = commonParam.cdTenpo;                                                              // 店舗コード
                        dto.DdWashplan = DateTime.Now.ToWashPlan();                                                     // 洗車計画日
                        dto.TmWashHour = j + int.Parse(addSetting.ElementAt(i).tmWSpecSt.Substring(0, 2));              // 洗車計画時間
                        // 1：基本設定の有無チェック
                        if (!washTime.ContainsKey(dto.TmWashHour))
                        {
                            // 1：基本設定が無い場合は、0：追加設定の情報を追加する
                            dto.NoHourSpec = int.Parse(resultDTO.Where(s => s.noWashPeople == addSetting.ElementAt(i).noWPeople).Single().noHourSpec.ToString());    // 1時間あたりの洗車台数
                            dto.NoWPeople = addSetting.ElementAt(i).noWPeople;                                          // 1時間あたりの作業人数
                            washTime.Add(dto.TmWashHour, dto);
                        }
                        else
                        {
                            // 1：基本設定がある場合は、0：追加設定の情報に更新する
                            var dtoDefault = (TVWL314MDTO)washTime[dto.TmWashHour];
                            dtoDefault.NoHourSpec = int.Parse(resultDTO.Where(s => s.noWashPeople == addSetting.ElementAt(i).noWPeople).Single().noHourSpec.ToString());    // 1時間あたりの洗車台数
                            dtoDefault.NoWPeople = addSetting.ElementAt(i).noWPeople;                                   // 1時間あたりの作業人数
                            washTime[dto.TmWashHour] = dtoDefault;
                        }
                    }
                }
                foreach (TVWL314MDTO dto in washTime.Values)
                {
                    // 当日洗車枠を登録する
                    dto.DdWashplan = DateTime.Now.ToWashPlan();
                    this.DbContext.TVWL314M.Insert(dto);
                }
            }

            // 基本洗車枠を登録する
            foreach (TVWL314MDTO dto in washTime.Values)
            {
                //  基本データを登録する
                dto.DdWashplan = "*";
                this.DbContext.TVWL314M.Insert(dto);
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return 0;
        }
        #endregion

    }
}
