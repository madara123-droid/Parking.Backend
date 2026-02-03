using AutoMapper;
using MediatR;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagement.Domain.Enums;

namespace ParkingManagement.Application.Features.Tickets.Commands.ProcessExit;

public class ProcessExitCommandHandler
    : IRequestHandler<ProcessExitCommand, PaiementDto>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IParkingSlotRepository _parkingSlotRepository;
    private readonly IPaymentService _paymentService;
    private readonly IMapper _mapper;

    public ProcessExitCommandHandler(
        ITicketRepository ticketRepository,
        IParkingSlotRepository parkingSlotRepository,
        IPaymentService paymentService,
        IMapper mapper)
    {
        _ticketRepository = ticketRepository;
        _parkingSlotRepository = parkingSlotRepository;
        _paymentService = paymentService;
        _mapper = mapper;
    }

    public async Task<PaiementDto> Handle(
        ProcessExitCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Récupérer le ticket
        var ticket = await _ticketRepository.GetByIdAsync(request.TicketId);
        if (ticket == null || ticket.HeureSortie.HasValue)
            throw new Exception("Ticket invalide ou déjà clôturé");

        // 2. Enregistrer la sortie
        ticket.EnregistrerSortie(DateTime.Now);
        var montant = ticket.CalculerMontant();

        // 3. Traiter le paiement
        var paiementReussi = await _paymentService.ProcessPaymentAsync(montant, request.ModePaiement);
        if (!paiementReussi)
            throw new Exception("Paiement échoué");

        // 4. Créer l'enregistrement de paiement
        var paiement = new Paiement(ticket.Id, montant,
            Enum.Parse<ModePaiement>(request.ModePaiement));

        paiement.ConfirmerPaiement(Guid.NewGuid().ToString());

        // 5. Libérer la place
        var place = await _parkingSlotRepository.GetByIdAsync(ticket.ParkingSlotId);
        place?.Liberer();

        // 6. Sauvegarder
        ticket.MarquerCommePaye();
        await _ticketRepository.UpdateAsync(ticket);
        if (place != null)
            await _parkingSlotRepository.UpdateAsync(place);
        await _ticketRepository.SaveAsync();

        return _mapper.Map<PaiementDto>(paiement);
    }
}