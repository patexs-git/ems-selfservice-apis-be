using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Services.Helpers.DynamicBinding
{
    public static class MatchAndMapService
    {
        private static bool IsPropertyExist(dynamic settings, string name)
        {
            if (settings is ExpandoObject)
                return ((IDictionary<string, object>)settings).ContainsKey(name);

            return settings.GetType().GetProperty(name) != null;
        }


        public static dynamic MatchAndMap(dynamic source, dynamic destination, CacheEmployeeDto employeeDto, string serviceName = null)
        {
            if (source != null && destination != null)
            {
                PropertyInfo[] sourceProperties = source.GetType().GetProperties();
                dynamic loVs = null;
                if (sourceProperties.Length == 0 && destination.name != "recognitionLevel")
                {
                    if (destination.type != "depdropdown" && destination.type != "dropdown" && destination.type != "empdropdown") return destination;
                    if (source.GetType().Name.ToString() == "cardHolders" && destination.name != "recognitionLevel")
                    {
                        if (destination.name == "gift")
                        {
                            var itemCount = source.Dependents.Count;
                            List<dynamic> giftList = new List<dynamic>();
                            for (int i = 0; i < itemCount; i++)
                            {
                                if (source.Dependents[i].key == "gift")
                                {
                                    source.Dependents[i].key = source.Dependents[i].label;
                                    giftList.Add(source.Dependents[i]);
                                }
                            }
                            loVs = giftList;
                        }
                        else if (destination.name == "dependecies"/*education-Allowance*/ || destination.name == "dependencies"/*special-needs-education*/)
                        {
                            // map & filter
                            if (destination.filters != null)
                            {
                                var dependents = new List<DropDownOptions>();
                                for (int i = 0; i < source.Dependents.Count; i++)
                                {
                                    var dependentData = new Dependent();
                                    foreach (var option in source.Dependents[i].data)
                                    {
                                        dependentData.birthDate = option.Key == "birthDate" ? option.Value : dependentData.birthDate;
                                        dependentData.email = option.Key == "email" ? option.Value : dependentData.email;
                                        dependentData.firstArabicName = option.Key == "firstArabicName" ? option.Value : dependentData.firstArabicName;
                                        dependentData.firstName = option.Key == "firstName" ? option.Value : dependentData.firstName;
                                        dependentData.fullName = option.Key == "fullName" ? option.Value : dependentData.fullName;
                                        dependentData.gender = option.Key == "gender" ? option.Value : dependentData.gender;
                                        dependentData.genderCode = option.Key == "genderCode" ? option.Value : dependentData.genderCode;
                                        dependentData.lastArabicName = option.Key == "lastArabicName" ? option.Value : dependentData.lastArabicName;
                                        dependentData.lastName = option.Key == "lastName" ? option.Value : dependentData.lastName;
                                        dependentData.nationalIdentifier = option.Key == "nationalIdentifier" ? option.Value : dependentData.nationalIdentifier;
                                        dependentData.nationality = option.Key == "nationality" ? option.Value : dependentData.nationality;
                                        dependentData.nationalityCode = option.Key == "nationalityCode" ? option.Value : dependentData.nationalityCode;
                                        dependentData.relationPersonId = option.Key == "relationPersonId" ? option.Value : dependentData.relationPersonId;
                                        dependentData.relationTypeMeaning = option.Key == "relationTypeMeaning" ? option.Value : dependentData.relationTypeMeaning;
                                        dependentData.relationTypeId = option.Key == "relationTypeId" ? option.Value : dependentData.relationTypeId;
                                        dependentData.secondArabicName = option.Key == "secondArabicName" ? option.Value : dependentData.secondArabicName;
                                        dependentData.secondName = option.Key == "secondName" ? option.Value : dependentData.secondName;
                                        dependentData.thirdArabicName = option.Key == "thirdArabicName" ? option.Value : dependentData.thirdArabicName;
                                        dependentData.thirdName = option.Key == "thirdName" ? option.Value : dependentData.thirdName;
                                    }
                                    source.Dependents[i].data = dependentData;
                                    dependents.Add(source.Dependents[i]);
                                }

                                // apply filter here
                                foreach (var filter in destination.filters)
                                {
                                    if (filter.key == "minAge")
                                    {
                                        var filterValue = int.Parse(((object)filter.value).ToString());
                                        dependents = dependents.Where(x => CalculateAge(((Dependent)x.data).birthDate) >= filterValue).ToList();
                                    }
                                    else if (filter.key == "maxAge")
                                    {
                                        var filterValue = int.Parse(((object)filter.value).ToString());
                                        dependents = dependents.Where(x => CalculateAge(((Dependent)x.data).birthDate) <= filterValue).ToList();
                                    }
                                }
                                loVs = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(dependents));
                            }
                            else
                            {
                                loVs = source.Dependents;
                            }
                        }
                        else
                        {
                            loVs = source.Dependents;
                        }
                    }
                    else if (destination.name == "suggestion")
                    {
                        loVs = source.SuggestionBenefits;
                        destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(loVs));
                    }
                    destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(loVs));
                }
                if (sourceProperties.Length == 0 && destination.name == "recognitionLevel" && (destination.label == "اختيار درجه التقدير (اختياري)" || destination.label == "Select recognition (Optional)") && destination.type == "dropdown")
                {
                    var itemCount = source.Dependents.Count;
                    var item = source.Dependents[itemCount - 1];
                    for (int i = 0; i < itemCount - 1; i++)
                    {
                        var recognitionLevelTaskFormDynamic = destination.options[i];
                        string recognitionLevelTaskFormDynamicKey = recognitionLevelTaskFormDynamic.key;
                        string recognitionLevelSelected = Convert.ToString(item.label);

                        if (recognitionLevelTaskFormDynamicKey.ToLower() == recognitionLevelSelected.ToLower())
                        {
                            destination.value = destination.options[i];
                            /*Swap to make last selected recognition Level is first item in dropdown */
                            var temp = destination.options[i];
                            destination.options[i] = destination.options[0];
                            destination.options[0] = temp;
                        }
                        else
                            continue;
                    }
                }
                if (serviceName == "TradeSIMRequest")
                {
                    if (destination.id == "SIMsBalance")
                    {
                        var simBalance = (int)source.SimBalance;
                        destination.value = (int)source.SimBalance;
                    }
                    else if (destination.id == "PreviouslyRequestedNumberOfSIMs")
                    {
                        var previouslyRequestedSims = (int)source.PreviouslyRequestedSims;
                        destination.value = (int)source.PreviouslyRequestedSims;
                    }
                    else if (destination.name == "sim" && destination.type == "dropdown-full-options")
                    {
                        var id = 1;
                        var optionForm = destination.options[0];
                        List<dynamic> optionsData = new List<dynamic>();

                        var sourceOptioneseList = ((List<DropDownOptions>)source.optionses);
                        for (int i = 0; i < sourceOptioneseList.Count; i += 2)
                        {
                            optionsData = JsonHelper.JsonHelper.CloneJson<List<dynamic>>(optionsData); // Clone

                            var optionDataList = new List<DropDownOptions>();
                            optionDataList.Add(sourceOptioneseList[i]);
                            optionDataList.Add(sourceOptioneseList[i + 1]);

                            var currentOption = optionForm;
                            currentOption.id = id;
                            currentOption.data = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(optionDataList));
                            optionsData.Add(currentOption);
                            id++;
                        }
                        destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(optionsData));
                    }
                }
                else if (serviceName == "CarLoanRequest")
                {
                    switch (destination.name.ToString())
                    {
                        case "installmentAmount": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value), 2) : 0; break;
                        case "totalAmount48": destination.value =  source.value != "0" ? Math.Round(decimal.Parse(source.value) * 48, 2) : 0; break;
                        case "totalAmount42": destination.value =  source.value != "0" ? Math.Round(decimal.Parse(source.value) * 42, 2) : 0; break;
                        case "totalAmount36": destination.value =  source.value != "0" ? Math.Round(decimal.Parse(source.value) * 36, 2) : 0; break;
                        case "totalAmount24": destination.value =  source.value != "0" ? Math.Round(decimal.Parse(source.value) * 24, 2) : 0; break;
                        case "totalAmount12": destination.value =  source.value != "0" ? Math.Round(decimal.Parse(source.value) * 12, 2) : 0; break;
                    }
                }
                else if (serviceName == "NonProfitLoanRequest")
                {
                    switch (destination.name.ToString())
                    {
                        case "LoanAmount": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value), 2) : 0; break;
                        case "InstallmentAmount3": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 3, 2) : 0; break;
                        case "InstallmentAmount6": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 6, 2) : 0; break;
                        case "InstallmentAmount9": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 9, 2) : 0; break;
                        case "InstallmentAmount12": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 12, 2) : 0; break;
                        case "InstallmentAmount15": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 15, 2) : 0; break;
                        case "InstallmentAmount18": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 18, 2) : 0; break;
                        case "InstallmentAmount24": destination.value = source.value != "0" ? Math.Round(decimal.Parse(source.value) / 24, 2) : 0; break;
                    }
                }
                else
                {
                    foreach (var sourceProperty in sourceProperties)
                    {
                        //TODO we need to handle this error -->'Microsoft.EntityFrameworkCore.Query.Internal.EntityQueryable<string>' does not contain a definition for 'name'
                        if (destination.name != sourceProperty.Name) continue;

                        if (destination.name == "letterReciever")
                        {
                            loVs = source.letterReciever.letterReciever;
                            destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(loVs));
                        }
                        else if (destination.name == "PersonType")
                        {
                            destination.value = source.PersonType;
                        }
                        else if (destination.name == "EmployeeCategory")
                        {
                            destination.value = source.EmployeeCategory;
                        }

                        else
                        {
                            if (destination.name == "bankAccounts")
                            {
                                destination.value = source.bankAccounts;
                            }
                            if (destination.name == "accountNumber")
                            {
                                destination.value = source.accountNumber;
                            }
                            if (destination.type == "checkbox")
                            {
                                var LOV = sourceProperty.GetValue(source, null);
                                destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(LOV));
                            }
                            else
                            {
                                if (destination.type == "dropdown")
                                {
                                    var LOV = sourceProperty.GetValue(source, null);
                                    destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(LOV));
                                }
                                else
                                {
                                    destination.value = sourceProperty.GetValue(source, null);
                                }
                            }
                        }
                    }
                }
            }
            return destination;
        }


        public static dynamic MatchAndMapViewSubmittedForm(dynamic source, dynamic destination)
        {
            if (source != null && destination != null)
            {
                //TODO we need to handle this error -->'Microsoft.EntityFrameworkCore.Query.Internal.EntityQueryable<string>' does not contain a definition for 'name'
                if (destination.name.ToString().ToLower() != source.name.ToString().ToLower())
                {
                    return destination;
                }
                try
                {
                    //custom check for work force
                    if (destination.name == "workForce")
                    {
                        destination = FillWorkForceProperties(destination, source);
                    }
                    if (destination.type == "radioButtonViewer")
                    {
                        destination.value = source.value[0].label;
                    }
                    else
                    {
                        if (destination.type == "checkboxViewer")
                        {
                            bool hasValue = false;
                            foreach (var item in source.value)
                            {
                                if (item.label != "")
                                {
                                    hasValue = true;
                                    break;
                                }
                            }

                            if (hasValue)
                            {
                                destination.isChecked = true;
                                destination.value = string.Empty;

                                foreach (var item in source.value)
                                {
                                    if (item.key.ToString().ToLower() == "others" ||
                                        item.key.ToString().ToLower() == "hall" ||
                                        item.key.ToString().ToLower() == "trophies" ||
                                        item.key.ToString().ToLower() == "certificates")
                                        break;
                                    if (!string.IsNullOrEmpty(item.key.ToString()))
                                    {
                                        destination.value += $"{item.label}, ";
                                    }
                                }
                                //destination.value = source.value[0].label;
                            }
                        }
                        else
                        {
                            if (destination.type == "checkbox")
                            {
                                var lov = source.value;

                                destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lov));
                            }
                            else
                            {
                                if (destination.type == "dropdown" || destination.type == "dependantViewer" || destination.type == "empDropdownViewer")
                                {
                                    var lov = source.value;

                                    destination.options = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lov));
                                }
                                else
                                {
                                    string value = source.value[0] as string;
                                    if (destination.type == "dataViewer" && value == null)
                                    {
                                        if (source.value[0].label != "")
                                        {
                                            destination.isChecked = true;
                                        }
                                        destination.value = source.value[0].label;
                                    }

                                    else
                                    {
                                        if (destination.type == "dataViewer" && source.value[0] != "")
                                        {
                                            destination.isChecked = true;
                                            destination.value = source.value[0];
                                        }
                                        //this is for mobile they need value to be null however they don't use this service :/
                                        else if (destination.name == "workForce")
                                        {
                                            destination.value = null;
                                        }
                                        else if (destination.type == "customComponent")
                                        {
                                            destination.data = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(source.value));
                                            destination.value = " ";
                                        }
                                        else
                                        {
                                            destination.value = source.value[0];
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    var a = ex;
                    destination.isChecked = false;
                }
            }
            return destination;
        }


        private static dynamic FillWorkForceProperties(dynamic destination, dynamic source)
        {
            var obj = source.value[0];
            destination.value = null;
            destination.data.employeeData = obj.employeeData;
            destination.data.requestType = obj.requestType;
            destination.data.costCenter = obj.costCenter;
            destination.data.reportingManager = obj.reportingManager;
            destination.data.comment = obj.comment;
            return destination;
        }

        private static float CalculateAge(string birthdatestring)
        {
            DateTime birthdate = DateTime.Parse(birthdatestring);
            var today = DateTime.Today;
            var age = today.Year - birthdate.Year;
            // Go back to the year the person was born in case of a leap year
            if (birthdate.Date > today.AddYears(-age)) age--;
            return age;
        }

    }
}
