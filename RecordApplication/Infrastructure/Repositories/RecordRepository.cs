using Microsoft.EntityFrameworkCore;
using RecordApplication.Application.DTOs;
using RecordApplication.Entities;
using RecordApplication.Infrastructure.Data;

namespace RecordApplication.Infrastructure.Repository
{
    public class RecordRepository : IRecordRepository
    {
        private readonly AppDbContext _context;

        public RecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request)
        {
            var record = new Record
            {
                UserName = request.UserName,
                Age = request.Age
            };

            _context.Records.Add(record);
            await _context.SaveChangesAsync();

            return new CreateRecordResponse
            {
                IsSuccess = true,
                Message = "Record created successfully."
            };
        }

        public async Task<ReadRecordResponse> readRecord()
        {
            var records = await _context.Records.ToListAsync();

            var response = new ReadRecordResponse
            {
                IsSuccess = true,
                Message = "Records fetched successfully.",
                readRecordData = records.Select(r => new ReadRecordData
                {
                    UserName = r.UserName,
                    Age = r.Age
                }).ToList()
            };

            return response;
        }

        public async Task<UpdateRecordResponse> UpdateRecord(UpdateRecordRequest request)
        {
            var record = await _context.Records.FindAsync(request.Id);
            if (record == null)
            {
                return new UpdateRecordResponse
                {
                    IsSuccess = false,
                    Message = "Record not found."
                };
            }

            // Only update UserName if provided (non-null)
            if (request.UserName != null)
            {
                record.UserName = request.UserName;
            }

            // Only update Age if provided; use .Value to convert int? -> int safely
            if (request.Age.HasValue)
            {
                record.Age = request.Age.Value;
            }

            _context.Records.Update(record);
            await _context.SaveChangesAsync();

            return new UpdateRecordResponse
            {
                IsSuccess = true,
                Message = "Record updated successfully."
            };
        }

        public async Task<DeleteRecordResponse> DeleteRecord(DeleteRecordRequest request)
        {
            var record = await _context.Records.FindAsync(request.Id);
            if (record == null)
            {
                return new DeleteRecordResponse
                {
                    IsSuccess = false,
                    Message = "Record not found."
                };
            }

            _context.Records.Remove(record);
            await _context.SaveChangesAsync();

            return new DeleteRecordResponse
            {
                IsSuccess = true,
                Message = "Record deleted successfully."
            };
        }
    }
}