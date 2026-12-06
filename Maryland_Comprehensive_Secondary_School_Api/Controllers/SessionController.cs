using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Session_Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Maryland_Comprehensive_Secondary_School_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;
        private readonly IMapper _mapper;
        private readonly ISession_Repository _session_Repository;
        public readonly Mcss_Api_Response _mcss_Api_Response;

        public SessionController(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator, IMapper mapper, ISession_Repository session_Repository)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
            _mapper = mapper;
            _session_Repository = session_Repository;
            this._mcss_Api_Response = new Mcss_Api_Response();
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Session_Response_Dto>> GetAllSessions()
        {
            try { 
            var session = _session_Repository.Get_All_Records();
            _mcss_Api_Response.Result = _mapper.Map<IEnumerable<Session>, IEnumerable<Session_Response_Dto>>(session);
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

        [HttpGet("{id:guid}", Name = "GetSession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Session_Response_Dto>> GetSessionAsync(Guid id)
        {
            try { 
            if (id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var session = await _session_Repository.Get_Session_By_Id_Async(id);
            if (session == null)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.NotFound;
                return NotFound(_mcss_Api_Response);
            }
            var session_Response_Dto = _mapper.Map<Session, Session_Response_Dto>(session);
            _mcss_Api_Response.Result = session_Response_Dto;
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
        public async Task<ActionResult<Session_Response_Dto>> Create_And_Update_SessionAsync([FromBody] Session_Dto session_Dto)
        {
            try { 
            if (session_Dto == null)
            {
                _mcss_Api_Response.Result = "Null Session Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var session = _mapper.Map<Session_Dto,Session>(session_Dto);
            await _session_Repository.Post_And_Save_Record_Async(session);
            session.Session_Hi_De = _hi_De_Creator.Generator(session.Session_Id,session.Session_Guid);
            await _session_Repository.SaveChanges_Async();
            var session_Response_Dto = _mapper.Map<Session, Session_Response_Dto>(session);
            _mcss_Api_Response.Result = session_Response_Dto;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return CreatedAtRoute("GetSession", new { id = session_Response_Dto.Session_Hi_De }, Ok(_mcss_Api_Response));
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPut("{id:guid}", Name = "UpdateSessionRecord")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update_Existing_Session(Guid id, [FromBody] Session_Dto session_Dto)
        {
            try { 
            if (session_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Session Error! or Empty Guid Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var session = await _session_Repository.Get_Session_By_Id_With_No_Tracking_Async(id);
            if (session == null)
            {
                _mcss_Api_Response.Result = "Null Session Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var new_Session = _mapper.Map<Session_Dto, Session>(session_Dto);
            var new_Session_2 = _mapper.Map<Session, Session>(new_Session, session);
            await _session_Repository.Update_And_Save_Recoord_Async(new_Session_2);
            return NoContent();
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPatch("{id:guid}", Name = "Patch_Session")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Partial_Session_UpdateAsync(Guid id, JsonPatchDocument<Session_Dto> patch_Dto)
        {
            try { 
            if (patch_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Session_Patch Error! or Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var session = await _session_Repository.Get_Session_By_Id_With_No_Tracking_Async(id);
            if (session == null)
            {
                _mcss_Api_Response.Result = "Null Session Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            Session_Dto session_Dto = new Session_Dto();
            patch_Dto.ApplyTo(session_Dto);
            var new_Session = _mapper.Map<Session_Dto, Session>(session_Dto);
            var new_Session_2 = _mapper.Map<Session, Session>(new_Session, session);
            await _session_Repository.Update_And_Save_Recoord_Async(new_Session_2);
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
