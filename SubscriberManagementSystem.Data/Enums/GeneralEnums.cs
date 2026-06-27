using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriberManagementSystem.Data.Enums
{
    public enum GeneralEnums
    {
        // Main Constant
        HousingStatus = 4,
        Gender = 5,
        WorkStatus = 13,
        TheHealthCondition = 14,
        Accommodation = 17,

        // Gender
        Male = 6,   
        Female = 7,

        // HousingStatus
        TotalDestruction = 8,
        PartialDestruction = 9,
        Intact = 10,
        
        // WorkStatus
        Unemployed = 11,
        Working = 12,

        // TheHealthCondition
        Healthy = 15,
        Negative = 16,

        Indoor = 18,
        Outdoor = 19,
    }
}
