using System.Threading.Tasks;
using RecordApplication.Application.DTOs;

namespace RecordApplication.Application.Services
{
    public interface IRecordService
    {
        public Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request);
        public Task<ReadRecordResponse> ReadRecord();
        public Task<UpdateRecordResponse?> UpdateRecord(UpdateRecordRequest request);
        public Task<DeleteRecordResponse?> DeleteRecord(DeleteRecordRequest request);
    }
}
