using Youxel.Dtos;

namespace Youxel.ServiceCatalog
{
  public  interface IUserManagementServiceBuilder
    {
        string GetUserDetailsServiceRequest(string email);
        string GetEmployeesServiceRequest();
        string GetRelationServiceRequest();
        string GetUserImage();
        string GetUserProfile();
        string GetSubOrdinatesServiceRequest();
    }
}
