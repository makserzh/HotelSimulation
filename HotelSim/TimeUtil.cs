using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    // Время - целое число часов от начала
    public static class TimeUtil
    {
        public static string Format(int hour)
        {
            int day = hour / 24;
            int h = hour % 24;
            return $"День: {day}, время: {h:D2}:00";
        }
    }
}
