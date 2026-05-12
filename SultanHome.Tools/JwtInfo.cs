using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Tools
{
    public sealed class JwtInfo
    {
        //Const sabit demektir
        //Const ile tanımlanan bir değişkenin değeri uygulama çalıştığı sürece değiştirilemez. Const ile tanımlanan bir değişkenin değeri derleme zamanında belirlenir ve bu değer kodun içinde sabit kalır. Const ile tanımlanan bir değişkenin değeri sadece tanımlandığı yerde atanabilir ve daha sonra değiştirilmesi mümkün değildir.
        public const string Issuer = "A100 Software";
        public const string Audience = "A100 Software Teams";
        public const string SecurityKey = "super-secret-key-e0a269d2-fd53-443a-9d22-1ccf7493a613";
    }
}
