using Microsoft.EntityFrameworkCore;
using Tutorial7Solution.Data;
using Tutorial7Solution.Dtos;
using Tutorial7Solution.Models;

namespace Tutorial7Solution.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcResponseDto>> GetAllAsync()
    {
        return await _context.PCs
            .Select(pc => ToPcResponse(pc))
            .ToListAsync();
    }

    public async Task<PcComponentsResponseDto?> GetComponentsAsync(int id)
    {
        return await _context.PCs
            .Where(pc => pc.Id == id)
            .Select(pc => new PcComponentsResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PCComponents.Select(pcc => new PcComponentDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDto
                    {
                        Code = pcc.Component.Code,
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.Manufacturer.Id,
                            Abbreviation = pcc.Component.Manufacturer.Abbreviation,
                            FullName = pcc.Component.Manufacturer.FullName,
                            FoundationDate = pcc.Component.Manufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pcc.Component.Type.Id,
                            Abbreviation = pcc.Component.Type.Abbreviation,
                            Name = pcc.Component.Type.Name
                        }
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PcResponseDto> CreateAsync(PcRequestDto request)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        return ToPcResponse(pc);
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto request)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null) return null;

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();
        return ToPcResponse(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }

    private static PcResponseDto ToPcResponse(PC pc)
    {
        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}
