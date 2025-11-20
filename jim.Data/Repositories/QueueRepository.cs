using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Data.Repositories
{
    public class QueueRepository
    {
        private readonly DataContex contex;
        public QueueRepository(DataContex _contex)
        {
            this.contex = _contex;
        }
        public List<Queue> GetQueue()
        {
            return contex.Queues;
        }
        public Queue GetById(int id)
        {
            return contex.Queues.Find(c => c.Id == id);
        }
    }
}
