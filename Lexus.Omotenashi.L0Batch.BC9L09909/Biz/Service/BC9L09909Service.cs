using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909Common.MVCUtil;
using Lexus.Omotenashi.BC9L09909Common.Constant;
using Lexus.Omotenashi.BC9L09909Common.Util;
using Lexus.Omotenashi.BC9L09909Common.InException;
using Lexus.Omotenashi.BC9L09909Biz.Models;
using Lexus.Omotenashi.BC9L09909Biz.Interface;
using Lexus.Omotenashi.BC9L09909Biz.Service;
using Lexus.Omotenashi.BC9L09909DBAccess;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.BC9L09909Biz
{
    #region サービスコンテキスト
    public partial class BC9L09909ServiceContext : BaseServiceContext
    {
        private IBC9L09909Service _BC9L09909Service = null;
        public IBC9L09909Service BC9L09909Service
        {
            get { return _BC9L09909Service ?? (_BC9L09909Service = new BC9L09909Service(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09909Biz.Service
{
    public class BC9L09909Service : BaseService<BC9L09909ServiceContext, BC9L09909DbAccessContext>, IBC9L09909Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public BC9L09909Service(BC9L09909ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 正しい実行パラメータの数
        /// </summary>
        private const int PARAMETER_CNT = 1;
        #endregion

        #region パラメータチェック
        /// <summary>
        /// バッチのパラメータチェック
        /// </summary>
        /// <param name="args"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public BC9L09909Model ChkParameter(string[] args, BC9L09909Model model)
        {
            // コマンドライン引数のチェック
            model = ChkArgumentParameter(args, model);

            // app.configのチェック
            model = ChkSettingParameter(model);

            // 実行パラメータを出力
            Log.Info(model.ToString());

            return model;
        }

        /// <summary>
        /// ai21非稼働バッチの起動パラメータのチェック
        /// </summary>
        /// <param name="args"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private BC9L09909Model ChkArgumentParameter(string[] args, BC9L09909Model model)
        {
            // パラメータが1件のみ許容する
            if (args.Length != PARAMETER_CNT)
            {
                throw new ParameterException(Constant.EXIT_CODE.PARAMETER_NONE_ERR
                                           , string.Format("実行ﾊﾟﾗﾒｰﾀ数が不正です。 args:[{0}]", String.Join(" ", args)));
            }

            // バッチ名を取得する
            model.BatchName = args[0];

            return model;
        }

        /// <summary>
        /// ai21非稼働バッチの設定パラメータのチェック
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private BC9L09909Model ChkSettingParameter(BC9L09909Model model)
        {

            // 外部バッチの相対パスを取得
            model.BatchRelativePath = ConfigurationManager.AppSettings["BatchRelativePath:" + model.BatchName];
            if (string.IsNullOrEmpty(model.BatchRelativePath))
            {
                throw new ParameterException(Constant.EXIT_CODE.CONFIG_NONE_ERR + Constant.ERR_DETAIL.RELATIVE_BATCH_PATH
                                           , string.Format("設定値が不足しています。 BatchRelativePath:{0}", Util.stringToLogFormat(model.BatchRelativePath)));
            }

            // 外部バッチがあるかチェック
            model.BatchAbsolutePath = GetProxyPgFilePath(model.BatchRelativePath);
            if (!File.Exists(model.BatchAbsolutePath))
            {
                throw new ParameterException(Constant.EXIT_CODE.CONFIG_INVALID_ERR + Constant.ERR_DETAIL.RELATIVE_BATCH_PATH
                                           , string.Format("設定値が不正です。(外部バッチなし) BatchAbsolutePath:{0}", Util.stringToLogFormat(model.BatchAbsolutePath)));
            }

            return model;
        }

        /// <summary>
        /// 代理実行する PG のフルパスを取得する
        /// </summary>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        static string GetProxyPgFilePath(string relativePath)
        {
            string proxyPgFilePath = "";

            // アセンブリから実行モジュールのパスを取得
            Assembly assembly = Assembly.GetEntryAssembly();
            string exeDirPath = Path.GetDirectoryName(assembly.Location);

            // ディレクトリパスの1つ上の階層を取得
            string exeUpperDirPath = Directory.GetParent(exeDirPath).ToString();

            // 絶対パスを生成する
            proxyPgFilePath = Path.Combine(exeUpperDirPath, relativePath);

            return proxyPgFilePath;
        }

        #endregion

        #region おもてなし稼働可否チェック
        /// <summary>
        /// 当日のおもてなしのスケジュールを確認する
        /// </summary>
        /// <returns></returns>
        public bool ChkOnOmtnsSchedule()
        {

            return true;
            // 当日のai21運用情報(TVWL041T)を取得する
            //BC9L09909TVWL041TDTO TVWL041TDTO = this.DbContext.BC9L09909Repository.SelectTVWL041T();

            // データが取得できなかった
            //if (TVWL041TDTO == null)
            //{
            //    throw new OmtnsScheduleException(Constant.EXIT_CODE.Ai21_NO_RECORD_ERR
            //                                    , "ai21運用情報(TVWL041T)が取得できませんでした");
            //}

            // 結果更新時間の有効時間の閾値を取得する
            //int ai21RunsThreshold = 0;
            SettingMasterModel setting = GetSettingMaster(Constant.TVWL003MConst.COMMON_CD_KAISYA,
                                                          Constant.TVWL003MConst.COMMON_CD_TENPO,
                                                          Constant.TVWL003MConst.CD_GMBLOCK_L0,
                                                          Constant.TVWL003MConst.CD_SETTING.AI21_RUNS_THRESHOLD);

            // 設定値が取得できたら値を反映させる
            //if (setting != null )
            //{
            //    // intに変換できたらai21RunsThresholdに設定される
            //    int.TryParse(setting.SettingValue, out ai21RunsThreshold);
            //}

            // 結果更新日付を
            DateTime kekka = DateTime.Now;
            //if (DateTime.TryParse(TVWL041TDTO.dtKekkaKosin, out kekka))
            //{
            //    //  現在時刻 > 結果更新日付を + 2分たってたら
            //    if (DateTime.Now >= kekka.AddMinutes(ai21RunsThreshold))
            //    {
            //        return true;
            //    }
            //}

            // ai21の疎通NG
            //bool result = false;
            //if (TVWL041TDTO.FlOnlnFail == Constant.TVWL041TConst.FL_ONLN_FAIL.NG)
            //{
            //    result = false;
            //}
            // ai21の疎通OK
            //else
            //{
            //    result = true;
            //}

            
        }

        /// <sammary>
        /// 設定値マスタより一意の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// <param name="settingCd">設定値コード</param>
        /// </sammary>
        public SettingMasterModel GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd)
        {
            // DBアクセス層の呼び出し
            var dto = this.DbContext.BC9L09909Repository.GetSettingMaster(kaisyaCd, tenpoCd, gmblockCd, settingCd);

            // 検索結果がない場合はnullを返す
            if (dto == null)
            {
                return null;
            }
            SettingMasterModel settingMaster = new SettingMasterModel
            {
                SettingCode = dto.SettingCode,
                SettingKey = dto.SettingKey,
                SettingValue = dto.SettingValue
            };

            return settingMaster;
        }

        #endregion
    }
}
