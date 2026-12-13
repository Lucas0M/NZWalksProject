using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.CustomActionFilters;
using NZWalks.Data;
using NZWalks.Models.Domain;
using NZWalks.Models.DTO;
using NZWalks.Repositories;

namespace NZWalks.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WalksController : ControllerBase
{
    private readonly IWalkRepository _walkRepository;
    private readonly IMapper _mapper;

    public WalksController(IWalkRepository walkRepository, IMapper mapper)
    {
        _walkRepository = walkRepository;
        _mapper = mapper;
    }

    // GET - WALKS
    // /api/walks?filterOn=Name&filterQuery=Park&sortBy=Name&isAscending=true&pageNumber=1&pageSize=1000
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery,
        [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 1000)
    {
        var walksDomain = await _walkRepository.GetAllAsync(filterOn, filterQuery, sortBy, isAscending ?? true, pageNumber, pageSize);

        return Ok(_mapper.Map<List<WalkDto>>(walksDomain));
    }

    [HttpGet]
    [Route("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        Walk? walkDomain = await _walkRepository.GetByIdAsync(id);

        if (walkDomain == null)
        {
            return NotFound();
        }
    
        return Ok(_mapper.Map<WalkDto>(walkDomain));
    } 

    [HttpPost]
    [ValidateModel]
    public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
    {
        var walkDomainModel = _mapper.Map<Walk>(addWalkRequestDto);

        await _walkRepository.CreateAsync(walkDomainModel);

        var walkDto = _mapper.Map<WalkDto>(walkDomainModel);

        return CreatedAtAction(nameof(GetById), new { id = walkDomainModel.Id }, walkDto);
    }

    [HttpPut]
    [Route("{id:guid}")]
    [ValidateModel]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateWalkRequestDto updateWalkRequestDto)
    {
        var walkDomain = _mapper.Map<Walk>(updateWalkRequestDto);

        walkDomain = await _walkRepository.UpdateAsync(id, walkDomain);

        if (walkDomain == null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<WalkDto>(walkDomain));
    }

    [HttpDelete]
    [Route("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var walkDomain = await _walkRepository.DeleteAsync(id);

        if (walkDomain == null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<WalkDto>(walkDomain));

    }
    
}