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
    public interface IIC9L00304Service
    {
        List<IC9L00304DTO> GetProcessList(string kaisyaCd, string tenpoCd);
        IC9L00304ResponseXmlData CreateResponseXml(IC9L00304ResponseXmlData.DetailCommon creCommon, List<IC9L00304DTO> list, DateTime rcvDate);
        void CheckXmlData(IC9L00304RequestXmlData xmlData);
    }
}