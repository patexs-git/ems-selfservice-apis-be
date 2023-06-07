using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using com.pcbsys.nirvana.client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using SelfService.Services.Services.RequestCommentsService.Dto;

namespace SelfService.Services.Helpers.Mq.Subscribers
{
    public class RequestCommentSubscriber : nEventListener
    {
        private readonly IConfiguration _configuration;
        private readonly IFileRepository _fileRepository;
        private readonly IBpmRepository _bpmRepository;
        private readonly ILogger<RequestCommentSubscriber> _logger;
        private string _selector = "RequestCommentFilter='RequestCommentMessage'";
        public RequestCommentSubscriber(IConfiguration configuration, IFileRepository fileRepository, IBpmRepository bpmRepository, ILogger<RequestCommentSubscriber> logger)
        {
            _bpmRepository = bpmRepository;
            _logger = logger;
            try
            {
                _configuration = configuration;
                _fileRepository = fileRepository;
                // construct your session and queue objects here
                Console.WriteLine("Welcome To Request Comment Subscriber");
                Console.WriteLine("\n");
                //_logger.LogInformation("Welcome To Request Comment Subscriber");
                String[] hub = _configuration["ExternalServicesBaseUrls:MqUrl"].Split(',');
                //_logger.LogInformation($"Url Of MQ {_configuration["ExternalServicesBaseUrls:MqUrl"]}");
                nSessionAttributes nsa = new nSessionAttributes(hub);
                nSession mySession = nSessionFactory.create(nsa);
                mySession.init();
                nChannelAttributes channel = new nChannelAttributes();
                channel.setName("BpmMQ");
                var myQueue = mySession.findQueue(channel);
                //begin consuming events from the queue
                nQueueReaderContext ctx = new nQueueReaderContext(this, 10);
                nQueueAsyncReader reader = myQueue.createAsyncReader(ctx);
                IEnumerable<nConsumeEvent> events = reader.peek(new nQueuePeekContext(10, _selector)) ?? new nConsumeEvent[0];
                if (events.Any())
                {
                    while (true)
                    {
                        foreach (var nConsumeEvent in events)
                        {
                            go(nConsumeEvent);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var serializerSettings = new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };

                var exception = new
                {
                    ex.Message,
                    ex.StackTrace,
                    ex.InnerException
                };
                _logger.LogError($"--Request Comment Consumer :Exception At Constructor Catch  {JsonConvert.SerializeObject(exception, serializerSettings)}");
            }
        }

        public void go(nConsumeEvent e)
        {
            try
            {
                Console.WriteLine("Consumed event Number" + e.getEventID());
                //_logger.LogInformation($"--Request Comment Consumer :Consumed Event Id {e.getEventID()}");
                var data = Encoding.Default.GetString(e.getEventData());
                var message = JsonConvert.DeserializeObject<RequestCommentMessageDto>(data);
                //_logger.LogInformation($"--Request Comment Consumer  :Request Id {message.RequestId}");
                //_logger.LogInformation($"Message At Request Comment Consumer : {JsonConvert.SerializeObject(message)}");

                GetFiles(message);

            }
            catch (Exception ex)
            {
                var serializerSettings = new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    Formatting = Formatting.Indented,
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };

                var exception = new
                {
                    ex.Message,
                    ex.StackTrace,
                    ex.InnerException
                };
                _logger.LogError($"--Request Comment Consumer :Exception At Go Catch  {JsonConvert.SerializeObject(exception, serializerSettings)}");
            }

        }

        private async void GetFiles(RequestCommentMessageDto dto)
        {
            var comment = new AddBpmRequestCommentBody
            {
                Comment = dto.Comment,
                ItRequestId = dto.ItRequestId,
                Username = dto.UserName,
                //NewRemedy = dto.NewRemedy

            };
            if (dto.FileIds!=null && dto.FileIds.Any())
            {
                var tokens = await _fileRepository.GetTokens(dto.FileIds);
                var fileTokenDtos = new List<FileTokenDto>();
                dto.FileIds.ForEach(e =>
                {
                    var fileTokenDto = new FileTokenDto
                    {
                        FileId = e,
                        Token = tokens.First(x => x.Id == e).Token
                    };
                    fileTokenDtos.Add(fileTokenDto);
                });
                var attachments = await _fileRepository.GetBase64ByFileIds(fileTokenDtos);
                comment.Attachments = attachments;
            }

            SendComment(comment, dto.RequestId);

        }

        private async void SendComment(AddBpmRequestCommentBody comment, string requestId)
        {
            var result = _bpmRepository.AddCommentToRemdySystem(comment, requestId);
        }


    }
}
