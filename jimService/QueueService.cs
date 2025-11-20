using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Service
{
    public class QueueService
    {
        private readonly IQueueRepository QueueRepository;
        public QueueService(IQueueRepository _queueRepository)
        {
            this.queueRepository = _queueRepository;
        }
        public List<Queue> GetQueues()
        {
            return queueRepository.GetQueues();
        }
        public Queue GetById(int id)
        {
            return queueRepository.GetById(id);
        }
    }
}
