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
    public interface IIC9L00306Service
    {
        string GetWashFunc(string cdKaisya, string cdTenpo);
        IC9L00306ResponseXmlData CreateResponseXml(IC9L00306ResponseXmlData.DetailCommon creCommon, string washFunc, DateTime rcvDate);
        void CheckXmlData(IC9L00306RequestXmlData xmlData);
    }
}
