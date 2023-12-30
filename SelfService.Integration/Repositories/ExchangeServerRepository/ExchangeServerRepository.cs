using ExchangeServerService;
using Microsoft.Extensions.Logging;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Repositories.ExchangeServerRepository.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;


namespace SelfService.Integration.Repositories.ExchangeServerRepository
{
    public class ExchangeServerRepository : IExchangeServerRepository
    {
        private readonly ExternalServicesUrls _externalServicesUrls;
        private readonly ILogger _logger;
        public ExchangeServerRepository(ExternalServicesUrls externalServicesUrls, ILogger<ExchangeServerRepository> logger)
        {
                _externalServicesUrls = externalServicesUrls;
            _logger= logger;
        }
        public async Task<bool> SendMailAsync(SendMailDto mailDto)
        {
            try
            {
                // Create a BasicHttpBinding
                BasicHttpBinding binding = new BasicHttpBinding();
                binding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;

                // Customize binding settings if needed
                binding.Security.Mode = BasicHttpSecurityMode.Transport;

                var endpoint = new MyEndpointAddress(_externalServicesUrls.ExchangeServerBaseUrl);

                ExchangeServerService.ExchangeServicePortTypeClient client = new ExchangeServerService.ExchangeServicePortTypeClient(binding, endpoint);
                client.ClientCredentials.Windows.ClientCredential = new NetworkCredential(_externalServicesUrls.ExchangeServerUserName,_externalServicesUrls.ExchangeServerPassword, _externalServicesUrls.ExchangeServerDomain);

                //#region Test
                //GetItemType getItemType = new GetItemType();
                //GetItemRequest getItemRequest = new GetItemRequest();
                //CalendarItemType mee = new CalendarItemType
                //{
                //    Subject = mailDto.Subject,
                //    Start = mailDto.StartDate,
                //    End = mailDto.StartDate.AddHours(mailDto.Period),
                //    Location = mailDto.Location,
                //    MeetingRequestWasSent = true,
                //    DateTimeCreated = DateTime.Now,
                //    DateTimeReceived = DateTime.Now,
                //    DateTimeSent = DateTime.Now,
                //};
                //int indexOfRequireAttendee = 0;
                //mee.RequiredAttendees = new AttendeeType[mailDto.RequiredAttendees.Count];
                //foreach (var item in mailDto.RequiredAttendees)
                //{
                //    mee.RequiredAttendees[indexOfRequireAttendee] = (new AttendeeType { Mailbox = new EmailAddressType { EmailAddress = item } });
                //    indexOfRequireAttendee++;
                //}
                //mee.OptionalAttendees = new AttendeeType[mailDto.OptionalAttendees.Count];
                //foreach (var item in mailDto.OptionalAttendees)
                //    mee.OptionalAttendees.Append(new AttendeeType { Mailbox = new EmailAddressType { EmailAddress = item } });
                //#endregion




                // Create a new meeting request
                CreateItemType createItemRequest = new CreateItemType();
                CreateItemRequest createItemRequestbase = new CreateItemRequest();
                // Create a new calendar item (meeting)
                CalendarItemType meeting = new CalendarItemType
                {
                    Subject =mailDto.Subject,
                    Start = mailDto.StartDate,
                    End = mailDto.StartDate.AddHours(mailDto.Period),
                    Location = mailDto.Location,
                    MeetingRequestWasSent = true,
                    DateTimeCreated = DateTime.Now,
                    DateTimeReceived = DateTime.Now,
                    DateTimeSent = DateTime.Now,
                    Body = new BodyType
                    {
                        Value = mailDto.Body,
                        BodyType1 = BodyTypeType.HTML
                    }
                };

                int indexOfRequireAttendees = 0;

                // Add attendees
                meeting.RequiredAttendees = new AttendeeType[mailDto.RequiredAttendees.Count];
                foreach (var item in mailDto.RequiredAttendees)
                {
                    meeting.RequiredAttendees[indexOfRequireAttendees] = (new AttendeeType { Mailbox = new EmailAddressType { EmailAddress = item } });
                    indexOfRequireAttendees++;
                }

                meeting.OptionalAttendees = new AttendeeType[mailDto.OptionalAttendees.Count];
                foreach (var item in mailDto.OptionalAttendees)
                {
                    meeting.OptionalAttendees.Append(new AttendeeType { Mailbox = new EmailAddressType { EmailAddress = item } });
                }
                // Set SendMeetingInvitations to SendToAllAndSaveCopy
                createItemRequest.Items = new NonEmptyArrayOfAllItemsType
                {
                    Items = new ItemType[] { meeting },
                };
                createItemRequest.MessageDisposition = MessageDispositionType.SendOnly;
                createItemRequest.SendMeetingInvitationsSpecified = true;
                createItemRequest.SendMeetingInvitations = CalendarItemCreateOrDeleteOperationType.SendOnlyToAll;
                createItemRequestbase.CreateItem = createItemRequest;
                createItemRequestbase.RequestServerVersion = new RequestServerVersion { Version = ExchangeVersionType.Exchange2007_SP1 };
                // Send the meeting invitation
                //CreateItemResponse createItemResponse = client.cre(createItemRequestbase);
                CreateItemResponseType createItemResponse = new CreateItemResponseType();
                client.CreateItem(
                    null, null, new RequestServerVersion { Version = ExchangeVersionType.Exchange2007_SP1 },
                    null, createItemRequest, out createItemResponse
                    );
                // Check if the operation was successful
                if (createItemResponse.ResponseMessages.Items[0].ResponseClass == ResponseClassType.Success)
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("Error sending meeting invitation: " + createItemResponse.ResponseMessages.Items[0].MessageText);
                    return false;
                }
            }
            catch (Exception ex)
            {

                _logger.LogError("error occured when integrate with exchange server");
                throw;
            }
        }
    }
}
