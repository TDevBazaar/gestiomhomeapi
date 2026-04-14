using System.Collections.Generic;
using System.Net;

namespace API.Helper
{
    public class ApiResponse
    {
        public HttpStatusCode httpStatusCode { get; set; }
        public bool isExitoso { get; set; } = true;
        public List<string> ErrorMessage { get; set; } = new List<string>();
        public object Data { get; set; } = null!;
        public int Pagina { get; set; }
        public int Tomados { get; set; }
        public int Total { get; set; }
    }
}
