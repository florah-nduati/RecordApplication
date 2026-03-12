using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecordApplication.Application.DTOs;


namespace RecordApplication.Infrastructure.Repository
{
    public interface IRecordRepository
    {
        public Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request);

        public Task<ReadRecordResponse> readRecord();

        public Task<UpdateRecordResponse> UpdateRecord(UpdateRecordRequest request);

        public Task<DeleteRecordResponse> DeleteRecord(DeleteRecordRequest request);
    }
}
