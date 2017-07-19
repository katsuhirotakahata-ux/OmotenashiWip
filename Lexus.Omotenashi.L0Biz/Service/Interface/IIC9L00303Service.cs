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
    public interface IIC9L00303Service
    {
        IC9L00303Model GetBeaconSetting(string kaisyaCd, string tenpoCd);
        IC9L00303ResponseXmlData CreateResponseXml(IC9L00303ResponseXmlData.DetailCommon creCommon, IC9L00303Model IC9L00303Model, DateTime rcvDate);
        void CheckXmlData(IC9L00303RequestXmlData xmlData);
    }
}