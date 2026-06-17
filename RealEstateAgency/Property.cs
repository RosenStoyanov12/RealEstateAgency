using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateAgency
{
    public class Property
    {
        public string ReferenceNumber { get; set; }
        public string District { get; set; }
        public string Street { get; set; }
        public decimal Area { get; set; }
        public decimal Price { get; set; }
        public int Rooms { get; set; }
        public string Status { get; set; }
        public List<string> ImagePaths { get; set; } = new List<string>();
        public decimal PricePerSquareMeter
        {
            get
            {
                if (Area == 0)
                {
                    return 0;
                }

                return Price / Area;
            }
        }
    }
    
    public static class PropertyData
    {
        public static List<Property> Properties { get; set; } = new List<Property>();

        
    }


}