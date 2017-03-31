<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;


using Lexus.Omotenashi.L0Biz.Service;namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 共通キークラス
    /// </summary>
    public class CommonParameter
    {
        #region 変数
        /// <summary>
        /// ユニークキー
        /// </summary>
        public string uKey { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 関数名
        /// </summary>
        private string funcName { get; set; }

        /// <summary>
        /// L0の設定値マスタのデータ
        /// </summary>
        public List<SettingMasterModel> L0DbSetting { get; set; }

        /// <summary>
        /// 設定値マスタのデータ
        /// </summary>
        public List<SettingMasterModel> DbSetting { get; set; }

        /// <summary>
        /// 処理時間計測用
        /// </summary>
        private Stopwatch swTime { get; set; }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="stFuncName">処理開始メソッド名</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public CommonParameter(string stFuncName, string cdKaisya = "", string cdTenpo = "")
        {
            this.funcName = stFuncName;
            this.cdKaisya = cdKaisya;
            this.cdTenpo = cdTenpo;
            this.L0DbSetting = new List<SettingMasterModel>();
            this.DbSetting = new List<SettingMasterModel>();

            // 処理キーを生成する
            uKey = DateTime.Now.ToString("yyyyMMddHHmmssfff");

            // ストップウォッチの初期化
            swTime = Stopwatch.StartNew();
            swTime.Reset();
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 指定の設定値マスタの値を保持する
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public void SetDbSettingVal(string gBlock, List<SettingMasterModel> data)
        {
            if (gBlock == L3Constant.L00)
                this.L0DbSetting = data;
            else
                this.DbSetting = data;
        }

        /// <summary>
        /// 指定の設定値マスタの値を取得する
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public string GetDbSettingVal(string gBlock, string code)
        {
            string ret = null;
            List<SettingMasterModel> data = new List<SettingMasterModel>();

            if (gBlock == L3Constant.L00)
                data = this.L0DbSetting.Where(o => o.SettingCode == code).ToList();
            else
                data = this.DbSetting.Where(o => o.SettingCode == code).ToList();
            
            if (data.Count > 0) 
                ret = data[0].SettingValue;

            return ret;
        }

        /// <summary>
        /// 設定値を取得しcommonParameterに登録保存する 
        /// </summary>
        /// <param name="gblock"></param>
        /// <param name="l0context"></param>
        public void GetSettingMaster(string gblock, L0ServiceContext l0context)
        {
            switch (gblock)
            {
                case L3Constant.L00:
                    // 設定パラメータを取得する
                    SetDbSettingVal(L3Constant.L00, l0context.SettingMaster.GetSettingMaster(this.cdKaisya, this.cdTenpo, L3Constant.L00));
                    break;
                case L3Constant.L03:
                    // 設定パラメータを取得する
                    SetDbSettingVal(L3Constant.L03, l0context.SettingMaster.GetSettingMaster(this.cdKaisya, this.cdTenpo, L3Constant.L03));
                    break;
            }
        }

        /// <summary>
        /// 計測開始
        /// </summary>
        /// <param name="arg">パラメータ</param>
        /// <returns></returns>
        public string TraceStart(string arg = "")
        {
            swTime = Stopwatch.StartNew();
            return string.Format("func:{0}, uKey:{1}, Begin. {2}", funcName, uKey, arg == "" ? "" : "arg:" + arg);
        }

        /// <summary>
        /// 途中計測
        /// </summary>
        /// <param name="refrection">処理途中のパラメータ</param>
        /// <returns></returns>
        public string TraceProgress(string refrection = "")
        {
            if (string.IsNullOrEmpty(refrection) == true)
                refrection = funcName;
            return string.Format("func:{0}, uKey:{1}, Progress. elapsed:{2}", refrection, uKey, swTime.Elapsed.ToString("s'.'ffff"));
        }

        /// <summary>
        /// 計測終了
        /// </summary>
        public string TraceEnd()
        {
            return string.Format("func:{0}, uKey:{1}, End. elapsed:{2}", funcName, uKey, swTime.Elapsed.ToString("s'.'ffff"));
        }
        #endregion
    }
}
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;


using Lexus.Omotenashi.L0Biz.Service;namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 共通キークラス
    /// </summary>
    public class CommonParameter
    {
        #region 変数
        /// <summary>
        /// ユニークキー
        /// </summary>
        public string uKey { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 関数名
        /// </summary>
        private string funcName { get; set; }

        /// <summary>
        /// L0の設定値マスタのデータ
        /// </summary>
        public List<SettingMasterModel> L0DbSetting { get; set; }

        /// <summary>
        /// 設定値マスタのデータ
        /// </summary>
        public List<SettingMasterModel> DbSetting { get; set; }

        /// <summary>
        /// 処理時間計測用
        /// </summary>
        private Stopwatch swTime { get; set; }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="stFuncName">処理開始メソッド名</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public CommonParameter(string stFuncName, string cdKaisya = "", string cdTenpo = "")
        {
            this.funcName = stFuncName;
            this.cdKaisya = cdKaisya;
            this.cdTenpo = cdTenpo;
            this.L0DbSetting = new List<SettingMasterModel>();
            this.DbSetting = new List<SettingMasterModel>();

            // 処理キーを生成する
            uKey = DateTime.Now.ToString("yyyyMMddHHmmssfff");

            // ストップウォッチの初期化
            swTime = Stopwatch.StartNew();
            swTime.Reset();
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 指定の設定値マスタの値を保持する
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public void SetDbSettingVal(string gBlock, List<SettingMasterModel> data)
        {
            if (gBlock == L3Constant.L00)
                this.L0DbSetting = data;
            else
                this.DbSetting = data;
        }

        /// <summary>
        /// 指定の設定値マスタの値を取得する
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public string GetDbSettingVal(string gBlock, string code)
        {
            string ret = null;
            List<SettingMasterModel> data = new List<SettingMasterModel>();

            if (gBlock == L3Constant.L00)
                data = this.L0DbSetting.Where(o => o.SettingCode == code).ToList();
            else
                data = this.DbSetting.Where(o => o.SettingCode == code).ToList();
            
            if (data.Count > 0) 
                ret = data[0].SettingValue;

            return ret;
        }

        /// <summary>
        /// 設定値を取得しcommonParameterに登録保存する 
        /// </summary>
        /// <param name="gblock"></param>
        /// <param name="l0context"></param>
        public void GetSettingMaster(string gblock, L0ServiceContext l0context)
        {
            switch (gblock)
            {
                case L3Constant.L00:
                    // 設定パラメータを取得する
                    SetDbSettingVal(L3Constant.L00, l0context.SettingMaster.GetSettingMaster(this.cdKaisya, this.cdTenpo, L3Constant.L00));
                    break;
                case L3Constant.L03:
                    // 設定パラメータを取得する
                    SetDbSettingVal(L3Constant.L03, l0context.SettingMaster.GetSettingMaster(this.cdKaisya, this.cdTenpo, L3Constant.L03));
                    break;
            }
        }

        /// <summary>
        /// 計測開始
        /// </summary>
        /// <param name="arg">パラメータ</param>
        /// <returns></returns>
        public string TraceStart(string arg = "")
        {
            swTime = Stopwatch.StartNew();
            return string.Format("func:{0}, uKey:{1}, Begin. {2}", funcName, uKey, arg == "" ? "" : "arg:" + arg);
        }

        /// <summary>
        /// 途中計測
        /// </summary>
        /// <param name="refrection">処理途中のパラメータ</param>
        /// <returns></returns>
        public string TraceProgress(string refrection = "")
        {
            if (string.IsNullOrEmpty(refrection) == true)
                refrection = funcName;
            return string.Format("func:{0}, uKey:{1}, Progress. elapsed:{2}", refrection, uKey, swTime.Elapsed.ToString("s'.'ffff"));
        }

        /// <summary>
        /// 計測終了
        /// </summary>
        public string TraceEnd()
        {
            return string.Format("func:{0}, uKey:{1}, End. elapsed:{2}", funcName, uKey, swTime.Elapsed.ToString("s'.'ffff"));
        }
        #endregion
    }
}
>>>>>>> renewalVisitor
