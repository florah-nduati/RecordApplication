using System;
using System.Collections.Generic;

namespace RecordApplication.Application.DTOs
{
    public class DeleteRecordRequest
    {
        public int Id { get; set; }
    }

    public class DeleteRecordResponse
    {
        public bool? IsSuccess { get; set; }
        public string? Message { get; set; }
        public List<DeleteRecordData>? Data { get; set; }
    }

    public class DeleteRecordData
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public int? Age { get; set; }
    }
}
