using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)サービス
    /// </summary>
    public class SC9L20115Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20115Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20115Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kinouCd">機能ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public SC9L20115Model GetInitData(string kaisyaCd, string tenpoCd, string kinouCd, string syainCd)
        {
            SC9L20115Model model = new SC9L20115Model();
            // 端末情報を取得
            model = GetTanmatuInfo(kaisyaCd, tenpoCd, kinouCd, syainCd);
            // ゲートカメラ情報を取得
            model.gkameraInfoList = GetGkameraInfoList(kaisyaCd, tenpoCd);
            // 来店通知リストを取得
            model.raitenInfoList = GetRaitenInfoList(kaisyaCd, tenpoCd, model.cdZyogai);
            // 来店目的リストを取得
            model.raitenmokutekiList = GetRaitenmokutekiList(kaisyaCd, tenpoCd);

            return model;
        }

        #endregion

        #region 非公開関数
        /// <summary>
        /// 端末情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kinouCd">機能ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>端末情報</returns>
        private SC9L20115Model GetTanmatuInfo(string kaisyaCd, string tenpoCd, string kinouCd, string syainCd)
        {
            // 端末情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetTanmatuInfo(kaisyaCd, tenpoCd, kinouCd, syainCd);

            if (dt.Rows.Count < 1)
            {
                // 「AC9L20103_通知端末設定API」を実行する
                return null;
            }

            SC9L20115Model model = new SC9L20115Model();
            model.cdTanmatu = dt.Rows[0]["CD_TANMATU"].ToString();
            model.cdZyogai = dt.Rows[0]["CD_ZYOGAI"].ToString();

            return model;
        }

        /// <summary>
        /// ゲートカメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        private List<TVWL201MDTO> GetGkameraInfoList(string kaisyaCd, string tenpoCd)
        {
            // ゲートカメラ情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetGkameraInfoList(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<TVWL201MDTO> list = new List<TVWL201MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 来店通知リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdZyogai">通知除外設定</param>
        /// <returns>来店目的リスト</returns>
        private List<RaitenTsuchiInfoDTO> GetRaitenInfoList(string kaisyaCd, string tenpoCd, string cdZyogai)
        {
            string newZyogaiCd = "";
            if (!string.IsNullOrEmpty(cdZyogai))
            {
                string[] zyogai = cdZyogai.Split('|');
                foreach(var item in zyogai){
                    if(!string.IsNullOrEmpty(item))
                    {
                        if (!string.IsNullOrEmpty(newZyogaiCd))
                        {
                            newZyogaiCd = newZyogaiCd + ",'" + item + "'";
                        }
                        else {
                            newZyogaiCd = "'" + item + "'";
                        }
                    }
                }
            } 
            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetRaitenInfoList(kaisyaCd, tenpoCd, newZyogaiCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<RaitenTsuchiInfoDTO> list = new List<RaitenTsuchiInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }
        
        /// <summary>
        /// 来店目的リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的リスト</returns>
        private List<TVWL206MDTO> GetRaitenmokutekiList(string kaisyaCd, string tenpoCd)
        {
            // 来店目的情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetRaitenmokutekiList(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<TVWL206MDTO> list = new List<TVWL206MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        #endregion
    }
}
