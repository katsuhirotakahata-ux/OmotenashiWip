using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 呈茶実績登録画面モデル
    /// </summary>
    public class OC9L00216Model
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        public string MjTaname { get; set; }

        /// <summary>
        /// 現在着席しているテーブルNO
        /// </summary>
        public string CdTableNo { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        public string KbTsiji { get; set; }

        /// <summary>
        ///  顧客情報の集合
        /// </summary>
        public VisitorData[] VisitorData { get; set; }

        /// <summary>
        /// 呈茶リスト
        /// </summary>
        public DrinkData[] DrinkData { get; set; }

        /// <summary>
        /// 現在エリアに存在するテーブルNO情報
        /// </summary>
        public string[] CdTableNoData { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepository(
            List<OC9L00216DTO.OC9L00216_Drink_DTO> drinkDTO,
            List<OC9L00216DTO.OC9L00216_Visitor_DTO> visitorDTO,
            List<OC9L00216DTO.OC9L00216_TableNo_DTO> tableNoDTO,
            OC9L00216DTO.OC9L00216_MyLocation_DTO seat)
        {
            // 呈茶リストの格納
            List<DrinkData> dList = new List<DrinkData>(0);
            if (drinkDTO != null && drinkDTO.Count > 0)
            {
                for (int i = 0; i < drinkDTO.Count; i++)
                {
                    DrinkData data = new DrinkData();
                    data.cdDrink = drinkDTO[i].cdDrink;
                    data.drinkName = drinkDTO[i].drinkName;
                    dList.Add(data);
                }
            }
            DrinkData = dList.ToArray();

            // 座席情報の取得
            if (seat != null)
            {
                // 店内エリアコードの格納
                CdTarea = seat.CdTarea;
                // 店内エリア名の格納
                MjTaname = seat.MjTaname;
                // テーブルNOの格納
                CdTableNo = seat.CdTableNo;
                // 呈茶指示フラグの格納
                KbTsiji = seat.KbTsiji;
            }

            // 顧客情報の集合の格納
            List<VisitorData> vList = new List<VisitorData>(0);
            if (visitorDTO != null && visitorDTO.Count > 0)
            {
                for (int i = 0; i < visitorDTO.Count; i++)
                {
                    VisitorData data = new VisitorData();
                    data.cdCstmr = visitorDTO[i].CdCstmr;
                    data.kbZokugara = ConfigureRelationship(visitorDTO[i].KbZokugara);
                    data.mjSkaoimg = visitorDTO[i].MjSkaoimg;
                    data.kbThuyo = visitorDTO[i].KbThuyo;
                    vList.Add(data);
                }
            }
            VisitorData = vList.ToArray();

            // テーブルNOリストの格納
            List<string> tList = new List<string>(0);
            if (tableNoDTO != null && tableNoDTO.Count > 0)
            {
                for (int i = 0; i < tableNoDTO.Count; i++)
                {
                    string data = tableNoDTO[i].noTable;
                    tList.Add(data);
                }
            }
            CdTableNoData = tList.ToArray();
        }

        /// <summary>
        /// 続柄の設定
        /// </summary>
        /// <param name="zokugara">続柄区分</param>
        /// <returns>続柄名称</returns>
        private String ConfigureRelationship(string zokugara)
        {
            string relationship = "";
            if (zokugara == L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal)
            {
                relationship = "ご本人";
            }
            else if (zokugara == L0Constant.TVWL013TConst.KB_ZOKUGARA.Spouse)
            {
                relationship = "配偶者";
            }
            else if (zokugara == L0Constant.TVWL013TConst.KB_ZOKUGARA.Child)
            {
                relationship = "お子様";
            }
            else if (zokugara == L0Constant.TVWL013TConst.KB_ZOKUGARA.Parents)
            {
                relationship = "ご両親";
            }
            else if (zokugara == L0Constant.TVWL013TConst.KB_ZOKUGARA.Friend)
            {
                relationship = "ご友人";
            }
            else
            {
                relationship = "その他";
            }
            return relationship;
        }
    }

    /// <summary>
    /// 顧客情報の集合
    /// </summary>
    public class VisitorData
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        public int cdCstmr { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        public string mjSkaoimg { get; set; }

        /// <summary>
        /// 続柄
        /// </summary>
        public string kbZokugara { get; set; }

        /// <summary>
        /// 呈茶不要
        /// </summary>
        public string kbThuyo { get; set; }
    }

    /// <summary>
    /// 呈茶リスト
    /// </summary>
    public class DrinkData
    {
        /// <summary>
        /// ドリンクID
        /// </summary>
        public string cdDrink { get; set; }

        /// <summary>
        /// ドリンク名称
        /// </summary>
        public string drinkName { get; set; }
    }
}
