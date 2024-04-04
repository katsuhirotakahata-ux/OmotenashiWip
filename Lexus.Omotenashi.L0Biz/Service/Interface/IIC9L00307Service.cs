using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IIC9L00307Service
    {
        List<IC9L00307DTO> GetProcessList(string kaisyaCd, string tenpoCd, string shainCd);
        IC9L00307ResponseXmlData CreateResponseXml(IC9L00307ResponseXmlData.DetailCommon creCommon, List<IC9L00307DTO> list, DateTime rcvDate);
        void CheckXmlData(IC9L00307RequestXmlData xmlData);
    }
}