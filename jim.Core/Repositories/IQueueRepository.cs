using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Core.Repositories
{
    public interface IQueueRepository
    {
        public List<Queue> GetQueue();
        public Queue GetById(int id);
    }
}
