using Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class UpgradeStrategy: IRoomSelectionStrategy
    {
        public string Name => "Улучшение типа номера";

        private readonly Dictionary<RoomTypes, List<RoomTypes>> _upgrades = new Dictionary<RoomTypes, List<RoomTypes>>()
        {
            { RoomTypes.Single, new List<RoomTypes>{RoomTypes.Lux, RoomTypes.Double, RoomTypes.DoubleLux, RoomTypes.President} },
            {RoomTypes.Lux, new List<RoomTypes>{RoomTypes.DoubleLux, RoomTypes.President} },
            {RoomTypes.Double, new List<RoomTypes>{RoomTypes.DoubleLux, RoomTypes.President} },
            {RoomTypes.DoubleLux, new List<RoomTypes>{RoomTypes.President } },
            {RoomTypes.President, new List<RoomTypes>() }
        };

        public Room FindRoom(Hotel hotel, Request request)
        {
            var exactRoom = hotel.Rooms.FirstOrDefault(r => r.Type == request.RequestedType && r.IsFree(request.StartHour, request.StartHour + request.Days * 24));

            if (exactRoom != null) return exactRoom;

            if (_upgrades.TryGetValue(request.RequestedType, out var upgradeOptions))
            {
                foreach (var upgradeType in upgradeOptions)
                {
                    var upgradeRoom = hotel.Rooms.FirstOrDefault(r => r.Type == upgradeType && r.IsFree(request.StartHour, request.StartHour + request.Days * 24));
                    if (upgradeRoom != null)
                    {
                        return upgradeRoom;
                    }
                }
                
            }
            return null;
        }
    }
}
