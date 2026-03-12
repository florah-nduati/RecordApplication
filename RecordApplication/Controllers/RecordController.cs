using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecordApplication.Application.DTOs;
using RecordApplication.Application.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text;

namespace RecordApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecordController : ControllerBase
    {
        public readonly IRecordService _recordService;
        public RecordController(IRecordService recordService)
        {
            _recordService = recordService;
        }

        [HttpPost]
        [Route(template: "CreateRecord")]
        public async Task<IActionResult> CreateRecord(CreateRecordRequest request)
        {
            CreateRecordResponse response = new CreateRecordResponse();
            try
            {
                response = await _recordService.CreateRecord(request);

            }
            catch (DbUpdateException dbEx)
            {
                return HandleDbUpdateException(dbEx);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return Ok(response);

        }

        [HttpGet]
        [Route("GetAllRecords")]
        public async Task<ActionResult<ReadRecordResponse>> ReadRecord()
        {
            ReadRecordResponse response;
            try
            {

                response = await _recordService.ReadRecord();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
            return Ok(response);
        }

        [HttpPatch]
        [Route(template: "UpdateRecord")]
        public async Task<IActionResult> UpdateRecord(UpdateRecordRequest request)
        {
            UpdateRecordResponse response = new UpdateRecordResponse();
            try
            {
                var svcResponse = await _recordService.UpdateRecord(request);
                response = svcResponse ?? response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpDelete]
        [Route(template: "DeleteRecord")]
        public async Task<IActionResult> DeleteRecord(int id)
        {
            DeleteRecordResponse response = new DeleteRecordResponse();
            try
            {
                DeleteRecordRequest request = new DeleteRecordRequest();
                request.Id = id;

                var svcResponse = await _recordService.DeleteRecord(request);
                response = svcResponse ?? response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        private IActionResult HandleDbUpdateException(DbUpdateException dbEx)
        {
            var details = dbEx.InnerException?.Message ?? dbEx.Message;
            return StatusCode(500, new { IsSuccess = false, Message = "Save failed", Details = details });
        }


    }
}
