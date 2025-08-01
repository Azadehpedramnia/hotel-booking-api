using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain.Enums
{
    /// <summary>
    /// Specifies the types of rooms available in a hotel.
    /// </summary>
    public enum RoomType 
    {
        /// <summary>
        /// A single room for one guest.
        /// </summary>
        Single = 1,

        /// <summary>
        /// A double room suitable for up to two guests.
        /// </summary>
        Double = 2,

        /// <summary>
        /// A deluxe room suitable for up to four guests.
        /// </summary>
        Deluxe = 3
    }
}
