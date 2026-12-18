using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSim
{
    public static class RoomType
    {
        // Название номеров по видам
        public static string Title(this RoomTypes type)
        {
            switch (type)
            {
                case RoomTypes.Single: return "Одноместный";
                case RoomTypes.Double: return "Двухместный";
                case RoomTypes.Lux: return "Одноместный Люкс";
                case RoomTypes.DoubleLux: return "Двухместный Люкс";
                case RoomTypes.President: return "Президентский";
                default: return type.ToString();
            }
        }
    }

    // Виды номеров
    public enum RoomTypes
    {
        Single, Double, Lux, DoubleLux, President
    }
}
