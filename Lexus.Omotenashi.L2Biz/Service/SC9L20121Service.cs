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
using System.Configuration;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20115_来店通知履歴サービス
    /// </summary>
    public class SC9L20121Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20121Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20121Service(L2ServiceContext serviceContext)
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
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        public SC9L20121Model GetInitData(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            SC9L20121Model model = new SC9L20121Model();

            // 来店通知リストを取得
            model.raitenInfoList = GetRaitenInfoList(kaisyaCd, tenpoCd, tuutiDt);
            // 来店目的リストを取得
            model.raitenmokutekiList = GetRaitenmokutekiList(kaisyaCd, tenpoCd);

            return model;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 来店通知リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns>来店目的リスト</returns>
        private List<RaitenTsuchiInfoDTO> GetRaitenInfoList(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20121Repository.GetRaitenInfoList(kaisyaCd, tenpoCd, tuutiDt);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<RaitenTsuchiInfoDTO> list = new List<RaitenTsuchiInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            string carPicturePath = ConfigurationManager.AppSettings["CarPicturePath"];
            foreach (var item in list)
            {
                item.MjVclpicnm = carPicturePath + item.MjVclpicnm;
            } 
            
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
