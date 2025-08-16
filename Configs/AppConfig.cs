using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_DBCLPM.Configs
{
    public class AppConfig
    {
        public static string BaseUrl = "http://localhost/mcdonaldver-main/";
        public static string Browser => "Chrome";
        public static int DefaultTimeout => 10; // Giây
        public static string filePath = "D:\\đảm bảo chất lượng phần mềm\\Test_DBCLPM\\TestData\\TestCase.xlsx";
    }
}
