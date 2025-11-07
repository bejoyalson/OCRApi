using System;
using System.Collections.Generic; 

namespace Infrastructure
{
    public class ResponseData
    {
        public List<CapturedFileData> CapturedData { get; set; } = new List<CapturedFileData>();
    }
}