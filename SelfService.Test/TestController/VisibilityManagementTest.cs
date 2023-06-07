using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Moq;
using SelfService.Api.Controllers.V2;
using SelfService.DAL.DataContext;
using SelfService.DAL.DataInitializer;
using SelfService.DAL.Repository;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTOS.VisibilityManagement;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Helpers;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.VisibilityManagement;
using SelfService.Test.Helpers;
using SelfService.Test.Mock;
using ServiceStack;
using Xunit;
using Xunit.Abstractions;
using Youxel.DependencyInjection;
using Youxel.Dtos;
using Youxel.Dtos.ADUserInfo;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Action = System.Action;
using IUserRepository = SelfService.Integration.Repositories.UserRepository.IUserRepository;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Test.TestController
{
    public class VisibilityManagementTest
    {
        #region Constructors

        public VisibilityManagementTest(ITestOutputHelper output)
        {
            _output = output;
            _userRepositoryMock = new Mock<IUserRepository>();
            _configuration = CommonHelper.GetConfigurations(new StringDictionary { { "ProjectMode:Demo", "false" } });
            _userName = "Test Person";
        }

        #endregion Constructors

        #region Fields

        private dynamic _controller;
        private SelfServiceDbContext _dbContext;
        private IUnitOfWork _unitOfWork;
        private IVisibilityManagementService _visibilityManagementService;
        //private IMapper _mapper;

        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly ITestOutputHelper _output;
        private readonly IConfiguration _configuration;

        private readonly string _userName;

        #endregion Fields


        #region Public Methods

        #region GetByServiceId

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_Default(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();


            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);
            Assert.Null(response.Employees);
            Assert.NotNull(response.Categories);
            Assert.Equal(6, response.Categories.Count());
            Assert.Equal(6,
                response.Categories.Count(t =>
                    t.VisibilityValue.ToLower() == VisibilityStaticValues.VisibilityDefaultValue.ToLower()));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_ResidualDefault(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Gender.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            Assert.Equal(6, response.Categories.Count());
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_InCorrect_ServiceIdNotFound(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            
            var exception=await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                var result = await _controller.GetByServiceId(serviceId);
            });
            _output.WriteLineSerializeObject(exception);
        }

        #region Correct Any

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_AnyGender(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Gender.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var gender = response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.Gender);
            Assert.NotNull(gender);
            Assert.Equal(VisibilityStaticValues.VisibilityDefaultValue, gender.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_AnyNationality(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Nationality.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var nationality =
                response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.Nationality);
            Assert.NotNull(nationality);
            Assert.Equal(VisibilityStaticValues.VisibilityDefaultValue, nationality.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_AnyGrade(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Nationality.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var nationality =
                response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.Nationality);
            Assert.NotNull(nationality);
            Assert.Equal(VisibilityStaticValues.VisibilityDefaultValue, nationality.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_AnyERP(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.ErpSystem.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var erpSystem =
                response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.ErpSystem);
            Assert.NotNull(erpSystem);
            Assert.Equal(VisibilityStaticValues.VisibilityDefaultValue, erpSystem.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_AnyEmployee(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Employee.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var employees = response.Employees;
            Assert.NotNull(employees);
            Assert.True(employees.IsAll);
        }

        #endregion Correct Any

        #region Correct Special

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_SpecialGender(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            var genderValue = "male";
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Gender.ToString(),
                VisibilityValue = genderValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var gender = response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.Gender);
            Assert.NotNull(gender);
            Assert.Equal(genderValue, gender.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_SpecialNationality(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            var nationalityValue = "saudi";
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Nationality.ToString(),
                VisibilityValue = nationalityValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var nationality =
                response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.Nationality);
            Assert.NotNull(nationality);
            Assert.Equal(nationalityValue, nationality.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_SpecialGrade(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            var gradeValue = "1";
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Nationality.ToString(),
                VisibilityValue = gradeValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var grade = response.Categories.FirstOrDefault(
                t => t.VisibilityCode == VisibilityManagementEnum.Nationality);
            Assert.NotNull(grade);
            Assert.Equal(gradeValue, grade.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_SpecialERP(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            var erpValue = "yes";
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.ErpSystem.ToString(),
                VisibilityValue = erpValue
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var erpSystem =
                response.Categories.FirstOrDefault(t => t.VisibilityCode == VisibilityManagementEnum.ErpSystem);
            Assert.NotNull(erpSystem);
            Assert.Equal(erpValue, erpSystem.VisibilityValue);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void GetByServiceId_Correct_SpecialEmployee(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();
            
            await _dbContext.ServiceVisibilityManagement.AddAsync(new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Employee.ToString(),
                VisibilityValue = _userName
            });
            await _dbContext.SaveChangesAsync();

            var result = await _controller.GetByServiceId(serviceId);
            VisibilityDetailDto response = CommonHelper.CheckIsOkAndReturnDataReference<VisibilityDetailDto>(result);

            var employees = response.Employees;
            Assert.NotNull(employees);
            Assert.False(employees.IsAll);
            var firstEmployee = employees.Employees.FirstOrDefault();
            Assert.NotNull(firstEmployee);
            Assert.Equal("Test Person", firstEmployee.Name);
        }

        #endregion Correct Special

        #endregion GetByServiceId

        #region Add Cetegories

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategories_Correct_All(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
            var newCategories = new[]
            {
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Gender
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Nationality
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.ErpSystem
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Grade
                }
            };

            var result = await _controller.AddCategories(serviceId, newCategories);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(4,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategories_Correct_AllAndValue(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
            var newCategories = new[]
            {
                new VisibilityValueDto
                {
                    VisibilityValue = "male",
                    VisibilityCode = VisibilityManagementEnum.Gender
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Nationality
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "yes",
                    VisibilityCode = VisibilityManagementEnum.ErpSystem
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Grade
                }
            };

            var result = await _controller.AddCategories(serviceId, newCategories);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(2,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
            Assert.Equal(2,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue != VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategories_Correct_Value(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
            var newCategories = new[]
            {
                new VisibilityValueDto
                {
                    VisibilityValue = "male",
                    VisibilityCode = VisibilityManagementEnum.Gender
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "saudi",
                    VisibilityCode = VisibilityManagementEnum.Nationality
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "yes",
                    VisibilityCode = VisibilityManagementEnum.ErpSystem
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "1",
                    VisibilityCode = VisibilityManagementEnum.Grade
                }
            };

            var result = await _controller.AddCategories(serviceId, newCategories);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(4,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue != VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategories_Correct_ConvertFromEmployee(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
            var oldValue = new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Employee.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            };
            await _dbContext.ServiceVisibilityManagement.AddAsync(oldValue);
            await _dbContext.SaveChangesAsync();
            _dbContext.Entry(oldValue).State = EntityState.Detached;
            var newCategories = new[]
            {
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Gender
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Nationality
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.ErpSystem
                },
                new VisibilityValueDto
                {
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    VisibilityCode = VisibilityManagementEnum.Grade
                }
            };

            var result = await _controller.AddCategories(serviceId, newCategories);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(4,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategory_Correct_EmptyList(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();


            var result = await _controller.AddCategories(serviceId, new VisibilityValueDto[0]);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(0,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategory_Correct_NullList(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();


            var result = await _controller.AddCategories(serviceId, null);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(0,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategories_Incorrect_invalidValue(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
            var newCategories = new[]
            {
                new VisibilityValueDto
                {
                    VisibilityValue = "male",
                    VisibilityCode = VisibilityManagementEnum.Gender
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "egy",
                    VisibilityCode = VisibilityManagementEnum.Nationality
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "yes",
                    VisibilityCode = VisibilityManagementEnum.ErpSystem
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "1",
                    VisibilityCode = VisibilityManagementEnum.Grade
                }
            };
            var result = await _controller.AddCategories(serviceId, newCategories);
            var message  = CommonHelper.CheckIsOkFail(result);
            Assert.Contains("Invalid", message);
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddCategories_Incorrect_invalidService(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            var newCategories = new[]
            {
                new VisibilityValueDto
                {
                    VisibilityValue = "male",
                    VisibilityCode = VisibilityManagementEnum.Gender
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "egy",
                    VisibilityCode = VisibilityManagementEnum.Nationality
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "yes",
                    VisibilityCode = VisibilityManagementEnum.ErpSystem
                },
                new VisibilityValueDto
                {
                    VisibilityValue = "1",
                    VisibilityCode = VisibilityManagementEnum.Grade
                }
            };

            var exception = await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                await _controller.AddCategories(serviceId, newCategories);
            });
        }

        #endregion Add Cetegories

        #region Add Employees

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_All(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, VisibilityStaticValues.VisibilityDefaultValue);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_Value(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, _userName);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue != VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_ConvertFromCategory(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
            
            var oldCategory = new ServiceVisibilityManagement
            {
                ServiceId = serviceId,
                VisibilityCode = VisibilityManagementEnum.Employee.ToString(),
                VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue
            };
            await _dbContext.ServiceVisibilityManagement.AddAsync(oldCategory);
            await _dbContext.SaveChangesAsync();
            _dbContext.Entry(oldCategory).State = EntityState.Detached;

            var result = await _controller.AddEmployees(serviceId, VisibilityStaticValues.VisibilityDefaultValue);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_EmptyValue(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, "");
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_WhiteSpaceValue(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, " ");
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_MultiWhiteSpaceValue(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, "      ");
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_NullValue(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, null);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == VisibilityStaticValues.VisibilityDefaultValue));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_CorrectUserId(Version version)
        {
            Prepare(version);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId,_userName);
            bool response = CommonHelper.CheckIsOkAndReturnDataValue<bool>(result);
            Assert.True(response);
            Assert.Equal(1,
                _dbContext.ServiceVisibilityManagement.Count(t =>
                    t.ServiceId == serviceId && t.VisibilityValue == _userName));
        }

        [Theory]
        [InlineData(Version.V2)]
        public async void AddEmployees_Correct_IncorrectUserId(Version version)
        {
            Prepare(version,mockUserRepository:MockIncorrectUserRepository_NotFound);
            var serviceId = Guid.NewGuid();
            await _dbContext.Services.AddAsync(new Service { Id = serviceId }); await _dbContext.SaveChangesAsync();

            var result = await _controller.AddEmployees(serviceId, "user-c");
            var message = CommonHelper.CheckIsOkFail(result);
            Assert.Contains("Can't find Users", message);
            //todo: undo this comment
            //Assert.Contains("user-c", exception.Message);

        }

        /* [Theory]
         [InlineData(Version.V2)]
         public async void AddEmployees_incorrect_DummyValue(Version version)
         {
             Prepare(version);
             var serviceId = Guid.NewGuid();
             await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
             var exception = await Assert.ThrowsAsync<YouxelException>(async () =>
             {
                 await _controller.AddEmployees(serviceId, "Test");
             });
             Assert.Contains("invalid", exception.Message);
         }

         [Theory]
         [InlineData(Version.V2)]
         public async void AddEmployees_incorrect_invalidGuid(Version version)
         {
             Prepare(version);
             var serviceId = Guid.NewGuid();
             await _dbContext.Services.AddAsync(new Service {Id = serviceId}); await _dbContext.SaveChangesAsync();
             var exception = await Assert.ThrowsAsync<YouxelException>(async () =>
             {
                 await _controller.AddEmployees(serviceId, "180777-0b6b-424c-9f03-76a8d4453");
             });
             Assert.Contains("invalid", exception.Message);
         }
        */
        #endregion Add Employees

        #endregion Public Methods


        #region Private Methods

        private void Prepare(Version version, string languageCode = "En",Action mockUserRepository = null)
        {
            //var serviceProviderMock = GetServiceProvider();
            //var ha = new HttpContextAccessor();
            //_unitOfWork = new UnitOfWork<SelfServiceDbContext>(_dbContext, serviceProviderMock);
            //var mockMapper = new MapperConfiguration(cfg =>
            //{

            //    cfg.AddProfile(new AutoMapperConfig()); //your automapperprofile 
            //});
            //_mapper = mockMapper.CreateMapper();

            //mockUserRepository ??= MockCorrectUserRepository;
            //mockUserRepository();
           

            //_visibilityManagementService =
            //    new VisibilityManagementService(_mapper, _unitOfWork, _configuration, _userRepositoryMock.Object,new VisibilityStaticValues(_configuration));
            //IntiController(version);

            //var httpHeaders = new HeaderDictionary { { "LanguageCode", new StringValues(languageCode) } };
            //(_controller as ControllerBase).AddMockHttpContext(httpHeaders);
        }

        private void MockCorrectUserRepository()
        {
            IEnumerable<UserProfileInfoADDto> dummyUsers = new List<UserProfileInfoADDto>
            {
                new UserProfileInfoADDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Test Person"
                }
            };
            _userRepositoryMock.Setup(t =>
                    t.GetUsersByIds(It.Is<IEnumerable<string>>(enumerable => enumerable.Contains(_userName)),
                        It.IsAny<Language>()))
                .Returns(() => Task.FromResult(dummyUsers));
        }

        private void MockIncorrectUserRepository_NotFound()
        {
            IEnumerable<UserProfileInfoADDto> dummyUsers = new List<UserProfileInfoADDto>
            {
            };
            _userRepositoryMock.Setup(t =>
                    t.GetUsersByIds(It.Is<IEnumerable<string>>(enumerable => enumerable.Contains(_userName)),
                        It.IsAny<Language>()))
                .Returns(() => Task.FromResult(dummyUsers));
        }

        private void IntiController(Version version)
        {
            switch (version)
            {
                default:
                case Version.V2:
                    _controller = new VisibilityManagementController(_visibilityManagementService);
                    break;

            }
        }

        private IServiceProvider GetServiceProvider()
        {
            //_dbContext = SelfServiceContextInMemory.GetDbContext(new DataInitializer());
            //var services = new ServiceCollection();

            //services.AddDbContext<SelfServiceDbContext>(provider => SelfServiceContextInMemory.SetOption(provider));
            //services.AddScoped<DbContext>(provider=>_dbContext);
            //services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork<SelfServiceDbContext>));

            //services.AddScoped<IConfiguration>(provider =>
            //    CommonHelper.GetConfigurations(new StringDictionary {{"ProjectMode:Demo", "false"}}));
            //services.RegisterGenericRepositories();
            //services.AddScoped<IServiceVisibilityManagementRepository, ServiceVisibilityManagementRepository>();
            //services.AddScoped<IVisibilityManagementRepository, VisibilityManagementRepository>();
            //services.AddScoped<IServiceRepository, ServiceRepository>();
            return  null;
        }

        #endregion Private Methods

        public enum Version
        {
            V1,
            V2
        }
    }
}