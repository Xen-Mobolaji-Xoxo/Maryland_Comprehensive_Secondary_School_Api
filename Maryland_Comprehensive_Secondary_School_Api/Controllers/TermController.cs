using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Term_Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Maryland_Comprehensive_Secondary_School_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TermController : ControllerBase
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;
        private readonly IMapper _mapper;
        private readonly ITerm_Repository _term_Repository;
        private readonly Mcss_Api_Response _mcss_Api_Response;

        public TermController(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator, IMapper mapper, ITerm_Repository term_Repository)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
            _mapper = mapper;
            _term_Repository = term_Repository;
            this._mcss_Api_Response = new Mcss_Api_Response();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Term_Response_Dto>> GetAllTerms()
        {
            try { 
            var terms = _term_Repository.Get_All_Records();
            var term_Response_Dtos = _mapper.Map<IEnumerable<Term>, IEnumerable<Term_Response_Dto>>(terms);
            _mcss_Api_Response.Result = term_Response_Dtos;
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

        [HttpGet("{id:guid}", Name = "Get_Term")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Term_Response_Dto>> Get_TermAsync(Guid id)
        {
            try { 
            if (id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var term = await _term_Repository.Get_Term_By_Id_Async(id);
            if (term == null)
            {
                return NotFound();
            }
            var term_Response_Dto = _mapper.Map<Term, Term_Response_Dto>(term);
            _mcss_Api_Response.Result = term_Response_Dto;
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
        public async Task<ActionResult<Term_Response_Dto>> Create_And_Update_TermAsync([FromBody] Term_Dto term_Dto)
        {
            try { 
            if (term_Dto == null)
            {
                _mcss_Api_Response.Result = "Null Term Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var term1 = _mapper.Map<Term_Dto, Term>(term_Dto);
            await _term_Repository.Post_And_Save_Record_Async(term1);
            term1.Term_Hi_De = _hi_De_Creator.Generator(term1.Term_Id, term1.Term_Guid);
            await _term_Repository.SaveChanges_Async();
            Term_Response_Dto term_Response_Dto = _mapper.Map<Term, Term_Response_Dto>(term1);
            _mcss_Api_Response.Result = term_Response_Dto;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return CreatedAtRoute("Get_Term", new { id = term_Response_Dto.Term_Hi_De }, Ok(_mcss_Api_Response));
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPut("{id:guid}", Name = "UpdateTermRecord")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update_Existing_TermAsync(Guid id, [FromBody] Term_Dto term_Dto)
        {
            try { 
            if (term_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Term Error! or Empty Guid Error";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var term = await _term_Repository.Get_Term_By_Id_With_No_Tracking_Async(id);
            if (term == null)
            {
                _mcss_Api_Response.Result = "Null Term Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var new_Term = _mapper.Map<Term_Dto, Term>(term_Dto);
            var new_Term_2 = _mapper.Map<Term, Term>(new_Term, term);
            await _term_Repository.Update_And_Save_Recoord_Async(new_Term_2);
            return NoContent();
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPatch("{id:guid}", Name = "Patch_Term")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Partial_Term_UpdateAsync(Guid id, JsonPatchDocument<Term_Dto> patch_Dto)
        {
            try { 
            if (patch_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.Result = "Null Term_Patch Error! or Empty Guid Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            var term = await _term_Repository.Get_Term_By_Id_With_No_Tracking_Async(id);
            if (term == null)
            {
                _mcss_Api_Response.Result = "Null Term Error!";
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_mcss_Api_Response);
            }
            Term_Dto term_Dto = new Term_Dto();
            patch_Dto.ApplyTo(term_Dto);
            var new_Term = _mapper.Map<Term_Dto, Term>(term_Dto);
            var new_Term_2 = _mapper.Map<Term, Term>(new_Term, term);
            await _term_Repository.Update_And_Save_Recoord_Async(new_Term_2);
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
