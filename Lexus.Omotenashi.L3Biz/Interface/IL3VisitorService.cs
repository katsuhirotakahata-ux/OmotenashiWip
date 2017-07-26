using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IL3VisitorService
    {
        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        IEnumerable<SC9L30321Model.WorkCategory> GetStaffActions(string funcId, CommonKey ck);

        /// <summary>
        /// 顧客タブマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <returns></returns>
        SC9L30336Model GetTabMaster(string funcId, CommonParameter ck);

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <param name="layout"></param>
        /// <returns></returns>
        IEnumerable<LayoutRaw> GetLayout(string funcId, CommonParameter ck, string floor, string layout);

        /// <summary>
        /// 店内フロア移動ボタンマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        IEnumerable<Button> GetButtons(string funcId, CommonParameter ck, string floor);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area> GetAreas(string funcId, CommonParameter ck, string floor);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Table> GetAreaTableMaster(string funcId, CommonParameter cp);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="delay"></param>
        /// <param name="report"></param>
        /// <returns></returns>
        int SetWorkCompleteStatus(string funcId, CommonParameter cp, decimal rttId, string delay, string report);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floorCd"></param>
        /// <param name="onlyMain"></param>
        /// <returns></returns>
        IEnumerable<dynamic> GetFloorVisitors(string funcId, CommonParameter cp, string floorCd, bool onlyMain, bool onlyToday);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floorCd"></param>
        /// <param name="onlyMain"></param>
        /// <returns></returns>
        IEnumerable<dynamic> GetOutVisitors(string funcId, CommonParameter cp, string floorCd, bool onlyMain, bool onlyToday);


        #region 退店/退店キャンセル
        /// <summary>
        /// 退店登録処理
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="taitenInfo"></param>
        /// <returns></returns>
        string SetTaiten(CommonParameter cp, RegistOutside taitenInfo);

        /// <summary>
        /// 退店通知
        /// </summary>
        /// <param name="funcid"></param>
        /// <param name="cp"></param>
        /// <param name="ro"></param>
        /// <param name="l3context"></param>
        void NotifyTaiten(string funcid, CommonParameter cp, RegistOutside ro);
        #endregion
    }
}
