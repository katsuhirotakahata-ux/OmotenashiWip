using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using System.Xml.Linq;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface INotificationHistoryService
    {
        void CreateNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime transDate, string tutiData);
        List<string> GetNotificationHistory(string kaisyaCd, string tenpoCd, List<string> tutiCdList, DateTime acquisitionDate);
        void CheckData(NotificationHistoryRequestXmlData xmlData);
        List<XElement> CreateInfoList(string programId, string infoName, List<string> list);
    }
}
