using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    public interface IIC9L30807Service
    {
        IC9L30807ResponseXmlData CreateResponseXml(IC9L30807ResponseXmlData.Common creCommon, List<string> list, DateTime rcvDate);
    }
}
