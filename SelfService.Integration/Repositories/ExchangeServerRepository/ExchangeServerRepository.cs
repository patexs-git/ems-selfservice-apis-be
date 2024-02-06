
using Audit.Core;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Logging;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Repositories.ExchangeServerRepository.Dtos;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;


namespace SelfService.Integration.Repositories.ExchangeServerRepository
{
    public class ExchangeServerRepository : IExchangeServerRepository
    {
        private readonly ExternalServicesUrls _externalServicesUrls;
        private readonly ILogger _logger;
        private TimeSpan Duration { get; set; }
        public ExchangeServerRepository(ExternalServicesUrls externalServicesUrls, ILogger<ExchangeServerRepository> logger)
        {
            _externalServicesUrls = externalServicesUrls;
            _logger = logger;
        }
        public async Task<string> SendMailAsync(SendMailDto mailDto)
        {
            NetworkCredential credential = new NetworkCredential(_externalServicesUrls.ExchangeServerUserName, _externalServicesUrls.ExchangeServerPassword, _externalServicesUrls.ExchangeServerDomain);
            ExchangeService service = new ExchangeService(ExchangeVersion.Exchange2013_SP1);
            service.Credentials = credential;
            service.Url = new Uri(_externalServicesUrls.ExchangeServerBaseUrl);

            try
            {
                Appointment appointment = new Appointment(service);
                // Set the properties on the meeting object to create the meeting.
                appointment.Subject = mailDto.Subject;
                appointment.Body = new MessageBody(BodyType.HTML, mailDto.Body);
                appointment.Start = mailDto.StartDate;
                appointment.End = mailDto.EndDate;
                appointment.Location = mailDto.Location;
                appointment.StartTimeZone = TimeZoneInfo.Local;

                foreach (var email in mailDto.RequiredAttendees)
                {
                    appointment.RequiredAttendees.Add(new Attendee(email));
                }

                appointment.ReminderMinutesBeforeStart = 60;
                //  ItemId itemId = service.CreateItem(appointment);
                var timer = DateTime.Now;

                // Save the appointment to your calendar.
                appointment.Save(SendInvitationsMode.SendToAllAndSaveCopy);
                Duration = DateTime.Now - timer;
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = appointment, ControllerName = "ExchangeServer", ActionName = "Add Appointment", Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.OK });
                return appointment.Id.UniqueId;
            }
            catch (ServiceRequestException ex)
            {
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = ex.Message, Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.BadRequest, ControllerName = "ExchangeServer", ActionName = "Add Appointment" });
                return null;
            }
            catch (WebException ex)
            {
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = ex.Message, Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.BadRequest, ControllerName = "ExchangeServer", ActionName = "Add Appointment" });
                return null;
            }
            catch (Exception ex)
            {
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = ex.Message, Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.BadRequest, ControllerName = "ExchangeServer", ActionName = "Add Appointment" });
                return null;
            }
        }

        public async Task<string> ReSendMailAsync(SendMailDto mailDto, string meetingId)
        {
            NetworkCredential credential = new NetworkCredential(_externalServicesUrls.ExchangeServerUserName, _externalServicesUrls.ExchangeServerPassword, _externalServicesUrls.ExchangeServerDomain);
            ExchangeService service = new ExchangeService(ExchangeVersion.Exchange2013_SP1);
            service.Credentials = credential;
            service.Url = new Uri(_externalServicesUrls.ExchangeServerBaseUrl);
            try
            {
                ItemId itemId = new ItemId(meetingId);
                Appointment appointment = Appointment.Bind(service, itemId, new PropertySet(AppointmentSchema.Subject, AppointmentSchema.Start, AppointmentSchema.End));
                // Update properties on the appointment with a new subject, start time, and end time.
                appointment.Body = new MessageBody(BodyType.HTML, mailDto.Body);
                appointment.Start = mailDto.StartDate;
                appointment.End = mailDto.EndDate;
                appointment.Location = mailDto.Location;
                appointment.StartTimeZone = TimeZoneInfo.Local;

                var timer = DateTime.Now;
                appointment.Update(ConflictResolutionMode.AlwaysOverwrite, true);
                Duration = DateTime.Now - timer;
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = appointment, ControllerName = "ExchangeServer", ActionName = "Update Appointment", Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.OK });
                return appointment.Id.UniqueId;
            }
            catch (ServiceRequestException ex)
            {
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = ex.Message, Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.BadRequest, ControllerName = "ExchangeServer", ActionName = "Add Appointment" });
                return null;
            }
            catch (WebException ex)
            {
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = ex.Message, Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.BadRequest, ControllerName = "ExchangeServer", ActionName = "Add Appointment" });
                return null;
            }
            catch (Exception ex)
            {
                await AuditScope.LogAsync(_externalServicesUrls.ExchangeServerBaseUrl, new { Duration = Duration.TotalMilliseconds.ToString(), Request = mailDto, Response = ex.Message, Headers = new Dictionary<string, string>(), ResponseStatusCode = HttpStatusCode.BadRequest, ControllerName = "ExchangeServer", ActionName = "Add Appointment" });
                return null;
            }
        }

    }
}
