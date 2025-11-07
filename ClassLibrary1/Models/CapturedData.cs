using System;
using System.Collections.Generic; 

namespace Infrastructure
{
    public class CapturedFileData
    {
        public string FileName { get; set; } 
        public List<KeyValuePair<string, string>> Fields { get; set; }
        public List<CapturedData> CapturedData { get; set; } = new List<CapturedData>();
        public string Message { get; set; } 
        public TimeSpan Duration { get; set; } 

    }
    public class CapturedData
    {
        public int PageNumber { get; set; }
        public string CapturedText { get; set; }
        public string Message { get; set; } 
    }
}