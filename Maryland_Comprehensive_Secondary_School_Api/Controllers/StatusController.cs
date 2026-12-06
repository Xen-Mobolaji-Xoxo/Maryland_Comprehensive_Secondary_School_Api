using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Session_Repository;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Status_Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Maryland_Comprehensive_Secondary_School_Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;
        private readonly IMapper _mapper;
        private readonly IStatus_Repository _status_Repository;
        private readonly Mcss_Api_Response _mcss_Api_Response;

        public StatusController(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator, IMapper mapper, IStatus_Repository status_Repository )
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
            _mapper = mapper;
            _status_Repository = status_Repository;
            this._mcss_Api_Response = new();
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Status_Response_Dto>> GetAllStatuses()
        {
            try { 
            var statuses = _status_Repository.Get_All_Records();
            var status_Response_Dtos = _mapper.Map<IEnumerable<Status>, IEnumerable<Status_Response_Dto>>(statuses);
            _mcss_Api_Response.Result = status_Response_Dtos;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return Ok(_mcss_Api_Response);
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }




        [HttpGet("{id:guid}", Name = "GetStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Status_Response_Dto>> GetStatusAsync (Guid id)
        {
            try { 
            if(id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var status = await _status_Repository.Get_Status_By_Id_Async(id);
            if (status == null)
            {
                return NotFound();
            }
            var status_Response_Dto = _mapper.Map<Status, Status_Response_Dto>(status);
            _mcss_Api_Response.Result = status_Response_Dto;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return Ok(_mcss_Api_Response);
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Status_Response_Dto>> Create_And_Update_StatusAsync([FromBody] Status_Dto status_Dto)
        {
            try { 
            if (status_Dto == null)
            {
                _mcss_Api_Response.Result = "Null Status Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var status1 = _mapper.Map<Status_Dto, Status>(status_Dto);
            await _status_Repository.Post_And_Save_Record_Async(status1);
            status1.Status_Hi_De = _hi_De_Creator.Generator(status1.Status_Id, status1.Status_Guid);
            await _status_Repository.SaveChanges_Async();
            Status_Response_Dto status_Response_Dto = _mapper.Map<Status,Status_Response_Dto>(status1);
            _mcss_Api_Response.Result = status_Response_Dto;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return CreatedAtRoute("GetStatus", new { id = status_Response_Dto.Status_Hi_De }, Ok(_mcss_Api_Response));
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }




        [HttpPut("{id:guid}", Name = "UpdateStatusRecord")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update_Existing_StatusAsync(Guid id, [FromBody] Status_Dto status_Dto)
        {
            try { 
            if (status_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Status Error! or Empty Guid Erroe";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var status = await _status_Repository.Get_Status_By_Id_With_No_Tracking_Async(id);
            if (status == null)
            {
                _mcss_Api_Response.Result = "Null Status Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var new_Status = _mapper.Map<Status_Dto, Status>(status_Dto);
            var new_Status_2 = _mapper.Map<Status, Status>(new_Status, status);
            await _status_Repository.Update_And_Save_Recoord_Async(new_Status_2);
            return NoContent();
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }




        [HttpPatch("{id:guid}", Name = "Patch_Student")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Partial_Status_UpdateAsync (Guid id, JsonPatchDocument<Status_Dto> patch_Dto)
        {
            try { 
            if (patch_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Status_Patch Error! or Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var status = await _status_Repository.Get_Status_By_Id_With_No_Tracking_Async (id);
            if (status == null)
            {
                _mcss_Api_Response.Result = "Null status error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            Status_Dto status_Dto = new Status_Dto();
            patch_Dto.ApplyTo(status_Dto);
            var new_Status = _mapper.Map<Status_Dto, Status>(status_Dto);
            var new_Status_2 = _mapper.Map<Status, Status>(new_Status, status);
            await _status_Repository.Update_And_Save_Recoord_Async(new_Status_2);
            if (!ModelState.IsValid)
            {
                _mcss_Api_Response.Result = ModelState;
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
             return NoContent();
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

    }

}
