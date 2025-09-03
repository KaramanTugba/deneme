using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.DataProtection
{
    public interface IDataProtection
    {
        string Protect(string text); //encode
        string UnProtect(string protectedText); //decode


    }
}
