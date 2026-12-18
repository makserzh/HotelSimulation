using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public interface  IRoomSelectionStrategy
    {
         string Name { get; }
         Room FindRoom(Hotel hotel, Request request);
    }
}
