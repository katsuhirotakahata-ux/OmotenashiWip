using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Reflection;
using System.Diagnostics;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L00225_新規登録・お客様検索サービス
    /// </summary>
    public class SC9L09804Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09804Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09804Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 役職情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>役職情報リスト</returns>
        public List<SC9L09804PostInformation> GetPostInformationList(string cdKaisya, string cdTenpo)
        {
            // 役職情報取得
            DataTable postInfo = this.DbContext.SC9L09804.GetPostInfo(cdKaisya, cdTenpo);

            List<SC9L09804PostInformation> list = new List<SC9L09804PostInformation>(); 

            if (postInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, postInfo);
            }

            return list;
        }

        /// <summary>
        /// 社員情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>社員情報リスト</returns>
        public List<SC9L09804StaffInformation> GetStaffInformationList(string cdKaisya, string cdTenpo)
        {
            // 社員情報取得
            DataTable staffInfo = this.DbContext.SC9L09804.GetStaffList(cdKaisya, cdTenpo);

            List<SC9L09804StaffInformation> list = new List<SC9L09804StaffInformation>();

            if (staffInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, staffInfo);
            }

            foreach (var item in list)
            {
                item.KbDataType = "0";

                if (string.IsNullOrEmpty(item.KjSyainmei))
                {
                    item.KjSyainmei = string.Empty;
                }
                if (string.IsNullOrEmpty(item.MjMail))
                {
                    item.MjMail = string.Empty;
                }
            }

            return list;
        }

        /// <summary>
        /// 社員情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>社員情報</returns>
        public SC9L09804StaffInformation GetStaffInformation(string cdKaisya, string cdTenpo, string cdSyain)
        {
            // 社員情報取得
            DataTable staffInfo = this.DbContext.SC9L09804.GetStaffInfo(cdKaisya, cdTenpo, cdSyain);


            if (staffInfo == null || staffInfo.Rows.Count == 0)
            {
                return null;
            }

            SC9L09804StaffInformation info = new SC9L09804StaffInformation();
            CommonUtil.SetDTOValueFromDataTable(info, staffInfo);

            return info;
        }

        /// <summary>
        /// 別店舗での登録有無チェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>true:別店舗での登録有、false:別店舗での登録無</returns>
        public bool CheckStaffOfTenpo(string cdKaisya, string cdTenpo, string cdSyain)
        {
            // 社員情報取得
            DataTable staffInfo = this.DbContext.SC9L09804.GetDummyLoginMaster(cdKaisya, cdSyain);

            if (staffInfo == null || staffInfo.Rows.Count == 0)
            {
                return false;
            }
            else
            {
                if (staffInfo.Rows[0]["CD_SYOZOTEN"].ToString() == cdTenpo)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        /// <summary>
        /// スタッフ情報を各種マスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="staffInfoList">削除対象のスタッフ情報リスト</param>
        public void DeleteStaffInfo(string cdKaisya, string cdTenpo, string cdHanbaiten,List<SC9L09804StaffInformation> staffInfoList)
        {
            if (staffInfoList == null || !staffInfoList.Any())
            {
                return;
            }

            var cdSyainListTm = from cd in staffInfoList select cd.CdSyain;
            var cdSyainList = cdSyainListTm.Distinct();

            foreach (var cdSyain in cdSyainList)
            {
                // ダミーログインマスタの削除
                DbContext.SC9L09804.DeleteDummyLoginMaster(cdKaisya, cdTenpo, cdSyain);

                // スタッフマスタの削除
                DbContext.SC9L09804.DeleteStaffMaster(cdKaisya, cdTenpo, cdSyain);

                // スタッフ付加の削除
                DbContext.SC9L09804.DeleteStaffAdditionalMaster(cdKaisya, cdTenpo, cdSyain);

                // スタッフ紐付解除
                CommonParameter cp = new CommonParameter("SC9L09804", cdKaisya, cdTenpo);
                ServiceContext.ScStaffControlService.SetScOutaiStaffCancel(cp, cdSyain);

                //スタッフスケジュールの削除
                DbContext.SC9L09804.DeleteStaffScheduleMaster(cdKaisya, cdTenpo, cdHanbaiten, cdSyain);
            }
        }

        /// <summary>
        /// スタッフ情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="staffInfoList">作成/更新対象のスタッフ情報リスト</param>
        public void CreateAndUpdateStaffInfo(string cdKaisya, string cdTenpo, string cdHanbaiten, List<SC9L09804StaffInformation> staffInfoList)
        {
            if (staffInfoList == null)
            {
                return;
            }

            foreach (var item in staffInfoList)
            {
                if (item.KbDataType == "0" && item.NoDispodr == item.NoDispodrBef)
                {
                    continue;
                }

                // ダミーログインマスタの作成/更新
                DbContext.SC9L09804.CreateAndUpdateDummyLoginMaster(cdKaisya, cdTenpo, cdHanbaiten, "omotenashi", item.CdSyain, item.KjSyainmei);

                // スタッフ付加の作成/更新
                DbContext.SC9L09804.CreateAndUpdateStaffAdditionalMaster(cdKaisya, cdTenpo, item.CdSyain, item.KjSyainmei, item.CdYakusyoku, item.MjMail, item.NoGroup, item.NoDispodr);

                // スタッフマスタの作成/更新
                DataTable dt = DbContext.SC9L09804.GetSyainDb(cdKaisya, cdTenpo, item.CdSyain);

                // ビュー(TVWL224V)の KB_SAKUSEISYS 判別フラグでおもてなし側既存有無を判定
                //   '1' = おもてなし側(TVWL222M)に既存 / '0' = ai21側(TVWL244S)のみに存在
                // MERGE 実行条件:
                //   ① ビューにデータが無い → 新規登録 (INSERT)
                //   ② ビューにデータが有り、かつ おもてなし側に既存 → 既存更新 (UPDATE)
                //      ※KN_SYAINMEI 等の項目を更新するために必須
                // MERGE スキップ条件:
                //   ③ ビューにデータが有り、ai21 側のみ存在 → 重複行回避のためスキップ
                bool existsInOmotenashi = false;
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        // ビューの KB_SAKUSEISYS 列でおもてなし側を判定
                        if (dt.Columns.Contains("KB_SAKUSEISYS")
                            && row["KB_SAKUSEISYS"] != null
                            && row["KB_SAKUSEISYS"].ToString() == "1")
                        {
                            existsInOmotenashi = true;
                            break;
                        }
                    }
                }
                bool isAi21Only = (dt != null && dt.Rows.Count > 0) && !existsInOmotenashi;

                if (!isAi21Only)
                {
                    DbContext.SC9L09804.CreateAndUpdateStaffMaster(cdKaisya, cdTenpo, item.CdSyain, item.KjSyainmei, item.KnSyainmei);
                }
            }
        }

        //public void UpdateStaffInformation(string cdKaisya, string cdTenpo, string settingValue)
        //{
        //    var watch = Stopwatch.StartNew();
        //    string param = string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], settingValue=[{2}])",cdKaisya, cdTenpo, settingValue );
        //    Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
        //    if (cdKaisya == null || cdTenpo == null||settingValue==null)
        //    {
        //        return;
        //    }
        //    //DbContext.SC9L09804.UpdateStaffInfo();
        //    Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
        //}
        #endregion

        #region 非公開関数
        #endregion
    }
}
