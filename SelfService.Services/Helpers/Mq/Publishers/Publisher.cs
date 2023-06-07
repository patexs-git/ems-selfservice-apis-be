using System;
using System.Linq;
using System.Text;
using com.pcbsys.nirvana.client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SelfService.Domain.DTOS.Common;

namespace SelfService.Services.Helpers.Mq.Publishers
{
    public class Publisher : IPublisher
    {
        private nChannelAttributes _bpmChannel;
        private nQueue _bpmQueue;
        private nSession _mySession;
        private nChannelAttributes[] _channels;
        private nEventProperties _props;
        private readonly IConfiguration _configuration;
        private readonly ILogger<Publisher> _logger;
        public Publisher(IConfiguration configuration, ILogger<Publisher> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }
        public void Publish<T>(T data , string queueName, KeyValue filter = null)
        {
            CreateSession(queueName);
            _bpmChannel = _channels.First(x => x.getName() == queueName);
            _bpmChannel.setName(queueName);
            _bpmQueue = _mySession.findQueue(_bpmChannel);
            if (filter != null)
            {
                _props = new nEventProperties();
                _props.put(filter.Key, filter.Value.ToString());
            }

            //_logger.LogInformation($"Data At Publisher {JsonConvert.SerializeObject(data)}");
            var message = new nConsumeEvent("RequestCommentTag", _props, Encoding.Default.GetBytes(JsonConvert.SerializeObject(data)));
            _bpmQueue.push(message);
        }

        private void CreateSession(string queueName)
        {
            //_logger.LogInformation("Welcome To Publisher At Self Service");
            // create session
            Console.WriteLine("Welcome To Publisher");
            Console.WriteLine("\n");
            String[] hub = _configuration["ExternalServicesBaseUrls:MqUrl"].Split(',');
            nSessionAttributes nsa = new nSessionAttributes(hub);
            _mySession = nSessionFactory.create(nsa);
            _mySession.init();
            // create channel with queue
            Console.WriteLine("Connection Established");
            _channels = _mySession.getChannels();
            var isQueueExist = _channels.Any(x => x.getName() == queueName);
            if (isQueueExist) return;
            _bpmChannel = new nChannelAttributes();
            _bpmChannel.setChannelMode(nChannelAttributes.QUEUE_MODE);
            _bpmChannel.setMaxEvents(0);
            _bpmChannel.setTTL(0);
            _bpmChannel.setType(nChannelAttributes.PERSISTENT_TYPE);
            _bpmChannel.setName(queueName);
            _mySession.createQueue(_bpmChannel);
        }


    }
}
