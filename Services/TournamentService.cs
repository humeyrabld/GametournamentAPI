using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GameTournamentApi.Data;
using GameTournamentApi.Dtos;
using GameTournamentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameTournamentApi.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TournamentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TournamentResponseDTO> CreateTournamentAsync(TournamentCreateDTO tournamentCreateDTO)
        {
            var tournament = _mapper.Map<Tournament>(tournamentCreateDTO);
            await _context.Tournaments.AddAsync(tournament);
            await _context.SaveChangesAsync();
            return _mapper.Map<TournamentResponseDTO>(tournament);
        }

        public async Task<IEnumerable<TournamentResponseDTO>> GetAllTournamentsAsync()
        {
            var tournaments = await _context.Tournaments.ToListAsync();
            return _mapper.Map<IEnumerable<TournamentResponseDTO>>(tournaments);
        }

        public async Task<TournamentResponseDTO> GetTournamentByIdAsync(int id)
        {
            var tournament = await _context.Tournaments.FindAsync(id);
            return _mapper.Map<TournamentResponseDTO>(tournament);
        }

        public async Task<bool> UpdateTournamentAsync(int id, TournamentUpdateDTO tournamentUpdateDTO)
        {
            var tournament = await _context.Tournaments.FindAsync(id);
            if (tournament == null) return false;

            _mapper.Map(tournamentUpdateDTO, tournament);
            _context.Tournaments.Update(tournament);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTournamentAsync(int id)
        {
            var tournament = await _context.Tournaments.FindAsync(id);
            if (tournament == null) return false;

            _context.Tournaments.Remove(tournament);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
