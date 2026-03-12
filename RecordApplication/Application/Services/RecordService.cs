using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecordApplication.Application.DTOs;
using RecordApplication.Application.Services;
using RecordApplication.Infrastructure.Repository;

namespace RecordApplication.Application.Services
{
    public class RecordService : IRecordService
    {
        public readonly IRecordRepository _recordRepository;

        public RecordService(IRecordRepository RecordRepository)
        {
            _recordRepository = RecordRepository; 
        }

        public async Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request)
        {
            return await _recordRepository.CreateRecord(request);
        }

        public async Task<ReadRecordResponse> ReadRecord()
        {
            return await _recordRepository.readRecord();
        }

        public async Task<UpdateRecordResponse> UpdateRecord(UpdateRecordRequest request)
        {
            return await _recordRepository.UpdateRecord(request);
        }

        public async Task<DeleteRecordResponse> DeleteRecord(DeleteRecordRequest request)
        {
            return await _recordRepository.DeleteRecord(request);
        }
    }
}
