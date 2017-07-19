using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class ChangeUtility
    {
        /// <summary>
        /// 色の名称を判別する為のマップ
        /// </summary>
        static private readonly System.Collections.ObjectModel.ReadOnlyDictionary<int, string>
            ColorDictionary = new System.Collections.ObjectModel.ReadOnlyDictionary<int, string>(new Dictionary<int, string>() 
            {
                {0, "白"},
                {1, "銀"},
                {2, "黒"},
                {3, "赤"},
                {4, "橙"},
                {5, "黄"},
                {6, "緑"},
                {7, "水色"},
                {8, "青"},
                {9, "紫"}
            });

        /// <summary>
        /// 渡されたカラーコードを色の和名に変えて返します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="colorCode">カラーコード</param>
        /// <returns>色の和名</returns>
        static public string ChangeColorName(string kaisyaCd, string colorCode)
        {
            if (string.IsNullOrWhiteSpace(colorCode))
            {
                return string.Empty;
            }
            L0DbAccessContext db = new L0DbAccessContext("ChangeUtility");
            DataTable dt = db.ChangeUtility.GetColorName(kaisyaCd, colorCode);

            if (dt.Rows.Count == 0)
            {
                return string.Empty;
            }
            CarColorMasterDTO dto = new CarColorMasterDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto.ColorName;
        }

        /// <summary>
        /// 渡された文字列に法人名がある場合、略称に置換して返します。
        /// </summary>
        /// <param name="companyName">法人名が含まれる文字列</param>
        /// <returns>法人名を略称に置換した文字列</returns>
        static public string ChangecompanyName(string companyName)
        {
            if (string.IsNullOrEmpty(companyName))
            {
                return companyName;
            }
            string abbreviatedName = companyName;
            // 会社系
            abbreviatedName = abbreviatedName.Replace("株式会社", "(株)");
            abbreviatedName = abbreviatedName.Replace("有限会社", "(有)");
            abbreviatedName = abbreviatedName.Replace("合資会社", "(合資)");
            abbreviatedName = abbreviatedName.Replace("合同会社", "(合同)");
            abbreviatedName = abbreviatedName.Replace("合名会社", "(合名)");
            // 法人系
            abbreviatedName = abbreviatedName.Replace("社会保険労務士法人", "(社保)");
            abbreviatedName = abbreviatedName.Replace("特定非営利活動法人", "NPO");
            abbreviatedName = abbreviatedName.Replace("司法書士法人", "(司)");
            abbreviatedName = abbreviatedName.Replace("特許業務法人", "(特)");
            abbreviatedName = abbreviatedName.Replace("一般社団法人", "(一社団)");
            abbreviatedName = abbreviatedName.Replace("一般財団法人", "(一財団)");
            abbreviatedName = abbreviatedName.Replace("公益財団法人", "(公財)");
            abbreviatedName = abbreviatedName.Replace("医療財団法人", "(医財)");
            abbreviatedName = abbreviatedName.Replace("社会医療法人", "(社医)");
            abbreviatedName = abbreviatedName.Replace("社会福祉法人", "(社福)");
            abbreviatedName = abbreviatedName.Replace("国立大学法人", "(国大)");
            abbreviatedName = abbreviatedName.Replace("税理士法人", "(税)");
            abbreviatedName = abbreviatedName.Replace("NPO法人", "NPO");
            abbreviatedName = abbreviatedName.Replace("医療法人", "(医)");
            abbreviatedName = abbreviatedName.Replace("監査法人", "(監)");
            abbreviatedName = abbreviatedName.Replace("社団法人", "(社団)");
            abbreviatedName = abbreviatedName.Replace("財団法人", "(財団)");
            abbreviatedName = abbreviatedName.Replace("学校法人", "(学)");
            abbreviatedName = abbreviatedName.Replace("宗教法人", "(宗)");
            abbreviatedName = abbreviatedName.Replace("社会法人", "(社)");
            abbreviatedName = abbreviatedName.Replace("福祉法人", "(福)");
            // 組合系
            abbreviatedName = abbreviatedName.Replace("生活協同組合", "生協");
            abbreviatedName = abbreviatedName.Replace("農業協同組合", "農協");
            abbreviatedName = abbreviatedName.Replace("企業組合", "(企)");
            abbreviatedName = abbreviatedName.Replace("協同組合", "(協)");
            abbreviatedName = abbreviatedName.Replace("労働組合", "労組");
            abbreviatedName = abbreviatedName.Replace("農業組合", "農組");
            abbreviatedName = abbreviatedName.Replace("森林組合", "森組");
            abbreviatedName = abbreviatedName.Replace("共同組合", "共組");
            // 信用金庫
            abbreviatedName = abbreviatedName.Replace("信用金庫", "信金");

            // 会社系(ｶﾀｶﾅ)
            abbreviatedName = abbreviatedName.Replace("ｶﾌﾞｼｷｶﾞｲｼｬ", "(ｶﾌﾞ)");
            abbreviatedName = abbreviatedName.Replace("ｶﾌﾞｼｷｶｲｼｬ", "(ｶﾌﾞ)");
            abbreviatedName = abbreviatedName.Replace("ﾕｳｹﾞﾝｶﾞｲｼｬ", "(ﾕｳ)");
            abbreviatedName = abbreviatedName.Replace("ﾕｳｹﾞﾝｶｲｼｬ", "(ﾕｳ)");
            abbreviatedName = abbreviatedName.Replace("ｺﾞｳｼｶﾞｲｼｬ", "(ｺﾞｳｼ)");
            abbreviatedName = abbreviatedName.Replace("ｺﾞｳｼｶｲｼｬ", "(ｺﾞｳｼ)");
            abbreviatedName = abbreviatedName.Replace("ｺﾞｳﾄﾞｳｶﾞｲｼｬ", "(ｺﾞｳﾄﾞｳ)");
            abbreviatedName = abbreviatedName.Replace("ｺﾞｳﾄﾞｳｶｲｼｬ", "(ｺﾞｳﾄﾞｳ)");
            abbreviatedName = abbreviatedName.Replace("ｺﾞｳﾒｲｶﾞｲｼｬ", "(ｺﾞｳﾒｲ)");
            abbreviatedName = abbreviatedName.Replace("ｺﾞｳﾒｲｶｲｼｬ", "(ｺﾞｳﾒｲ)");
            // 法人系(ｶﾀｶﾅ)
            abbreviatedName = abbreviatedName.Replace("ｼｬｶｲﾎｹﾝﾛｳﾑｼﾎｳｼﾞﾝ", "(ｼｬﾎ)");
            abbreviatedName = abbreviatedName.Replace("ﾄｸﾃｲﾋｴｲﾘｶﾂﾄﾞｳﾎｳｼﾞﾝ", "NPO");
            abbreviatedName = abbreviatedName.Replace("ｼﾎｳｼｮｼﾎｳｼﾞﾝ", "(ｼ)");
            abbreviatedName = abbreviatedName.Replace("ﾄｯｷｮｷﾞｮｳﾑﾎｳｼﾞﾝ", "(ﾄｸ)");
            abbreviatedName = abbreviatedName.Replace("ｲｯﾊﾟﾝｼｬﾀﾞﾝﾎｳｼﾞﾝ", "(ｲﾁｼｬ)");
            abbreviatedName = abbreviatedName.Replace("ｲｯﾊﾟﾝｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ", "(ｲﾁｻﾞｲ)");
            abbreviatedName = abbreviatedName.Replace("ｺｳｴｷｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ", "(ｺｳｻﾞｲ)");
            abbreviatedName = abbreviatedName.Replace("ｲﾘｮｳｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ", "(ｲｻﾞｲ)");
            abbreviatedName = abbreviatedName.Replace("ｼｬｶｲｲﾘｮｳﾎｳｼﾞﾝ", "(ｼｬｲ)");
            abbreviatedName = abbreviatedName.Replace("ｼｬｶｲﾌｸｼﾎｳｼﾞﾝ", "(ｼｬﾌｸ)");
            abbreviatedName = abbreviatedName.Replace("ｺｸﾘﾂﾀﾞｲｶﾞｸﾎｳｼﾞﾝ", "(ｺｸﾀﾞｲ)");
            abbreviatedName = abbreviatedName.Replace("ｾﾞｲﾘｼﾎｳｼﾞﾝ", "(ｾﾞｲ)");
            abbreviatedName = abbreviatedName.Replace("NPOﾎｳｼﾞﾝ", "NPO");
            abbreviatedName = abbreviatedName.Replace("ｲﾘｮｳﾎｳｼﾞﾝ", "(ｲ)");
            abbreviatedName = abbreviatedName.Replace("ｶﾝｻﾎｳｼﾞﾝ", "(ｶﾝ)");
            abbreviatedName = abbreviatedName.Replace("ｼｬﾀﾞﾝﾎｳｼﾞﾝ", "(ｼｬ)");
            abbreviatedName = abbreviatedName.Replace("ｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ", "(ｻﾞｲ)");
            abbreviatedName = abbreviatedName.Replace("ｶﾞｯｺｳﾎｳｼﾞﾝ", "(ｶﾞｸ)");
            abbreviatedName = abbreviatedName.Replace("ｼｭｳｷｮｳﾎｳｼﾞﾝ", "(ｼｭｳ)");
            abbreviatedName = abbreviatedName.Replace("ｼｬｶｲﾎｳｼﾞﾝ", "(ｼｬｶ)");
            abbreviatedName = abbreviatedName.Replace("ﾌｸｼﾎｳｼﾞﾝ", "(ﾌｸ)");
            // 組合系(ｶﾀｶﾅ)
            abbreviatedName = abbreviatedName.Replace("ｾｲｶﾂｷｮｳﾄﾞｳｸﾐｱｲ", "ｾｲｷｮｳ");
            abbreviatedName = abbreviatedName.Replace("ﾉｳｷﾞｮｳｷｮｳﾄﾞｳｸﾐｱｲ", "ﾉｳｷｮｳ");
            abbreviatedName = abbreviatedName.Replace("ｷｷﾞｮｳｸﾐｱｲ", "(ｷ)");
            abbreviatedName = abbreviatedName.Replace("ｷｮｳﾄﾞｳｸﾐｱｲ", "(ｷｮｳ)");
            abbreviatedName = abbreviatedName.Replace("ﾛｳﾄﾞｳｸﾐｱｲ", "ﾛｳｸﾐ");
            abbreviatedName = abbreviatedName.Replace("ﾉｳｷﾞｮｳｸﾐｱｲ", "ﾉｳｸﾐ");
            abbreviatedName = abbreviatedName.Replace("ｼﾝﾘﾝｸﾐｱｲ", "ｼﾝｸﾐ");
            // 信用金庫(ｶﾀｶﾅ)
            abbreviatedName = abbreviatedName.Replace("ｼﾝﾖｳｷﾝｺ", "ｼﾝｷﾝ");

            return abbreviatedName;
        }

        /// <summary>
        /// 渡された文字列に法人名がある場合、削除して返します。
        /// </summary>
        /// <param name="companyName">法人名が含まれる文字列</param>
        /// <returns>法人名を削除した文字列</returns>
        static public string RemoveCompanyName(string companyName)
        {
            if (string.IsNullOrEmpty(companyName))
            {
                return companyName;
            }
            // 万全を期す為に、括弧無しに置換される名称は先に削除する処理を行う。
            // 法人系
            companyName = companyName.Replace("特定非営利活動法人", "");
            companyName = companyName.Replace("NPO法人", "");
            // 組合系
            companyName = companyName.Replace("生活協同組合", "");
            companyName = companyName.Replace("農業協同組合", "");
            companyName = companyName.Replace("労働組合", "");
            companyName = companyName.Replace("農業組合", "");
            companyName = companyName.Replace("森林組合", "");
            companyName = companyName.Replace("共同組合", "");
            // 信用金庫
            companyName = companyName.Replace("信用金庫", "");

            // 法人系(ｶﾀｶﾅ)
            companyName = companyName.Replace("ﾄｸﾃｲﾋｴｲﾘｶﾂﾄﾞｳﾎｳｼﾞﾝ", "");
            companyName = companyName.Replace("NPOﾎｳｼﾞﾝ", "");
            // 組合系(ｶﾀｶﾅ)
            companyName = companyName.Replace("ｾｲｶﾂｷｮｳﾄﾞｳｸﾐｱｲ", "");
            companyName = companyName.Replace("ﾉｳｷﾞｮｳｷｮｳﾄﾞｳｸﾐｱｲ", "");
            companyName = companyName.Replace("ﾛｳﾄﾞｳｸﾐｱｲ", "");
            companyName = companyName.Replace("ﾉｳｷﾞｮｳｸﾐｱｲ", "");
            companyName = companyName.Replace("ｼﾝﾘﾝｸﾐｱｲ", "");
            // 信用金庫(ｶﾀｶﾅ)
            companyName = companyName.Replace("ｼﾝﾖｳｷﾝｺ", "");

            // 法人名がある場合、略称に置換して返します。
            companyName = ChangecompanyName(companyName);

            // 会社系
            companyName = companyName.Replace("(株)", "");
            companyName = companyName.Replace("(有)", "");
            companyName = companyName.Replace("(合資)", "");
            companyName = companyName.Replace("(合同)", "");
            companyName = companyName.Replace("(合名)", "");
            // 法人系
            companyName = companyName.Replace("(社保)", "");
            companyName = companyName.Replace("(司)", "");
            companyName = companyName.Replace("(特)", "");
            companyName = companyName.Replace("(一社団)", "");
            companyName = companyName.Replace("(一財団)", "");
            companyName = companyName.Replace("(公財)", "");
            companyName = companyName.Replace("(医財)", "");
            companyName = companyName.Replace("(社医)", "");
            companyName = companyName.Replace("(社福)", "");
            companyName = companyName.Replace("(国大)", "");
            companyName = companyName.Replace("(税)", "");
            companyName = companyName.Replace("(医)", "");
            companyName = companyName.Replace("(監)", "");
            companyName = companyName.Replace("(社団)", "");
            companyName = companyName.Replace("(財団)", "");
            companyName = companyName.Replace("(学)", "");
            companyName = companyName.Replace("(宗)", "");
            companyName = companyName.Replace("(社)", "");
            companyName = companyName.Replace("(福)", "");
            // 組合系
            companyName = companyName.Replace("(企)", "");
            companyName = companyName.Replace("(協)", "");

            // 会社系(ｶﾀｶﾅ)
            companyName = companyName.Replace("(ｶﾌﾞ)", "");
            companyName = companyName.Replace("(ﾕｳ)", "");
            companyName = companyName.Replace("(ｺﾞｳｼ)", "");
            companyName = companyName.Replace("(ｺﾞｳﾄﾞｳ)", "");
            companyName = companyName.Replace("(ｺﾞｳﾒｲ)", "");
            // 法人系(ｶﾀｶﾅ)
            companyName = companyName.Replace("(ｼｬﾎ)", "");
            companyName = companyName.Replace("(ｼ)", "");
            companyName = companyName.Replace("(ﾄｸ)", "");
            companyName = companyName.Replace("(ｲﾁｼｬ)", "");
            companyName = companyName.Replace("(ｲﾁｻﾞｲ)", "");
            companyName = companyName.Replace("(ｺｳｻﾞｲ)", "");
            companyName = companyName.Replace("(ｲｻﾞｲ)", "");
            companyName = companyName.Replace("(ｼｬｲ)", "");
            companyName = companyName.Replace("(ｼｬﾌｸ)", "");
            companyName = companyName.Replace("(ｺｸﾀﾞｲ)", "");
            companyName = companyName.Replace("(ｾﾞｲ)", "");
            companyName = companyName.Replace("(ｲ)", "");
            companyName = companyName.Replace("(ｶﾝ)", "");
            companyName = companyName.Replace("(ｼｬ)", "");
            companyName = companyName.Replace("(ｻﾞｲ)", "");
            companyName = companyName.Replace("(ｶﾞｸ)", "");
            companyName = companyName.Replace("(ｼｭｳ)", "");
            companyName = companyName.Replace("(ｼｬｶ)", "");
            companyName = companyName.Replace("(ﾌｸ)", "");
            // 組合系(ｶﾀｶﾅ)
            companyName = companyName.Replace("(ｷ)", "");
            companyName = companyName.Replace("(ｷｮｳ)", "");

            // 全角半角スペースを削除
            companyName = companyName.TrimStart();
            companyName = companyName.TrimEnd();
            return companyName;
        }
    }
}
