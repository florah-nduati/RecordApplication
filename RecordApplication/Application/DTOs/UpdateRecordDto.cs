using System;
using System.Collections.Generic;

namespace RecordApplication.Application.DTOs
{
    public class UpdateRecordRequest
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public int? Age { get; set; }
    }

    public class UpdateRecordResponse
    {
        public bool? IsSuccess { get; set; }
        public string? Message { get; set; }
        public List<UpdateRecordData>? Data { get; set; }
    }

    public class UpdateRecordData
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public int? Age { get; set; }
    }
}