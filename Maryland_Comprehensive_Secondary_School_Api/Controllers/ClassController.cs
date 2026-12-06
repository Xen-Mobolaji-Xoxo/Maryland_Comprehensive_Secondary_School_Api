using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Class_Details_Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Maryland_Comprehensive_Secondary_School_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;
        private readonly IMapper _mapper;
        private readonly IClass_Details_Repository _class_Details_Repository;
        private readonly Mcss_Api_Response _mcss_Api_Response;

        public ClassController(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator, IMapper mapper, IClass_Details_Repository class_Details_Repository)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
            _mapper = mapper;
            _class_Details_Repository = class_Details_Repository;
            this._mcss_Api_Response = new();
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Class_Details_Response_Dto>> Get_Class_Details()
        {
            try
            {
                var new_class_Details = _class_Details_Repository.Get_All_Records();
                _mcss_Api_Response.Result = _mapper.Map<IEnumerable<Class_Details>, IEnumerable<Class_Details_Response_Dto>>(new_class_Details);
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

        [HttpGet("{id:guid}", Name = "Get_Class_Detail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Class_Details_Response_Dto>> Get_Class_Detail(Guid id)
        {
            try 
            { 
            if (id == Guid.Empty)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Empty Guid Error!";
                return BadRequest(_mcss_Api_Response);
            }
            var class_Detail = await _class_Details_Repository.Get_Class_Details_By_Id_Async(id);
            if (class_Detail == null)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Null Object Error";
                return BadRequest(_mcss_Api_Response);
            }
            _mcss_Api_Response.Result = _mapper.Map<Class_Details, Class_Details_Response_Dto>(class_Detail);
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<Class_Details_Response_Dto>> Create_Class_Detail([FromBody] Class_Details_Dto class_Details_Dto)
        {
            try 
            { 
            if (class_Details_Dto == null)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Null Class_Detail Error!";
                return BadRequest(_mcss_Api_Response);
            }
            var class_Detail = _mapper.Map<Class_Details_Dto,Class_Details>(class_Details_Dto);
            await _class_Details_Repository.Post_And_Save_Record_Async(class_Detail);
            class_Detail.Class_Hi_De = _hi_De_Creator.Generator(class_Detail.Class_Id, class_Detail.Class_Guid);
            await _class_Details_Repository.SaveChanges_Async();
            var class_Detail_Response_Dto = _mapper.Map<Class_Details, Class_Details_Response_Dto>(class_Detail);
            _mcss_Api_Response.Result = class_Detail_Response_Dto;
            _mcss_Api_Response.StatusCode = HttpStatusCode.OK;
            _mcss_Api_Response.IsSuccess = true;
            return CreatedAtRoute("Get_Class_Detail", new { id = class_Detail_Response_Dto.Class_Hi_De }, Ok(_mcss_Api_Response));
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPut("{id:guid}", Name = "Update_Class_Detail")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update_Existing_Class_Detail(Guid id, [FromBody] Class_Details_Dto class_Details_Dto)
        {
            try 
            { 
            if (class_Details_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Null Class_Detail error! or Empty guid!";
                return BadRequest(_mcss_Api_Response);
            }
            var class_Detail = await _class_Details_Repository.Get_Class_Details_By_Id_WithNoTracking_Async(id);
            if (class_Detail == null)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Null Class_Detail error!";
                return BadRequest(_mcss_Api_Response);
            }
            var new_class_Detail = _mapper.Map<Class_Details_Dto,Class_Details>(class_Details_Dto);
            var new_class_Detail_2 = _mapper.Map<Class_Details, Class_Details>(new_class_Detail, class_Detail);
            await _class_Details_Repository.Update_And_Save_Recoord_Async(new_class_Detail_2);
            return NoContent();
            }
            catch (Exception ex)
            {
                _mcss_Api_Response.ErrorMessages = new List<string> { ex.ToString() };
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
            }
            return BadRequest(_mcss_Api_Response);
        }

        [HttpPatch("{id:guid}", Name = "Patch_Class_Detail")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Partial_Class_Detail_Update(Guid id, JsonPatchDocument<Class_Details_Dto> patch_Dto)
        {
            try { 
            if (patch_Dto == null || id == Guid.Empty)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Null Patch_Class_Detail Error! or Empty Guid Error!";
                return BadRequest(_mcss_Api_Response);
            }
            var class_Detail = await _class_Details_Repository.Get_Class_Details_By_Id_WithNoTracking_Async(id);
            if (class_Detail == null)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = "Null Class_Detail error!";
                return BadRequest(_mcss_Api_Response);
            }
            Class_Details_Dto class_Details_Dto = new Class_Details_Dto();
            patch_Dto.ApplyTo(class_Details_Dto);
            var new_class_Detail = _mapper.Map<Class_Details_Dto, Class_Details>(class_Details_Dto);
            var new_class_Detail_2 = _mapper.Map<Class_Details, Class_Details>(new_class_Detail, class_Detail);
            await _class_Details_Repository.Update_And_Save_Recoord_Async(new_class_Detail_2);
            if (!ModelState.IsValid)
            {
                _mcss_Api_Response.StatusCode = HttpStatusCode.BadRequest;
                _mcss_Api_Response.Result = ModelState;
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
