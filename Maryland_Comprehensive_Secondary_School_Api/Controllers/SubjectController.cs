using AutoMapper;
using Azure;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Subject_Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Maryland_Comprehensive_Secondary_School_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;
        private readonly IMapper _mapper;
        private readonly ISubject_Repository _subject_Repository;
        public readonly Mcss_Api_Response _mcss_Api_Response;
        public SubjectController(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator, IMapper mapper, ISubject_Repository subject_Repository)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
            _mapper = mapper;
            _subject_Repository = subject_Repository;
            this._mcss_Api_Response = new Mcss_Api_Response();
        }


        [HttpGet]
	    [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Subject_Response_Dto>> GetVillas()
        {
            try { 
            var subjects = _subject_Repository.Get_All_Records();
            var subject_Response_Dtos = _mapper.Map<IEnumerable<Subject>, IEnumerable<Subject_Response_Dto>>(subjects);
            _mcss_Api_Response.Result = subject_Response_Dtos;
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

        [HttpGet("{id:guid}", Name = "Get_Subject")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Subject_Response_Dto>> GetSubjectAsync (Guid id)
        {
            try { 
            if (id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var subject = await _subject_Repository.Get_Subject_By_Id_Async(id);
            if (subject == null)
            {
                _mcss_Api_Response.Result = "Null Subject Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var subject_Response_Dto = _mapper.Map<Subject, Subject_Response_Dto>(subject);
            _mcss_Api_Response.Result = subject_Response_Dto;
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Subject_Response_Dto>> Create_SubjectAsync([FromBody] Subject_Dto subject_Dto)
        {
            try { 
            if (subject_Dto == null)
            {
                _mcss_Api_Response.Result = "Null Subject Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var subject1 = _mapper.Map<Subject_Dto, Subject>(subject_Dto);
            await _subject_Repository.Post_And_Save_Record_Async(subject1);
            subject1.Subject_Hi_De = _hi_De_Creator.Generator(subject1.Subject_Id, subject1.Subject_Guid);
            await _subject_Repository.SaveChanges_Async();
            Subject_Response_Dto subject_Response_Dto = _mapper.Map<Subject, Subject_Response_Dto>(subject1);
            _mcss_Api_Response.Result = subject_Response_Dto;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return CreatedAtRoute("Get_Subject", new { id = subject_Response_Dto.Subject_Hi_De }, Ok(_mcss_Api_Response));
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }


        [HttpPut("{id:guid}", Name = "Update_Subject_Record")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update_SubjectAsync(Guid id, [FromBody] Subject_Dto subject_Dto)
        {
            try { 
            if (subject_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Subject Error or Empty Guid Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }

            var subject = await _subject_Repository.Get_Subject_By_Id_With_No_Tracking_Async(id); 
            if (subject == null)
            {
                _mcss_Api_Response.Result = "Null Subject Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var new_Subject = _mapper.Map<Subject_Dto, Subject>(subject_Dto);
            var new_Subject_2 = _mapper.Map<Subject, Subject>(new_Subject, subject);
            await _subject_Repository.Update_And_Save_Recoord_Async(new_Subject_2);
            return NoContent();
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPatch("{id:guid}", Name = "Update_Subject_Property")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update_Partial_SubjectAsync (Guid id, JsonPatchDocument<Subject_Dto> patchDto)
        {
            try { 
            if (patchDto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Subject Error! or Empty Guid Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var subject = await _subject_Repository.Get_Subject_By_Id_With_No_Tracking_Async(id);
            if (subject == null)
            {
                _mcss_Api_Response.Result = "Null Subject Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var subject_Dto = new Subject_Dto();
            patchDto.ApplyTo(subject_Dto);
            var new_Subject = _mapper.Map<Subject_Dto, Subject>(subject_Dto);
            var new_Subject_2 = _mapper.Map<Subject, Subject>(new_Subject, subject);
            await _subject_Repository.Update_And_Save_Recoord_Async(new_Subject_2);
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
