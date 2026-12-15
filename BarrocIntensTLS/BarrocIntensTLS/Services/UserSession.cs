using BarrocIntensTLS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BarrocIntensTLS.Services
{
    public static class UserSession
    {
        public static Employee? CurrentEmployee { get; set; }
    }
}
