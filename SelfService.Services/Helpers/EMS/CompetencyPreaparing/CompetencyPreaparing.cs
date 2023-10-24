using Newtonsoft.Json;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Helpers.EMS.CompetencyPreaparing
{
    public static class CompetencyPreaparing
    {
        public static string PreparingCompetency(List<CompetencyRequest> CompetencyReq)
        {
            List<CompetencyDto> CompetencyLst = new List<CompetencyDto>();
            if (CompetencyReq != null && CompetencyReq.Count > 0)
            {
                foreach (var item in CompetencyReq)
                {
                    CompetencyDto Competency = new CompetencyDto();
                    Competency.Code = item.Code;

                    if (!string.IsNullOrWhiteSpace(item.NameEn))
                    {
                        string[] result = item.NameEn.Split("-");
                        Competency.MaturityName = item.NameEn != null && result.Length > 1 ? result[result.Length - 1].ToUpper() : "DEVELOPING";
                        Competency.NameAr = item.NameAr;
                    }
                    else if (!string.IsNullOrWhiteSpace(item.NameAr))
                    {
                        string[] result = item.NameAr.Split("-");
                        Competency.MaturityName = item.NameAr != null && result.Length > 1 ? result[result.Length - 1].ToUpper() : "DEVELOPING";
                        Competency.NameEn = item.NameEn;
                    }

                    //Competency.NameAr = item.NameAr;
                    //String[] result = item.NameEn.Split("-");
                    //Competency.NameEn = string.Join(" ", result);
                    //Competency.MaturityName = item.NameEn != null && result.Length > 1 ? result[result.Length-1].ToUpper() : "DEVELOPING";
                    // Competency.MaturityName = Competency.MaturityName == null ? "DEVELOPING" : Competency.MaturityName;

                    switch (Competency.MaturityName)
                    {
                        case "DEVELOPING":
                            Competency.Maturity = (float)33.3;
                            break;
                        case "EFFICENCY":
                            Competency.Maturity = (float)66.6;
                            break;
                        case "ADVANCED":
                            Competency.Maturity = (float)99.9;
                            break;
                        default:
                            Competency.Maturity = (float)33.3;
                            break;
                    }
                    CompetencyLst.Add(Competency);
                }
                return JsonConvert.SerializeObject(CompetencyLst);
            }
            return null;
        }

    }
}
