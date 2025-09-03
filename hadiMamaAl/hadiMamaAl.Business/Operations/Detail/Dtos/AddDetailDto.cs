using hadiMamaAl.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.Detail.Dtos
{
    public class AddDetailDto
    {
        public string Age { get; set; }
        public int Sterile { get; set; }
        public Type_A type_a { get; set; }


    }
}
