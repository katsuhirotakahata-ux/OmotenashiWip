using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    #region CommonParameterをL0に作成したのでこっちは使用しない
    /// <summary>
    /// 共通キークラス
    /// </summary>
    public class CommonKey
    {

        /// <summary>
        /// ユニークキー
        /// </summary>
        public int uKey { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string KaisyaCd { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string TenpoCd { get; set; }

        /// <summary>
        /// 端末ID
        /// </summary>
        public string TanmatuID { get; set; }

        /// <summary>
        /// 設定値マスタのデータ
        /// </summary>
        public List<SettingMasterModel> SettingMaster { get; set; }

        /// <summary>
        /// 関数名
        /// </summary>
        private string funcName { get; set; }

        /// <summary>
        /// 処理時間計測用
        /// </summary>
        private Stopwatch swTime { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CommonKey()
        {
            this.KaisyaCd = "";
            this.TenpoCd = "";
            this.TanmatuID = "";
            this.SettingMaster = new List<SettingMasterModel>();

            // 処理キーを生成する
            Random cRandom = new System.Random();
            uKey = cRandom.Next(99999999);

            // ストップウォッチの初期化
            swTime = Stopwatch.StartNew();
            swTime.Reset();
        }

        #region "設定値マスタ取得"
        /// <summary>
        /// 指定の設定値マスタの値を取得する
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public string GetSettingMasterValue(string code) 
        {
            string ret = null;

            for (int i = 0; i < this.SettingMaster.Count; i++) {
                if (SettingMaster[i].SettingCode == code) {
                    ret = SettingMaster[i].SettingValue;
                    break;
                }
            }

            return ret;
        }
        #endregion

        #region "ストップウォッチ処理"
        /// <summary>
        /// ストップウォッチの計測開始
        /// </summary>
        public string StopWatchStart(string refrection, string arg = "")
        {
            swTime = Stopwatch.StartNew();
            funcName = refrection;
            return string.Format("{0},{1}, Begin. {2}", uKey, funcName, arg == "" ? "" : "arg:" + arg);
        }

        /// <summary>
        /// ストップウォッチの途中計測
        /// </summary>
        public string StopWatchProgress(string refrection = "")
        {
            if (string.IsNullOrEmpty(refrection) == true)
                refrection = funcName;

            return string.Format("{0},{1}, Progress. elapsed:{2}", uKey, refrection, swTime.Elapsed.ToString("s'.'ffff"));
        }

        /// <summary>
        /// ストップウォッチの計測終了
        /// </summary>
        public string StopWatchEnd()
        {
            return string.Format("{0},{1}, End. elapsed:{2}", uKey, funcName, swTime.Elapsed.ToString("s'.'ffff"));
        }
        #endregion

    }
    #endregion
}
