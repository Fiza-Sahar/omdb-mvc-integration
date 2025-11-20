using System.Collections.Generic;

namespace OmdbDemo.Models
{
    public class OmdbResponse
    {
        public List<OmdbSearchResult> Search { get; set; }
        public string totalResults { get; set; }
        public string Response { get; set; } // "True" ya "False"
        public string Error { get; set; }
    }
}
