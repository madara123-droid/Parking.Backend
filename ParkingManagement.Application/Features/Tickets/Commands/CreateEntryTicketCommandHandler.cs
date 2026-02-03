using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Interfaces;

namespace ParkingManagement.Application.Features.Tickets.Commands
{
    public  class CreateEntryTicketCommandHandler: IRequestHandler<CreateEntryTicketCommand, TicketDto>
    {
        //Definition du constructeur
        private readonly ITicketRepository _ticketRepository;
        private readonly IParkingSlotRepository _parkingSlotRepository;
        private readonly IUtilisateurRepository _utilisateurRepository;

        private readonly IMapper _mapper;

        // Definition du constructeur
        public CreateEntryTicketCommandHandler(ITicketRepository ticketRepository, IParkingSlotRepository parkingSlotRepository, IUtilisateurRepository utilisateur, IMapper mapper)
        {
            _ticketRepository = ticketRepository;
            _parkingSlotRepository = parkingSlotRepository;
            _utilisateurRepository = utilisateur;
            _mapper = mapper;
        }

        //Definition de la methode Handle

        public async Task<TicketDto> Handle(CreateEntryTicketCommand request, CancellationToken cancellationToken)
        {
            // 1. verifier la place 
            var place =  await _parkingSlotRepository.GetByIdAsync(request.ParkingSLotId);
            if(place == null || !place.EstDisponible())
            {
                                throw new Exception("La place de parking n'est pas disponible");
            }

            // 2. verifier l'agent
            var agent = await _utilisateurRepository.GetByEmailAsync(request.AgentMatricule);
            if (agent == null || agent.Role != "Agent")
                throw new Exception("Agent non autorisé");

            // 3.creer le ticket
            var ticket = new Ticket(request.ParkingSLotId, DateTime.Now, request.Immatriculation);

            // 4.Occuper la place 
            place.Occuper();

            // 5.Sauvegarder
            await _ticketRepository.AddAsync(ticket);
            await _parkingSlotRepository.UpdateAsync(place);

            await _ticketRepository.SaveAsync();

            return _mapper.Map<TicketDto>(ticket);


        }

    }
}
