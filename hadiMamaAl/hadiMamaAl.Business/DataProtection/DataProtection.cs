using Microsoft.AspNetCore.DataProtection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.DataProtection
{
    public class DataProtection : IDataProtection
    {

        private readonly IDataProtector _prot;

        public DataProtection(IDataProtectionProvider provider)
        {
            _prot = provider.CreateProtector("security-v2");
        }

        public string Protect(string text)
        {
           return _prot.Protect(text);
        }

        public string UnProtect(string protectedText)
        {
            return _prot.Unprotect(protectedText);
        }
    }
}
