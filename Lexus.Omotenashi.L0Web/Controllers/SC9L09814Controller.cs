using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.SC9L09814;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;
using System.Text;
using System.Linq;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09814Controller : BaseController<SC9L09814Model>
    {
        CommonParameter _cp = null;
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    _cp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09814Controller()
            : base(new SC9L09814Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L09814";

        /// <summary>
        /// 画面に返す結果コード(成功)
        /// </summary>
        private const string RESULT_SUCCESS = "0";

        /// <summary>
        /// 画面に返す結果コード(排他)
        /// </summary>
        private const string RESULT_EXCLUSIVE = "1";

        /// <summary>
        /// 画面に返す結果コード(失敗)
        /// </summary>
        private const string RESULT_FAILED = "2";

        #endregion


        /// <summary>
        /// 初期表示（タブ情報のみ取得）
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                this.Model = new SC9L09814Model();

                this.Model.Tabs = Context.SC9L09814.GetTabMaster(CommonParam);

                // 初期表示時は先頭を選択状態に
                this.Model.Tabs[0].IsActive = true;

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }


        /// <summary>
        /// 選択されたタブのレイアウト情報を取得
        /// </summary>
        /// <param name="floorCd">フロアコード</param>
        /// <param name="layoutCd">レイアウトコード</param>
        /// <returns></returns>
        public ActionResult GetLayout(string floorCd, string layoutCd)
        {
            try
            {
                this.Model  = Context.SC9L09814.GetDispLayoutData(CommonParam, floorCd, layoutCd);

                return PartialView("_Area", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;

            }
        }


        /// <summary>
        /// データ登録
        /// </summary>
        /// <param name="floorCd">フロアコード</param>
        /// <param name="layoutCd">レイアウトコード</param>
        /// <param name="l302m_kosin">L302Mの最終更新日時</param>
        /// <param name="l312m_kosin">L312Mの最終更新日時</param>
        /// <param name="regModel">登録情報</param>
        /// <returns></returns>
        public ActionResult Commit(string floorCd, string layoutCd, string l302m_kosin, string l312m_kosin, List<DispArea> regModel)
        {
            try
            {
                // 現時点でのフロアコード・レイアウトコードを基にした情報取得
                var nowModel = Context.SC9L09814.GetDispLayoutData(CommonParam, floorCd, layoutCd);

                // フロア・レイアウト単位で取得した最終更新日時と、画面から受け取った最終更新日時を比較し排他チェック
                if (l302m_kosin != nowModel.L302M_DtKosin || l312m_kosin != nowModel.L312M_DtKosin) {
                    // エリアテーブルマスタとフロアレイアウトマスタのどちらかの最終更新日時が異なっていたら排他エラー
                    return Json(RESULT_EXCLUSIVE);
                }

                // データ登録
                var ret = Context.SC9L09814.SetLayoutData(CommonParam, floorCd, layoutCd, regModel);

                var result = RESULT_SUCCESS;

                // データ登録に失敗していた場合は失敗として返す
                if (!ret) 
                {
                    result = RESULT_FAILED;
                }

                // 正常終了
                return Json(result);
            }
            catch (Exception e)
            {
                // エラー内容をログ出力
                Log.Error(e);
                Log.Error(e.StackTrace);

                this.Context.Abort();

                // エラーとして返す
                return Json(RESULT_FAILED);

            }
        }
    }
}
