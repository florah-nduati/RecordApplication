using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;


namespace RecordApplication.Application.DTOs
{
    public class CreateRecordRequest
    {
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    public class CreateRecordResponse
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
    }
}
