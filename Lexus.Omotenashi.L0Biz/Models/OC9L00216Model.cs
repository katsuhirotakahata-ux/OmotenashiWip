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
        /// 呈茶リスト
        /// </summary>
        public DrinkData[] DrinkData { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepository(
            List<OC9L00216DTO.OC9L00216_Drink_DTO> drinkDTO)
        {
            // 呈茶リストの格納
            var dList = new List<DrinkData>(0);
            if (drinkDTO != null && drinkDTO.Count > 0)
            {
                for (int i = 0; i < drinkDTO.Count; i++)
                {
                    DrinkData data = new DrinkData();
                    data.cdDrink = drinkDTO[i].cdDrink;
                    data.drinkName = drinkDTO[i].drinkName;
                    data.drinkNameA = drinkDTO[i].drinkNameA;
                    dList.Add(data);
                }
            }
            DrinkData = dList.ToArray();
        }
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

        /// <summary>
        /// ドリンク名称(AppleWatch)
        /// </summary>
        public string drinkNameA { get; set; }
    }
}
