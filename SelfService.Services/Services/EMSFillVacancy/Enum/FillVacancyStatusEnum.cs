using DocumentFormat.OpenXml.Presentation;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFillVacancy.Enum
{
    public enum FillVacancyStatusEnum
    {
        New =1,
        InProgress = 2,
        UnderReview =3,
        Completed = 4,
        Rejected = 5,
        Closed=9,
        Withdrawn = 12,
    }
}
